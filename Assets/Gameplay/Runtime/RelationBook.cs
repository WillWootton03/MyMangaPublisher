using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    public enum RelationType { EmployeePublisher, MangakaPublisher, EditorMangaka }

    public readonly struct RelationKey : IEquatable<RelationKey>
    {
        public readonly RelationType Type;
        public readonly Guid First, Second;

        internal RelationKey(RelationType type, Guid first, Guid second)
        {
            Type = type; First = first; Second = second;
        }

        public bool Equals(RelationKey other) => Type == other.Type && First == other.First && Second == other.Second;
        public override bool Equals(object other) => other is RelationKey key && Equals(key);
        public override int GetHashCode() => HashCode.Combine(Type, First, Second);
    }

    [Serializable]
    public struct SavedRelation
    {
        public RelationType type;
        public string first, second;
        public float score;
    }

    public sealed class RelationBook
    {
        readonly GameState game;
        readonly Dictionary<RelationKey,float> scores = new();
        internal RelationBook(GameState game) => this.game = game;
        public int ActiveCount => scores.Count;

        static RelationKey Pair(Party a, Party b)
        {
            if (a is Publisher || a is Mangaka && b is Employee) (a,b) = (b,a);
            if (a is Employee e)
            {
                if (b is Publisher) return new RelationKey(RelationType.EmployeePublisher,a.Id,b.Id);
                if (b is Mangaka && e.role == Role.Editor)
                    return new RelationKey(RelationType.EditorMangaka,a.Id,b.Id);
            }
            if (a is Mangaka && b is Publisher)
                return new RelationKey(RelationType.MangakaPublisher,a.Id,b.Id);
            throw new ArgumentException("Unsupported relationship.");
        }

        public float Score(Party a, Party b) => scores.TryGetValue(Pair(a,b),out float score) ? score : 0;

        // Pair defines the endpoint order. Each endpoint takes one typed lookup.
        Party Resolve(RelationType type, Guid id, bool first) => type switch
        {
            RelationType.EmployeePublisher => first ? game.Employees[id] : game.Publishers[id],
            RelationType.MangakaPublisher => first ? game.Mangaka[id] : game.Publishers[id],
            RelationType.EditorMangaka => first ? game.Employees[id] : game.Mangaka[id],
            _ => throw new ArgumentException("Unknown relationship type.")
        };

        // Scan only when building a profile. Resolve just its matching partners.
        public IEnumerable<(Party Partner, float Score)> Partners(Guid id)
        {
            foreach (var pair in scores)
            {
                var k = pair.Key;
                if (k.First == id) yield return (Resolve(k.Type,k.Second,false),pair.Value);
                else if (k.Second == id) yield return (Resolve(k.Type,k.First,true),pair.Value);
            }
        }

        internal void FirstHire(Employee employee, Publisher publisher)
        {
            var key = Pair(employee,publisher);
            employee.previousEmployers ??= new List<string>();
            if (!employee.previousEmployers.Contains(publisher.id))
            {
                employee.previousEmployers.Add(publisher.id);
                scores[key] = 50;
            }
        }

        public void SignedTitle(Mangaka artist, Publisher publisher) =>
            Apply(artist,publisher,Score(artist,publisher) == 0 ? 30 : 10,true);

        public void Change(Person person, Party other, float delta) => Apply(person,other,delta,false);

        void Apply(Person person, Party other, float delta, bool signing)
        {
            if (!float.IsFinite(delta)) throw new ArgumentOutOfRangeException(nameof(delta));
            var key = Pair(person,other);
            scores.TryGetValue(key,out float score);
            if (delta > 0)
            {
                if (key.Type == RelationType.MangakaPublisher && !signing && score == 0) return;
                if (key.Type == RelationType.EditorMangaka)
                    delta *= 1f + ((person as Employee) ?? (Employee)other).Effective(Skill.Morale)*.005f;
                else if (person.Has("Loyal")) delta *= 1.25f;
                else if (person.Has("Fickle")) delta *= .75f;
            }
            score = Math.Clamp(score+delta,0,100);
            if (score == 0) scores.Remove(key);
            else scores[key] = score;
        }

        internal void Forget(Guid id)
        {
            var expired = new List<RelationKey>();
            foreach (var key in scores.Keys)
                if (key.First==id || key.Second==id) expired.Add(key);
            foreach (var key in expired) scores.Remove(key);
        }

        internal SavedRelation[] Export()
        {
            var rows = new SavedRelation[scores.Count];
            int i = 0;
            foreach (var pair in scores)
                rows[i++] = new SavedRelation { type = pair.Key.Type, first = pair.Key.First.ToString("N"),
                    second = pair.Key.Second.ToString("N"), score = pair.Value };
            Array.Sort(rows,(x,y) => {
                int order = string.CompareOrdinal(x.first,y.first);
                return order != 0 ? order : string.CompareOrdinal(x.second,y.second);
            });
            return rows;
        }

        internal void Restore(SavedRelation row)
        {
            var first = Resolve(row.type,Guid.Parse(row.first),true);
            var second = Resolve(row.type,Guid.Parse(row.second),false);
            var key = Pair(first,second);
            if (key.Type != row.type || !(row.score > 0 && row.score <= 100))
                throw new ArgumentException("Invalid saved relationship.");
            scores.Add(key,row.score);
        }
    }
}
