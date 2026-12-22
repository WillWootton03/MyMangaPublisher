using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class WallVisibilityTests
    {
        [TestCase(WallMode.All)]
        [TestCase(WallMode.Exterior)]
        [TestCase(WallMode.Down)]
        public void ShowingNearSidesPreservesInteriorHeightAndOpeningTargets(WallMode mode)
        {
            foreach (int sign in new[] { -1, 1 })
            {
                var offset = new Vector2(sign * 20, sign * 20);
                int edge = sign < 0 ? 0 : 12;
                var cut = new WallVisibility(mode, offset, 12, 12);
                var full = new WallVisibility(mode, offset, 12, 12, true);
                foreach (bool horizontal in new[] { true, false })
                {
                    Assert.AreEqual(cut.HeightAt(horizontal, 6, 12, 12), full.HeightAt(horizontal, 6, 12, 12));
                    Assert.AreEqual(cut.HeightAt(horizontal, 12 - edge, 12, 12), full.HeightAt(horizontal, edge, 12, 12));
                    Assert.Greater(full.ForOpeningPlacement(true).HeightAt(horizontal, edge, 12, 12), 0);
                    if (mode != WallMode.Down) Assert.Zero(cut.HeightAt(horizontal, edge, 12, 12));
                }
            }
        }
    }
}
