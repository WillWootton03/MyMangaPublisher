using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class OfficeAudioTests
    {
        [Test]
        public void LibraryIncludesEachGameClipOnceAndEachEffectIsAddressable()
        {
            var library = Resources.Load<GameAudioLibrary>("GameAudioLibrary");
            Assert.NotNull(library);
            var clips = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/GameAssets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid)));
            CollectionAssert.AreEquivalent(clips, library.tracks.Select(t => t.clip).Concat(library.effects),
                "Run Tools / My Manga Publisher / Refresh Audio Library after adding sound assets.");
            foreach (var clip in library.effects)
                Assert.AreSame(clip, library.Effect(GameAudioLibrary.EffectId(clip.name)));
            foreach (var size in new[] { "small", "large" })
                foreach (var variation in new[] { "01", "02" })
                    Assert.NotNull(library.Effect($"place_{size}_{variation}"));
        }

        [Test]
        public void PlaylistStreamsDayThenNightForEveryDecade()
        {
            var songs = Resources.Load<GameAudioLibrary>("GameAudioLibrary").tracks;
            CollectionAssert.IsOrdered(songs.Select(t => t.period).ToArray());
            foreach (var era in System.Enum.GetValues(typeof(BuildDecade)).Cast<BuildDecade>())
            {
                Assert.True(songs.Any(t => t.period == $"{(int)era}s  /  DAY"));
                Assert.True(songs.Any(t => t.period == $"{(int)era}s  /  NIGHT"));
            }
            foreach (var song in songs)
            {
                Assert.IsNotEmpty(song.title);
                Assert.AreEqual(AudioClipLoadType.Streaming, song.clip.loadType);
                Assert.Greater(song.clip.length, 0);
            }
        }

        [Test]
        public void OnlySuccessfulItemDropsNotifyOnceEvenWithAttachments()
        {
            var grid = new TileGrid(12, 12);
            var history = grid.StartBuildHistory();
            var drops = new List<PlacedItem>();
            grid.ItemPlaced += drops.Add;
            var pose = new FloorPlacement(new Vector2Int(3, 3), new Vector2Int(2, 1));
            Assert.True(grid.TryPlace("desk", 300, pose, out var desk, FurnitureKind.Desk));
            Assert.False(grid.TryPlace("other", 30, pose, out _));
            Assert.True(grid.TryMove(desk, pose));
            var cell = new FloorPlacement(pose.Area.min, Vector2Int.one);
            Assert.True(grid.TryPlace("chair", 50, cell, out var chair, FurnitureKind.Chair));
            Assert.True(grid.TryPlace("pc", 150, cell, out var pc, FurnitureKind.Computer));
            Assert.False(grid.TryMove(desk, pose.Shift(Vector2Int.left * 5)));
            Assert.True(grid.TryMove(desk, pose.Shift(Vector2Int.right * 3)));
            Assert.True(history.Undo());
            Assert.True(history.Redo());
            Assert.True(grid.TryRemove(desk));
            CollectionAssert.AreEqual(new[] { desk, chair, pc, desk }, drops);
        }

        [Test]
        public void OpeningsAndWallDecorReportOneDropIndependentOfLinkedTrim()
        {
            var grid = new TileGrid(12, 12);
            var structures = new List<BuildTool>();
            var drops = new List<PlacedItem>();
            grid.StructurePlaced += structures.Add;
            grid.ItemPlaced += drops.Add;
            WallFace Face(int x, int y) => new(new Vector2Int(x, y), true, y == 0);
            Assert.True(grid.TryEditRoom(new RectInt(3, 3, 5, 5)));
            Assert.True(grid.TryEditWindow(Face(4, 0)));
            Assert.True(grid.TryMount("curtain", 60, Face(4, 0), 1, out var curtain, fixture: WallFixture.Curtains));
            Assert.True(grid.TryMoveWindow(Face(4, 0), Face(6, 0)));
            Assert.False(grid.TryEditWindow(Face(6, 0)));
            Assert.True(grid.TryEditWindow(Face(6, 0), true));
            Assert.True(grid.TryEditDoor(Face(4, 3)));
            Assert.True(grid.TryEditDoor(Face(5, 3), isArchway: true));
            Assert.False(grid.TryMoveDoor(Face(4, 3), Face(5, 3), false));
            Assert.True(grid.TryEditDoor(Face(4, 3), true));
            CollectionAssert.AreEqual(new[] { curtain }, drops);
            CollectionAssert.AreEqual(new[] { BuildTool.Room, BuildTool.Window, BuildTool.Window,
                BuildTool.Door, BuildTool.Archway }, structures);
        }
    }
}
