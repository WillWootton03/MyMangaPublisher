using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class ComputerTests
    {
        TileGrid grid;
        BuildHistory history;
        PlacedItem desk;

        [SetUp]
        public void SetUp()
        {
            grid = new TileGrid(20, 20);
            history = grid.StartBuildHistory();
            desk = PlaceDesk(5, 6);
        }

        static FloorPlacement Tile(int x, int y) => new FloorPlacement(new Vector2Int(x, y), Vector2Int.one);

        PlacedItem PlaceDesk(int x, int y)
        {
            var pose = new FloorPlacement(new Vector2Int(x, y), new Vector2Int(2, 1));
            Assert.IsTrue(grid.TryPlace("Desk", 300m, pose, out var item, FurnitureKind.Desk));
            return item;
        }

        PlacedItem AttachComputer(int x = 5, int y = 6)
        {
            Assert.IsTrue(grid.TryPlace("Computer", 500m, Tile(x, y), out var pc, FurnitureKind.Computer));
            return pc;
        }

        PlacedItem AttachChair()
        {
            Assert.IsTrue(grid.TryPlace("Chair", 80m, Tile(5, 6), out var chair, FurnitureKind.Chair));
            return chair;
        }

        [TestCase(5)]
        [TestCase(6)]
        public void EitherHalfAcceptsOneComputerAndKeepsBothDeskTiles(int x)
        {
            Assert.IsFalse(grid.TryPlace("Computer", 500m, Tile(0, 0), out _, FurnitureKind.Computer));
            var computer = AttachComputer(x);
            Assert.AreSame(desk, computer.ConnectedDesk);
            Assert.AreSame(computer, desk.ConnectedComputer);
            Assert.AreSame(desk, grid.ItemAt(new Vector2Int(5, 6)));
            Assert.AreSame(desk, grid.ItemAt(new Vector2Int(6, 6)));
            Assert.IsFalse(grid.TryPlace("Computer", 500m, Tile(6, 6), out _, FurnitureKind.Computer));
            Assert.AreEqual(800m, grid.AssetCost);
            Assert.AreEqual(2, history.UndoCount);
            history.Undo();
            Assert.IsNull(desk.ConnectedComputer);
            Assert.AreEqual(300m, grid.AssetCost);
            history.Redo();
            Assert.AreSame(computer, desk.ConnectedComputer);
        }

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void MovingDeskCarriesBothAttachmentsAsOneEdit(int rotation)
        {
            var computer = AttachComputer();
            var chair = AttachChair();
            var target = new FloorPlacement(new Vector2Int(13, 12), desk.Placement.Size, rotation);
            Assert.IsTrue(grid.TryMove(desk, target));
            Assert.AreEqual(target.Area.min, computer.Placement.Area.min);
            Assert.AreEqual(rotation, computer.Placement.Rotation);
            Assert.AreSame(chair, grid.ItemAt(new DeskLayout(target).ChairRow.min));
            Assert.IsNull(grid.ItemAt(new Vector2Int(5, 6)));
            history.Undo();
            Assert.AreSame(desk, grid.ItemAt(new Vector2Int(5, 6)));
            Assert.AreEqual(0, computer.Placement.Rotation);
            history.Redo();
            Assert.AreSame(desk, grid.ItemAt(computer.Placement.Area.min));
            Assert.AreEqual(880m, grid.AssetCost);
        }

        [Test]
        public void TransferRejectsFloorDropsWithoutChangingHistory()
        {
            var other = PlaceDesk(12, 12);
            var computer = AttachComputer();
            var chair = AttachChair();
            Assert.IsTrue(grid.TryMove(computer, Tile(13, 12)));
            Assert.IsNull(desk.ConnectedComputer);
            Assert.AreSame(computer, other.ConnectedComputer);
            Assert.AreSame(chair, desk.ConnectedChair);
            int count = history.UndoCount;
            var plan = grid.Plan(computer.Kind, Tile(4, 4), computer);
            Assert.IsFalse(plan.Valid);
            Assert.IsNull(plan.TargetSurface);
            Assert.AreEqual(default(RectInt), plan.Area);
            Assert.IsFalse(grid.TryMove(computer, Tile(4, 4)));
            Assert.AreSame(computer, other.ConnectedComputer);
            Assert.IsNull(grid.ItemAt(new Vector2Int(4, 4)));
            Assert.AreEqual(count, history.UndoCount);
            history.Undo();
            Assert.AreSame(computer, desk.ConnectedComputer);
            Assert.IsNull(other.ConnectedComputer);
            history.Redo();
            Assert.AreSame(computer, other.ConnectedComputer);
            Assert.AreEqual(1180m, grid.AssetCost);
        }

        [Test]
        public void OccupiedDesksChairsAndOffGridDropsLeaveConnectionsIntact()
        {
            var computer = AttachComputer();
            AttachChair();
            var other = PlaceDesk(14, 12);
            var otherComputer = AttachComputer(14, 12);
            int count = history.UndoCount;
            Assert.IsFalse(grid.TryMove(computer, Tile(15, 12)));
            Assert.IsFalse(grid.TryMove(computer, Tile(5, 7)));
            Assert.IsFalse(grid.TryMove(computer, Tile(-1, 0)));
            Assert.IsTrue(grid.TryMove(computer, Tile(6, 6)));
            Assert.AreEqual(count, history.UndoCount);
            Assert.AreSame(computer, desk.ConnectedComputer);
            Assert.AreSame(otherComputer, other.ConnectedComputer);
        }

        [Test]
        public void DeletingOneAttachmentLeavesTheOtherAlone()
        {
            var chair = AttachChair();
            var computer = AttachComputer();
            Assert.IsTrue(grid.TryRemove(computer));
            Assert.IsNull(desk.ConnectedComputer);
            Assert.AreSame(chair, desk.ConnectedChair);
            Assert.AreEqual(380m, grid.AssetCost);
            history.Undo();
            Assert.IsTrue(grid.TryRemove(chair));
            Assert.AreSame(computer, desk.ConnectedComputer);
            Assert.AreSame(desk, grid.ItemAt(computer.Placement.Area.min));
            Assert.AreEqual(800m, grid.AssetCost);
        }

        [Test]
        public void RemovingDeskDeletesBothAttachmentsInOneUndoableAction()
        {
            var chair = AttachChair();
            var computer = AttachComputer();
            var area = desk.GroupArea;
            int count = history.UndoCount;
            Assert.IsTrue(grid.TryRemove(desk));
            Assert.AreEqual(count + 1, history.UndoCount);
            for (int i = 0; i < 2; i++)
            {
                Assert.IsTrue(grid.IsFree(area));
                Assert.IsNull(chair.AttachedTo);
                Assert.IsNull(computer.AttachedTo);
                Assert.IsFalse(grid.TryRemove(computer));
                Assert.IsFalse(grid.TryRemove(chair));
                Assert.AreEqual(0m, grid.AssetCost);
                Assert.IsTrue(history.Undo());
                Assert.AreSame(desk, grid.ItemAt(computer.Placement.Area.min));
                Assert.AreSame(computer, desk.ConnectedComputer);
                Assert.AreSame(chair, desk.ConnectedChair);
                Assert.AreSame(chair, grid.ItemAt(chair.Placement.Area.min));
                Assert.AreEqual(880m, grid.AssetCost);
                Assert.IsTrue(history.Redo());
            }
        }

        [Test]
        public void DeletingDeskWithComputerLeavesLooseChairAndOtherDeskAlone()
        {
            var pc = AttachComputer();
            Assert.IsTrue(grid.TryPlace("Chair", 80m, Tile(5, 7), out var loose, FurnitureKind.Chair));
            var other = PlaceDesk(12, 12);
            var second = AttachComputer(12, 12);
            Assert.IsTrue(grid.TryRemove(desk));
            Assert.IsNull(pc.AttachedTo);
            Assert.AreSame(loose, grid.ItemAt(new Vector2Int(5, 7)));
            Assert.AreSame(second, other.ConnectedComputer);
            Assert.AreEqual(880m, grid.AssetCost);
            history.Undo();
            Assert.AreSame(pc, desk.ConnectedComputer);
            Assert.IsNull(desk.ConnectedChair);
            Assert.AreEqual(1680m, grid.AssetCost);
        }

        [TestCase(FurnitureKind.Table)]
        [TestCase(FurnitureKind.Bookshelf)]
        public void SurfaceTypeMustMatchTheItemForPurchasesAndMoves(FurnitureKind kind)
        {
            var pc = AttachComputer();
            var target = Tile(12, 12);
            Assert.IsTrue(grid.TryPlace("Surface", 200m, target, out var host, kind));
            Assert.IsFalse(grid.TryPlace("Computer", 500m, target, out _, FurnitureKind.Computer));
            Assert.IsFalse(grid.TryMove(pc, target));
            Assert.AreSame(pc, desk.ConnectedComputer);
            Assert.IsFalse(grid.TryPlace("Plant", 10m, Tile(14, 14), out _, FurnitureKind.SurfaceItem));
            Assert.IsTrue(grid.TryPlace("Plant", 10m, target, out var plant, FurnitureKind.SurfaceItem));
            Assert.AreSame(host, plant.AttachedTo);
            Assert.AreSame(plant, host.MountedItem);
            Assert.AreSame(host, grid.ItemAt(target.Area.min));
            Assert.IsFalse(grid.TryMove(plant, Tile(14, 14)));
            Assert.IsTrue(grid.TryMove(host, Tile(14, 14)));
            Assert.AreEqual(host.Placement.Area.min, plant.Placement.Area.min);
            Assert.IsTrue(grid.TryRemove(host));
            Assert.IsNull(plant.AttachedTo);
            history.Undo();
            Assert.AreSame(host, plant.AttachedTo);
        }
    }
}
