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
        public void QuietSignalsGetFullBoostAndSilenceStaysSilent()
        {
            var limiter = new OfficeLimiter();
            var data = new float[512];
            System.Array.Fill(data, .125f);
            limiter.Process(data, 1);
            Assert.AreEqual(.25f, data[data.Length - 1], .0001f);
            System.Array.Clear(data, 0, data.Length);
            limiter.Process(data, 1);
            Assert.AreEqual(0, data[data.Length - 1]);
        }

        [Test]
        public void OverlappingSoundsStayBelowFullScaleAndKeepStereoBalanceAcrossBuffers()
        {
            var limiter = new OfficeLimiter();
            float loudest = 0;
            // An irregular buffer size exercises peaks that cross processing windows.
            var data = new float[254];
            for (int block = 0; block < 5; block++)
            {
                for (int i = 0; i < data.Length; i += 2)
                {
                    data[i] = i == 0 || i == data.Length - 2 ? 5f : .1f;
                    data[i+1] = -.5f * data[i];
                }
                limiter.Process(data, 2);
                for (int i = 0; i < data.Length; i += 2)
                {
                    loudest = Mathf.Max(loudest, Mathf.Abs(data[i]));
                    Assert.AreEqual(-.5f * data[i], data[i+1], .0001f);
                }
            }
            Assert.AreEqual(.92f, loudest, .0001f);
        }

        [Test]
        public void LibraryIncludesEachGameClipOnceAndEachEffectIsAddressable()
        {
            var library = Resources.Load<GameAudioLibrary>("GameAudioLibrary");
            Assert.NotNull(library);
            var clips = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/GameAssets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid)));
            CollectionAssert.AreEquivalent(clips, library.tracks.Concat(library.personalTracks).Select(t => t.clip).Concat(library.effects),
                "Run Tools / My Manga Publisher / Refresh Audio Library after adding sound assets.");
            foreach (var clip in library.effects)
                Assert.AreSame(clip, library.Effect(GameAudioLibrary.EffectId(clip.name)));
            Assert.NotNull(library.Effect("ui_key"), "Game menu feedback");
            Assert.NotNull(library.Effect("Sell Item_Room"), "Item and room sales and placement refunds");
            Assert.NotNull(library.Effect("page_turn_02"), "Floor up");
            Assert.NotNull(library.Effect("page_turn_03"), "Floor down");
            foreach (var size in new[] { "small", "large" })
                foreach (var variation in new[] { "01", "02" })
                    Assert.NotNull(library.Effect($"place_{size}_{variation}"));
        }

        [Test]
        public void MonthRecapReversesWholeStereoFramesAndOfficeHasItsOwnCue()
        {
            const string folder = "Assets/GameAssets/Audio/My Sounds/";
            var library = Resources.Load<GameAudioLibrary>("GameAudioLibrary");
            AudioClip Cue(string name)
            {
                var clip = library.Effect(name);
                Assert.NotNull(clip, name);
                Assert.AreEqual(folder+name+".wav", AssetDatabase.GetAssetPath(clip));
                Assert.AreEqual(2, clip.channels);
                return clip;
            }
            var opening = Cue("End of Month");
            var closing = Cue("End of Month Reverse");
            var newOffice = Cue("New Office");
            Assert.AreNotSame(opening, newOffice);
            Assert.AreEqual(opening.frequency, closing.frequency);
            Assert.AreEqual(opening.samples, closing.samples);
            var a = new float[opening.samples*opening.channels];
            var b = new float[a.Length];
            Assert.True(opening.GetData(a,0));
            Assert.True(closing.GetData(b,0));
            Assert.True(System.Array.Exists(a, sample => Mathf.Abs(sample)>.01f));
            for (int i=0; i<a.Length; i+=2)
            {
                int j = b.Length-2-i;
                if (a[i]!=b[j] || a[i+1]!=b[j+1]) Assert.Fail($"Reversed stereo frame mismatch at {i/2}.");
            }
        }

        [Test]
        public void PersonalPlaylistContainsOnlyStreamedSongsFromMySongs()
        {
            var library = Resources.Load<GameAudioLibrary>("GameAudioLibrary");
            const string folder = "Assets/GameAssets/Audio/My Sounds/My Songs";
            var paths = AssetDatabase.FindAssets("t:AudioClip", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath);
            CollectionAssert.AreEquivalent(paths, library.personalTracks.Select(t => AssetDatabase.GetAssetPath(t.clip)));
            foreach (var song in library.personalTracks)
            {
                Assert.AreEqual(AudioClipLoadType.Streaming, song.clip.loadType);
                CollectionAssert.DoesNotContain(library.effects, song.clip);
            }
        }

        [Test]
        public void LocalSoundsKeepTheCarAndStreamOfficeAndFiveMinuteNatureLoop()
        {
            var library = Resources.Load<GameAudioLibrary>("GameAudioLibrary");
            Assert.NotNull(library.Effect("Car Driving"));
            AudioClip ambience = library.Effect("Office Sounds");
            Assert.NotNull(ambience);
            Assert.AreEqual(AudioClipLoadType.Streaming, ambience.loadType);
            Assert.AreEqual(600, ambience.length, .1f);
            var nature = library.Effect("Basic Nature Ambiance");
            Assert.NotNull(nature);
            Assert.AreEqual(AudioClipLoadType.Streaming, nature.loadType);
            Assert.AreEqual(300f, nature.length, .1f);
            Assert.AreEqual(2, nature.channels);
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
