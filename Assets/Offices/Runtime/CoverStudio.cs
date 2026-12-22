using System.Collections.Generic;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        const int IconsPerPage = 15;
        readonly CoverRenderer coverRenderer = new();
        CoverLibrary covers;
        GameRandom coverRoll;
        MangaCover draftCover, editingCover;
        readonly List<CoverLibrary.Element> libraryPage = new();
        string suggestedName;
        int fantasy, artPage, layer, colorPart;
        bool customArtwork, allElements;
        readonly CoverTransform gesture = new();
        CoverTransform.Tool hoverTool;
        string DraftTitle => string.IsNullOrWhiteSpace(draftName) ? suggestedName : draftName.Trim();
        Genre CoverGenre => selectedTitle?.genre ?? draftGenre;
        int CoverTopic => selectedTitle?.topic ?? primary;
        int OtherTopic => selectedTitle?.secondTopic ?? secondary;

        void RefreshArtwork()
        {
            suggestedName = covers.Title(coverRoll,draftGenre,primary,secondary,true);
            if (!customArtwork)
                draftCover = covers.Generate(coverRoll,draftGenre,primary,secondary);
        }

        void OpenStudio()
        {
            if (selectedTitle?.completed==true) return;
            editingCover = (selectedTitle?.cover ?? draftCover).Copy();
            SetLayer(editingCover.layers.Count-1);
            ShowElements(false);
        }

        void CloseStudio(bool save)
        {
            if (save && selectedTitle?.completed!=true)
            {
                if (selectedTitle==null) { draftCover = editingCover; customArtwork = true; }
                else selectedTitle.cover = editingCover;
            }
            editingCover = null;
            coverRenderer.Clear();
            gesture.End();
        }

        void ShowElements(bool showAll)
        {
            artPage = 0;
            allElements = showAll;
            libraryPage.Clear();
            if (showAll) libraryPage.AddRange(covers.elements);
            else
            {
                AddTheme(CoverTopic);
                if (OtherTopic>=0) AddTheme(OtherTopic);
            }
        }

        void AddTheme(int topic)
        {
            foreach (string id in covers.themes[topic].motifs)
            {
                var art = covers.Art(id);
                if (!libraryPage.Contains(art)) libraryPage.Add(art);
            }
        }

        void SetLayer(int index)
        {
            layer = index;
            colorPart = 0;
            gesture.End();
        }

        static void DrawElement(Rect rect, CoverLibrary.Element art, int[] slots, Color[] colors)
        {
            if (Event.current.type!=EventType.Repaint) return;
            for (int i=0;i<art.masks.Length;i++)
                Texture(rect,art.masks[i].asset,colors[slots[i]]);
        }

        void DrawCover(Rect area, MangaCover cover, string title, bool showTitle)
        {
            if (Event.current.type!=EventType.Repaint || cover==null) return;
            Color[] colors = covers.palettes[(int)cover.palette].colors;
            float k = area.width/600;
            Texture(area,coverRenderer.Render(covers,cover,showTitle,cover==editingCover ? layer : -1),Color.white);
            if (showTitle && cover.titleBand!=2)
            {
                float y = (cover.titleBand==0 ? 48 : 714)*k;
                var band = new Rect(area.x+22*k,area.y+y,556*k,120*k);
                Box(band,colors[0]);
                Box(new Rect(band.x,band.yMax,556*k,8*k),colors[2]);
                var textArea=Inset(band,12*k);
                skin.Text(textArea,skin.FitTitle(title,textArea.width,8,false),74*k,colors[3]);
            }
        }

        void DragLayer(Rect sheet)
        {
            var ev = Event.current;
            float scale = sheet.width/600;
            Vector2 point = (ev.mousePosition-sheet.position)/scale;
            var stack = editingCover.layers;
            hoverTool = CoverTransform.Tool.None;
            if (layer>=0 && Hot(sheet))
                hoverTool = CoverTransform.Hit(stack[layer],point,scale);

            if (ev.type==EventType.MouseDown && ev.button==0 && Hot(sheet))
            {
                // Give the active frame priority, including its outside rotation zone.
                if (hoverTool==CoverTransform.Tool.None)
                {
                    SetLayer(-1);
                    for (int i=stack.Count-1;i>=0;i--)
                    {
                        if (!CoverTransform.Contains(stack[i],point)) continue;
                        SetLayer(i);
                        hoverTool = CoverTransform.Tool.Move;
                        break;
                    }
                }
                if (layer>=0) gesture.Begin(stack[layer],point,hoverTool);
                ev.Use();
            }
            if (gesture.Active==CoverTransform.Tool.None) return;
            if (ev.type==EventType.MouseDrag && ev.button==0)
            {
                gesture.Drag(point);
                ev.Use();
            }
            if (ev.rawType==EventType.MouseUp && ev.button==0)
            {
                gesture.End();
                ev.Use();
            }
        }

        void DrawLayerHandles(Rect sheet)
        {
            if (layer<0 || Event.current.type!=EventType.Repaint) return;
            var item = editingCover.layers[layer];
            var tool = gesture.Active==CoverTransform.Tool.None ? hoverTool : gesture.Active;
            for (int x=-1;x<=1;x++)
            for (int y=-1;y<=1;y++)
            {
                if (x==0 && y==0) continue;
                Vector2 pos = sheet.position+CoverTransform.Handle(item,x,y)*(sheet.width/600);
                if (!sheet.Contains(pos)) continue;
                bool corner = x!=0 && y!=0;
                bool hot = corner ? tool is CoverTransform.Tool.Scale or CoverTransform.Tool.Rotate :
                    tool==(x==0 ? CoverTransform.Tool.Height : CoverTransform.Tool.Width);
                float width = corner ? 9 : 7;
                var box = new Rect(pos.x-width/2,pos.y-width/2,width,width);
                Box(box,Color.black,1);
                Box(Inset(box,1),hot ? skin.Trim : Color.white,1);
            }
            string hint = tool switch
            {
                CoverTransform.Tool.Rotate => $"Rotate   {Mathf.Repeat(item.rot,360):0}°",
                CoverTransform.Tool.Width => $"Width   {item.w:0}",
                CoverTransform.Tool.Height => $"Height   {item.h:0}",
                CoverTransform.Tool.Scale => $"Scale   {item.w:0} × {item.h:0}",
                CoverTransform.Tool.Move => "Drag to move",
                _ => "Rotate just outside a corner"
            };
            skin.Text(Dir(722,432,298,29),hint,14*S,skin.Ink,false,TextAnchor.MiddleCenter,false);
        }

        void DrawStudio()
        {
            if (Event.current.isMouse) coverRenderer.Invalidate();
            var art = editingCover;
            var sheet = Dir(343,-17,354,531);
            Box(Dir(339,-21,362,539),skin.Edge);
            DragLayer(sheet);
            DrawCover(sheet,art,selectedTitle?.name ?? DraftTitle,true);
            DrawLayerHandles(sheet);
            DrawLibrary();
            DrawTools();
            Box(Dir(20,533,1000,1),skin.Edge);
            string topics = StoryRules.Topics[CoverTopic];
            if (OtherTopic>=0) topics += " + "+StoryRules.Topics[OtherTopic];
            Line(20,557,457,$"{CoverGenre}     {topics}",15,true);
            if (DirButton(Dir(496,548,171,49),"Randomize"))
            {
                editingCover = covers.Generate(coverRoll,CoverGenre,CoverTopic,OtherTopic);
                SetLayer(editingCover.layers.Count-1);
            }
            if (DirButton(Dir(679,548,138,49),"Cancel")) CloseStudio(false);
            if (DirButton(Dir(829,548,191,49),"Use cover",true)) CloseStudio(true);
        }

        void DrawLibrary()
        {
            Line(20,-24,295,"Layouts",18,true);
            for (int i=0;i<covers.layouts.Length;i++)
                if (DirButton(Dir(20+i%2*153,12+i/2*41,147,35),covers.layouts[i].name))
                {
                    editingCover = covers.Arrange(i,editingCover.palette);
                    SetLayer(-1);
                }
            Line(20,108,142,"Elements",18,true);
            if (DirButton(Dir(209,105,111,34),"Blank"))
            {
                editingCover.layers.Clear();
                SetLayer(-1);
            }
            if (DirButton(Dir(20,152,147,33),"My topics",!allElements)) ShowElements(false);
            if (DirButton(Dir(173,152,147,33),$"All {covers.elements.Length}",allElements)) ShowElements(true);
            for (int i=0;i<IconsPerPage && i+artPage*IconsPerPage<libraryPage.Count;i++)
            {
                var elem = libraryPage[i+artPage*IconsPerPage];
                int x = 20+i%3*102, y = 197+i/3*55;
                var rect = Dir(x,y,96,50);
                Box(rect,Hot(rect) ? skin.Accent : skin.Edge,skin.Radius*S);
                Box(Inset(rect,1),skin.Card,skin.Radius*S);
                float w = 34*Mathf.Min(1,elem.aspect), h = 30/Mathf.Max(1,elem.aspect);
                DrawElement(Dir(x+48-w/2,y+17-h/2,w,h),elem,elem.slots,covers.palettes[(int)editingCover.palette].colors);
                skin.Text(Dir(x+4,y+31,88,18),elem.label,12*S,skin.Ink);
                if (RosterClick(rect))
                {
                    editingCover.layers.Add(elem.Place(300,450,260));
                    SetLayer(editingCover.layers.Count-1);
                }
            }
            Pager(20,481,300,ref artPage,libraryPage.Count,IconsPerPage);
        }

        void DrawTools()
        {
            var art = editingCover;
            var layers = art.layers;
            Line(722,-24,180,"Palette",18,true);
            for (int i=0;i<covers.palettes.Length;i++)
                if (DirButton(Dir(722+i%3*101,12+i/3*41,96,35),((Genre)i).ToString(),(int)art.palette==i))
                    art.palette = (Genre)i;
            Line(722,103,108,"Canvas",15,true);
            art.background = Swatches(104,art.background);
            Line(722,153,86,"Title",15,true);
            for (int i=0;i<3;i++)
                if (DirButton(Dir(788+i*79,150,74,34),i==0 ? "Top" : i==1 ? "Base" : "Hide",art.titleBand==i))
                    art.titleBand=i;
            Line(722,206,178,"Layers",18,true);
            Line(900,206,120,$"{layer+1} of {layers.Count}",15,false,true);
            if (layers.Count==0) { Line(722,249,299,"Choose an element to add it."); return; }
            if (DirButton(Dir(722,245,40,36),"<")) SetLayer(layer<=0 ? layers.Count-1 : layer-1);
            if (DirButton(Dir(980,245,40,36),">")) SetLayer((layer+1)%layers.Count);
            skin.Text(Dir(764,245,214,36),layer<0 ? "Select a layer" : covers.Art(layers[layer].id).label,16*S,skin.Ink);
            if (layer<0) { Line(722,311,299,"Click and drag artwork to move it."); return; }
            var item = layers[layer];
            if (DirButton(Dir(722,297,70,36),"Smaller")) ResizePiece(item,1/1.12f);
            if (DirButton(Dir(798,297,70,36),"Larger")) ResizePiece(item,1.12f);
            if (DirButton(Dir(874,297,70,36),"- 15°")) item.rot -= 15;
            if (DirButton(Dir(950,297,70,36),"+ 15°")) item.rot += 15;
            if (DirButton(Dir(722,343,96,36),"Back",false,layer>0)) Reorder(-1);
            if (DirButton(Dir(823,343,96,36),"Forward",false,layer+1<layers.Count)) Reorder(1);
            if (DirButton(Dir(924,343,96,36),"Flip")) item.flip = !item.flip;
            if (DirButton(Dir(722,396,105,35),$"Part {colorPart+1} of {item.slots.Length}",false,item.slots.Length>1))
                colorPart = (colorPart+1)%item.slots.Length;
            item.slots[colorPart] = Swatches(399,item.slots[colorPart]);
            if (DirButton(Dir(722,464,143,40),"Remove"))
            {
                layers.RemoveAt(layer);
                SetLayer(-1);
            }
            if (DirButton(Dir(877,464,143,40),"Deselect")) SetLayer(-1);
        }

        int Swatches(int y, int selected)
        {
            var colors = covers.palettes[(int)editingCover.palette].colors;
            for (int i=0;i<colors.Length;i++)
            {
                var rect = Dir(838+i*37,y,32,29);
                Box(rect,i==selected ? skin.Accent : skin.Edge,2*S);
                Box(Inset(rect,(i==selected ? 4 : 1)*S),colors[i]);
                if (RosterClick(rect)) return i;
            }
            return selected;
        }

        void Reorder(int step)
        {
            var stack = editingCover.layers;
            var item = stack[layer];
            stack.RemoveAt(layer);
            stack.Insert(layer+step,item);
            layer += step;
        }

        static void ResizePiece(CoverLayer item, float factor)
        {
            float size = Mathf.Max(item.w,item.h);
            factor = Mathf.Clamp(size*factor,30,1400)/size;
            item.x -= item.w*(factor-1)/2;
            item.y -= item.h*(factor-1)/2;
            item.w *= factor;
            item.h *= factor;
        }
    }
}
