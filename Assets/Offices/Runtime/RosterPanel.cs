using System;
using System.Collections.Generic;
using System.Linq;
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
        int rosterPage, relationPage;
        bool showRelations;
        GUIStyle rosterInput;
        public bool RosterOpen { get; private set; }

        public void ToggleRoster(bool playSound = true)
        {
            if (RosterOpen && office.World.AwaitingEditor) return;
            RosterOpen = !RosterOpen;
            if (playSound) office.Sound?.PlayEffect("ui_key");
            DismissRosterDropdown();
            if (!RosterOpen)
            {
                search.ClearResults();
                partners.Clear();
                return;
            }
            Dismiss();
            Typing = false;
            OpenStaffList();
        }

        void OpenStaffList() => ResetDirectory(office.World.Settings.mode == RosterMode.WorldPreview ? Pool.Employees : Pool.MyStaff);

        public void OpenDirectory(Pool pool, Mangaka artist = null)
        {
            if (office.World.AwaitingEditor) return;
            if (PublishingOpen) TogglePublishing();
            if (!RosterOpen)
            {
                RosterOpen=true;
                Dismiss();
                Typing=false;
            }
            ResetDirectory(pool, artist: artist);
        }

        readonly HashSet<string> myArtists=new();
        bool onlyMyArtists;
        void ResetDirectory(Pool pool, bool allArtists = false, Mangaka artist = null)
        {
            DismissRosterDropdown();
            onlyMyArtists=false;
            if (pool==Pool.Mangaka)
            {
                myArtists.Clear();
                if (office.World.Year!=null)
                    foreach(var contract in office.World.Year.Data.deals)
                        if(contract.publisher==office.World.Player.id) myArtists.Add(contract.artist);
                foreach(var book in office.World.Publishing.Active) myArtists.Add(book.artistId);
                // A completed title can link to a former collaborator outside the current roster.
                if (artist!=null) myArtists.Add(artist.id);
                onlyMyArtists=!allArtists && office.World.Year!=null;
            }
            bool recruiting=pool==Pool.Employees || pool==Pool.Mangaka && !onlyMyArtists;
            search.Reset(pool,recruiting ? office.World.Player.tier : null);
            if (pool is Pool.MyStaff or Pool.Employees) search.Department=Role.Editor;
            if (office.World.AwaitingEditor) InspectParty(null);
            else FilterRoster(artist);
        }

        bool Listed(Party party) => party switch
        {
            Employee e when search.Pool==Pool.Employees => string.IsNullOrEmpty(e.employer) && !e.openingCandidate,
            Publisher p => !p.IsPlayer,
            Mangaka author => !onlyMyArtists || myArtists.Contains(author.id),
            _ => true
        };

        static string KindOf(Party party) => party is Publisher ? "Company" : RosterSearch.Occupation(party);
        readonly List<Employee> firmStaff=new();
        readonly List<MangaTitle> currentBooks=new(), pastBooks=new();
        readonly List<Mangaka> firmAuthors=new();
        int firmTab,firmPage;
        MangaTitle workingOn;

        void FilterRoster(Party select = null)
        {
            search.Run(office.World,office.DebugMode ? SearchWarning : null,Listed);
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
            relationPage = 0;
            if (party == null) return;
            var game = office.World;
            foreach (var link in game.Relations.Partners(party.Id))
                partners.Add((link.Partner,link.Score));
            partners.Sort((a,b) => a.score != b.score ? b.score.CompareTo(a.score) :
                string.CompareOrdinal(a.person.name,b.person.name));
            firmPage=firmTab=0;
            firmStaff.Clear();
            firmAuthors.Clear();
            currentBooks.Clear();
            pastBooks.Clear();
            workingOn=null;
            if (party is Publisher publisher)
            {
                foreach (var e in game.Employees.Values)
                    if (e.employer==party.id) firmStaff.Add(e);
                var catalog=publisher.IsPlayer ? game.Publishing.Catalog : game.Rivals.Catalog;
                foreach (var t in catalog)
                    if (t.publisherId==party.id)
                    {
                        (t.completed ? pastBooks : currentBooks).Add(t);
                        if (!t.completed && game.Mangaka.TryGetValue(Guid.Parse(t.artistId),out var a) && !firmAuthors.Contains(a))
                            firmAuthors.Add(a);
                    }
                if (game.Year!=null)
                    foreach (var d in game.Year.Data.deals)
                        if (d.publisher==party.id && game.Mangaka.TryGetValue(Guid.Parse(d.artist),out var a) && !firmAuthors.Contains(a))
                            firmAuthors.Add(a);
            }
            else
                workingOn=game.Publishing.Active.Concat(game.Rivals.Catalog).FirstOrDefault(t=>
                    !t.completed && (t.artistId==party.id || t.editorId==party.id));
        }

        void EnterRoster()
        {
            if (GameMenuOpen) ShowPage(MenuPage.Closed);
            ToggleRoster(playSound: false);
        }

        float DirectoryTop => PublishingOpen ? -102 : -40;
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
            if (active) Box(rect,skin.Accent,skin.Radius*S);
            else FramedBox(rect,skin.Edge,enabled && Hot(rect) ? skin.Hover : skin.Card,S,skin.Radius*S);
            skin.Text(Inset(rect,4*S),text,15*S,active ? skin.AccentText :
                enabled ? skin.Ink : Color.Lerp(skin.Ink,skin.Paper,.55f));
            return enabled && RosterClick(rect);
        }

        string DirInput(Rect rect, string value, int max, string placeholder)
        {
            FramedBox(rect,Hot(rect) ? skin.Accent : skin.Edge,skin.Card,S,skin.Radius*S);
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
            if (!office.World.AwaitingEditor && ClickedOutside(Dir(0,top,1040,height)))
            {
                ToggleRoster();
                return;
            }
            Box(new Rect(0,0,layout.Width,layout.Height),new Color(0,0,0,.55f));
            Box(Dir(0,top+6,1040,height),Shade,skin.Radius*S);
            Box(Dir(0,top,1040,height),skin.Edge,skin.Radius*S);
            Box(Dir(2,top+2,1036,height-4),skin.Paper,skin.Radius*S);
            skin.Banner(Dir(1,top+1,1038,58));
            var game = office.World;
            if (game.AwaitingEditor)
            {
                skin.Text(Dir(25,top,640,58),"Choose your first editor",26*S,skin.Head,false,TextAnchor.MiddleLeft);
                skin.Text(Dir(680,top,330,58),"WEEK 1     PAUSED",16*S,skin.Trim,true,TextAnchor.MiddleRight);
                DrawOpeningEditors();
                return;
            }
            string heading=search.Pool switch
            {
                Pool.MyStaff => "Employees", Pool.Employees => "Available roster",
                Pool.Publishers => "Rival publishers", _ => "Mangaka"
            };
            skin.Text(Dir(22,top,427,58),heading,25*S,skin.Head,false,TextAnchor.MiddleLeft);
            if (game.Year!=null && search.Pool is Pool.MyStaff or Pool.Employees)
            {
                if (DirButton(Dir(670,top+10,142,37),"Hiring")) { ToggleRoster(false); TogglePublishing(true); return; }
                if (DirButton(Dir(821,top+10,142,37),"Manage staff")) { ToggleRoster(false); TogglePublishing(); yearTab=3; return; }
            }
            if (search.Pool==Pool.Mangaka)
            {
                if(game.Year!=null && DirButton(Dir(627,top+10,183,37),onlyMyArtists ? "All mangaka" : "My mangaka"))
                {
                    ResetDirectory(Pool.Mangaka, allArtists: onlyMyArtists);
                }
                if(CanPublish && DirButton(Dir(820,top+10,143,37),"My manga")) { OpenManga(); return; }
            }
            if (HandleFilterSummary()) return;
            HandleRosterDropdown();
            if (Utility(Dir(981,top+11,41,36),Icon.Close,""))
            {
                GUI.FocusControl(null);
                ToggleRoster();
                return;
            }
            DrawFilters();
            Box(Dir(20,125,1000,1),skin.Edge);
            Box(Dir(411,141,1,415),skin.Edge);
            DrawRosterList();
            if (focus != null)
            {
                Line(431,145,405,focus.name,24,true);
                Chip(Dir(856,145,159,31),KindOf(focus));
                if (DirButton(Dir(431,186,285,37),"Profile",!showRelations)) showRelations = false;
                if (DirButton(Dir(724,186,295,37),$"Relationships  ({partners.Count})",showRelations))
                    showRelations = true;
                if (showRelations) DrawPartners();
                else DrawProfile();
            }
            else Line(431,300,575,search.Error ?? (onlyMyArtists && myArtists.Count==0
                ? "You have no contracted mangaka yet. Review pitches in the inbox."
                : "No matches. Try a different range or remove a filter."));
            Box(Dir(20,570,1000,1),skin.Edge);
            string hint = "Select a name to view the profile. Choose Relationships to follow a connection.";
            if (office.DebugMode)
                hint = game.Settings.mode == RosterMode.WorldPreview ? "Pre-hire preview. Replay resets the roster only." :
                    game.Settings.IsStart ? $"{game.Settings.mainGenre} main     {game.Settings.secondaryGenre} secondary. F4 opens publishing." :
                    game.Settings.sampleHistory ? "Sample work history enabled. Replay resets the roster only." :
                    "Only hiring relationships are seeded.";
            Line(20,577,730,hint,14);
            Line(755,577,263,"F2     Esc    Close",14,true,true);
            DrawRosterDropdown();
            DrawFilterSummary();
        }

        const int EditorSkillCount = (int)Skill.Management + 1;

        // Compare only editing skills, even if the applicant has higher ratings in another department.
        static int BestEditorRating(Employee editor)
        {
            int best = 0;
            for (int i=0; i<EditorSkillCount; i++) best = Math.Max(best,editor.skills[i]);
            return best;
        }

        void DrawOpeningEditors()
        {
            var game = office.World;
            skin.Text(Dir(32,25,976,54),$"{game.Player.name}     {game.Settings.mainGenre} main     {game.Settings.secondaryGenre} secondary",
                18*S,skin.Ink,false,TextAnchor.MiddleLeft);
            int column = 0;
            foreach (var e in game.Employees.Values)
            {
                if (!e.openingCandidate) continue;
                int x = 28 + column++ * 332;
                var card = Dir(x,85,320,496);
                FramedBox(card,skin.Edge,skin.Card,2*S,6*S);
                Line(x+18,109,203,e.name,21,true);
                Chip(Dir(x+18,141,103,30),e.mainGenre.ToString());
                Chip(Dir(x+127,141,94,30),"Level "+e.level);
                // Reserve the same portrait space for every candidate until portraits are available.
                var portrait = Dir(x+234,103,68,68);
                Initials(portrait,e.name);

                int highest = BestEditorRating(e);
                for (int i=0; i<EditorSkillCount; i++)
                {
                    int y = 189 + 38*i;
                    bool best = e.skills[i] == highest;
                    Color fill = best ? new Color32(204,235,204,255) : new Color32(255,237,179,255);
                    Color ink = best ? new Color32(20,84,54,255) : new Color32(99,64,12,255);
                    Box(Dir(x+18,y,284,33),fill,3*S);
                    skin.Text(Dir(x+30,y,202,33),SkillLabels[i],16*S,ink,false,TextAnchor.MiddleLeft,best);
                    skin.Text(Dir(x+237,y,52,33),e.skills[i].ToString(),17*S,ink,true,TextAnchor.MiddleRight);
                }
                var hire = Dir(x+18,508,284,53);
                skin.Primary(hire,Hot(hire));
                skin.Text(hire,$"Hire     {Cash(e.WeeklyBenchmarkCents(game.Settings))} per week",17*S,skin.AccentText);
                if (!Click(hire)) continue;
                GUI.FocusControl(null);
                game.ChooseOpeningEditor(e);
                bool showPitch=game.Year?.UnreadPitches>0;
                ToggleRoster(playSound: !showPitch);
                if (showPitch) TogglePublishing();
                else office.SyncStations();
                return;
            }
        }

        void DrawRosterList()
        {
            bool ranked=search.SortIndex>=0;
            bool filtered=!ranked && search.HasBounds;
            Line(33,141,170,$"Name  ({Matches.Count})",15,true);
            Line(200,141,125,ranked ? search.Sort.Label : filtered ? search.Filter.Label : search.Department.HasValue ? "Level" : "Fans",14,true,true);
            Line(330,141,55,"Tier",14,true,true);
            for (int i = 0; i < RosterRows && rosterPage*RosterRows+i < Matches.Count; i++)
            {
                var result = Matches[rosterPage*RosterRows+i];
                var party = result.Party;
                float y = 176+i*48;
                var row = Dir(20,y,372,44);
                int tier=party is Person p ? p.tier : ((Publisher)party).tier;
                bool unavailable=search.Pool==Pool.Employees && party is Employee e && (tier>office.World.Player.tier ||
                    e.WeeklyBenchmarkCents(office.World.Settings)>office.World.Player.cashCents);
                Color bg=party==focus || Hot(row) ? skin.Hover : skin.Card;
                FramedBox(row,unavailable ? new Color32(177,56,54,255) : party==focus ? skin.Trim : skin.Edge,
                    unavailable ? Color.Lerp(bg,Color.red,.13f) : bg,(unavailable || party==focus ? 2 : 1)*S,skin.Radius*S);
                Initials(Dir(26,y+5,34,34),party.name);
                Line(66,y+8,136,party.name,15,party==focus);
                string value=ranked ? $"{search.Sort.Label} {result.Value:0.##}" :
                    filtered ? $"{search.Filter.Label} {search.Filter.Read(party):0.##}" : party switch
                {
                    Employee person => "Level "+person.level, Mangaka a => $"{a.fans:N0}", _ => $"{((Publisher)party).fans:N0}"
                };
                Chip(Dir(207,y+6,119,32),value);
                Chip(Dir(332,y+6,54,32),"Tier "+tier);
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
                Chip(Dir(744,y+4,145,30),KindOf(person));
                Line(905,y+5,78,score.ToString("0.###"),16,true,true);
                skin.Symbol(Dir(992,y+12,14,14),Icon.Right,skin.Ink);
                if (RosterClick(row))
                {
                    InspectParty(person);
                    return;
                }
            }
            if (partners.Count > RelationRows) DirPager(431,588,partners.Count,RelationRows,ref relationPage);
        }

        static readonly string[] MangakaTierLabels = { "Amateur", "Semi-Pro", "Professional", "Veteran", "Super Elite" };
        static readonly string[] SkillLabels = { "Scouting","Ideation","Encouragement","Scheduling","Mentoring",
            "Morale","Management","Creativity","Budgeting","Targeting","Research" };

        void DrawProfile()
        {
            if (focus is Publisher publisher) { DrawPublisher(publisher); return; }
            if (workingOn!=null && workingOn.publisherId==office.World.Player.id && CanPublish)
            {
                if(DirButton(Dir(432,531,584,33),"Working on   "+workingOn.name)) { OpenManga(workingOn); return; }
            }
            else if (workingOn!=null) Chip(Dir(432,536,584,28),"Working on   "+workingOn.name);
            else if (focus is Mangaka) Chip(Dir(432,536,584,28),"No active manga");
            else if (office.DebugMode) Line(432,531,584,$"ID   {focus.id}",13);
            if (Event.current.type != EventType.Repaint) return;
            var person = (Person)focus;
            string tier = person is Mangaka && person.tier >= 1 && person.tier <= MangakaTierLabels.Length
                ? $"Tier {person.tier} · {MangakaTierLabels[person.tier-1]}" : $"Tier {person.tier}";
            Chip(Dir(432,237,182,28),tier);
            Chip(Dir(620,237,97,28),"Age "+person.age);
            Chip(Dir(723,237,136,28),person.gender.ToString());
            Chip(Dir(865,237,151,28),$"Stress {person.stress:0.#}");
            Line(432,267,584,string.Join("     ",person.traits),16);
            if (person is Employee employee)
            {
                string position = employee.openingCandidate ? "Opening candidate" : "Available";
                if (!string.IsNullOrEmpty(employee.employer))
                    position = office.World.Publishers[Guid.Parse(employee.employer)].name;
                string capacity = employee.role == Role.Editor ? $"     Penalty-free slots {employee.PenaltyFreeSlots}" : "";
                string mood=employee.paidLeave ? $"    Paid leave    {LeaveDuration(employee)}" : employee.workplace==null ? "" :
                    $"    Mood {employee.mood:0.#}    Target {employee.targetMood:0.#}    Productivity {employee.Productivity:P0}";
                Line(432,298,584,$"{position}    Level {employee.level}{mood}{capacity}",15,true);
                for (int i = 0; i < employee.skills.Length; i++)
                {
                    float x = 432+(i/4)*198, y = 332+(i%4)*30;
                    Line(x,y,134,SkillLabels[i],15);
                    Line(x+135,y,40,employee.skills[i].ToString(),16,true,true);
                }
                bool hired=!string.IsNullOrEmpty(employee.employer);
                long pay=hired ? employee.salaryCents : employee.WeeklyBenchmarkCents(office.World.Settings);
                Chip(Dir(432,464,306,29),(hired ? "Salary   " : "Expected pay   ")+Cash(pay)+" per week");
            }
            else if (person is Mangaka artist)
            {
                Line(432,297,584,$"Prefers {artist.preferred}     Dislikes {artist.disliked}     Seeks prestige {artist.PreferredPrestige}",15,true);
                for (int i = 0; i < artist.skills.Length; i++)
                {
                    float y = 327+i*27;
                    var interest = artist.passions[i];
                    skin.SkillLabel(Dir(432,y,206,28),((ProductionSkill)i).ToString(),15*S,skin.Ink,interest);
                    Line(646,y,46,artist.skills[i].ToString(),16,true,true);
                    if (interest != Passion.BurningPassion && interest != Passion.Passion)
                        Line(733,y,265,interest.ToString(),15);
                }
            }
            string genres = "";
            for (int i = 0; i < person.expertise.Length; i++)
                genres += (i > 0 ? "   " : "") + (Genre)i + " " + person.expertise[i];
            Line(432,498,584,genres,15,true);
        }
    }
}
