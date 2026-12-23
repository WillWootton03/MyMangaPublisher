using System;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        enum DirectoryMenu { None, Role, Range, Sort }
        const int SortX = 85, RangeX = 526, RoleX = 391;
        DirectoryMenu directoryMenu;
        static readonly string[] Departments = { "Editors", "Marketers", "Researchers" };
        static readonly (string label, RosterPool pool)[] Sections =
        {
            ("My staff", RosterPool.MyStaff), ("Available", RosterPool.Employees),
            ("Mangaka", RosterPool.Mangaka), ("Publishers", RosterPool.Publishers)
        };

        void DrawFilters()
        {
            bool staff = search.Pool is RosterPool.Employees or RosterPool.MyStaff;
            string query = DirInput(Dir(20,30,staff ? 362 : 526,38),search.Query,48,"Search by name or role");
            bool changed = query != search.Query;
            search.Query = query;
            if (staff) DropdownButton(DirectoryMenu.Role,Dir(RoleX,30,155,38),Departments[RoleIndex]);
            for (int i = 0; i < Sections.Length; i++)
            {
                var (label,pool) = Sections[i];
                if (DirButton(Dir(556+i*117,30,112,38),label,pool == search.Pool) && pool != search.Pool)
                {
                    ResetDirectory(pool);
                    return;
                }
            }

            Line(20,83,61,"Sort by",15,true);
            DropdownButton(DirectoryMenu.Sort,Dir(SortX,79,183,36),search.Sort.Label);
            bool sorted = search.SortIndex >= 0;
            if (DirButton(Dir(276,79,155,36),sorted && !search.HighestFirst ? "Lowest first" : "Highest first",false,sorted))
            {
                search.HighestFirst = !search.HighestFirst;
                changed = true;
            }
            Box(Dir(449,82,1,30),skin.Edge);
            Line(466,83,57,"Range",15,true);
            DropdownButton(DirectoryMenu.Range,Dir(RangeX,79,176,36),search.Filter.Label);
            string min = DirInput(Dir(710,79,72,36),search.Minimum,10,"Min");
            skin.Text(Dir(783,79,24,36),"to",14*S,skin.Ink);
            string max = DirInput(Dir(808,79,72,36),search.Maximum,10,"Max");
            changed |= min != search.Minimum || max != search.Maximum;
            search.Minimum = min;
            search.Maximum = max;
            int count=search.Ranges.Count;
            if (DirButton(AddFilterButton,count==0 ? "Add filters" : $"Add filters ({count})"))
            {
                if (search.AddFilter()) changed=true;
                showingFilters=hover.Show(AddFilterButton,SummaryBounds,clicked:true);
            }
            if (changed) FilterRoster();
        }

        bool showingFilters;
        Rect AddFilterButton => Dir(895,79,125,36);
        int RangeRows => Math.Max(1,Math.Min(11,search.Ranges.Count));
        int RangeColumns => Math.Max(1,(search.Ranges.Count+10)/11);
        Rect SummaryBounds => Dir(1020-292*RangeColumns,115,292*RangeColumns,81+RangeRows*32);
        Rect RangeRow(int index) => Dir(1028-292*RangeColumns+292*(index/11),157+32*(index%11),276,30);

        bool HandleFilterSummary()
        {
            var e=Event.current;
            if (directoryMenu!=DirectoryMenu.None) { hover.Reset(); showingFilters=false; return false; }
            if (e.type!=EventType.Repaint && !e.isMouse) return false;
            hover.Begin(search);
            showingFilters=hover.Show(AddFilterButton,SummaryBounds);
            if (!showingFilters || !Hot(SummaryBounds) || e.type!=EventType.MouseDown) return false;
            if (e.button==0)
            {
                GUI.FocusControl(null);
                int remove=-1;
                for(int i=0;i<search.Ranges.Count;i++)
                    if (Hot(RangeRow(i))) { remove=i; break; }
                if (remove>=0 || Hot(Dir(906,122,103,29)) && (search.Ranges.Count>0 || search.HasBounds))
                {
                    if (remove>=0) search.RemoveFilter(remove);
                    else search.ClearFilters();
                    office.Sound?.PlayEffect("ui_key");
                    FilterRoster();
                }
            }
            e.Use();
            return true;
        }

        void DrawFilterSummary()
        {
            if (!showingFilters || Event.current.type!=EventType.Repaint) return;
            var panel=SummaryBounds;
            FramedBox(panel,skin.Edge,skin.Paper,S,4*S);
            int left=1032-RangeColumns*292;
            Line(left,122,159,"Active filters",16,true);
            if (search.Ranges.Count>0 || search.HasBounds)
            {
                var clear=Dir(906,122,103,29);
                Box(clear,Hot(clear) ? skin.Hover : skin.Card,3*S);
                skin.Text(clear,"Clear all",14*S,skin.Ink);
            }
            for (int i=0;i<search.Ranges.Count;i++)
            {
                var row=RangeRow(i);
                var range=search.Ranges[i];
                Box(row,Hot(row) ? skin.Hover : skin.Card,3*S);
                skin.Symbol(new Rect(row.xMax-24*S,row.y+7*S,16*S,16*S),Icon.Close,skin.Ink);
                row.xMin+=7*S; row.xMax-=29*S;
                skin.Text(row,range.Summary,15*S,skin.Ink,false,TextAnchor.MiddleLeft);
            }
            if (search.Ranges.Count==0) Line(left,157,260,"No saved ranges",15);
            string help=search.Error ?? (search.HasBounds ?
                $"Preview   {search.Filter.Label}   {(search.Minimum.Length==0 ? "0" : search.Minimum)} to {(search.Maximum.Length==0 ? "any" : search.Maximum)}" :
                search.Ranges.Count==0 ? "Enter a minimum or maximum first." : "Select a range to remove it.");
            Line(left,160+RangeRows*32,292*RangeColumns-24,help,14);
        }

        int RoleIndex => search.Department.HasValue ? (int)search.Department.Value : 0;
        int MenuCount => directoryMenu == DirectoryMenu.Role ? Departments.Length :
            search.Fields.Count + (directoryMenu == DirectoryMenu.Sort ? 1 : 0);
        int MenuRows => MenuCount <= 12 ? MenuCount : (MenuCount+1)/2;

        Rect OptionRect(int i)
        {
            int rows = MenuRows;
            float x = directoryMenu == DirectoryMenu.Role ? RoleX : directoryMenu == DirectoryMenu.Range ? RangeX : SortX;
            float y = directoryMenu == DirectoryMenu.Role ? 73 : 120;
            return Dir(x+(i/rows)*200,y+(i%rows)*35,200,35);
        }

        string OptionLabel(int i) => directoryMenu switch
        {
            DirectoryMenu.Role => Departments[i],
            DirectoryMenu.Range => search.Fields[i].Label,
            _ => i == 0 ? RosterSearch.Original.Label : search.Fields[i-1].Label
        };

        void DropdownButton(DirectoryMenu which, Rect r, string label)
        {
            FramedBox(r,directoryMenu == which ? skin.Accent : skin.Edge,Hot(r) ? skin.Hover : skin.Card,S,skin.Radius*S);
            var text = r;
            text.xMin += 10*S;
            text.xMax -= 27*S;
            skin.Text(text,label,15*S,skin.Ink,false,TextAnchor.MiddleLeft);
            var icon = new Rect(r.xMax-22*S,r.center.y-7*S,14*S,14*S);
            var matrix = GUI.matrix;
            if (directoryMenu != which) GUIUtility.RotateAroundPivot(180,icon.center);
            skin.Symbol(icon,Icon.Up,skin.Ink);
            GUI.matrix = matrix;
            if (RosterClick(r)) directoryMenu = which;
        }

        public bool DismissRosterDropdown()
        {
            hover.Reset();
            showingFilters=false;
            if (directoryMenu == DirectoryMenu.None) return false;
            directoryMenu = DirectoryMenu.None;
            return true;
        }

        // Handle the popup before the controls underneath so clicks cannot select a row behind it.
        void HandleRosterDropdown()
        {
            var ev = Event.current;
            if (directoryMenu == DirectoryMenu.None || ev.type != EventType.MouseDown) return;
            if (ev.button == 0)
            {
                for (int i = 0; i < MenuCount; i++)
                {
                    if (!Hot(OptionRect(i))) continue;
                    switch (directoryMenu)
                    {
                        case DirectoryMenu.Role:
                            search.Department = (Role)i;
                            break;
                        case DirectoryMenu.Range:
                            if (i!=search.FilterIndex) search.Minimum=search.Maximum="";
                            search.FilterIndex = i;
                            break;
                        case DirectoryMenu.Sort:
                            search.SortIndex = i-1;
                            break;
                    }
                    FilterRoster();
                    office.Sound?.PlayEffect("ui_key");
                    break;
                }
            }
            DismissRosterDropdown();
            ev.Use();
        }

        void DrawRosterDropdown()
        {
            if (directoryMenu == DirectoryMenu.None || Event.current.type != EventType.Repaint) return;
            int selected = directoryMenu == DirectoryMenu.Role ? RoleIndex :
                directoryMenu == DirectoryMenu.Sort ? search.SortIndex+1 : search.FilterIndex;
            var panel = OptionRect(0);
            if (MenuCount > MenuRows) panel.width *= 2;
            panel.height *= MenuRows;
            Box(Inset(panel,-5*S),Shade,skin.Radius*S);
            Box(Inset(panel,-3*S),skin.Edge,skin.Radius*S);
            Box(Inset(panel,-2*S),skin.Card,skin.Radius*S);
            if (MenuCount > MenuRows) Box(new Rect(panel.center.x,panel.y,S,panel.height),skin.Edge);
            for (int i = 0; i < MenuCount; i++)
            {
                var cell = OptionRect(i);
                if (i == selected || Hot(cell)) Box(Inset(cell,S),i == selected ? skin.Accent : skin.Hover,skin.Radius*S);
                cell.xMin += 11*S;
                skin.Text(cell,OptionLabel(i),15*S,i == selected ? skin.AccentText : skin.Ink,false,TextAnchor.MiddleLeft);
            }
        }
    }
}
