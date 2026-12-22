using MyMangaPublisher.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class FirstYearOfficeTests
    {
        [Test]
        public void StarterRoomSeatsOneEmployeeAndDeskSurvivesAComputerSwap()
        {
            var grid=new TileGrid(20,20);
            var origin=new Vector2Int(8,8);
            var desk=new FloorPlacement(origin+new Vector2Int(2,3),new Vector2Int(2,1));
            Assert.True(grid.TryEditRoom(new RectInt(origin,new Vector2Int(6,6))));
            Assert.True(grid.TryEditDoor(new WallFace(origin+Vector2Int.right,true,true)));
            Assert.True(grid.TryPlace("Office desk",300,desk,out var d,FurnitureKind.Desk));
            Assert.True(grid.TryPlace("Chair",80,desk.SurfaceAnchor,out var chair,FurnitureKind.Chair));
            Assert.True(grid.TryPlace("Computer",500,desk.SurfaceAnchor,out var pc,FurnitureKind.Computer));
            Assert.AreEqual(1,grid.RoomAt(d.Placement.Area.min).DoorCount);
            Assert.AreSame(chair,d.ConnectedChair);
            Assert.AreSame(pc,d.ConnectedComputer);
            var id=d.Id;
            Assert.True(grid.TryRemove(pc));
            Assert.True(grid.TryPlace("Computer",500,desk.SurfaceAnchor,out pc,FurnitureKind.Computer));
            Assert.AreEqual(id,d.Id);
            Assert.AreSame(pc,d.ConnectedComputer);
        }

        [Test]
        public void OnlyPaidEdgesAndFixturesAffectTheBuildingLedger()
        {
            var building=new OfficeBuilding(12,12,count:1);
            var grid=building[0];
            var room=new RectInt(2,2,3,4);
            decimal paid=0;
            building.BuildCharge+=value=>paid+=value;
            building.StartBuildHistory();
            var undo=grid.StartBuildHistory();
            Assert.True(grid.TryDesignateRoom(room,BuildRoom.Office));
            Assert.Zero(paid);
            Assert.True(undo.Undo());
            Assert.True(undo.Redo());
            Assert.Zero(paid);
            Assert.True(grid.TryEditWalls(WallRun.Side(room,0)));
            Assert.AreEqual(60m,paid);
            Assert.True(grid.TryEditDoor(new WallFace(new Vector2Int(3,2),true,true)));
            Assert.AreEqual(160m,paid);
            Assert.True(grid.TryDesignateRoom(room,BuildRoom.Office,true));
            Assert.AreEqual(160m,paid);
            Assert.AreEqual(160m,building.AssetCost);
            Assert.True(undo.Undo());
            Assert.AreEqual(160m,paid);
            Assert.True(undo.Undo());
            Assert.AreEqual(60m,paid);
            Assert.True(undo.Undo());
            Assert.Zero(paid);
        }

        [Test]
        public void OldRoomPricesValidateOnceWithoutCreatingFreeSaleValue()
        {
            var grid=new TileGrid(12,12);
            Assert.True(grid.InstallStarterOffice(new RectInt(6,6,6,6)));
            var area=new RectInt(0,6,4,4);
            Assert.True(grid.TryDesignateRoom(area,BuildRoom.Research));
            var layout=grid.CaptureLayout(1);
            var legacy=layout.rooms[1];
            legacy.price=80000;
            layout.rooms[1]=legacy;
            layout.cost+=legacy.price;
            var copy=new TileGrid(12,12);
            copy.RestoreLayout(layout);
            Assert.Zero(copy.AssetCost);
            Assert.Zero(copy.CaptureLayout(1).rooms[1].price);
            Assert.True(copy.TryDesignateRoom(area,BuildRoom.Research,true));
            Assert.Zero(copy.AssetCost);
        }

        [Test]
        public void UnfinishedRoomsDoNotShareItemsOrCreateWalls()
        {
            var grid=new TileGrid(12,12);
            var history=grid.StartBuildHistory();
            var left=new RectInt(1,1,4,5);
            var right=new RectInt(5,1,4,5);
            int walls=grid.WallCount;
            Assert.False(grid.TryDesignateRoom(new RectInt(1,1,2,5),BuildRoom.Office));
            Assert.False(grid.TryDesignateRoom(left,BuildRoom.Library));
            Assert.True(grid.TryDesignateRoom(left,BuildRoom.Office));
            Assert.True(grid.TryDesignateRoom(right,BuildRoom.Research));
            Assert.AreEqual(walls,grid.WallCount);
            Assert.True(history.Undo());
            Assert.AreEqual(BuildRoom.All,grid.RoomTypeAt(right.min));
            Assert.True(history.Redo());
            Assert.True(grid.TryPlace("plant",40,new FloorPlacement(left.min,Vector2Int.one),out var plant,FurnitureKind.FloorPlant));
            var rooms=grid.InspectRooms(new[]{plant});
            Assert.AreEqual(1,rooms[left].Items);
            Assert.AreEqual(0,rooms[right].Items);
            Assert.False(rooms[left].Ready);
            Assert.AreEqual(0,rooms[left].SharedMood(1));
            Assert.True(grid.TryEditWalls(WallRun.Side(right,2)));
            Assert.True(grid.TryDesignateRoom(left,BuildRoom.Office,true));
            Assert.True(grid.HasWall(right.min,false));
        }

        [Test]
        public void ManualWallUndoRestoresFreeStarterWallAndAccessWithoutRefund()
        {
            var grid=new TileGrid(12,12);
            var area=new RectInt(6,6,6,6);
            Assert.True(grid.InstallStarterOffice(area));
            var history=grid.StartBuildHistory();
            Assert.True(grid.TryEditWalls(WallRun.Side(area,0),true));
            Assert.Zero(grid.AssetCost);
            Assert.AreEqual(BuildRoom.Office,grid.RoomTypeAt(area.min));
            Assert.AreEqual(1,grid.DoorCount);
            Assert.True(history.Undo());
            Assert.AreEqual(2,grid.DoorCount);
            Assert.Zero(grid.AssetCost);
            var saved=grid.CaptureLayout(1);
            var restored=new TileGrid(12,12);
            restored.RestoreLayout(saved);
            Assert.Zero(restored.AssetCost);
        }

        [TestCase(1,3,2,100f)]
        [TestCase(2,3,2,50f)]
        [TestCase(2,5,5,90f)]
        [TestCase(3,5,5,66.66667f)]
        [TestCase(5,5,5,40f)]
        public void RoomUsesLowestConnectedLevelAndIndependentPointCaps(int tier,int level,int cooler,float expected)
        {
            var grid=new TileGrid(12,12);
            Assert.True(grid.InstallStarterOffice(new RectInt(9,9,3,3)));
            var area=new RectInt(2,2,6,6);
            Assert.True(grid.TryDesignateRoom(area,BuildRoom.Research));
            for (int i=0;i<4;i++) Assert.True(grid.TryEditWalls(WallRun.Side(area,i)));
            Assert.True(grid.TryEditDoor(new WallFace(new Vector2Int(4,2),true,true)));
            grid.EquipmentLevel=id=>id=="chair" ? level : id=="cooler" ? cooler : 5;
            var desk=new FloorPlacement(new Vector2Int(4,5),new Vector2Int(2,1));
            Assert.True(grid.TryPlace("desk",300,desk,out var d,FurnitureKind.Desk));
            Assert.True(grid.TryPlace("chair",80,desk.SurfaceAnchor,out var c,FurnitureKind.Chair));
            Assert.True(grid.TryPlace("computer",500,desk.SurfaceAnchor,out var pc,FurnitureKind.Computer));
            Assert.True(grid.TryPlace("cooler",100,new FloorPlacement(new Vector2Int(2,6),Vector2Int.one),out var wc,FurnitureKind.WaterCooler));
            Assert.True(grid.TryPlace("bin",20,new FloorPlacement(new Vector2Int(6,6),Vector2Int.one),out var bin,FurnitureKind.Bin));
            RoomInspection Inspect()=>grid.InspectRooms(new[]{d,c,pc,wc,bin})[area];
            var room=Inspect();
            Assert.True(room.Ready,room.Summary);
            Assert.AreEqual(5,room.Items);
            Assert.AreEqual(5*level,room.WorkstationPoints);
            Assert.AreEqual(5*cooler,room.SupplementalPoints);
            Assert.AreEqual(expected,room.SharedMood(tier),.0001);
            Assert.True(grid.TryRemove(bin));
            room=grid.InspectRooms(new[]{d,c,pc,wc})[area];
            Assert.True(room.Ready);
            Assert.IsEmpty(room.Missing);
            Assert.False(room.MoodReady);
            Assert.Zero(room.SharedMood(tier));
            Assert.True(grid.TryRemove(pc));
            Assert.Zero(grid.InspectRooms(new[]{d,c,wc})[area].WorkstationPoints);
            Assert.True(grid.TryEditWalls(WallRun.Side(area,1),true));
            room = grid.InspectRooms(new[]{d,c,wc})[area];
            Assert.True(room.Accessible);
            CollectionAssert.AreEqual(new[]{"Computer"},room.Missing);
        }

        [TestCase(BuildRoom.Office)]
        [TestCase(BuildRoom.Research)]
        public void OpenAndPartialWorkZonesOnlyNeedAccessAndAConnectedStation(BuildRoom type)
        {
            var grid = new TileGrid(16,16);
            Assert.True(grid.InstallStarterOffice(new RectInt(10,10,6,6)));
            var area = new RectInt(3,3,5,5);
            Assert.True(grid.TryDesignateRoom(area, type));
            var furniture = new System.Collections.Generic.List<PlacedItem>();
            RoomInspection Inspect() => grid.InspectRooms(furniture)[area];
            Assert.True(Inspect().Accessible);
            CollectionAssert.AreEqual(new[]{"Desk","Computer","Chair"}, Inspect().Missing);
            var desk = new FloorPlacement(new Vector2Int(4,5),new Vector2Int(2,1));
            Assert.True(grid.TryPlace("desk",300,desk,out var d,FurnitureKind.Desk));
            furniture.Add(d);
            CollectionAssert.AreEqual(new[]{"Computer","Chair"}, Inspect().Missing);
            Assert.True(grid.TryPlace("pc",500,desk.SurfaceAnchor,out var pc,FurnitureKind.Computer));
            furniture.Add(pc);
            CollectionAssert.AreEqual(new[]{"Chair"}, Inspect().Missing);
            Assert.True(grid.TryPlace("chair",80,desk.SurfaceAnchor,out var chair,FurnitureKind.Chair));
            furniture.Add(chair);
            Assert.True(Inspect().Ready);
            Assert.False(Inspect().MoodReady);
            Assert.True(grid.TryBuildRectangle(new RectInt(1,1,8,8)));
            Assert.False(Inspect().Ready);
            CollectionAssert.AreEqual(new[]{"Accessibility"}, Inspect().Missing);
            Assert.True(grid.TryEditDoor(new WallFace(new Vector2Int(5,1),true,true)));
            Assert.True(Inspect().Ready);
            Assert.IsEmpty(Inspect().Missing);
        }

        [Test]
        public void OpenZoneBlockedByItemsCannotBorrowAccessFromTheHall()
        {
            var grid = new TileGrid(12,12);
            Assert.True(grid.InstallStarterOffice(new RectInt(6,6,6,6)));
            var area = new RectInt(0,0,3,3);
            Assert.True(grid.TryDesignateRoom(area,BuildRoom.Kitchen));
            RoomInspection Inspect() => grid.InspectRooms(System.Array.Empty<PlacedItem>())[area];
            Assert.True(Inspect().Accessible);
            PlacedItem last = null;
            for (int i=0;i<3;i++)
            {
                Assert.True(grid.TryPlace("box",0,new FloorPlacement(new Vector2Int(3,i),Vector2Int.one),out _));
                Assert.True(grid.TryPlace("box",0,new FloorPlacement(new Vector2Int(i,3),Vector2Int.one),out last));
            }
            Assert.False(Inspect().Accessible);
            Assert.True(grid.TryRemove(last));
            Assert.True(Inspect().Accessible);
        }

        [Test]
        public void NewGameAndCheckpointRestoreCalendarWithoutReplayingEvents()
        {
            var clock=new SimulationManager();
            int calls=0;
            clock.Weekly.WeekEnded+=week=>calls++;
            clock.RestorePosition(48,11,.4);
            Assert.AreEqual(0,calls);
            clock.FinishStep();
            Assert.AreEqual(1,calls);
            Assert.AreEqual(1981,clock.Year);
            clock.RestorePosition(1,0,0);
            Assert.AreEqual(1980,clock.Year);
            Assert.AreEqual(1,clock.AbsoluteWeek);
            Assert.AreEqual(0,clock.WorkStep);
            Assert.IsTrue(clock.Paused);
        }
    }
}
