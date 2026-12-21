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
