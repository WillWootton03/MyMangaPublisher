using System.Collections.Generic;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    // Both Update (world picking) and OnGUI use the same layout, including the open drop-up.
    internal readonly struct BuildMenuLayout
    {
        const float DockHeight = 212f;
        const float BottomMargin = 20f;
        public readonly int Width, Height, Columns;
        public readonly float Scale, Left, Top;
        public BuildMenuLayout(int width, int height, bool building = false)
        {
            Width = width;
            Height = height;
            Scale = Mathf.Min(width / 1140f, Mathf.Min(height / 745f, Mathf.Max(width / 1440f, .82f)));
            Left = (width - 1088 * Scale) / 2;
            Top = height - (DockHeight + BottomMargin) * Scale;
            // Keep the same camera clearance. On compact displays move the dock
            // left first, then shrink only if the Build label still needs space.
            if (building && Left < 114 * Scale)
            {
                Scale = Mathf.Min(Scale, width / (14f + 1088 + 114));
                Left = width - (1088 + 114) * Scale;
            }
            Columns = width < 880 ? 6 : 8;
        }

        public Rect R(float x, float y, float w, float h) =>
            new Rect(Left + x * Scale, Top + y * Scale, w * Scale, h * Scale);

        public Rect Dock => R(0, 0, 1088, DockHeight);

        // Keep the closed controls anchored to the bottom as the expanded menu changes size.
        public Rect Footer(float x, float y, float w, float h) => R(x, DockHeight - 57 + y, w, h);
        public Rect CloseWalls => new(Width-153*Scale,Height-139*Scale,137*Scale,40*Scale);
        public Rect Walls => new(Width-153*Scale,Height-94*Scale,137*Scale,40*Scale);
        public Rect Clock => new(Width-458*Scale,12*Scale,444*Scale,60*Scale);
        public Rect NextBackground => new(Clock.xMax-198*Scale,Clock.yMax+7*Scale,198*Scale,32*Scale);
        public Rect History(int index) => new(14*Scale,(12+34*index)*Scale,135*Scale,30*Scale);
        public static float RowHeight(bool room) => room ? 32 : 27;
        public Rect Popup(bool room, int count)
        {
            float height = count * RowHeight(room) + 12;
            return R(room ? 420 : 651, 40 - height, 221, height);
        }
    }

    internal sealed partial class BuildMenu
    {
        enum Section { Furnish, Structure, Finishes }
        enum Popup { None, Room, Type, Era, Variant, Style }
        static readonly string[] Tabs = { "FURNISH", "ROOMS", "FINISHES" };
        static readonly Icon[] TabIcons = { Icon.Chair, Icon.Room, Icon.Roller };
        static readonly Color Shade = new Color(0,0,0,.32f);
        readonly OfficeGridPreview office;
        readonly BuildCatalogue catalogue;
        readonly BuildFilter filter;
        readonly Dictionary<BuildCatalogue.Entry, string> prices = new Dictionary<BuildCatalogue.Entry, string>();
        readonly Dictionary<BuildCatalogue.Entry, int> choices = new Dictionary<BuildCatalogue.Entry, int>();
        BuildMenuSkin skin;
        BuildDecade era;
        Section tab;
        Popup popup;
        int page, previousPage = -1;
        float pageStarted;
        Vector2 cardOffset;
        BuildMenuLayout layout;
        BuildCatalogue.Entry preview;
        string pageText;
        int lastPage = -1, lastTotal;
        float menuScale=1;
        float S => layout.Scale*menuScale;
        Rect R(float x, float y, float w, float h)
        {
            var rect = layout.R(x, y, w, h);
            rect.position += cardOffset;
            return rect;
        }
        static bool Hot(Rect r) => r.Contains(Event.current.mousePosition);
        // Consume the press before any control on the underlying page can act on it.
        static bool ClickedOutside(Rect bounds)
        {
            var ev = Event.current;
            if (ev.type != EventType.MouseDown || ev.button != 0 || Hot(bounds)) return false;
            GUI.FocusControl(null);
            ev.Use();
            return true;
        }

        bool Click(Rect r)
        {
            // The last option sits above the tabs and view buttons. It must win the click.
            if (popup != Popup.None && Hot(DropRect())) return false;
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        readonly List<BuildCatalogue.Entry> structure = new();

        public GameObject ResolveModel(string id) =>
            TryGetDecor(id, out var row) ? row.entry.ModelAt(row.choice) : null;

        public BuildMenu(OfficeGridPreview office)
        {
            this.office = office;
            catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
            // Share each card and its selected row across Structure and Furnish search.
            string[] examples = { null, "Office desk", "Computer", "Meeting table", "Sofa", "Fridge",
                "Dining table", "Bathroom sink", "Bookshelf", "Reception desk" };
            foreach (var entry in catalogue.structure)
            {
                if (entry.tool != BuildTool.Room) { structure.Add(entry); continue; }
                for (int i = 1; i < BuildFilter.Rooms.Length; i++)
                {
                    var example = System.Array.Find(catalogue.items, item => item.label == examples[i]);
                    var room = new BuildCatalogue.Entry {
                        label = BuildFilter.Rooms[i], tool = BuildTool.Room, thumbnail = example?.ThumbnailAt(0) ?? -1,
                        rooms = (BuildRoom)(1 << (i - 1)), price = entry.price
                    };
                    structure.Add(room);
                    prices.Add(room, Price(room));
                }
            }
            var searchable = new List<BuildCatalogue.Entry>(catalogue.items);
            if (office.Building.Count == 1) searchable.RemoveAll(item => item.propKind == FurnitureKind.Stairs);
            foreach (var item in searchable)
                if (item.category == BuildCategory.Architecture) structure.Add(item);
            foreach (var item in searchable)
                if (item.alsoArchitecture) structure.Add(item);
            foreach (var item in catalogue.structure)
                if (item.IsOpening) searchable.Add(item);
                else prices.Add(item, Price(item));
            filter = new BuildFilter(searchable.ToArray());
            foreach (var item in searchable)
            {
                prices.Add(item, Price(item));
                if (!item.UsesModel) continue;
                for (int i = 0; i < item.ChoiceCount; i++)
                {
                    var source = item.ModelAt(i);
                    if (source != null) decor.Add(source.name, (item, i));
                }
            }
        }

        // Scene references choose the initial rows. Hotkeys and clicks then share the user's choices.
        public void SetDefault(GameObject model)
        {
            if (model != null && TryGetDecor(model.name, out var row)) choices[row.entry] = row.choice;
        }

        public void BeginCard(BuildTool tool)
        {
            foreach (var entry in tool is BuildTool.Door or BuildTool.Window or BuildTool.Archway ? catalogue.structure : catalogue.items)
                if (entry.tool == tool)
                {
                    choices.TryGetValue(entry, out int choice);
                    office.BeginDecor(entry, choice);
                    return;
                }
        }

        string Price(BuildCatalogue.Entry entry)
        {
            if (entry.tool == BuildTool.Move) return "Tool";
            if (entry.tool == BuildTool.Room) return "$" + TileGrid.RoomTilePrice + " per tile";
            var amount = office.Price(entry.tool) ?? entry.price;
            return amount < 0 ? "TBD" : "$" + amount;
        }

        public void Dispose()
        {
            skin?.Dispose();
            coverRenderer.Clear();
        }

        public bool Dismiss()
        {
            if (popup == Popup.None && preview == null) return false;
            popup = Popup.None;
            preview = null;
            return true;
        }

        public void Reset()
        {
            Dismiss();
            tab = Section.Furnish;
            Typing = false;
            if (filter.Search.Length > 0) filter.SetSearch("");
            filter.SetType(BuildCategory.All);
            filter.SetRoom(0);
            previousPage = -1;
            page = 0;
        }

        public void Shortcut(BuildTool tool)
        {
            Dismiss();
            if (tool == BuildTool.Floor || tool == BuildTool.WallPaint) tab = Section.Finishes;
            else if (tool == BuildTool.Desk || tool == BuildTool.Chair || tool == BuildTool.Computer) Reset();
            else tab = Section.Structure;
            previousPage = -1;
            page = 0;
            office.Activate(tool);
        }

        IReadOnlyList<BuildCatalogue.Entry> Entries => tab == Section.Structure ? structure : filter.Results;
        int PageCount => layout.Columns == 0 ? 1 : Mathf.Max(1, (Entries.Count + layout.Columns - 1) / layout.Columns);
        int[] Counts => popup == Popup.Room ? filter.RoomCounts : filter.TypeCounts;
        Rect DropRect()
        {
            if (ChoosingStyle) return StylePopup();
            int count = 0;
            for (int i = 0; i < Counts.Length; i++) if (i == 0 || Counts[i] > 0) count++;
            return layout.Popup(popup == Popup.Room, count);
        }

        public bool Covers(Vector3 mouse)
        {
            if (StartMenuOpen || MonthRecapOpen || GameMenuOpen || RosterOpen || PublishingOpen) return true;
            var bounds = new BuildMenuLayout(Screen.width, Screen.height, office.BuildMenuOpen);
            var point = new Vector2(mouse.x, Screen.height - mouse.y);
            if (bounds.Clock.Contains(point)) return true;
            if (!office.BuildMenuOpen)
            {
                if (office.DebugMode && bounds.NextBackground.Contains(point)) return true;
                if (CoversDashboard(bounds,point)) return true;
            }
            else if (bounds.History(0).Contains(point) || bounds.History(1).Contains(point)) return true;
            if (office.Sound?.HasMusic == true && PlayerBounds(bounds).Contains(point)) return true;
            if (!office.BuildMenuOpen) return false;
            if (office.Picker?.Open == false)
                return bounds.Footer(421,7,196,43).Contains(point) || bounds.Footer(628,7,138,43).Contains(point)
                    || bounds.Walls.Contains(point) || bounds.CloseWalls.Contains(point);
            // The first outside click dismisses the menu without also placing the current brush.
            if (popup != Popup.None) return true;
            return bounds.Dock.Contains(point) || (preview != null && bounds.R(673,-45,415,43).Contains(point));
        }

        public void ChangePage(int step)
        {
            if (tab != Section.Furnish || PageCount <= 1 || popup != Popup.None) return;
            int next = Mathf.Clamp(page + step, 0, PageCount - 1);
            if (next == page) return;
            office.Activate(BuildTool.Move);
            previousPage = page;
            page = next;
            pageStarted = Time.unscaledTime;
            Dismiss();
        }

        public void Draw(BuildDecade decade, string readout, string hint)
        {
            var next = new BuildMenuLayout(Screen.width, Screen.height, office.BuildMenuOpen);
            if (layout.Columns != next.Columns && HasSelection)
                page = Mathf.Max(0, IndexOfCard(selectedCard)) / next.Columns;
            layout = next;
            if (skin == null || era != decade)
            {
                skin?.Dispose();
                era = decade;
                skin = new BuildMenuSkin(catalogue, era);
            }
            if (office.BuildMenuOpen) skin.DrawBuildFrame(layout);
            if (StartMenuOpen)
            {
                DrawStartMenu();
                return;
            }
            if (MonthRecapOpen)
            {
                DrawMonthRecap();
                return;
            }
            // Wait for an unobstructed view so a weekly signing cannot interrupt a build or a dialog.
            if (HasNewTitle && CanPublish && !showingAcceptance && !office.BuildMenuOpen && !RosterOpen &&
                !GameMenuOpen && editingCover==null && picking==PublishPick.Closed && researchChoice==null)
                OpenSignedTitle();
            if (PublishingOpen)
            {
                DrawPublishing();
                return;
            }
            if (RosterOpen)
            {
                DrawRoster();
                return;
            }
            if (GameMenuOpen)
            {
                DrawGameMenu();
                return;
            }
            DrawStatus();
            DrawPlayer();
            if (!office.BuildMenuOpen)
            {
                DrawClosed();
                return;
            }
            if (popup == Popup.None) DrawToolHint(readout, hint);
            if (office.Picker?.Open == false)
            {
                DrawCloseWalls(layout.CloseWalls);
                DrawWalls(layout.Walls);
                if (Utility(layout.Footer(421,7,196,43),Icon.Roller,"Show finishes")) office.Picker.Open = true;
                if (Utility(layout.Footer(628,7,138,43),Icon.Close,"B  Close")) office.ToggleBuildMenu();
                return;
            }
            if (popup != Popup.None && Event.current.type == EventType.MouseDown &&
                !Hot(DropRect()) && !Hot(R(ChoosingStyle ? 224 : 420,47,ChoosingStyle ? 648 : 452,44)))
            {
                Dismiss();
                if (!Hot(layout.Dock)) Event.current.Use();
            }
            // Changing pages cancels placement. A held item keeps wheel control with the camera.
            if (!office.DraggingItem && tab != Section.Finishes && popup == Popup.None && PageCount > 1 && Hot(layout.Dock) &&
                Event.current.type == EventType.ScrollWheel && Event.current.delta.y != 0)
            {
                ChangePage(Event.current.delta.y > 0 ? 1 : -1);
                Event.current.Use();
            }
            if (Typing && (tab != Section.Furnish || HasSelection || office.SelectedDecor != null ||
                (Event.current.type == EventType.MouseDown && !Hot(R(224,47,185,41)))))
            {
                Typing = false;
                GUI.FocusControl(null);
            }
            Frame();
            TabsAndTools();
            Header();
            if (!office.BuildMenuOpen) return;
            if (tab == Section.Finishes) Finishes();
            else Cards();
            if (ChoosingStyle) StyleOptions();
            else if (popup != Popup.None) Options();
        }

        void DrawStatus()
        {
            DrawClock(layout.Clock);
            if (office.BuildMenuOpen)
            {
                if (Utility(layout.History(0),Icon.Undo,"Undo  Ctrl Z",office.CanUndo)) office.UndoBuild();
                if (Utility(layout.History(1),Icon.Redo,"Redo  Ctrl Y",office.CanRedo)) office.RedoBuild();
                return;
            }

        }

        void DrawToolHint(string readout, string hint)
        {
            // Keep placement costs and instructions beside the active tool, off the office HUD.
            if (string.IsNullOrEmpty(hint)) return;
            var panel = office.Picker?.Open == false ? layout.Footer(208,-54,672,52) : R(0,-57,662,52);
            Box(panel,skin.Tab,skin.Radius*S);
            skin.Text(new Rect(panel.x+10*S,panel.y+3*S,panel.width-20*S,22*S),readout,15*S,skin.Head,true);
            skin.Text(new Rect(panel.x+10*S,panel.y+25*S,panel.width-20*S,23*S),hint,14*S,skin.Trim,true);
        }

        bool Utility(Rect r, Icon icon, string text, bool enabled = true)
        {
            var ink = enabled ? skin.Head : Color.Lerp(skin.Head,skin.Tab,.58f);
            Box(r, skin.Trim, skin.Radius*S);
            Box(Inset(r,1), enabled && Hot(r) ? Color.Lerp(skin.Tab,skin.Trim,.22f) : skin.Tab, skin.Radius*S);
            bool iconOnly = string.IsNullOrEmpty(text);
            float iconX = iconOnly ? r.center.x-8*S : r.x+9*S;
            skin.Symbol(new Rect(iconX,r.center.y-8*S,16*S,16*S),icon,ink);
            if (!iconOnly) skin.Text(new Rect(r.x+27*S,r.y,r.width-33*S,r.height),text,15*S,ink,true);
            return enabled && Click(r);
        }

        void DrawCloseWalls(Rect rect)
        {
            if (Utility(rect,Icon.View,office.ShowCloseWalls ? "Hide near" : "Show near"))
                office.ToggleCloseWalls();
        }

        void DrawWalls(Rect rect)
        {
            if (Utility(rect,Icon.Walls,office.WallLabel)) office.ToggleWallHeight();
        }

        void Frame()
        {
            var jacket = R(0,33,1088,177);
            Box(R(1,38,1088,177),Shade,6*S);
            Box(jacket,skin.PaperStyle ? skin.Trim : skin.Edge,6*S);
            if (skin.PaperStyle)
            {
                Box(R(8,197,1072,8),skin.Edge);
                Box(R(8,199,1072,4),skin.Paper);
            }
            Box(R(7,40,1074,160),skin.Paper,skin.Radius*S);
            skin.Banner(R(7,40,1074,53));
        }

        void TabsAndTools()
        {
            for (int i = 2; i >= 0; i--)
            {
                bool active = tab == (Section)i;
                float x = i == 0 ? 0 : i == 1 ? 137 : 293;
                float width = i == 1 ? 168 : 149;
                var r = R(x,active ? 0 : 4,width,active ? 35 : 31);
                var ink = skin.TabFace(r,active,Hot(r));
                skin.Symbol(R(x+15,10,18,18),TabIcons[i],ink);
                skin.Text(R(x+38,3,width-55,32),Tabs[i],16*S,ink,true);
                if (Click(r) && !active)
                {
                    Dismiss();
                    tab = (Section)i;
                    previousPage = -1;
                    page = 0;
                    office.Activate(tab == Section.Finishes ? BuildTool.Floor : BuildTool.Move);
                }
            }
            if (Utility(R(601,0,98,31),Icon.Move,"Move")) { Dismiss(); office.Activate(BuildTool.Move); }
            if (Utility(R(704,0,119,31),Icon.Rotate,"R  Rotate",office.CanRotate)) office.Rotate();
            DrawCloseWalls(R(828,0,122,31));
            DrawWalls(R(955,0,133,31));
        }

        const string SearchName = "OfficeBuildSearch";
        GUIStyle searchStyle;
        public bool Typing { get; private set; }

        void ApplySearch(string value)
        {
            filter.SetSearch(value);
            previousPage = -1;
            page = 0;
            preview = null;
        }

        void SearchBox()
        {
            var field = R(224,47,185,41);
            var input = R(233,49,146,37);
            var e = Event.current;
            bool clear = filter.Search.Length != 0;
            if (Typing && e.type == EventType.KeyDown &&
                (e.keyCode == KeyCode.Escape || e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
            {
                if (e.keyCode == KeyCode.Escape) ApplySearch("");
                GUI.FocusControl(null);
                Typing = false;
                e.Use();
            }

            skin.CardFace(field,Hot(field) || Typing,false,true);
            if (searchStyle == null)
            {
                searchStyle = new GUIStyle(GUIStyle.none) {
                    alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip,
                    fontStyle = FontStyle.Bold, font = GUI.skin.textField.font
                };
            }
            searchStyle.fontSize = Mathf.Max(9, Mathf.RoundToInt(16 * S));
            // IMGUI starts the empty caret at the top of the content area.
            int inset = Mathf.Max(0, Mathf.FloorToInt((input.height - searchStyle.lineHeight) * .5f));
            searchStyle.padding.top = searchStyle.padding.bottom = inset;
            searchStyle.normal.textColor = searchStyle.focused.textColor = skin.Ink;
            var oldCursor = GUI.skin.settings.cursorColor;
            GUI.skin.settings.cursorColor = skin.Ink;
            GUI.SetNextControlName(SearchName);
            string next = GUI.TextField(input, filter.Search, 48, searchStyle);
            GUI.skin.settings.cursorColor = oldCursor;
            Typing = GUI.GetNameOfFocusedControl() == SearchName;
            if (next != filter.Search) ApplySearch(next);
            if (filter.Search.Length == 0)
            {
                if (!Typing) skin.Text(input,"Search items",16*S,skin.Ink,false,TextAnchor.MiddleLeft);
                // Leave the lens transparent so the field's current fill shows through.
                if (e.type == EventType.Repaint)
                    GUI.DrawTexture(R(383,59,14,14), Texture2D.whiteTexture,
                        ScaleMode.StretchToFill, true, 0, skin.Ink, 2*S, 7*S);
                var matrix = GUI.matrix;
                GUIUtility.RotateAroundPivot(45,R(395,71,0,0).position);
                Box(R(394,70,9,3),skin.Ink,S);
                GUI.matrix = matrix;
                if (e.type == EventType.MouseDown && Hot(field) && !Hot(input))
                {
                    GUI.FocusControl(SearchName);
                    Typing = true;
                    e.Use();
                }
            }
            else if (clear)
            {
                var reset = R(380,52,27,31);
                skin.Symbol(R(385,59,17,17),Icon.Close,skin.Ink);
                if (Click(reset)) { ApplySearch(""); GUI.FocusControl(null); Typing = false; }
            }
        }

        void Header()
        {
            Box(R(23,49,39,39),skin.Trim,20*S);
            Box(R(25,51,35,35),skin.PaperStyle ? skin.Accent : skin.Tab,18*S);
            skin.Symbol(R(31,57,23,23),Icon.Nib,skin.Head);
            skin.Text(R(73,42,150,52),HasSelection ? "Selected" : "Build Menu",28*S,skin.Head,false,TextAnchor.MiddleLeft);
            var entry = selectedCard ?? office.SelectedDecor;
            if (entry != null && entry.HasVariants) AppearanceFields(entry);
            else if (tab == Section.Furnish) SearchBox();
            else
            {
                for (int i = 0; i < 2; i++)
                {
                    Box(R(232,67+3*i,74,1),skin.Trim);
                    Box(R(329,67+3*i,74,1),skin.Trim);
                }
                skin.Text(R(308,57,20,22),"Ã¢â€”â€ ",11*S,skin.Trim,true);
            }
            if (tab == Section.Furnish && entry?.HasVariants != true)
            {
                Selector(420,Popup.Room,Icon.Room,"ROOM TYPE",BuildFilter.Rooms[filter.RoomIndex]);
                Selector(651,Popup.Type,Icon.Box,"ITEM TYPE",BuildFilter.Categories[(int)filter.Type]);
            }
            if (tab == Section.Structure && entry?.HasVariants != true)
                skin.Text(R(430,45,430,46),"Rooms & architecture",18*S,skin.Head,false,TextAnchor.MiddleRight);
            if (tab != Section.Finishes && PageCount > 1)
            {
                page = Mathf.Min(page, PageCount-1);
                if (page != lastPage || PageCount != lastTotal)
                {
                    pageText = (page+1) + " / " + PageCount;
                    lastPage = page;
                    lastTotal = PageCount;
                }
                skin.Text(R(923,45,58,46),pageText,16*S,skin.Head,true);
                if (Arrow(889,false,page > 0)) ChangePage(-1);
                if (Arrow(982,true,page+1 < PageCount)) ChangePage(1);
            }
            var close = R(1035,52,32,32);
            skin.Primary(close,Hot(close));
            skin.Symbol(R(1041,58,20,20),Icon.Close,skin.AccentText);
            if (Click(close)) office.ToggleBuildMenu();
        }

        // Use the space between the title and page counter for appearance controls.
        bool Arrow(float x, bool down, bool enabled)
        {
            var r = R(x,52,32,32);
            Box(r,skin.Trim,3*S);
            Box(Inset(r,1),enabled && Hot(r) ? Color.Lerp(skin.Tab,skin.Trim,.2f) : skin.Tab,3*S);
            var matrix = GUI.matrix;
            if (down) GUIUtility.RotateAroundPivot(180, r.center);
            skin.Symbol(R(x+7,59,18,18),Icon.Up,enabled ? skin.Head : Color.Lerp(skin.Head,skin.Tab,.64f));
            GUI.matrix = matrix;
            return enabled && Click(r);
        }

        void Selector(float x, Popup id, Icon icon, string title, string value)
        {
            var r = R(x,47,221,41);
            skin.CardFace(r,Hot(r) || popup==id,false,true);
            skin.Symbol(R(x+11,57,21,21),icon,skin.Ink);
            skin.Text(R(x+42,49,145,15),title,12*S,skin.Ink,true,TextAnchor.MiddleLeft);
            skin.Text(R(x+42,61,149,25),value,17*S,skin.Ink,false,TextAnchor.MiddleLeft);
            skin.Symbol(R(x+192,60,16,16),Icon.Up,skin.Ink);
            if (!Click(r)) return;
            preview = null;
            popup = popup == id ? Popup.None : id;
        }

        void Options()
        {
            bool rooms = popup == Popup.Room;
            var values = rooms ? BuildFilter.Rooms : BuildFilter.Categories;
            var counts = Counts;
            int selected = rooms ? filter.RoomIndex : (int)filter.Type;
            var r = DropRect();
            Box(new Rect(r.x,r.y+3,r.width,r.height),Shade,4*S);
            Box(r,skin.Edge,4*S);
            Box(Inset(r,1),skin.Paper,4*S);
            float y = r.y+6*S;
            float rowHeight = BuildMenuLayout.RowHeight(rooms) * S;
            for (int i=0; i<values.Length; i++)
            {
                if (i != 0 && counts[i] == 0) continue;
                var row = new Rect(r.x+5*S,y,r.width-10*S,rowHeight);
                var ink = selected==i ? skin.AccentText : skin.Ink;
                if (selected==i) skin.Primary(row,false);
                else if (Hot(row)) Box(row,skin.Hover);
                if (selected==i) skin.Symbol(new Rect(r.x+11*S,row.center.y-7*S,14*S,14*S),Icon.Check,ink);
                skin.Text(new Rect(r.x+33*S,y,144*S,rowHeight),values[i],15*S,ink,false,TextAnchor.MiddleLeft);
                skin.Text(new Rect(r.xMax-43*S,y,34*S,rowHeight),counts[i].ToString(),14*S,ink,true);
                y+=rowHeight;
                if (!GUI.Button(row, GUIContent.none, GUIStyle.none)) continue;
                if (rooms) filter.SetRoom(i);
                else filter.SetType((BuildCategory)i);
                previousPage = -1;
                page = 0;
                Dismiss();
                office.Activate(BuildTool.Move);
                return;
            }
        }

        // Use the same row for furniture, structural tools and finish samples.
        Rect Card(float x, float width) => R(x,99,width,95);

        void Cards()
        {
            if (Entries.Count == 0)
            {
                skin.Text(R(115,112,580,60),"No matches. Try another name, room or item type.",18*S,skin.Ink);
                var reset = R(712,122,190,40);
                skin.Primary(reset,Hot(reset));
                skin.Text(reset,"Clear all filters",16*S,skin.AccentText,true);
                if (Click(reset)) Reset();
                return;
            }
            float t = Mathf.Clamp01((Time.unscaledTime - pageStarted) / .16f);
            if (previousPage < 0 || t >= 1 || tab != Section.Furnish)
            {
                previousPage = -1;
                DrawPage(page, true);
                return;
            }
            // Clip both rows to the card strip. Page down brings the next row up from below.
            var strip = R(8,96,1072,101);
            GUI.BeginGroup(strip);
            float distance = Mathf.Sign(page - previousPage) * strip.height;
            float offset = -distance * Mathf.SmoothStep(0, 1, t);
            cardOffset = -strip.position + Vector2.up * offset;
            DrawPage(previousPage, false);
            cardOffset.y += distance;
            DrawPage(page, true);
            cardOffset = Vector2.zero;
            GUI.EndGroup();
        }

        BuildCatalogue.Entry pressedCard;
        Vector2 cardPress;

        void DrawPage(int number, bool interactive)
        {
            float step = 1062f / layout.Columns;
            int first = number * layout.Columns;
            for (int n=0; n<layout.Columns && first+n<Entries.Count; n++)
            {
                var entry = Entries[first+n];
                float x = 13 + n*step;
                var tile = Card(x+3,step-7);
                bool decor = entry.UsesModel;
                choices.TryGetValue(entry, out int choice);
                bool locked = !office.Available(entry.tool) || (decor && entry.ModelAt(choice) == null);
                bool selected = HasSelection ? entry == selectedCard : locked ? preview == entry : decor ? office.SelectedDecor == entry :
                    office.ActiveTool == entry.tool && preview == null &&
                    (entry.tool != BuildTool.Room || entry.rooms == office.SelectedRoomType);
                skin.CardFace(tile,Hot(tile),selected);
                var art = R(x+step/2-34,102,68,53);
                if (entry.HasVariants) skin.Thumbnail(art,entry.variants[choice].thumbnail);
                else if (entry.thumbnail >= 0) skin.Thumbnail(art,entry.thumbnail);
                else skin.Symbol(R(x+step/2-20,109,40,40),entry.tool == BuildTool.Room ? Icon.Room : Icon.Move,skin.Ink);
                skin.Text(R(x+6,153,step-12,21),entry.DisplayName,15*S,skin.Ink);
                if (entry.HasVariants && Hot(tile))
                    skin.Text(R(x+6,172,step-12,20),"View options",13*S,skin.Accent,true);
                else if (decor && Hot(tile))
                    skin.Text(R(x+6,172,step-12,20),entry.PlacementAt(choice),13*S,skin.Accent,true);
                else skin.Text(R(x+6,172,step-12,20),prices[entry],15*S,skin.Accent,true);
                if (locked || selected)
                {
                    var badge = R(x+step-24,99,20,20);
                    Box(badge,selected ? skin.Accent : skin.Paper,3*S);
                    skin.Symbol(Inset(badge,3*S),locked ? Icon.Lock : Icon.Check,selected ? skin.AccentText : skin.Ink);
                }
                if (!interactive) continue;
                var ev = Event.current;
                if (ev.rawType == EventType.MouseUp) pressedCard = null;
                if (ev.type == EventType.MouseDown && ev.button == 0 && Hot(tile))
                {
                    pressedCard = decor && !locked && !entry.IsOpening &&
                        entry.tool != BuildTool.WallItem && entry.tool != BuildTool.Rug ? entry : null;
                    cardPress = ev.mousePosition;
                }
                if (ev.type == EventType.MouseDrag && ev.button == 0 && pressedCard == entry &&
                    cardPress.y - ev.mousePosition.y > 12 * S)
                {
                    pressedCard = null;
                    GUIUtility.hotControl = 0;
                    Dismiss();
                    office.BeginDecor(entry, choice, menuDrag: true);
                    ev.Use();
                    continue;
                }
                if (!Click(tile)) continue;
                Dismiss();
                if (locked)
                {
                    office.Activate(BuildTool.Move);
                    preview = selected ? null : entry;
                }
                else if (decor) office.BeginDecor(entry, choice);
                else if (entry.tool == BuildTool.Room) office.BeginWalls(entry.rooms);
                else office.Activate(entry.tool);
            }
            if (interactive && preview != null)
            {
                var r = R(673,-45,415,41);
                skin.CardFace(r,false,false,true);
                skin.Symbol(R(685,-33,16,16),Icon.Lock,skin.Accent);
                skin.Text(R(707,-45,340,41),preview.DisplayName + "    /    " + preview.placement + "    /    Preview only",15*S,skin.Ink);
                skin.Symbol(R(1058,-33,17,17),Icon.Close,skin.Ink);
                if (Click(r)) Dismiss();
            }
        }

        void Finishes()
        {
            // Floor and wall brushes keep their own material and colour when switching tools.
            var picker = office.Picker;
            if (picker == null)
            {
                if (Utility(R(420,48,160,40),Icon.Room,"Floors")) office.Activate(BuildTool.Floor);
                if (Utility(R(587,48,160,40),Icon.Roller,"Wall paint")) office.Activate(BuildTool.WallPaint);
                skin.Text(Card(13,1062),"Choose a finish to start painting",18*S,skin.Ink);
                return;
            }
            var palette = picker.Palette;
            var before = picker.Finish;
            int groups = palette.categories.Length;
            float width = 344f/(groups+1);
            for (int i=0;i<=groups;i++)
            {
                var r=R(420+width*i,51,width-5,34);
                bool active=picker.Walls ? i==groups : picker.Group==i;
                if (active) skin.Primary(r,Hot(r));
                else skin.CardFace(r,Hot(r),false,true);
                skin.Text(Inset(r,2*S), i==groups ? "Walls" : palette.categories[i],14*S,
                    active ? skin.AccentText : skin.Ink);
                if (!Click(r)) continue;
                if (picker.Walls != (i==groups)) office.Activate(i==groups ? BuildTool.WallPaint : BuildTool.Floor);
                picker = office.Picker;
                if (!picker.Walls && picker.Group != i) picker.SelectPattern(i*palette.PatternsPerCategory);
            }
            int first = picker.Walls ? 0 : picker.Group*palette.PatternsPerCategory;
            int count = picker.Walls ? palette.walls.Length : palette.PatternsPerCategory;
            var patterns = picker.Walls ? palette.walls : palette.patterns;
            float pitch = 1062f/count;
            for (int i=0;i<count;i++)
            {
                float x=16+i*pitch;
                int index=first+i;
                var tile=Card(x,pitch-7);
                var material=patterns[index].material;
                skin.CardFace(tile,Hot(tile),index+1==picker.Finish.Pattern);
                var tint=picker.Finish.Color != 0 ? palette.colors[picker.Finish.Color].color :
                    picker.Walls ? material.color : Color.white;
                if (Event.current.type == EventType.Repaint)
                    GUI.DrawTexture(R(x+8,105,pitch-23,56),material.mainTexture,ScaleMode.ScaleAndCrop,false,0,tint,0,2);
                skin.Text(R(x+6,162,pitch-19,29),patterns[index].label,15*S,skin.Ink);
                if (Click(tile)) picker.SelectPattern(index);
            }
            float step = 247f/palette.colors.Length;
            for (int i=0; i<palette.colors.Length; i++)
            {
                var r=R(772+i*step,46,step-6,27);
                Box(r,Hot(r) || picker.Finish.Color==i ? skin.Trim : skin.Tab,4*S);
                Box(Inset(r,3*S),i==0 ? Color.white : palette.colors[i].color,2*S);
                if (i==0) skin.Text(r,"Ãƒâ€”",19*S,new Color32(171,52,35,255));
                if (Click(r)) picker.SelectColor(i);
            }
            skin.Text(R(772,74,240,19),picker.ColorName,14*S,skin.Head,true);
            if (!before.Matches(picker.Finish)) office.BrushChanged();
        }
    }
}
