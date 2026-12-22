using System;
using System.IO;
using System.Linq;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class StudioSaveTests
    {
        string directory, studio;
        StudioSaves saves;

        [SetUp] public void Open()
        {
            studio = Guid.NewGuid().ToString("N");
            directory = Path.Combine(Application.temporaryCachePath, "SaveTest-" + studio);
            saves = new StudioSaves(directory);
        }

        [TearDown] public void Clean()
        {
            if (!Directory.Exists(directory)) return;
            foreach (var path in Directory.GetFiles(directory)) File.Delete(path);
            Directory.Delete(directory);
        }

        static StudioSnapshot Snapshot(int rivals = 10)
        {
            var game = WorldGenerator.Generate(new GameSettings().Tutorial(rivals));
            game.ChooseOpeningEditor(game.Employees.Values.First(e => e.openingCandidate));
            for (int week = 1; week <= 4; week++) game.Year.CloseWeek(week);
            game.Publishing.AdvanceTick(5, 3);
            return new StudioSnapshot {
                world = game.Capture(), week = 5, step = 3, fraction = .625,
                phase = OfficePhase.Work, speed = GameSpeed.Double
            };
        }

        [TestCase(10)]
        [TestCase(200)]
        public void DiskRoundTripPreservesWorkInProgressAndTheNextFinancialClose(int rivals)
        {
            var snapshot = Snapshot(rivals);
            saves.Write(studio, "After January", snapshot, false);
            var next = new StudioSaves(directory);
            var slot = next.List(out int invalid).Single();
            Assert.Zero(invalid);
            var saved = next.Read(slot);
            var clock = new SimulationManager();
            saved.RestoreClock(clock);
            Assert.True(clock.Paused);
            Assert.AreEqual(GameSpeed.Double, clock.Speed);
            Assert.AreEqual(5, clock.AbsoluteWeek);
            Assert.AreEqual(3, clock.WorkStep);
            Assert.AreEqual(.625, clock.PositionFraction);
            var restored = saved.RestoreWorld(CalendarDate.CampaignEnd);
            var reference = GameState.Restore(snapshot.world);
            Assert.AreEqual(reference.Year.Data.inbox.Count, restored.Year.Data.inbox.Count);
            Assert.AreEqual(1, restored.Year.Data.reports.Count);
            restored.Year.CloseWeek(5);
            reference.Year.CloseWeek(5);
            Assert.AreEqual(JsonUtility.ToJson(reference.Capture()), JsonUtility.ToJson(restored.Capture()));
        }

        [Test] public void IdenticalStudiosOwnSeparateRollingAutosavesAndManualSaves()
        {
            var data = Snapshot();
            var second = Guid.NewGuid().ToString("N");
            var manual = saves.Write(studio, "April / attempt 1", data, false);
            var first = saves.Write(studio, "Monthly autosave", data, true);
            saves.Write(second, "Monthly autosave", data, true);
            data.fraction = .9;
            var next = saves.Write(studio, "Monthly autosave", data, true);
            Assert.AreEqual(first.path, next.path);
            Assert.AreEqual(3, saves.List(out _).Count);
            Assert.AreEqual(.625, saves.Read(manual).fraction);
            Assert.AreEqual(.9, saves.Read(next).fraction, 1e-9);
            Assert.Throws<ArgumentException>(() => saves.Write(second, "Test", data, false, manual));
            Assert.Throws<ArgumentException>(() => saves.Write(studio, "Test", data, false, next));
            Assert.AreEqual(manual.path, saves.Write(studio, manual.name, data, false, manual).path);
            Assert.AreEqual(3, Directory.GetFiles(directory).Length);
        }

        [Test] public void RejectTruncatedAndDamagedFilesWithoutLosingOtherSaves()
        {
            var data = Snapshot();
            var good = saves.Write(studio, "One", data, false);
            var damaged = saves.Write(studio, "Two", data, false);
            var bytes = File.ReadAllBytes(damaged.path);
            bytes[bytes.Length/2] ^= 1;
            File.WriteAllBytes(damaged.path, bytes);
            Assert.Throws<InvalidDataException>(() => saves.Read(damaged));
            File.WriteAllBytes(damaged.path, new byte[3]);
            File.WriteAllText(damaged.path + ".tmp", "unfinished");
            var slots = saves.List(out int invalid);
            Assert.AreEqual(1, invalid);
            Assert.AreEqual(good.path, slots.Single().path);
            Assert.AreEqual(data.step, saves.Read(good).step);
        }

        [Test] public void RestoreRoomFinishesAttachmentsStationsAndPaidValueWithNoHistory()
        {
            var grid = new TileGrid(12,12);
            Assert.True(grid.InstallStarterOffice(new RectInt(6,6,6,6)));
            grid.StartBuildHistory();
            Assert.True(grid.TryEditRoom(new RectInt(0,6,6,6),type:BuildRoom.Research));
            var door = new WallFace(new Vector2Int(3,6),true,true);
            Assert.True(grid.TryEditDoor(door,handleAtEnd:true,assetId:"Door"));
            var window = new WallFace(new Vector2Int(1,12),true,false);
            Assert.True(grid.TryEditWindow(window,assetId:"Window"));
            Assert.True(grid.TryMount("Curtain",15,window,1,out _,fixture:WallFixture.Curtains));
            grid.WallFinishes.Set(door,new FloorFinish(3,4));
            grid.Flooring.Restore(3,8,new FloorFinish(2,1));
            var pose = new FloorPlacement(new Vector2Int(8,9),new Vector2Int(2,1));
            Assert.True(grid.TryPlace("Desk",0,pose,out var desk,FurnitureKind.Desk));
            Assert.True(grid.TryPlace("Chair",0,pose.SurfaceAnchor,out var chair,FurnitureKind.Chair));
            Assert.True(grid.TryPlace("Computer",170.25m,pose.SurfaceAnchor,out var pc,FurnitureKind.Computer));
            var data = JsonUtility.FromJson<TileGrid.Layout>(JsonUtility.ToJson(grid.CaptureLayout(1)));
            var copy = new TileGrid(12,12);
            var items = copy.RestoreLayout(data);
            Assert.AreEqual(4,items.Count);
            Assert.AreEqual(BuildRoom.Research,copy.RoomTypeAt(new Vector2Int(1,7)));
            Assert.AreEqual(door,copy.DoorAt(door).Value.Face);
            Assert.True(copy.DoorAt(door).Value.HandleAtEnd);
            Assert.AreEqual("Window",copy.WindowAssetAt(window));
            Assert.AreEqual("Curtain",copy.MountAt(window).AssetId);
            Assert.AreEqual(4,copy.WallFinishes.At(door).Color);
            Assert.AreEqual(2,copy.Flooring.At(3,8).Pattern);
            var station = copy.ItemAt(pose.Area.min);
            Assert.AreEqual(desk.Id,station.Id);
            Assert.AreEqual(chair.Id,station.ConnectedChair.Id);
            Assert.AreEqual(pc.Id,station.ConnectedComputer.Id);
            Assert.AreEqual(170.25m,station.ConnectedComputer.PurchasePrice);
            Assert.AreEqual(grid.AssetCost,copy.AssetCost);
            Assert.Zero(station.PurchasePrice);
            Assert.IsNull(copy.History);
            Assert.True(copy.TryRemove(station.ConnectedComputer));
            Assert.AreEqual(grid.AssetCost-170.25m,copy.AssetCost);
        }

        [Test] public void MonthlySaveBoundaryFollowsYearEndAndNeverRepeatsWhenRestoring()
        {
            var clock = new SimulationManager();
            int saved = 0, closed = 0;
            clock.RestorePosition(48,12,.9,OfficePhase.Departure);
            clock.Monthly.MonthEnded += _ => clock.Pause();
            clock.YearEnd.YearEnded += week => closed = week;
            clock.MonthSettled += () => {
                Assert.AreEqual(48,closed);
                Assert.AreEqual(49,clock.AbsoluteWeek);
                Assert.AreEqual(OfficePhase.Arrival,clock.Phase);
                saved++;
            };
            clock.FinishWeek();
            clock.RestorePosition(49,0,0,OfficePhase.Arrival);
            clock.FinishWeek();
            Assert.AreEqual(1,saved);
        }
    }
}
