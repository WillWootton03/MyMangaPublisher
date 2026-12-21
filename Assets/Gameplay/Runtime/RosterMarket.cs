using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    // Non-serialized views over GameState's canonical records. Zero means detached.
    public sealed class RosterMarket
    {
        internal const int GenreCount = 6;
        const int GroupCount = 5 * GenreCount;
        readonly GameState game;
        readonly Groups<Employee> editors;
        readonly Groups<Mangaka> artists;

        // One link per person, shared by the open market and all employer lists.
        // Slots are assigned per type, independent of dictionary order or other departments.
        sealed class Groups<T> where T : Person
        {
            T[] heads;
            T[] next;
            int[] membership;
            int count;

            internal Groups(int size,int groups)
            {
                heads = new T[groups+1];
                next = new T[size];
                membership = new int[size];
            }

            internal void Register(T person,int group)
            {
                if (count==next.Length)
                {
                    int capacity = Math.Max(4,count*2);
                    Array.Resize(ref next,capacity);
                    Array.Resize(ref membership,capacity);
                }
                person.marketSlot = count++;
                Move(person,group);
            }

            internal T First(int group) => group < heads.Length ? heads[group] : null;
            internal T Next(T person) => next[person.marketSlot];
            internal bool Listed(T person) => membership[person.marketSlot]!=0;

            // A caller may hire or assign the current person while iterating.
            internal IEnumerable<T> Members(int group,bool requireSubmaxStress=false)
            {
                var current = First(group);
                while (current!=null)
                {
                    var following = Next(current);
                    if (!requireSubmaxStress || current.stress<100) yield return current;
                    current = following;
                }
            }

            internal void Move(T person,int group)
            {
                int slot = person.marketSlot;
                int old = membership[slot];
                if (old==group) return;
                if (old!=0)
                {
                    T previous = null;
                    for (var p=heads[old]; p!=person; p=Next(p))
                    {
                        if (p==null) throw new InvalidOperationException("Broken roster link.");
                        previous = p;
                    }
                    if (previous==null) heads[old] = next[slot];
                    else next[previous.marketSlot] = next[slot];
                }
                if (group>=heads.Length) Array.Resize(ref heads,Math.Max(group+1,heads.Length*2));
                membership[slot] = group;
                next[slot] = heads[group];
                if (group!=0) heads[group] = person;
            }
        }

        internal RosterMarket(GameState world,GameSettings settings)
        {
            game = world;
            bool test = settings.mode==RosterMode.PublishingTest;
            editors = new Groups<Employee>(test ? 4 : settings.editors,GroupCount+settings.rivals+1);
            artists = new Groups<Mangaka>(test ? settings.testMangaka : settings.mangaka,GroupCount);
        }

        static int Key(int tier,Genre genre)
        {
            if (tier<1 || tier>5) throw new ArgumentOutOfRangeException(nameof(tier));
            if ((uint)genre>=GenreCount) throw new ArgumentOutOfRangeException(nameof(genre));
            return 1+(tier-1)*GenreCount+(int)genre;
        }

        static int Team(Publisher company) => GroupCount+1+company.RosterOrder;

        int EditorGroup(Employee editor)
        {
            if (!string.IsNullOrEmpty(editor.employer))
                return Team(game.Publishers[Guid.Parse(editor.employer)]);
            return editor.retired || editor.openingCandidate ? 0 : Key(editor.tier,editor.mainGenre);
        }

        internal void Register(Party party)
        {
            if (party is Employee e && e.role==Role.Editor) editors.Register(e,EditorGroup(e));
            if (party is Mangaka a) artists.Register(a,Key(a.tier,a.preferred));
        }

        // Use after bulk roster edits. Ordinary hiring updates only the affected editor.
        public void RefreshEditor(Employee editor)
        {
            if (editor==null || editor.role!=Role.Editor ||
                !game.Employees.TryGetValue(editor.Id,out var record) || record!=editor)
                throw new ArgumentException("Expected an editor in this world.");
            editors.Move(editor,EditorGroup(editor));
        }

        public void ChangeSpecialty(Person person,int tier,Genre genre)
        {
            int group = Key(tier,genre);
            if (person is Employee e && e.role==Role.Editor &&
                game.Employees.TryGetValue(e.Id,out var editor) && editor==e)
            {
                e.tier = tier;
                e.mainGenre = genre;
                RefreshEditor(e);
            }
            else if (person is Mangaka a && game.Mangaka.TryGetValue(a.Id,out var artist) && artist==a)
            {
                a.tier = tier;
                a.preferred = genre;
                if (artists.Listed(a)) artists.Move(a,group);
            }
            else throw new ArgumentException("Expected an editor or mangaka in this world.");
        }

        internal Employee FirstEditor(int tier,Genre genre) => editors.First(Key(tier,genre));
        internal Employee FirstStaff(Publisher publisher) => editors.First(Team(publisher));
        internal Employee NextEditor(Employee e) => editors.Next(e);

        public IEnumerable<Employee> AvailableEditors(int tier,Genre genre) => editors.Members(Key(tier,genre));

        public IEnumerable<Employee> Staff(Publisher publisher)
        {
            if (publisher==null || !game.Publishers.TryGetValue(publisher.Id,out var record) || publisher!=record)
                throw new ArgumentException("Expected a publisher in this world.");
            return editors.Members(Team(publisher));
        }

        // A series or mandatory hiatus removes the artist. Only player selection also checks stress.
        internal void SetAvailable(Mangaka artist,bool available) =>
            artists.Move(artist,available ? Key(artist.tier,artist.preferred) : 0);

        internal bool AssignedOrResting(Mangaka artist) =>
            artist==null || !game.Mangaka.TryGetValue(artist.Id,out var record) ||
            record!=artist || !artists.Listed(artist);

        public IEnumerable<Mangaka> AvailableMangaka(int tier,Genre genre,bool forRival=false) =>
            artists.Members(Key(tier,genre),requireSubmaxStress: !forRival);
    }
}
