using System;
using System.Collections.Generic;
using UnityEngine;
using MyMangaPublisher.Gameplay;
using Pool = MyMangaPublisher.Gameplay.RosterPool;

using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        const int RosterRows = 7, RelationRows = 6;
        readonly RosterSearch search = new();
        IReadOnlyList<RosterSearch.Row> Matches => search.Results;
        static readonly Action<string> SearchWarning = message => Debug.LogWarning(message);
        readonly List<(Party person,float score)> partners = new();
        Party focus;
        int rosterPage, relationPage, staffCount;
        string seedText;
        bool showRelations;
        bool choosingStart;
        Genre startMain, startSecondary;
        GUIStyle rosterInput;
        public bool RosterOpen { get; private set; }

        public void ToggleRoster()
        {
            RosterOpen = !RosterOpen;
            choosingStart = false;
            office.Sound?.PlayEffect("ui_key");
            DismissRosterDropdown();
            if (!RosterOpen)
            {
                search.ClearResults();
                partners.Clear();
                return;
            }
            Dismiss();
            Typing = false;
            seedText = office.World.Settings.seed.ToString();
            FilterRoster(focus);
        }

        static Pool GroupOf(Party party) => party is Employee ? Pool.Employees :
            party is Mangaka ? Pool.Mangaka : Pool.Publishers;

        void FilterRoster(Party select = null)
        {
            search.Run(office.World,office.DebugMode ? SearchWarning : null);
            int index = 0;
            if (select != null)
                for (int i = 0; i < Matches.Count; i++)
                    if (Matches[i].Party == select) { index = i; break; }
            rosterPage = index / RosterRows;
            InspectParty(Matches.Count == 0 ? null : Matches[index].Party);
        }

        void InspectParty(Party party)
        {
            focus = party;
            showRelations = false;
            partners.Clear();
            relationPage = staffCount = 0;
            if (party == null) return;
            var game = office.World;
            foreach (var link in game.Relations.Partners(party.Id))
                partners.Add((link.Partner,link.Score));
            partners.Sort((a,b) => a.score != b.score ? b.score.CompareTo(a.score) :
                string.CompareOrdinal(a.person.name,b.person.name));
            if (party is Publisher)
                foreach (var e in game.Employees.Values)
                    if (e.employer == party.id) staffCount++;
        }

        void LoadRoster(int seed, RosterMode mode, bool defaults = false)
        {
            if (!office.DebugMode) return;
            var settings = defaults ? new GameSettings() :
                mode == office.World.Settings.mode ? office.World.Settings.Copy() : office.RosterDefaults;
            if (choosingStart && mode == RosterMode.CampaignStart)
            {
                settings.mainGenre = startMain;
                settings.secondaryGenre = startSecondary;
            }
            choosingStart = false;
            settings.seed = seed;
            settings.mode = mode;
            office.GenerateRoster(settings);
            seedText = seed.ToString();
            search.Reset(Pool.Employees);
            FilterRoster();
        }

        float DirectoryTop => office.DebugMode ? -102 : -40;
        Rect Dir(float x, float y, float width, float height) =>
            new(layout.Width/2f + (x-520)*S, layout.Height/2f + (y-307-DirectoryTop*.5f)*S, width*S, height*S);

        void Line(float x, float y, float width, string value, float size = 16, bool bold = false,
            bool right = false) => skin.Text(Dir(x,y,width,28),value,size*S,skin.Ink,false,
                right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft,bold);

        bool RosterClick(Rect rect)
        {
            if (!Click(rect)) return false;
            GUI.FocusControl(null);
            office.Sound?.PlayEffect("ui_key");
            return true;
        }

        bool DirButton(Rect rect, string text, bool active = false, bool enabled = true)
        {
            Box(rect,active ? skin.Accent : skin.Edge,skin.Radius*S);
            if (!active) Box(Inset(rect,1),enabled && Hot(rect) ? skin.Hover : skin.Card,skin.Radius*S);
            skin.Text(Inset(rect,4*S),text,15*S,active ? skin.AccentText :
                enabled ? skin.Ink : Color.Lerp(skin.Ink,skin.Paper,.55f));
            return enabled && RosterClick(rect);
        }

        string DirInput(Rect rect, string value, int max, string placeholder)
        {
            Box(rect,Hot(rect) ? skin.Accent : skin.Edge,skin.Radius*S);
            Box(Inset(rect,1),skin.Card,skin.Radius*S);
            rosterInput ??= new GUIStyle(GUIStyle.none) { alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Clip, font = GUI.skin.textField.font };
            rosterInput.fontSize = Mathf.Max(9,Mathf.RoundToInt(16*S));
            // IMGUI anchors an empty caret at the top of the content area.
            int inset = Mathf.Max(0,Mathf.FloorToInt((rect.height - rosterInput.lineHeight) * .5f));
            rosterInput.padding.top = rosterInput.padding.bottom = inset;
            rosterInput.normal.textColor = rosterInput.focused.textColor = skin.Ink;
            var previous = GUI.skin.settings.cursorColor;
            GUI.skin.settings.cursorColor = skin.Ink;
            rect.xMin += 10*S;
            rect.xMax -= 8*S;
            GUI.SetNextControlName(placeholder);
            value = GUI.TextField(rect,value,max,rosterInput);
            GUI.skin.settings.cursorColor = previous;
            if (value.Length == 0 && GUI.GetNameOfFocusedControl() != placeholder)
                skin.Text(rect,placeholder,15*S,Color.Lerp(skin.Ink,skin.Card,.34f),false,TextAnchor.MiddleLeft,false);
            return value;
        }

        void DrawRoster()
        {
            float top = DirectoryTop, height = 614-top;
            Box(new Rect(0,0,layout.Width,layout.Height),new Color(0,0,0,.55f));
            Box(Dir(0,top+6,1040,height),Shade,skin.Radius*S);
            Box(Dir(0,top,1040,height),skin.Edge,skin.Radius*S);
            Box(Dir(2,top+2,1036,height-4),skin.Paper,skin.Radius*S);
            skin.Banner(Dir(1,top+1,1038,58));
            skin.Text(Dir(22,top,427,58),"Company directory",26*S,skin.Head,false,TextAnchor.MiddleLeft);
            var game = office.World;
            string summary = office.DebugMode
                ? $"SEED {game.Settings.seed}   /   {game.Relations.ActiveCount} ACTIVE RELATIONSHIPS"
                : $"{game.Employees.Count} employees   /   {game.Mangaka.Count} mangaka   /   {game.Publishers.Count} publishers";
            skin.Text(Dir(475,top,490,58),summary,16*S,skin.Trim,true,TextAnchor.MiddleRight);
            HandleRosterDropdown();
            if (Utility(Dir(981,top+11,41,36),Icon.Close,""))
            {
                GUI.FocusControl(null);
                ToggleRoster();
                return;
            }
            if (office.DebugMode) DrawSeedControls();
            if (game != office.World) return;
            if (office.DebugMode && choosingStart) { DrawStartSettings(); return; }
            if (office.World.AwaitingEditor) { DrawOpeningEditors(); return; }
            DrawFilters();
            Box(Dir(20,125,1000,1),skin.Edge);
            Box(Dir(411,141,1,415),skin.Edge);
            DrawRosterList();
            if (focus != null)
            {
                Line(431,145,405,focus.name,24,true);
                Line(838,145,179,RosterSearch.Occupation(focus),17,true,true);
                if (DirButton(Dir(431,186,285,37),"Profile",!showRelations)) showRelations = false;
                if (DirButton(Dir(724,186,295,37),$"Relationships  ({partners.Count})",showRelations))
                    showRelations = true;
                if (showRelations) DrawPartners();
                else DrawProfile();
            }
            else Line(431,300,575,search.Error ?? "No matches. Try a different range or reset the filters.");
            Box(Dir(20,570,1000,1),skin.Edge);
            string hint = "Select a name to view the profile. Choose Relationships to follow a connection.";
            if (office.DebugMode)
                hint = !int.TryParse(seedText,out _) ? "Enter a seed between -2147483648 and 2147483647." :
                    game.Settings.mode == RosterMode.WorldPreview ? "Pre-hire preview. Replay resets the roster only." :
                    game.Settings.IsStart ? $"{game.Settings.mainGenre} main   /   {game.Settings.secondaryGenre} secondary. F4 opens publishing." :
                    game.Settings.sampleHistory ? "Sample work history enabled. Replay resets the roster only." :
                    "Only hiring relationships are seeded.";
            Line(20,577,730,hint,14);
            Line(755,577,263,"F2  /  Esc    Close",14,true,true);
            DrawRosterDropdown();
        }

        void DrawStartSettings()
        {
            bool valid = int.TryParse(seedText,out int seed);
            Line(32,48,950,"Start a new roster",23,true);
            Line(32,89,970,"Replaces the roster and publishing history. The office layout and clock stay in place.");
            Line(32,150,950,"Main genre      +10% sales    /    +10% genre XP    /    +15% new fans",17,true);
            Line(32,270,950,"Secondary genre      +5% sales    /    +5% new fans",17,true);
            for (int i=0; i<6; i++)
            {
                var genre = (Genre)i;
                if (DirButton(Dir(32+i*164,190,154,50),genre.ToString(),startMain==genre))
                {
                    if (genre==startSecondary) startSecondary=startMain;
                    startMain=genre;
                }
                if (DirButton(Dir(32+i*164,310,154,50),genre.ToString(),startSecondary==genre,startMain!=genre))
                    startSecondary=genre;
            }
            Line(32,416,972,"Tutorial locks Shonen and Kodomo. Each other main genre gets one rival.");
            if (DirButton(Dir(32,474,266,54),"Tutorial",false,valid)) LoadRoster(seed,RosterMode.TutorialDemo);
            else if (DirButton(Dir(314,474,370,54),"Start with selected genres",true,valid)) LoadRoster(seed,RosterMode.CampaignStart);
            else if (DirButton(Dir(700,474,304,54),"Cancel")) choosingStart=false;
        }

        void DrawOpeningEditors()
        {
            var game = office.World;
            Line(32,44,964,$"{game.Player.name}     /     {game.Settings.mainGenre} main     /     {game.Settings.secondaryGenre} secondary",19,true);
            Line(32,90,970,"Choose your first editor. The other two will return to the shared hiring pool.");
            int column = 0;
            foreach (var e in game.Employees.Values)
            {
                if (!e.openingCandidate) continue;
                int x = 32+column++*328;
                Box(Dir(x,144,316,394),skin.Card,skin.Radius*S);
                Line(x+16,159,284,e.name,19,true);
                Line(x+16,195,284,$"{e.mainGenre}   /   Level {e.level}",16,true);
                for (int i=0; i<8; i++)
                {
                    Line(x+16,235+i*25,210,SkillLabels[i],15);
                    Line(x+230,235+i*25,64,e.skills[i].ToString(),15,true,true);
                }
                if (!DirButton(Dir(x+16,466,284,52),$"Hire   /   ${e.Benchmark(game.Settings):N2} yearly")) continue;
                game.ChooseOpeningEditor(e);
                FilterRoster(e);
                return;
            }
        }

        void DrawRosterList()
        {
            bool ranked = search.SortIndex >= 0;
            Line(33,141,170,"Name",15,true);
            Line(211,141,169,ranked ? search.Sort.Label : "Role",15,true,true);
            for (int i = 0; i < RosterRows && rosterPage*RosterRows+i < Matches.Count; i++)
            {
                var result = Matches[rosterPage*RosterRows+i];
                var party = result.Party;
                float y = 176+i*48;
                var row = Dir(20,y,372,44);
                Box(row,party == focus || Hot(row) ? skin.Hover : skin.Card,skin.Radius*S);
                if (party == focus) Box(Dir(20,y,4,44),skin.Accent);
                Line(33,y+8,215,party.name,16,party == focus);
                Line(253,y+8,127,ranked ? result.Value.ToString("0.##") : RosterSearch.Occupation(party),15,ranked,true);
                if (RosterClick(row)) InspectParty(party);
            }
            if (DirPager(20,372,Matches.Count,RosterRows,ref rosterPage))
                InspectParty(Matches[rosterPage*RosterRows].Party);
        }

        bool DirPager(float x, float width, int total, int perPage, ref int current)
        {
            int first = current*perPage;
            string range = total == 0 ? "0 results" : $"{first+1} - {Math.Min(first+perPage,total)} of {total}";
            skin.Text(Dir(x+90,523,width-180,33),range,15*S,skin.Ink,true);
            if (DirButton(Dir(x,523,88,33),"Previous",false,current > 0)) current--;
            else if (DirButton(Dir(x+width-88,523,88,33),"Next",false,first+perPage < total)) current++;
            else return false;
            return true;
        }

        void DrawPartners()
        {
            if (partners.Count == 0)
            {
                Line(433,245,560,"No active relationships.",17,true);
                return;
            }
            Line(443,233,294,"Name",15,true);
            Line(744,233,145,"Role",15,true);
            Line(905,233,78,"Score",15,true,true);
            for (int i = 0; i < RelationRows && relationPage*RelationRows+i < partners.Count; i++)
            {
                var (person,score) = partners[relationPage*RelationRows+i];
                float y = 266+41*i;
                var row = Dir(431,y,588,38);
                Box(row,Hot(row) ? skin.Hover : skin.Card,skin.Radius*S);
                Line(443,y+5,294,person.name,16,true);
                Line(744,y+5,145,RosterSearch.Occupation(person));
                Line(905,y+5,78,score.ToString("0.###"),16,true,true);
                skin.Symbol(Dir(992,y+12,14,14),Icon.Right,skin.Ink);
                if (RosterClick(row))
                {
                    search.Reset(GroupOf(person));
                    FilterRoster(person);
                    return;
                }
            }
            if (partners.Count > RelationRows) DirPager(431,588,partners.Count,RelationRows,ref relationPage);
        }

        static readonly string[] MangakaTierLabels = { "Amateur", "Semi-Pro", "Professional", "Veteran", "Super Elite" };
        static readonly string[] SkillLabels = { "Scouting","Ideation","Encouragement","Scheduling","Mentoring",
            "Morale","Negotiation","Management","Creativity","Budgeting","Targeting","Research" };

        void DrawProfile()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (office.DebugMode) Line(432,531,584,$"ID   {focus.id}",13);
            if (focus is Publisher publisher)
            {
                Line(432,239,584,$"Prestige tier {publisher.tier}     /     Office tier {publisher.officeTier}     /     {publisher.style}",18,true);
                Line(432,285,584,$"Cash     ${publisher.cashCents/100m:N2}");
                Line(432,322,584,$"Outstanding loan     ${publisher.loanCents/100m:N2}");
                Line(432,359,584,$"Fans     {publisher.fans:N0}");
                Line(432,396,584,$"Employees     {staffCount}");
                Line(432,433,584,$"Prestige points     {publisher.prestige:0.##}");
                var settings = office.World.Settings;
                if (settings.IsStart)
                    Line(432,470,584,publisher.IsPlayer ? $"Main   {settings.mainGenre}     /     Secondary   {settings.secondaryGenre}" :
                        $"Focus   {publisher.rivalFocus}     /     Opening salary budget   ${publisher.openingSalaryBudgetCents/100m:N0}",16,true);
                return;
            }
            var person = (Person)focus;
            string tier = person is Mangaka && person.tier >= 1 && person.tier <= MangakaTierLabels.Length
                ? $"Tier {person.tier} · {MangakaTierLabels[person.tier-1]}" : $"Tier {person.tier}";
            Line(432,237,584,$"{tier}     /     Age {person.age}     /     {person.gender}     /     Stress {person.stress:0.#}",17,true);
            Line(432,267,584,string.Join("   /   ",person.traits),16);
            if (person is Employee employee)
            {
                string position = employee.openingCandidate ? "Opening candidate" : "Available";
                if (!string.IsNullOrEmpty(employee.employer))
                    position = office.World.Publishers[Guid.Parse(employee.employer)].name;
                string capacity = employee.role == Role.Editor ? $"     /     Penalty-free slots {employee.PenaltyFreeSlots}" : "";
                Line(432,298,584,$"{position}     /     Level {employee.level}     /     Mood {employee.mood}{capacity}",15,true);
                for (int i = 0; i < employee.skills.Length; i++)
                {
                    float x = 432+(i/4)*198, y = 332+(i%4)*30;
                    Line(x,y,134,SkillLabels[i],15);
                    Line(x+135,y,40,employee.skills[i].ToString(),16,true,true);
                }
                string pay = string.IsNullOrEmpty(employee.employer) ? "" : $"     /     Salary   ${employee.salaryCents/100m:N2}";
                Line(432,464,584,$"Annual benchmark   ${employee.Benchmark(office.World.Settings):N2}{pay}",16,true);
            }
            else if (person is Mangaka artist)
            {
                Line(432,297,584,$"Prefers {artist.preferred}     /     Dislikes {artist.disliked}     /     Seeks prestige {artist.PreferredPrestige}",15,true);
                for (int i = 0; i < artist.skills.Length; i++)
                {
                    float y = 327+i*27;
                    Line(432,y,206,((ProductionSkill)i).ToString(),15);
                    Line(646,y,46,artist.skills[i].ToString(),16,true,true);
                    Line(733,y,265,artist.passions[i] == Passion.BurningPassion ? "Burning passion" : artist.passions[i].ToString(),15);
                }
            }
            string genres = "";
            for (int i = 0; i < person.expertise.Length; i++)
                genres += (i > 0 ? "   " : "") + (Genre)i + " " + person.expertise[i];
            Line(432,498,584,genres,15,true);
        }
    }
}
