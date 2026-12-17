using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace MyMangaPublisher.Names.Tests
{
    public class NameGeneratorTests
    {
        [Test]
        public void PoolsHaveThreeHundredDistinctNamesEach()
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var pool in new[] { NamePools.Male, NamePools.Female, NamePools.Family })
            {
                Assert.AreEqual(300, pool.Length);
                foreach (string name in pool)
                {
                    StringAssert.IsMatch("^[A-Z][a-z]+$", name);
                    Assert.IsTrue(seen.Add(name), name);
                }
            }
        }

        [TestCase(Gender.Male)]
        [TestCase(Gender.Female)]
        public void DrawsUseOnlyExpectedPoolsAndReachEveryEntry(Gender gender)
        {
            var allowed = new HashSet<string>(gender == Gender.Male ? NamePools.Male : NamePools.Female);
            var family = new HashSet<string>(NamePools.Family);
            var firstSeen = new HashSet<string>();
            var lastSeen = new HashSet<string>();
            var generator = new NameGenerator(1980);
            for (int i = 0; i < 10000; i++)
            {
                var n = generator.Generate(gender);
                if (!allowed.Contains(n.FirstName) || !family.Contains(n.LastName))
                    Assert.Fail(n.ToString());
                firstSeen.Add(n.FirstName);
                lastSeen.Add(n.LastName);
            }
            Assert.AreEqual(300, firstSeen.Count);
            Assert.AreEqual(300, lastSeen.Count);
        }

        [Test]
        public void SeedReplaysBothFields()
        {
            var a = new NameGenerator(25);
            var b = new NameGenerator(25);
            for (int i = 0; i < 50; i++)
                Assert.AreEqual(a.Generate((Gender)(i % 2)), b.Generate((Gender)(i % 2)));
        }

        [Test]
        public void DisplayOrderKeepsFieldsSeparate()
        {
            var n = new PersonName("Emi", "Sato");
            Assert.AreEqual("Emi Sato", n.ToString());
            Assert.AreEqual("Sato Emi", n.FamilyNameFirst);
        }

        [Test]
        public void RejectsUnknownGender()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new NameGenerator().Generate((Gender)5));
        }
    }
}
