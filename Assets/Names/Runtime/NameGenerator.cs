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
        private readonly Random random;

        public NameGenerator() : this(Guid.NewGuid().GetHashCode()) { }
        public NameGenerator(int seed) { random = new Random(seed); }

        public PersonName Generate(Gender gender)
        {
            string[] first;
            switch (gender)
            {
                case Gender.Male: first = NamePools.Male; break;
                case Gender.Female: first = NamePools.Female; break;
                default: throw new ArgumentOutOfRangeException(nameof(gender), gender, "Unknown name pool.");
            }
            return new PersonName(first[random.Next(first.Length)],
                                  NamePools.Family[random.Next(NamePools.Family.Length)]);
        }
    }
}
