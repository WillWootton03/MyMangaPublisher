using System;

namespace MyMangaPublisher.Gameplay
{
    // A single test title with its own clock and random state. No hiring or changes to the live world.
    public sealed class RivalProductionPreview
    {
        readonly GameState sample = new(new GameSettings { mode = RosterMode.WorldPreview }, GameSettings.TestSeed);
        readonly Employee editor;
        readonly MangaTitle title;
        readonly bool depleted;
        public Mangaka Artist { get; }
        public int Level => editor.level;
        public int Week => sample.Rivals.LastWeek;
        public bool Complete => title.completed;
        public ChapterScore? LastChapter => title.lastCalculation;

        public RivalProductionPreview(int level = 1, bool depleted = false)
        {
            this.depleted = depleted;
            string Id() => sample.Random.NextId().ToString("N");
            var publisher = new Publisher { id = Id(), style = PublisherStyle.Safe };
            editor = new Employee { id = Id(), employer = publisher.id, mainGenre = Genre.Shonen,
                level = Math.Clamp(level, 1, 30), traits = Array.Empty<string>() };
            editor.expertise[(int)Genre.Shonen] = 50;
            editor.skills[(int)Skill.Encouragement] = depleted ? 52 : 50;
            editor.skills[(int)Skill.Ideation] = depleted ? 55 : 46;
            editor.skills[(int)Skill.Scheduling] = depleted ? 57 : 50;
            Artist = new Mangaka { id = Id(), tier = 1, traits = Array.Empty<string>(),
                motivation = depleted ? 0 : 28, inspiration = depleted ? 0 : 31, stress = depleted ? 100 : 75 };
            Array.Fill(Artist.skills, 60);
            sample.Add(publisher);
            sample.Add(editor);
            sample.Add(Artist);
            title = sample.Rivals.Start("Preview", editor, Artist, Genre.Shonen, 3, -1, ReleaseCycle.Weekly, 1);
            title.Arc.lockedBase = 6; // Reference example in Publishers.md.
        }

        public (RivalWeekPlan plan, ChapterScore score) Forecast(RivalProductionRates rates)
        {
            if (Complete) throw new InvalidOperationException("Restart the completed sample before forecasting.");
            var (plan, points) = sample.Rivals.Forecast(title, Artist, editor, rates);
            return (plan, ChapterProduction.Score(points, title.cycle));
        }

        public void Advance(RivalProductionRates rates)
        {
            if (Complete) return;
            sample.Settings.SetRivalProduction(rates);
            sample.Rivals.CloseWeek(Week + 1);
            // The HTML depletion test holds genre level at zero across all weeks.
            if (depleted)
            {
                Artist.expertise[(int)title.genre] = 0;
                Artist.genreXp[(int)title.genre] = 0;
            }
        }
    }
}
