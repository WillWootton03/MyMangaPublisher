using System;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class TileGridTests
    {
        [Test]
        public void All400CentersResolveToDifferentFreeTiles()
        {
            var grid = new TileGrid(20, 20);
            for (int z = 0; z < 20; z++)
            for (int x = 0; x < 20; x++)
            {
                Assert.IsTrue(grid.TryGetTile(new Vector2(x + .5f, z + .5f), out var tile));
                Assert.AreEqual(new Vector2Int(x, z), tile);
                Assert.IsTrue(grid.IsFree(new RectInt(x, z, 1, 1)));
            }
        }

        [TestCase(-.001f, 5)]
        [TestCase(5, -.001f)]
        [TestCase(20, 5)]
        [TestCase(5, 20)]
        public void NeverClampOutsidePointsToEdgeCells(float x, float z)
        {
            var grid = new TileGrid(20, 20);
            Assert.IsFalse(grid.TryGetTile(new Vector2(x, z), out _));
        }

        [Test]
        public void GridLinesBelongToTheTileThatStartsThere()
        {
            var grid = new TileGrid(20, 20);
            Assert.IsTrue(grid.TryGetTile(Vector2.zero, out var tile));
            Assert.AreEqual(Vector2Int.zero, tile);
            Assert.IsTrue(grid.TryGetTile(new Vector2(19, 19.999f), out tile));
            Assert.AreEqual(new Vector2Int(19, 19), tile);
        }

        [Test]
        public void InvalidOrOverlappingAreasCannotPartlyChangeTheGrid()
        {
            var grid = new TileGrid(3, 5);
            var edge = new RectInt(2, 3, 1, 2);
            Assert.IsFalse(grid.IsFree(new RectInt(0, 0, 0, 1)));
            Assert.IsFalse(grid.IsFree(new RectInt(0, 0, 1, -1)));
            Assert.IsFalse(grid.IsFree(new RectInt(2, 3, 2, 1)));
            Assert.IsFalse(grid.IsFree(new RectInt(2, 4, 1, 2)));
            grid.Occupy(edge);
            Assert.Throws<InvalidOperationException>(() => grid.Occupy(new RectInt(1, 4, 2, 1)));
            Assert.IsTrue(grid.IsFree(new RectInt(1, 4, 1, 1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => grid.Release(new RectInt(2, 3, 1, 3)));
            Assert.IsFalse(grid.IsFree(edge));
            grid.Release(edge);
            Assert.IsTrue(grid.IsFree(new RectInt(0, 0, 3, 5)));
        }
    }
}
