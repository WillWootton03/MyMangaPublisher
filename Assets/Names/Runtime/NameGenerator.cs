using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("MyMangaPublisher.Names.Tests")]

namespace MyMangaPublisher.Names
{
    public enum Gender { Male, Female }

    public readonly struct PersonName
    {
        public string FirstName { get; }
        public string LastName { get; }
        public string FamilyNameFirst => LastName + " " + FirstName;

        public PersonName(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public override string ToString() => FirstName + " " + LastName;
    }

    // Keep one instance per simulation. Repeated names are possible.
    public sealed class NameGenerator
    {
        private readonly Func<int,int> next;

        public NameGenerator() : this(Guid.NewGuid().GetHashCode()) { }
        public NameGenerator(int seed) : this(new Random(seed).Next) { }
        public NameGenerator(Func<int,int> next) { this.next = next ?? throw new ArgumentNullException(nameof(next)); }

        public PersonName Generate(Gender gender)
        {
            string[] first;
            switch (gender)
            {
                case Gender.Male: first = NamePools.Male; break;
                case Gender.Female: first = NamePools.Female; break;
                default: throw new ArgumentOutOfRangeException(nameof(gender), gender, "Unknown name pool.");
            }
            return new PersonName(first[next(first.Length)],
                                  NamePools.Family[next(NamePools.Family.Length)]);
        }
    }
}
