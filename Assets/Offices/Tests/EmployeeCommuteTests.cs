using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class EmployeeCommuteTests
    {
        static TileGrid Office(int size, bool north, out PlacedItem chair, int turn = 0)
        {
            var grid = new TileGrid(size, size);
            var room = new RectInt(size - 6, size - 6, 6, 6);
            Assert.True(grid.InstallStarterOffice(room,
                new WallFace(new Vector2Int((size - 1) / 2, north ? size : 0), true, !north)));
            var desk = new FloorPlacement(room.min + new Vector2Int(2, 2), new Vector2Int(2, 1), turn);
            Assert.True(grid.TryPlace("Desk", 0, desk, out _, FurnitureKind.Desk));
            Assert.True(grid.TryPlace("Chair", 0, desk.SurfaceAnchor, out chair, FurnitureKind.Chair));
            Assert.True(grid.TryPlace("Computer", 0, desk.SurfaceAnchor, out _, FurnitureKind.Computer));
            return grid;
        }

        [TestCase(12, false, 0)]
        [TestCase(16, false, 90)]
        [TestCase(20, true, 180)]
        [TestCase(24, true, 270)]
        [TestCase(28, false, 0)]
        public void RoutesCrossDoorsAndStopAtAnAccessibleSideOfTheAssignedChair(int size, bool north, int turn)
        {
            var grid = Office(size, north, out var chair, turn);
            var map = new OfficeRoutes(grid);
            Assert.True(map.Approach(chair, out var approach, out var seat));
            Assert.True(chair.OccupiedArea.Contains(seat));
            var path = map.Steps(approach);
            Assert.AreEqual(north ? size - 1 : 0, path[0].y);
            Assert.AreEqual(approach, path.Last());
            Assert.AreEqual(path.Count, path.Distinct().Count());
            foreach (var step in path) Assert.True(grid.Walkable(step));
            path.Add(seat);
            for (int i = 1; i < path.Count; i++)
            {
                var a = path[i - 1];
                var b = path[i];
                Assert.AreEqual(1, (a - b).sqrMagnitude);
                Vector2Int edge = Vector2Int.Max(a, b);
                bool horizontal = a.y != b.y;
                if (grid.HasWall(edge, horizontal)) Assert.True(grid.HasDoor(edge, horizontal));
            }
            Assert.True(map.WaitingSpot(0, out var first));
            Assert.True(map.WaitingSpot(1, out var second));
            Assert.AreNotEqual(first, second);
            Assert.AreNotEqual(map.Entry, first);
        }

        [Test] public void InaccessibleChairCannotBeAssignedUntilTheAisleReopens()
        {
            var grid = Office(12, false, out var chair);
            var row = chair.OccupiedArea;
            PlacedItem block = null;
            while (new OfficeRoutes(grid).Approach(chair, out var from, out _))
                Assert.True(grid.TryPlace("Crate", 0, new FloorPlacement(from, Vector2Int.one), out block));
            Assert.NotNull(block);
            var routes = new OfficeRoutes(grid);
            Assert.That(grid.RoomAt(row.min).Tiles, Has.Some.Matches<Vector2Int>(tile => routes.CanReach(tile)));
            Assert.True(grid.TryRemove(block));
            Assert.True(new OfficeRoutes(grid).Approach(chair, out var reopened, out _));
            Assert.AreEqual(block.Placement.Area.min, reopened);
        }

        [Test] public void SharedLibraryDrivesWalkSeatedWorkAndDepartureWithoutMovingTheStoredChair()
        {
            var library = Resources.Load<EmployeeModelLibrary>("EmployeeModels");
            Assert.NotNull(library);
            Assert.AreEqual(60, library.outfits.Distinct().Count());
            Assert.True(library.outfits.All(mesh => mesh != null && mesh.bindposes.Length == 13));
            Assert.AreEqual("Walk", library.walk.name);
            Assert.NotNull(library.finish.mainTexture);
            Assert.True(library.finish.shader.isSupported);
            var grid = Office(12, false, out var chair);
            var map = new OfficeRoutes(grid);
            Assert.True(map.Approach(chair, out var from, out var seat));
            var path = map.Steps(from);
            path.Add(seat);
            var parent = new GameObject("Floor");
            var seatModel = new GameObject("Chair").transform;
            seatModel.SetParent(parent.transform);
            seatModel.position = new Vector3(9, 0, 9);
            seatModel.rotation = Quaternion.Euler(0, 180, 0);
            try
            {
                var start = seatModel.position;
                var route = new EmployeeRoute(1, Vector3.zero, map, path, seatModel);
                using var employee = new EmployeeActor(library, parent.transform, "seed", "Editor")
                    { Route = route, Speed = route.Length / 3 };
                employee.Sample(-.1f, 1, false, 0);
                Assert.False(employee.Model.activeSelf);
                employee.Sample(0, 1, false, 0);
                Assert.Less(employee.Model.transform.position.z, 0);
                var skin = employee.Model.GetComponentInChildren<SkinnedMeshRenderer>();
                var values = new MaterialPropertyBlock();
                float Alpha()
                {
                    skin.GetPropertyBlock(values);
                    return values.GetFloat("_Opacity");
                }
                Assert.AreEqual(0, Alpha());
                employee.Sample(.08f, 1, false, .08f);
                float fadingIn = Alpha();
                Assert.That(fadingIn, Is.GreaterThan(0).And.LessThan(1));
                employee.Sample(1, 1, false, 1);
                Assert.AreEqual(1, Alpha());
                var onWay = employee.Model.transform.position;
                Assert.True(employee.Walking);
                employee.Sample(3.5f, 1, false, 3.5f);
                Assert.False(employee.Walking);
                employee.Sample(6, 1, false, 6);
                Assert.AreEqual(route.End, employee.Model.transform.position);
                Assert.Less(employee.Model.transform.Find("Rig/Hips").localPosition.y, .7f);
                Assert.AreEqual(seatModel.forward, employee.Model.transform.forward);
                employee.Sample(3.5f, 1, true, 36.5f);
                employee.Sample(1, 1, true, 39);
                Assert.AreEqual(onWay, employee.Model.transform.position);
                employee.Sample(.08f, 1, true, 45.5f);
                Assert.AreEqual(fadingIn, Alpha(), .001f);
                employee.Hide();
                Assert.AreEqual(start, seatModel.position);
            }
            finally { Object.DestroyImmediate(parent); }
        }
    }
}
