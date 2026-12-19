using System.Collections.Generic;
using System.Globalization;
using MyMangaPublisher.Gameplay;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        sealed class SkillRange
        {
            public CardOrder field;
            public string minimum = "", maximum = "";
            public float low, high;
            public bool Empty => minimum.Length==0 && maximum.Length==0;

            public bool Validate() =>
                Parse(minimum,0,out low) && Parse(maximum,100,out high) && low<=high;

            static bool Parse(string text, float fallback, out float number)
            {
                number = fallback;
                return text.Length==0 ||
                    float.TryParse(text,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out number)
                    && number>=0 && number<=100;
            }
        }

        // Edits are staged so Back/Escape never modifies the active set of filters.
        List<SkillRange> filterDraft;

        void BeginSkillFilters()
        {
            choosingOrder = false;
            filterDraft = new List<SkillRange>();
            foreach (var field in ForEditors ? EditorFields : ArtistFields)
            {
                if (field is CardOrder.Roster or CardOrder.GenreSkills or CardOrder.Specialty or CardOrder.Load) continue;
                var previous = StaffOrder.filters.Find(range=>range.field==field);
                filterDraft.Add(new SkillRange { field=field, minimum=previous?.minimum ?? "", maximum=previous?.maximum ?? "" });
            }
        }

        bool MatchesFilters(Person candidate)
        {
            foreach (var range in StaffOrder.filters)
            {
                float value = CardValue(candidate,range.field);
                if (value<range.low || value>range.high) return false;
            }
            return true;
        }

        void FilterCards(bool opening)
        {
            pickRows.Clear();
            int count = ForEditors ? editors.Count : artists.Count;
            for (int i=0;i<count;i++)
            {
                if (!ForEditors && desk.Busy(artists[i])) continue;
                if (MatchesFilters(ForEditors ? editors[i] : artists[i])) pickRows.Add(i);
            }
            ArrangeCards(opening);
        }

        void ApplySkillFilters(bool clear)
        {
            var filters = StaffOrder.filters;
            filters.Clear();
            if (!clear)
                foreach (var range in filterDraft)
                    if (!range.Empty) filters.Add(range);
            filterDraft = null;
            FilterCards(false);
        }

        void DrawSkillFilters()
        {
            Line(54,42,927,$"Skill filters    /    {StaffGenre}     •     Leave a limit blank to keep that end open.",16,true);
            bool valid = true;
            int rows = (filterDraft.Count+1)/2;
            for (int i=0;i<filterDraft.Count;i++)
            {
                var range = filterDraft[i];
                int x = 54+i/rows*471, y = 124+i%rows*60;
                if (i%rows==0)
                {
                    Line(x+224,86,98,"Minimum",14,true);
                    Line(x+341,86,98,"Maximum",14,true);
                }
                range.minimum = DirInput(Dir(x+222,y,104,37),range.minimum,6,"");
                range.maximum = DirInput(Dir(x+339,y,104,37),range.maximum,6,"");
                bool ok = range.Validate();
                Line(x,y+5,213,(ok ? "" : "!  ")+FieldName(range.field),16,!range.Empty);
                valid &= ok;
            }
            Line(54,482,923,valid ? "Candidates must meet every range. Both limits are inclusive." :
                "Check the marked ranges. Enter 0 to 100 with the minimum first.",15,!valid);
            if (DirButton(Dir(54,524,187,40),"Clear filters")) ApplySkillFilters(true);
            else if (DirButton(Dir(784,524,193,40),"Apply filters",valid,valid)) ApplySkillFilters(false);
        }
    }
}
