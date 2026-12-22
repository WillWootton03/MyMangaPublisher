using System.Linq;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        Vector2Int? inspectedTile, hoveredRoomTile;
        GUIStyle roomLabel;
        RectInt SelectedArea => inspectedTile.HasValue ? Grid.BuiltRoomAt(inspectedTile.Value) : default;
        internal RoomInspection InspectedRoom => inspectedTile.HasValue ? current?.Inspect(inspectedTile.Value) : null;
        internal RoomInspection DisplayedRoom => (hoveredRoomTile.HasValue ? current?.Inspect(hoveredRoomTile.Value) : null) ?? InspectedRoom;
        internal void CloseRoomDetails() => inspectedTile = hoveredRoomTile = null;

        void InspectRoomAt(Ray ray)
        {
            CloseRoomDetails();
            if (OpeningHit(ray, true, out _, wallView.Visibility, false) is WallFace edge)
            {
                inspectedTile = edge.AdjacentTile;
                if (InspectedRoom == null)
                    inspectedTile = new WallFace(edge.Origin, edge.Horizontal, !edge.Positive).AdjacentTile;
            }
            if (InspectedRoom == null) inspectedTile = TryPick(ray, out var tile) ? tile : null;
            if (InspectedRoom == null) inspectedTile = null;
        }

        // Delete follows the selected tile, never the room under a moving pointer.
        internal bool RoomShortcut(KeyCode key, bool control, bool shift)
        {
            if (!BuildMenuOpen || menu.Typing) return false;
            if (control && (key == KeyCode.Y || key == KeyCode.Z))
            {
                if (key == KeyCode.Y || shift) RedoBuild();
                else UndoBuild();
                return true;
            }
            if (key == KeyCode.Y)
            {
                menu.Shortcut(BuildTool.RemoveRoom);
                return true;
            }
            if (key != KeyCode.Delete || IsPlacing || DraggingItem || menu.HasSelection ||
                selectedOpening.HasValue || InspectedRoom == null) return false;
            if (Grid.RemoveRoomAt(inspectedTile.Value)) RoomRemoved();
            return true;
        }

        void RoomRemoved()
        {
            wallTool.Cancel();
            if (InspectedRoom == null) CloseRoomDetails();
            Refresh();
        }

        // Project from floor coordinates so the type stays readable through camera
        // rotation, wall cutaways and tall furniture. Labels never capture clicks.
        void DrawRoomLabels()
        {
            if (Event.current.type!=EventType.Repaint || view==null) return;
            roomLabel ??= new GUIStyle(GUIStyle.none) {
                fontStyle=FontStyle.Bold, alignment=TextAnchor.MiddleCenter
            };
            roomLabel.font = menu.BuildFont;
            var bounds=floor.bounds;
            Vector3 Project(float x,float y)
            {
                var screen=view.WorldToScreenPoint(new Vector3(bounds.min.x+x,
                    bounds.max.y+DestinationHeight+.03f,bounds.min.z+y));
                screen.y=Screen.height-screen.y;
                return screen;
            }

            var selectedArea = SelectedArea;
            foreach (var pair in current.Rooms)
            {
                var area=pair.Key;
                if (pair.Value.Tiles==0) continue;
                var center=area.center;
                // Avoid a nested designation taking both labels at the same position.
                if (!Grid.BuiltRoomAt(Vector2Int.FloorToInt(center)).Equals(area))
                    foreach (var tile in area.allPositionsWithin)
                        if (Grid.BuiltRoomAt(tile).Equals(area)) { center=(Vector2)tile+Vector2.one*.5f; break; }
                var pos=Project(center.x,center.y);
                if (pos.z<=0) continue;
                bool selected=area.Equals(selectedArea);
                bool incomplete = !pair.Value.Ready;
                Color color = incomplete ? new Color32(171,26,20,255) : selected ? BuildYellow : Color.white;
                var a=Project(area.xMin,area.yMin);
                var b=Project(area.xMax,area.yMin);
                var c=Project(area.xMax,area.yMax);
                var d=Project(area.xMin,area.yMax);
                if (Mathf.Min(Mathf.Min(a.z,b.z),Mathf.Min(c.z,d.z))>0)
                {
                    var border = incomplete ? new Color(1f,.2f,.16f,1f) : selected ? BuildYellow : new Color(.52f,.94f,.67f,.9f);
                    float thickness = selected ? 4f : 2.5f;
                    void Outline(Vector2 from, Vector2 to)
                    {
                        if (selected) Edge(from,to,new Color(1,.88f,.59f,.95f),thickness+3);
                        Edge(from,to,border,thickness);
                    }
                    if (pair.Value.Outline == null)
                    {
                        Outline(a,b); Outline(b,c);
                        Outline(c,d); Outline(d,a);
                    }
                    else
                        foreach (var run in pair.Value.Outline)
                            Outline(Project(run.Start.x, run.Start.y), Project(run.End.x, run.End.y));
                }
                float span=Mathf.Max(Vector2.Distance(a,c),Vector2.Distance(b,d));
                roomLabel.fontSize=Mathf.RoundToInt(Mathf.Clamp(span/10f,13,24));
                var label=new Rect(pos.x-120,pos.y-21,240,42);
                var title=pair.Value.Caption;
                roomLabel.normal.textColor=incomplete ? new Color32(255,243,220,255) : new Color(.07f,.16f,.13f,.98f);
                for (int i=0;i<8;i++)
                {
                    var shade=label;
                    shade.x += Mathf.Round(2*Mathf.Cos(i*Mathf.PI/4));
                    shade.y += Mathf.Round(2*Mathf.Sin(i*Mathf.PI/4));
                    GUI.Label(shade,title,roomLabel);
                }
                roomLabel.normal.textColor=color;
                GUI.Label(label,title,roomLabel);
            }
        }

        static void Edge(Vector2 a,Vector2 b,Color color,float thickness)
        {
            var delta=b-a;
            var previous=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,a);
            Box(new Rect(a.x,a.y-thickness*.5f,delta.magnitude,thickness),color);
            GUI.matrix=previous;
        }
    }

    internal sealed partial class BuildMenu
    {
        static int NeedCount(RoomInspection room) => 1 + room.Required.Count +
            (room.Missing.Contains("Chair at computer desk") ? 1 : 0) +
            (room.Missing.Contains("3 × 3 space") ? 1 : 0);

        Rect RoomPanel(BuildMenuLayout b)
        {
            var room = office.DisplayedRoom;
            if (room == null) return default;
            float h = 123 + 25 * NeedCount(room) + (room.Workroom ? 112 : 0);
            return new Rect(14*b.Scale, 86*b.Scale, 302*b.Scale, h*b.Scale);
        }

        void DrawRoomPanel(RoomInspection room)
        {
            var panel = RoomPanel(layout);
            Rect Area(float x, float y, float w, float h) => new(panel.x+x*S, panel.y+y*S, w*S, h*S);
            var red = skin.Paper.grayscale < .45f ? new Color32(255,125,119,255) : new Color32(164,32,26,255);
            var good = skin.PaperStyle ? (Color)new Color32(38,101,75,255) : skin.Ink;
            FramedBox(panel,skin.Edge,skin.Paper,2*S,skin.Radius*S);
            Box(Area(2,2,298,45),skin.Tab,skin.Radius*S);
            Box(Area(2,45,298,3),skin.Trim);
            skin.Symbol(Area(15,14,22,22),Icon.Room,skin.Trim);
            skin.BuildText(Area(48,4,200,40),room.Caption,21*S,skin.Head,TextAnchor.MiddleLeft);
            var close=Area(261,7,32,32);
            skin.Symbol(Inset(close,8*S),Icon.Close,skin.Head);
            if (Click(close)) office.CloseRoomDetails();
            skin.BuildText(Area(12,54,75,27),$"{room.Tiles} tiles",14*S,skin.Ink);
            skin.BuildText(Area(91,54,84,27),$"{room.Items} items",14*S,skin.Ink);
            skin.BuildText(Area(178,54,110,27),room.Ready ? "Ready" : "Incomplete",14*S,room.Ready ? good : red);
            Box(Area(88,61,1,14),skin.Edge);
            Box(Area(177,61,1,14),skin.Edge);
            Box(Area(16,86,270,1),skin.Edge);
            float y = 91;
            if (room.Workroom)
            {
                float score = room.SharedMood(office.ActiveTier);
                skin.BuildText(Area(16,y,160,30),"Room mood",17*S,skin.Ink,TextAnchor.MiddleLeft);
                skin.BuildText(Area(183,y,102,30),$"{score:0.#}%",19*S,skin.Ink,TextAnchor.MiddleRight);
                Box(Area(16,y+34,270,7),Color.Lerp(skin.Paper,skin.Edge,.48f),3*S);
                if (score > 0) Box(Area(16,y+34,2.7f*score,7),good,3*S);
                Box(Area(16,y+54,270,1),skin.Edge);
                y += 59;
            }
            skin.BuildText(Area(16,y,200,24),"ROOM NEEDS",13*S,skin.Ink,TextAnchor.MiddleLeft);
            y += 25;
            Need("Accessibility",room.Accessible ? 1 : 0);
            foreach (var item in room.Required)
                Need(char.ToUpperInvariant(item[0]) + item.Substring(1),room.Count(item));
            if (room.Missing.Contains("Chair at computer desk")) Need("Chair at computer desk",0);
            if (room.Missing.Contains("3 × 3 space")) Need("3 × 3 space",0);
            if (room.Workroom)
            {
                Box(Area(16,y+6,270,1),skin.Edge);
                var (value, _) = office.ProductivityFor(room);
                skin.BuildText(Area(16,y+11,192,35),"Current productivity",17*S,skin.Ink,TextAnchor.MiddleLeft);
                skin.BuildText(Area(210,y+11,76,35),$"{value*100:0.#}%",20*S,skin.Ink,TextAnchor.MiddleRight);
            }

            void Need(string name,int count)
            {
                var color = count == 0 ? (Color)red : good;
                float left = count == 0 ? 33 : 16;
                if (count == 0) Box(Area(17,y+10,7,7),red,4*S);
                skin.BuildText(Area(left,y,210-left,25),name,15*S,color,TextAnchor.MiddleLeft,count == 0);
                skin.BuildText(Area(216,y,70,25),$"{count} of 1",15*S,color,TextAnchor.MiddleRight);
                y += 25;
            }
        }
    }
}
