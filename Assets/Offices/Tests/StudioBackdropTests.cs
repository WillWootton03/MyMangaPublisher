using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class StudioBackdropTests
    {
        [Test]
        public void FiveCompleteLoopsBeforeEachChangeAndNoImmediateRepeats()
        {
            var list = new StudioRotation(new System.Random(173));
            var seen = new HashSet<string>();
            for (int i = 0; i < 200; i++)
            {
                var movie = list.Current;
                if (seen.Add(movie))
                    Assert.IsTrue(File.Exists(Path.Combine(Application.streamingAssetsPath, "TitleStudios", movie)), movie);
                for (int n = 1; n < 5; n++)
                {
                    Assert.IsFalse(list.CompleteLoop());
                    Assert.AreEqual(movie, list.Current);
                }
                Assert.IsTrue(list.CompleteLoop());
                Assert.AreNotEqual(movie, list.Current);
            }
            Assert.AreEqual(10, seen.Count);
        }

        [Test]
        public void BadMoviesAreSkippedOnceAndLastPlayableStudioCanKeepLooping()
        {
            var list = new StudioRotation(new System.Random(42));
            var bad = new HashSet<string>();
            for (int i = 0; i < 9; i++)
            {
                Assert.IsTrue(bad.Add(list.Current));
                list.SkipUnavailable();
            }
            Assert.IsFalse(bad.Contains(list.Current));
            for (int i = 0; i < 20; i++) Assert.IsFalse(list.CompleteLoop());
            list.SkipUnavailable();
            Assert.IsNull(list.Current);
        }
    }
}
