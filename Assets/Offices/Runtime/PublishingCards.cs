using System;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        enum CardOrder
        {
            Roster, Tier, GenreSkills, Specialty, Expertise, Stress, Story, Art, Characters, Dialogue, Paneling, Worldbuilding, Motivation, Inspiration,
            Ticks, Ideation, Encouragement, Scouting, Mentoring, Morale, Scheduling, Load, Level
        }

        static readonly CardOrder[] ArtistFields = {
            CardOrder.Roster, CardOrder.Tier, CardOrder.GenreSkills, CardOrder.Expertise,
            CardOrder.Story, CardOrder.Art, CardOrder.Characters, CardOrder.Dialogue,
            CardOrder.Paneling, CardOrder.Worldbuilding, CardOrder.Stress, CardOrder.Motivation, CardOrder.Inspiration
        };
        static readonly CardOrder[] EditorFields = {
            CardOrder.Roster, CardOrder.Tier, CardOrder.Specialty, CardOrder.Expertise,
            CardOrder.Ticks, CardOrder.Ideation, CardOrder.Encouragement, CardOrder.Scouting,
            CardOrder.Mentoring, CardOrder.Morale, CardOrder.Scheduling, CardOrder.Load,
            CardOrder.Level, CardOrder.Stress
        };

        sealed class CardSort
        {
            public CardOrder field;
            public bool ascending;
            public readonly System.Collections.Generic.List<SkillRange> filters = new();
        }

        readonly CardSort editorOrder = new(), artistOrder = new();
        readonly ProductionSkill[] orderedSkills = new ProductionSkill[6];
        bool choosingOrder;
        bool ForEditors => picking==PublishPick.Editor;
        CardSort StaffOrder => ForEditors ? editorOrder : artistOrder;
        Genre StaffGenre => selectedTitle?.genre ?? draftGenre;
        int StaffPageSize => ForEditors ? 4 : 6;

        string FieldName(CardOrder field) => field switch
        {
            CardOrder.Roster => "Roster order",
            CardOrder.GenreSkills => "Genre skills",
            CardOrder.Specialty => "Genre specialty",
            CardOrder.Expertise => StaffGenre+" expertise",
            CardOrder.Ticks => "Weekly ticks",
            CardOrder.Encouragement => "Encouragement",
            CardOrder.Load => "Assigned titles",
            _ => field.ToString()
        };

        // Use the same main and secondary pairs as the card colors. Weight in tenths so ties stay exact.
        float GenreSkillScore(Mangaka artist)
        {
            var skills = artist.skills;
            int main = skills[(int)orderedSkills[0]] + skills[(int)orderedSkills[1]];
            int secondary = skills[(int)orderedSkills[2]] + skills[(int)orderedSkills[3]];
            return (7*main + 3*secondary)/10f;
        }

        float CardValue(Person person, CardOrder field)
        {
            switch (field)
            {
                case CardOrder.Tier: return person.tier;
                case CardOrder.Stress: return person.stress;
                case CardOrder.Expertise: return person.expertise[(int)StaffGenre];
                case CardOrder.Roster: return person.RosterOrder;
            }
            if (person is Mangaka artist)
            {
                if (field==CardOrder.GenreSkills) return GenreSkillScore(artist);
                if (field==CardOrder.Motivation) return artist.motivation;
            if (field==CardOrder.Inspiration) return artist.inspiration;
                var skill = field switch
                {
                    CardOrder.Story => ProductionSkill.Story,
                    CardOrder.Art => ProductionSkill.Art,
                    CardOrder.Characters => ProductionSkill.Characters,
                    CardOrder.Dialogue => ProductionSkill.Dialogue,
                    CardOrder.Paneling => ProductionSkill.Paneling,
                    CardOrder.Worldbuilding => ProductionSkill.Worldbuilding,
                    _ => throw new ArgumentOutOfRangeException(nameof(field))
                };
                return artist.skills[(int)skill];
            }
            var e = (Employee)person;
            return field switch
            {
                CardOrder.Ticks => e.WeeklyTicks,
                CardOrder.Load => desk.Assigned(e),
                CardOrder.Level => e.level,
                CardOrder.Ideation => e.Rating(Skill.Ideation),
                CardOrder.Encouragement => e.Rating(Skill.Encouragement),
                CardOrder.Scouting => e.Rating(Skill.Scouting),
                CardOrder.Mentoring => e.Rating(Skill.Mentoring),
                CardOrder.Morale => e.Rating(Skill.Morale),
                CardOrder.Scheduling => e.Rating(Skill.Scheduling),
                _ => throw new ArgumentOutOfRangeException(nameof(field))
            };
        }

        int CompareStaff(int left, int right)
        {
            Person a = ForEditors ? editors[left] : artists[left];
            Person b = ForEditors ? editors[right] : artists[right];
            var order = StaffOrder;
            int result;
            if (order.field==CardOrder.Specialty)
            {
                var first = editors[left].mainGenre;
                var second = editors[right].mainGenre;
                result = (first==StaffGenre).CompareTo(second==StaffGenre);
                if (result==0) result = ((int)second).CompareTo((int)first);
            }
            else result = CardValue(a,order.field).CompareTo(CardValue(b,order.field));
            if (result==0) return a.RosterOrder.CompareTo(b.RosterOrder);
            return order.ascending ? result : -result;
        }

        // Only reorder the filtered indices. Picking a card still selects its original roster record.
        void ArrangeCards(bool opening)
        {
            choosingOrder = false;
            pickPage = 0;
            if (StaffOrder.field==CardOrder.Roster)
            {
                if (!opening) pickRows.Sort();
            }
            else
            {
                // A saved sort runs before the first card is drawn after a genre change.
                if (StaffOrder.field==CardOrder.GenreSkills) OrderSkills(StaffGenre);
                pickRows.Sort(CompareStaff);
            }
            if (!opening) return;
            int selected = ForEditors ? (selectedTitle==null ? editorIndex : selectedTitle.vacant ? -1 : editors.IndexOf(desk.Editor(selectedTitle))) : artistIndex;
            pickPage = Math.Max(0,pickRows.IndexOf(selected))/StaffPageSize;
        }

        void DrawCardSort()
        {
            var order = StaffOrder;
            Line(54,45,64,"Sort by",15,true);
            var sortButton = Dir(122,40,214,37);
            if (DirButton(sortButton,FieldName(order.field),choosingOrder)) choosingOrder = !choosingOrder;
            var arrow = Dir(310,51,13,14);
            var matrix = GUI.matrix;
            if (!choosingOrder) GUIUtility.RotateAroundPivot(180,arrow.center);
            skin.Symbol(arrow,Icon.Up,choosingOrder ? skin.AccentText : skin.Ink);
            GUI.matrix = matrix;
            string direction = order.field==CardOrder.Specialty ? (order.ascending ? "Matches last" : "Matches first") :
                (order.ascending ? "Low to high" : "High to low");
            if (order.field!=CardOrder.Roster && DirButton(Dir(344,40,140,37),direction))
            {
                order.ascending = !order.ascending;
                ArrangeCards(false);
            }
            int count = order.filters.Count;
            if (DirButton(Dir(497,40,151,37),count==0 ? "Skill filters" : $"Skill filters   ({count})",count>0))
                BeginSkillFilters();
            Line(659,45,321,$"{StaffGenre}     {(ForEditors ? "Editing skills" : "Production skills")}",15,true,true);
        }

        void DrawStaff(int selected)
        {
            if (filterDraft!=null) { DrawSkillFilters(); return; }
            DrawCardSort();
            if (choosingOrder)
            {
                var fields = ForEditors ? EditorFields : ArtistFields;
                Line(54,107,923,"Choose a sorting field",18,true);
                for (int i=0;i<fields.Length;i++)
                    if (DirButton(Dir(54+i%3*312,162+i/3*58,302,48),FieldName(fields[i]),StaffOrder.field==fields[i]))
                    {
                        StaffOrder.field = fields[i];
                        StaffOrder.ascending = false;
                        ArrangeCards(false);
                        return;
                    }
                return;
            }
            if (pickRows.Count==0)
            {
                Line(55,108,924,StaffOrder.filters.Count>0 ? "No available matches. Adjust or clear your skill filters." :
                    "All mangaka are currently working on a title.");
                return;
            }
            int columns = ForEditors ? 2 : 3, stride = 936/columns;
            int size = StaffPageSize;
            for (int slot=0;slot<size && slot+pickPage*size<pickRows.Count;slot++)
            {
                int id = pickRows[slot+pickPage*size];
                int x = 54+slot%columns*stride, y = 92+slot/columns*212, width = stride-10;
                var rect = Dir(x,y,width,202);
                bool active = selected==id;
                Box(rect,active ? skin.Accent : skin.Edge,skin.Radius*S);
                Box(Inset(rect,(active ? 3 : 1)*S),Hot(rect) ? Color.Lerp(skin.Card,skin.Hover,.55f) : skin.Card,skin.Radius*S);
                if (ForEditors) EditorCard(x,y,width,editors[id],active);
                else ArtistCard(x,y,width,artists[id],StaffGenre,active);
                if (RosterClick(rect)) { SelectChoice(id); return; }
            }
            Line(55,531,608,ForEditors ? "Slots include the Workaholic allowance. Extra assignments incur overload." :
                $"{pickRows.Count} available     Green for main skills     Yellow for secondary skills",14);
            if (pickRows.Count>size) Pager(690,524,290,ref pickPage,pickRows.Count,size);
        }

        enum Emphasis { Main, Secondary, Other }

        void CardStat(int x, int y, int width, string label, int value, Emphasis emphasis, Passion passion = Passion.Neutral)
        {
            var box = Dir(x,y,width,29);
            Color fill, text;
            switch (emphasis)
            {
                case Emphasis.Main:
                    fill = new Color32(196,234,204,255);
                    text = new Color32(21,79,48,255);
                    break;
                case Emphasis.Secondary:
                    fill = new Color32(255,230,157,255);
                    text = new Color32(101,66,10,255);
                    break;
                default:
                    fill = Color.Lerp(skin.Card,skin.Edge,.10f);
                    text = skin.Ink;
                    break;
            }
            Box(box,Color.Lerp(fill,text,.28f),3*S);
            Box(Inset(box,1),fill,3*S);
            skin.SkillLabel(Dir(x+8,y,width-45,29),label,14*S,text,passion);
            skin.Text(Dir(x+width-36,y,29,29),value.ToString(),16*S,text,true,TextAnchor.MiddleRight);
        }

        // The desk can display a manga before the player has ever opened the picker.
        // Cache the order for the displayed genre and reuse it across all cards.
        Genre? orderedGenre;
        void OrderSkills(Genre genre)
        {
            if (orderedGenre==genre) return;
            orderedGenre = genre;
            for (int i=0;i<orderedSkills.Length;i++) orderedSkills[i] = (ProductionSkill)i;
            Array.Sort(orderedSkills,(a,b)=>
            {
                int weight = ChapterProduction.SkillWeight(genre,b).CompareTo(ChapterProduction.SkillWeight(genre,a));
                return weight!=0 ? weight : ((int)a).CompareTo((int)b);
            });
        }

        void CardHeader(int x, int y, int w, Person person, bool selected)
        {
            Line(x+13,y+8,w-104,person.name,18,true);
            var tier = Dir(x+w-82,y+8,70,26);
            Box(tier,selected ? skin.Accent : skin.Paper,skin.Radius*S);
            skin.Text(tier,$"Tier {person.tier}",14*S,selected ? skin.AccentText : skin.Ink);
        }

        void ArtistCard(int x, int y, int w, Mangaka artist, Genre genre, bool selected, bool profileLink = false)
        {
            OrderSkills(genre);
            CardHeader(x,y,w,artist,selected);
            Chip(Dir(x+12,y+37,134,27),"Prefers "+artist.preferred);
            Chip(Dir(x+152,y+37,w-164,27),$"{genre} Lv {artist.expertise[(int)genre]}");
            int half = (w-26)/2;
            for (int index=0;index<orderedSkills.Length;index++)
            {
                var skill = orderedSkills[index];
                int row = index/2;
                CardStat(x+10+(index%2)*(half+6),y+69+row*33,half,skill.ToString(),artist.skills[(int)skill],
                    row==0 ? Emphasis.Main : row==1 ? Emphasis.Secondary : Emphasis.Other,artist.passions[(int)skill]);
            }
            if (profileLink)
            {
                skin.Text(Dir(x+10,y+166,w-20,28),"View mangaka profile",14*S,skin.Ink);
                return;
            }
            Line(x+13,y+166,132,$"Stress {artist.stress:0.#}",14);
            if (picking==PublishPick.Mangaka && artistOrder.field==CardOrder.GenreSkills)
                skin.Text(Dir(x+88,y+166,w-192,28),$"{GenreSkillScore(artist):0.#} of 200",14*S,skin.Ink);
            if (picking!=PublishPick.Mangaka || artistOrder.field!=CardOrder.GenreSkills)
                Line(x+76,y+166,w-88,$"Motivation {artist.motivation:0.#}   Inspiration {artist.inspiration:0.#}",13,false,true);
        }

        void EditorCard(int x, int y, int w, Employee editor, bool selected)
        {
            CardHeader(x,y,w,editor,selected);
            Chip(Dir(x+12,y+37,99,27),"Level "+editor.level);
            Chip(Dir(x+117,y+37,w-241,27),"Specialty   "+editor.mainGenre);
            Chip(Dir(x+w-118,y+37,106,27),editor.WeeklyTicks+" ticks");
            int half = (w-26)/2, left = x+10, right = x+16+half;
            CardStat(left,y+69,half,"Ideation",editor.Rating(Skill.Ideation),Emphasis.Main);
            CardStat(right,y+69,half,"Encouragement",editor.Rating(Skill.Encouragement),Emphasis.Main);
            CardStat(left,y+102,half,StaffGenre+" expertise",editor.expertise[(int)StaffGenre],Emphasis.Secondary);
            CardStat(right,y+102,half,"Scouting",editor.Rating(Skill.Scouting),Emphasis.Other);
            CardStat(left,y+135,half,"Mentoring",editor.Rating(Skill.Mentoring),Emphasis.Other);
            CardStat(right,y+135,half,"Morale",editor.Rating(Skill.Morale),Emphasis.Other);
            Line(x+13,y+166,w-26,$"Scheduling {editor.Rating(Skill.Scheduling)}     Stress {editor.stress:0.#}",14);
            Line(x+w-144,y+166,130,$"Slots {desk.Assigned(editor)} of {editor.PenaltyFreeSlots}",14,true,true);
        }
    }
}
