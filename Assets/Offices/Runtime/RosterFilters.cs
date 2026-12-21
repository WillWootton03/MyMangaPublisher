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
        static readonly string[] Departments = { "All roles", "Editors", "Marketers", "Researchers" };
        static readonly string[] Sections = { "Employees", "Mangaka", "Publishers" };

        void DrawSeedControls()
        {
            var settings = office.World.Settings;
            bool test = settings.mode == RosterMode.PublishingTest;
            Line(20,-27,78,"Seed",16,true);
            seedText = DirInput(Dir(75,-31,161,36),seedText,11,"Enter an integer");
            bool valid = int.TryParse(seedText,out int seed);
            if (DirButton(Dir(244,-31,102,36),"Replay",false,valid)) LoadRoster(seed,settings.mode);
            if (DirButton(Dir(354,-31,120,36),"Test seed"))
                LoadRoster(GameSettings.TestSeed,RosterMode.PublishingTest,true);
            if (DirButton(Dir(482,-31,117,36),"New seed"))
                LoadRoster(Guid.NewGuid().GetHashCode(),settings.mode);
            if (DirButton(Dir(610,-31,120,36),"New start",choosingStart,valid))
            {
                choosingStart = !choosingStart;
                startMain = settings.IsStart ? settings.mainGenre : Genre.Shonen;
                startSecondary = settings.IsStart ? settings.secondaryGenre : Genre.Kodomo;
            }
            if (DirButton(Dir(738,-31,138,36),"Publishing test",test,valid) && !test)
                LoadRoster(seed,RosterMode.PublishingTest);
            bool preview = settings.mode == RosterMode.WorldPreview;
            if (DirButton(Dir(884,-31,136,36),"World preview",preview,valid) && !preview)
                LoadRoster(seed,RosterMode.WorldPreview);
            Box(Dir(20,18,1000,1),skin.Edge);
        }

        void DrawFilters()
        {
            bool staff = search.Pool == RosterPool.Employees;
            string query = DirInput(Dir(20,30,staff ? 362 : 526,38),search.Query,48,"Search by name or role");
            bool changed = query != search.Query;
            search.Query = query;
            if (staff) DropdownButton(DirectoryMenu.Role,Dir(RoleX,30,155,38),Departments[RoleIndex]);
            for (int i = 0; i < Sections.Length; i++)
            {
                var pool = (RosterPool)i;
                if (DirButton(Dir(574+i*151,30,144,38),Sections[i],pool == search.Pool) && pool != search.Pool)
                {
                    search.Reset(pool);
                    changed = true;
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
            if (DirButton(Dir(902,79,118,36),"Reset filters"))
            {
                search.Reset(search.Pool);
                changed = true;
            }
            if (changed) FilterRoster();
        }

        int RoleIndex => search.Department.HasValue ? 1+(int)search.Department.Value : 0;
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
            Box(r,directoryMenu == which ? skin.Accent : skin.Edge,skin.Radius*S);
            Box(Inset(r,1),Hot(r) ? skin.Hover : skin.Card,skin.Radius*S);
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
                            search.Department = i == 0 ? (Role?)null : (Role)(i-1);
                            break;
                        case DirectoryMenu.Range:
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
