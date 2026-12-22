using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public readonly struct PlacementPlan
    {
        public bool Valid { get; }
        public RectInt Area { get; }
        public PlacedItem TargetSurface { get; }
        public int Slot { get; }
        public PlacedItem TargetDesk => TargetSurface?.Kind == FurnitureKind.Desk ? TargetSurface : null;

        internal PlacementPlan(bool valid, RectInt area, PlacedItem targetSurface = null, int slot = -1)
        {
            Valid = valid;
            Area = area;
            TargetSurface = targetSurface;
            Slot = slot;
        }
    }

    public readonly struct DoorPlacement : IEquatable<DoorPlacement>
    {
        public WallFace Face { get; }
        // End is the increasing grid coordinate (+X or +Z), independent of the camera.
        public bool HandleAtEnd { get; }

        public string AssetId { get; }
        public bool IsArchway { get; }

        public decimal PurchasePrice { get; }

        public DoorPlacement(WallFace face, bool handleAtEnd, string assetId = null, bool isArchway = false,
            decimal purchasePrice = TileGrid.DoorPrice)
        {
            Face = face;
            HandleAtEnd = !isArchway && handleAtEnd;
            AssetId = assetId;
            IsArchway = isArchway;
            PurchasePrice = purchasePrice;
        }

        public bool Equals(DoorPlacement other) => Face.Equals(other.Face) && HandleAtEnd == other.HandleAtEnd &&
            AssetId == other.AssetId && IsArchway == other.IsArchway && PurchasePrice == other.PurchasePrice;
        public override bool Equals(object obj) => obj is DoorPlacement other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Face, HandleAtEnd, AssetId, IsArchway, PurchasePrice);
    }

    internal enum WallBlock { None, Boundary, Overlap, Crossing, Furniture }

    // One floor. Grid x,y correspond to world X,Z. Walls live on edges, outside occupancy.
    public sealed partial class TileGrid
    {
        readonly PlacedItem[,] occupied, rugs, lights;
        // Count shared standing space separately from solid furniture and walkable rugs.
        readonly byte[,] reservedAccess;
        FloorRoom[,] rooms;
        // Each shared edge is keyed once by its left or lower corner and direction.
        enum WallSource { Exterior, Individual, Room }
        readonly Dictionary<(Vector2Int origin, bool horizontal), WallSource> walls =
            new Dictionary<(Vector2Int, bool), WallSource>();
        internal IEnumerable<(Vector2Int origin, bool horizontal)> Walls => walls.Keys;
        // One purchase per physical edge. The face records which way the door faces.
        readonly Dictionary<(Vector2Int origin, bool horizontal), DoorPlacement> doors =
            new Dictionary<(Vector2Int, bool), DoorPlacement>();
        internal IEnumerable<DoorPlacement> Doors => doors.Values;
        public int DoorCount => doors.Count;
        // Windows always face into the building, regardless of the side clicked.
        readonly Dictionary<WallFace, string> windows = new();
        internal IEnumerable<WallFace> Windows => windows.Keys;
        public string WindowAssetAt(WallFace face) =>
            windows.TryGetValue(WindowFace(face.Origin, face.Horizontal), out var id) ? id : null;
        public int WindowCount => windows.Count;
        public const decimal WindowPrice = 150m;
        public const decimal DoorPrice = 100m;

        // Each newly drawn interior edge is a separate purchase within the stroke.
        public const decimal WallPrice = 20m;
        public int WallCount => walls.Count;
        public FloorPainting Flooring { get; }
        public WallPainting WallFinishes { get; }
        internal BuildHistory History { get; private set; }
        internal event Action<PlacedItem> ItemChanged;
        internal event Action WallsChanged;

        // Once per successful drop, outside the low-level mutations shared by
        // scene setup, undo/redo, attached children, and appearance changes.
        public event Action<PlacedItem> ItemPlaced;
        public event Action<BuildTool> StructurePlaced;

        // Scene setup is not a player action. Start tracking on the first menu open.
        internal void EnsureHistory() => History ??= new BuildHistory(building);

        internal void EndHistory()
        {
            History?.Clear();
            History = null;
        }

        public BuildHistory StartBuildHistory()
        {
            if (building == null) EnsureHistory();
            else if (History == null) building.StartBuildHistory();
            return History;
        }

        public decimal AssetCost { get; private set; }
        public int Width => occupied.GetLength(0);
        public int Depth => occupied.GetLength(1);

        internal SurfaceSlots Slots { get; }

        public TileGrid(int width, int depth, SurfaceSlots slots = null)
        {
            Slots = slots ?? new SurfaceSlots();
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (depth <= 0) throw new ArgumentOutOfRangeException(nameof(depth));
            occupied = new PlacedItem[width, depth];
            rugs = new PlacedItem[width, depth];
            lights = new PlacedItem[width, depth];
            reservedAccess = new byte[width, depth];
            Flooring = new FloorPainting(this);
            WallFinishes = new WallPainting(this);
            for (int x = 0; x < width; x++)
            {
                walls.Add((new Vector2Int(x, 0), true), WallSource.Exterior);
                walls.Add((new Vector2Int(x, depth), true), WallSource.Exterior);
            }
            for (int z = 0; z < depth; z++)
            {
                walls.Add((new Vector2Int(0, z), false), WallSource.Exterior);
                walls.Add((new Vector2Int(width, z), false), WallSource.Exterior);
            }
        }

        // Resolve each region on first use. Subsequent hovers are a single lookup.
        public FloorRoom RoomAt(Vector2Int tile)
        {
            if (tile.x < 0 || tile.y < 0 || tile.x >= Width || tile.y >= Depth) return null;
            rooms ??= new FloorRoom[Width, Depth];
            return rooms[tile.x, tile.y] ?? new FloorRoom(this, tile, rooms);
        }

        public bool HasWall(Vector2Int origin, bool horizontal) => walls.ContainsKey((origin, horizontal));

        public bool HasDoor(Vector2Int origin, bool horizontal) => doors.ContainsKey((origin, horizontal));

        internal static WallFace WindowFace(Vector2Int origin, bool horizontal) =>
            new WallFace(origin, horizontal, (horizontal ? origin.y : origin.x) == 0);

        public bool HasWindow(Vector2Int origin, bool horizontal) =>
            windows.ContainsKey(WindowFace(origin, horizontal));

        public bool CanPlaceWindow(WallFace face) =>
            walls.TryGetValue((face.Origin, face.Horizontal), out var source) && source == WallSource.Exterior &&
            !HasDoor(face.Origin, face.Horizontal) && !HasWindow(face.Origin, face.Horizontal) &&
            !HasWallItemEitherSide(face.Origin, face.Horizontal);

        public bool TryEditWindow(WallFace face, bool erase = false, string assetId = null)
        {
            var inside = WindowFace(face.Origin, face.Horizontal);
            if (erase ? !windows.ContainsKey(inside) : !CanPlaceWindow(inside)) return false;
            CommitWindow(erase ? inside : null, erase ? null : inside, assetId);
            if (!erase) StructurePlaced?.Invoke(BuildTool.Window);
            return true;
        }

        public bool TryMoveWindow(WallFace from, WallFace target)
        {
            var source = WindowFace(from.Origin, from.Horizontal);
            if (!windows.TryGetValue(source, out var assetId)) return false;
            var destination = WindowFace(target.Origin, target.Horizontal);
            if (source.Equals(destination)) return true;
            if (!CanPlaceWindow(destination)) return false;
            CommitWindow(source, destination, assetId);
            StructurePlaced?.Invoke(BuildTool.Window);
            return true;
        }

        // Perimeter walls are permanent. Room edits reassign the window to
        // the new room on the inside without transferring or repurchasing it.
        void CommitWindow(WallFace? before, WallFace? after, string assetId)
        {
            string oldId = before.HasValue ? windows[before.Value] : null;
            var trim = CaptureTrim(before, after);
            void Apply(WallFace? remove, WallFace? place, bool forward)
            {
                if (remove.HasValue) windows.Remove(remove.Value);
                if (place.HasValue) windows.Add(place.Value, forward ? assetId : oldId);
                trim?.Invoke(forward);
                if (!remove.HasValue) AssetCost += WindowPrice;
                if (!place.HasValue) AssetCost -= WindowPrice;
                var previous = remove.HasValue ? CachedRoomAt(remove.Value.AdjacentTile) : null;
                var next = place.HasValue ? CachedRoomAt(place.Value.AdjacentTile) : null;
                previous?.RefreshOpeningCounts(this);
                if (previous != next) next?.RefreshOpeningCounts(this);
                WallsChanged?.Invoke();
            }
            Apply(before, after, true);
            History?.Record(() => Apply(after, before, false), () => Apply(before, after, true));
        }

        // Reuse the existing opening, access tiles and purchase when switching artwork.
        public bool TryRestyleOpening(WallFace face, BuildCatalogue.Entry entry, int choice)
        {
            if (entry == null || !entry.IsOpening || choice < 0 || choice >= entry.ChoiceCount ||
                entry.ModelAt(choice) == null) return false;
            string id = entry.ModelAt(choice).name;
            if (entry.tool == BuildTool.Window)
            {
                var inside = WindowFace(face.Origin, face.Horizontal);
                if (!windows.TryGetValue(inside, out var old) || id == old) return false;
                CommitWindow(inside, inside, id);
            }
            else
            {
                if (IsEntrance(face) || DoorAt(face) is not DoorPlacement door || door.IsArchway != (entry.tool == BuildTool.Archway) ||
                    door.AssetId == id) return false;
                CommitDoor(door, new DoorPlacement(door.Face, door.HandleAtEnd, id, door.IsArchway, door.PurchasePrice));
            }
            return true;
        }

        public DoorPlacement? DoorAt(WallFace face) =>
            doors.TryGetValue((face.Origin, face.Horizontal), out var door) ? door : null;

        public bool CanPlaceDoor(WallFace face) =>
            walls.TryGetValue((face.Origin, face.Horizontal), out var source) && source != WallSource.Exterior &&
            !HasDoor(face.Origin, face.Horizontal) && !HasWindow(face.Origin, face.Horizontal) &&
            !HasWallItemEitherSide(face.Origin, face.Horizontal) && DoorAccessClear(face);

        static (Vector2Int first, Vector2Int second) DoorTiles(WallFace face) =>
            (face.Origin, face.Origin - (face.Horizontal ? Vector2Int.up : Vector2Int.right));

        // Several doors and fixtures may share the same walkable tile.
        internal bool DoorAccessClear(WallFace face)
        {
            var (first, second) = DoorTiles(face);
            return Walkable(first) && Walkable(second);
        }

        internal bool Walkable(Vector2Int tile, PlacedItem moving = null)
        {
            if (!TryGetTile(tile, out _) || UnderShelf(tile) || IsStairOpening(tile)) return false;
            var occupant = ItemAt(tile);
            return occupant == null || occupant == moving;
        }

        public bool TryEditDoor(WallFace face, bool erase = false, bool handleAtEnd = false,
            string assetId = null, bool isArchway = false)
        {
            if (IsEntrance(face)) return false;
            var current = DoorAt(face);
            if (erase ? !current.HasValue : !CanPlaceDoor(face)) return false;
            CommitDoor(current, erase ? null : new DoorPlacement(face, handleAtEnd, assetId, isArchway));
            if (!erase) StructurePlaced?.Invoke(isArchway ? BuildTool.Archway : BuildTool.Door);
            return true;
        }

        public bool TryMoveDoor(WallFace from, WallFace target, bool handleAtEnd)
        {
            if (IsEntrance(from)) return false;
            var original = DoorAt(from);
            if (!original.HasValue) return false;
            if (from.Origin == target.Origin && from.Horizontal == target.Horizontal)
            {
                // Moving within an edge changes only the hinge, even from the opposite room.
                if (!DoorAccessClear(target)) return false;
                if (original.Value.IsArchway || original.Value.HandleAtEnd == handleAtEnd) return true;
                target = original.Value.Face;
            }
            else if (!CanPlaceDoor(target)) return false;
            CommitDoor(original, new DoorPlacement(target, handleAtEnd, original.Value.AssetId, original.Value.IsArchway, original.Value.PurchasePrice));
            StructurePlaced?.Invoke(original.Value.IsArchway ? BuildTool.Archway : BuildTool.Door);
            return true;
        }

        void CommitDoor(DoorPlacement? before, DoorPlacement? after)
        {
            var trim = CaptureTrim(before?.Face, after?.Face);
            void Apply(DoorPlacement? remove, DoorPlacement? place, bool forward)
            {
                if (remove.HasValue) SetDoor(remove.Value, true);
                if (place.HasValue) SetDoor(place.Value, false);
                trim?.Invoke(forward);
                if (!before.HasValue || !after.HasValue || !before.Value.Face.Equals(after.Value.Face))
                {
                    if (remove.HasValue) RefreshNeighbors(remove.Value.Face);
                    if (place.HasValue) RefreshNeighbors(place.Value.Face);
                }
                WallsChanged?.Invoke();
            }
            Apply(before, after, true);
            History?.Record(() => Apply(after, before, false), () => Apply(before, after, true));
        }

        void RefreshNeighbors(WallFace face)
        {
            var (a, b) = DoorTiles(face);
            var first = CachedRoomAt(a);
            var second = CachedRoomAt(b);
            first?.RefreshOpeningCounts(this);
            if (first != second) second?.RefreshOpeningCounts(this);
        }

        FloorRoom CachedRoomAt(Vector2Int tile) =>
            rooms != null && tile.x >= 0 && tile.x < Width && tile.y >= 0 && tile.y < Depth
                ? rooms[tile.x, tile.y] : null;

        void SetDoor(DoorPlacement door, bool remove)
        {
            var key = (door.Face.Origin, door.Face.Horizontal);
            if (remove)
            {
                if (!doors.Remove(key)) return;
            }
            else doors.Add(key, door);
            var (first, second) = DoorTiles(door.Face);
            if (IsEntrance(door.Face)) UpdateAccess(door.Face.AdjacentTile, remove);
            else
            {
                UpdateAccess(first, remove);
                UpdateAccess(second, remove);
            }
            AssetCost += remove ? -door.PurchasePrice : door.PurchasePrice;
        }

        // A room can be built inside another, so the newest rectangle at a tile
        // is always the innermost one. Painting still uses the actual floor regions.
        readonly List<RectInt> builtRooms = new List<RectInt>();

        public RectInt BuiltRoomAt(Vector2Int tile)
        {
            for (int i = builtRooms.Count - 1; i >= 0; i--)
                if (InPlan(builtRooms[i], tile)) return builtRooms[i];
            return default;
        }

        // An enclosing room can cover both tiles alongside an edge without
        // owning that wall. Only another perimeter should keep it in place.
        bool SharedBoundary(RectInt removed, Vector2Int edge, Vector2Int across)
        {
            foreach (var room in builtRooms)
                if (!room.Equals(removed) && room.Contains(edge) != room.Contains(edge - across))
                    return true;
            return false;
        }

        bool SplitsItem(Vector2Int edge, Vector2Int across)
        {
            var other = edge - across;
            return CutsOpening(edge, other) || CutsOpening(other, edge) ||
                   RequiresAccess(ItemAt(edge), other) || RequiresAccess(ItemAt(other), edge) ||
                   RugAt(edge)?.GroupArea.Contains(other) == true || SplitsMount(edge, across) ||
                   ItemAt(edge)?.GroupArea.Contains(other) == true ||
                   ItemAt(other)?.GroupArea.Contains(edge) == true;
        }

        // Collect only changed portions of each side. A partial shared wall can split
        // a side into several strips. No wall, finish or cost changes during planning.
        internal int RoomChanges(RectInt area, bool erase, List<WallRun> edits, out WallBlock block)
        {
            edits.Clear();
            block = WallBlock.Boundary;
            if (!Contains(area)) return 0;
            if (erase)
            {
                if (!builtRooms.Contains(area)) return 0;
            }
            else
            {
                block = WallBlock.Overlap;
                foreach (var room in builtRooms)
                {
                    if (!area.Overlaps(room)) continue;
                    // RectInt excludes its maximum corner. Sharing a side is legal.
                    if (area.Equals(room) || !room.Contains(area.min) ||
                        !room.Contains(area.max - Vector2Int.one)) return 0;
                }
                block = WallBlock.Crossing;
                if (CrossesWall(area)) return 0;
            }

            return CollectPerimeter(area, erase, edits, out block);
        }

        // Plan walls independently of room types. An existing side, including
        // a door or a shared partition, never forms part of the new purchase.
        internal int RectangleChanges(RectInt area, List<WallRun> edits, out WallBlock block, bool erase = false)
        {
            edits.Clear();
            block = WallBlock.Boundary;
            if (!Contains(area)) return 0;
            if (erase)
            {
                // Record only real edges. Undo must preserve gaps and leave exterior walls intact.
                for (int i = 0; i < 4; i++)
                {
                    var side = WallRun.Side(area,i);
                    if (side.IsExterior(Width,Depth)) continue;
                    for (int j = 0; j < side.Length; j++)
                        if (HasWall(side.EdgeAt(j),side.Horizontal))
                            edits.Add(new WallRun(side.EdgeAt(j),side.EdgeAt(j+1)));
                }
                if (edits.Count > 0) block = WallBlock.None;
                return edits.Count;
            }
            int count = CollectPerimeter(area, false, edits, out block);
            // Corners may meet other rooms, but a new side may not cross
            // an existing partition between its two endpoints.
            foreach (var run in edits)
            {
                var across = run.Horizontal ? Vector2Int.up : Vector2Int.right;
                for (int i = 0; i <= run.Length; i++)
                {
                    var edge = run.EdgeAt(i);
                    int axis = run.Horizontal ? edge.x : edge.y;
                    if (axis == (run.Horizontal ? area.xMin : area.yMin) ||
                        axis == (run.Horizontal ? area.xMax : area.yMax)) continue;
                    if (HasWall(edge, !run.Horizontal) && HasWall(edge - across, !run.Horizontal))
                    {
                        block = WallBlock.Crossing;
                        return 0;
                    }
                }
            }
            return count;
        }

        internal bool TryBuildRectangle(RectInt area, bool erase = false)
        {
            var edits = new List<WallRun>(4);
            int count = RectangleChanges(area, edits, out _, erase);
            if (count == 0) return false;
            CommitWalls(edits, count, erase, null);
            if (!erase) StructurePlaced?.Invoke(BuildTool.Wall);
            return true;
        }

        int CollectPerimeter(RectInt area, bool erase, List<WallRun> edits, out WallBlock block)
        {
            int count = 0;
            for (int s = 0; s < 4; s++)
            {
                var side = WallRun.Side(area, s);
                if (side.IsExterior(Width, Depth)) continue;
                var across = side.Horizontal ? Vector2Int.up : Vector2Int.right;
                int first = -1;
                for (int i = 0; i <= side.Length; i++)
                {
                    var edge = side.EdgeAt(i);
                    bool change = false;
                    if (i < side.Length)
                    {
                        if (erase)
                        {
                            change = walls.TryGetValue((edge, side.Horizontal), out var existing) && existing == WallSource.Room &&
                                     !SharedBoundary(area, edge, across);
                        }
                        else if (!HasWall(edge, side.Horizontal))
                        {
                            if (SplitsItem(edge, across))
                            {
                                edits.Clear();
                                block = WallBlock.Furniture;
                                return 0;
                            }
                            change = true;
                        }
                    }
                    if (change)
                    {
                        if (first < 0) first = i;
                        count++;
                    }
                    else if (first >= 0)
                    {
                        edits.Add(new WallRun(side.EdgeAt(first), edge));
                        first = -1;
                    }
                }
            }
            block = count == 0 && !erase ? WallBlock.Boundary : WallBlock.None;
            return count;
        }

        // Legacy bundled construction remains available for enclosed layout fixtures.
        public bool TryEditRoom(RectInt area, bool erase = false, BuildRoom type = BuildRoom.Office)
        {
            var edits = new List<WallRun>(4);
            int count = RoomChanges(area, erase, edits, out var block);
            if (block != WallBlock.None) return false;
            CommitWalls(edits, count, erase, area, type);
            if (!erase) StructurePlaced?.Invoke(BuildTool.Room);
            return true;
        }

        // Preview and commit validate the same complete stroke before editing any edges.
        public int WallChanges(WallRun run, bool erase = false) => WallChanges(run, erase, out _);

        internal int WallChanges(WallRun run, bool erase, out WallBlock block)
        {
            block = WallBlock.Boundary;
            if (!run.Fits(Width, Depth) || run.IsExterior(Width, Depth)) return 0;
            int count = 0;
            var across = run.Horizontal ? Vector2Int.up : Vector2Int.right;
            for (int i = 0; i < run.Length; i++)
            {
                var edge = run.EdgeAt(i);
                bool exists = HasWall(edge, run.Horizontal);
                if (erase)
                {
                    if (exists) count++;
                    continue;
                }

                if (exists)
                {
                    block = WallBlock.Overlap;
                    return 0;
                }

                if (SplitsItem(edge, across))
                {
                    block = WallBlock.Furniture;
                    return 0;
                }
                count++;
            }

            if (!erase)
            {
                // Corners and T joints are legal. A four-way crossing is not, even
                // when the player tries to finish the crossing with a second stroke.
                var along = run.Horizontal ? Vector2Int.right : Vector2Int.up;
                for (int i = 0; i <= run.Length; i++)
                {
                    var corner = run.EdgeAt(i);
                    if (i == 0 && !HasWall(corner - along, run.Horizontal)) continue;
                    if (i == run.Length && !HasWall(corner, run.Horizontal)) continue;
                    if (HasWall(corner - across, !run.Horizontal) && HasWall(corner, !run.Horizontal))
                    {
                        block = WallBlock.Crossing;
                        return 0;
                    }
                }
            }

            block = WallBlock.None;
            return count;
        }

        public bool TryEditWalls(WallRun run, bool erase = false)
        {
            int count = WallChanges(run, erase);
            if (count == 0) return false;
            // Erasing a line can span gaps. Undo must restore only the original edges.
            var edits = new List<WallRun>();
            if (erase && count < run.Length)
            {
                for (int i = 0; i < run.Length; i++)
                    if (HasWall(run.EdgeAt(i), run.Horizontal))
                        edits.Add(new WallRun(run.EdgeAt(i), run.EdgeAt(i + 1)));
            }
            else edits.Add(run);
            CommitWalls(edits, count, erase, null);
            if (!erase) StructurePlaced?.Invoke(BuildTool.Wall);
            return true;
        }

        void CommitWalls(List<WallRun> edits, int count, bool erase, RectInt? room,
            BuildRoom type = BuildRoom.All, HashSet<Vector2Int> mask = null)
        {
            // A starter or legacy perimeter was bundled with its room. Selling those
            // segments separately must never create cash, even after undo or reload.
            HashSet<(Vector2Int,bool)> bundled = null;
            if (erase && !room.HasValue)
                foreach (var run in edits)
                    for (int i=0; i<run.Length; i++)
                    {
                        var edge = (run.EdgeAt(i),run.Horizontal);
                        if (walls[edge]!=WallSource.Room) continue;
                        (bundled ??= new()).Add(edge);
                        count--;
                    }
            decimal cost = room.HasValue ? 0m : count * WallPrice;
            if (room.HasValue && erase)
            {
                type = roomPlans[room.Value];
                roomMasks.TryGetValue(room.Value, out mask);
            }
            var decor = erase ? CaptureMounts(edits) : null;
            // Preserve the original nesting order even if an outer room was
            // removed first. Revalidating a new drag around a child would fail.
            int index = room.HasValue && erase ? builtRooms.IndexOf(room.Value) : builtRooms.Count;
            var source = room.HasValue ? WallSource.Room : WallSource.Individual;
            var paint = erase && History != null ? WallFinishes.Capture(edits) : null;
            // Shared walls are absent from edits, so their doors stay in place.
            List<DoorPlacement> openings = null;
            if (erase && doors.Count > 0)
            {
                foreach (var run in edits)
                for (int i = 0; i < run.Length; i++)
                    if (doors.TryGetValue((run.EdgeAt(i), run.Horizontal), out var door))
                        (openings ??= new List<DoorPlacement>()).Add(door);
            }

            void Apply(bool remove)
            {
                if (room.HasValue)
                {
                    if (remove)
                    {
                        builtRooms.RemoveAt(index);
                        roomPlans.Remove(room.Value);
                        roomMasks.Remove(room.Value);
                    }
                    else
                    {
                        builtRooms.Insert(index, room.Value);
                        roomPlans.Add(room.Value, type);
                        if (mask != null) roomMasks.Add(room.Value, mask);
                    }
                }
                foreach (var run in edits) ApplyRun(run, remove, source);
                if (!remove && bundled!=null)
                    foreach (var edge in bundled) walls[edge]=WallSource.Room;
                if (openings != null)
                    foreach (var door in openings) SetDoor(door, remove);
                if (!remove && paint != null)
                    foreach (var (face, finish) in paint) WallFinishes.Set(face, finish);
                if (decor != null)
                    foreach (var applyMount in decor) applyMount(remove);
                FinishWallEdit(remove ? -cost : cost);
            }

            Apply(erase);
            History?.Record(() => Apply(!erase), () => Apply(erase));
        }

        void ApplyRun(WallRun run, bool erase, WallSource source)
        {
            for (int i = 0; i < run.Length; i++)
            {
                var edge = (origin: run.EdgeAt(i), run.Horizontal);
                if (erase)
                {
                    walls.Remove(edge);
                    WallFinishes.Remove(edge.origin, run.Horizontal);
                }
                else walls.Add(edge, source);
            }
        }

        void FinishWallEdit(decimal priceDelta)
        {
            rooms = null;
            Flooring.Cancel();
            WallFinishes.Cancel();
            AssetCost += priceDelta;
            WallsChanged?.Invoke();
        }

        // The near edges are inclusive. The far edges are outside the floor.
        public bool TryGetTile(Vector2 point, out Vector2Int tile)
        {
            if (point.x >= 0 && point.x < Width && point.y >= 0 && point.y < Depth)
            {
                tile = Vector2Int.FloorToInt(point);
                return true;
            }
            tile = default;
            return false;
        }

        bool Contains(RectInt area) =>
            area.width > 0 && area.height > 0 && area.x >= 0 && area.y >= 0 &&
            area.x <= Width - area.width && area.y <= Depth - area.height;

        public PlacedItem ItemAt(Vector2Int tile) =>
            tile.x >= 0 && tile.y >= 0 && tile.x < Width && tile.y < Depth
                ? occupied[tile.x, tile.y] : null;

        int lightCount;

        // Imported models register their actual heights. Grid-only callers can still
        // reject full-height fixtures when there is no mesh measurement available.
        bool FitsUnderLight(string lightId, float top, FurnitureKind kind)
        {
            if (kind.NeedsUpperClearance()) return false;
            float drop = HeightOf(lightId);
            if (float.IsInfinity(top) || float.IsInfinity(drop)) return true;
            return top + drop < WallView.Height;
        }

        public PlacedItem LightAt(Vector2Int tile) =>
            tile.x >= 0 && tile.y >= 0 && tile.x < Width && tile.y < Depth ? lights[tile.x, tile.y] : null;

        public PlacedItem RugAt(Vector2Int tile) =>
            tile.x >= 0 && tile.y >= 0 && tile.x < Width && tile.y < Depth ? rugs[tile.x, tile.y] : null;

        // Walls on the outside of a footprint leave its tiles available.
        bool CrossesWall(RectInt area)
        {
            foreach (var cell in area.allPositionsWithin)
                if ((cell.x > area.x && HasWall(cell, false)) ||
                    (cell.y > area.y && HasWall(cell, true))) return true;
            return false;
        }

        bool RequiresAccess(PlacedItem item, Vector2Int tile) =>
            StairAccess(item, tile) || item != null && !item.IsMounted && item.Kind.NeedsFrontAccess() && item.Placement.InteractionTile == tile;

        // Only committed edits (including history replay) change the counts.
        void UpdateAccess(Vector2Int tile, bool remove)
        {
            ref byte count = ref reservedAccess[tile.x, tile.y];
            count = checked((byte)(count + (remove ? -1 : 1)));
        }

        bool BlocksAccess(Vector2Int tile, PlacedItem moving)
        {
            int count = reservedAccess[tile.x, tile.y];
            if (count == 0) return false;
            // A moving fixture may reuse its own standing tile only if nobody else needs it.
            return count > 1 || !(StairAccess(moving, tile) || Owns(moving) && RequiresAccess(moving, tile));
        }

        bool FrontAccessible(FloorPlacement pose, PlacedItem moving)
        {
            var access = pose.InteractionTile;
            return Walkable(access, moving) && !HasWall(Vector2Int.Max(access, pose.Area.min), pose.Forward.y != 0);
        }

        // A desk or table moving with its seats can reuse their current cells.
        public bool IsFree(RectInt area, PlacedItem moving = null, string assetId = null) =>
            CanOccupy(area, moving, assetId ?? moving?.AssetId, moving);

        bool CanOccupy(RectInt area, PlacedItem moving, string assetId, PlacedItem contents)
        {
            if (!Contains(area) || CrossesWall(area)) return false;
            foreach (var cell in area.allPositionsWithin)
            {
                if (IsStairOpening(cell) || BlocksAccess(cell, moving)) return false;
                if (lightCount > 0 && LightAt(cell) is PlacedItem light &&
                    !FitsUnderLight(light.AssetId, FloorTop(assetId, contents), contents?.Kind ?? FurnitureKind.Other))
                    return false;
                if (lowerShelves.TryGetValue(cell, out var board) &&
                    !FitsBelow(board.AssetId, FloorTop(assetId, contents))) return false;
                var occupant = occupied[cell.x, cell.y];
                if (occupant != null && occupant != moving &&
                    !(moving != null && occupant is ChairItem && occupant.AttachedTo == moving)) return false;
            }
            return true;
        }

        bool RugFits(RectInt bounds, PlacedItem moving)
        {
            if (!Contains(bounds) || CrossesWall(bounds)) return false;
            foreach (var cell in bounds.allPositionsWithin)
            {
                if (IsStairOpening(cell)) return false;
                var rug = RugAt(cell);
                if (rug != null && rug != moving) return false;
            }
            return true;
        }

        // Both the hover preview and the final drop use this read-only check.
        public PlacementPlan Plan(FurnitureKind kind, FloorPlacement target, PlacedItem moving = null,
            WallItem shelf = null, SurfaceType? surfaces = null, string assetId = null, int slot = -1)
        {
            assetId ??= moving?.AssetId;
            if (!FitsRoom(target.Area.min, assetId)) return new PlacementPlan(false, target.Area);
            if (moving != null && (!CanReceive(moving) || moving.Kind != kind || moving.Placement.Size != target.Size))
                return new PlacementPlan(false, target.Area);

            var allowed = kind == FurnitureKind.SurfaceItem
                ? moving?.AllowedSurfaces ?? surfaces ?? kind.AllowedSurfaces()
                : kind.AllowedSurfaces();
            if (kind == FurnitureKind.WallItem || (kind == FurnitureKind.SurfaceItem && allowed == SurfaceType.None))
                return new PlacementPlan(false, default);
            if (shelf != null && (!Owns(shelf) || !shelf.IsShelf || !shelf.Placement.Area.Contains(target.Area.min) ||
                (allowed & SurfaceType.WallShelf) == 0))
                return new PlacementPlan(false, default);
            if (kind == FurnitureKind.CeilingLight)
            {
                var light = LightAt(target.Area.min);
                var below = ItemAt(target.Area.min);
                bool clear = !IsStairOpening(target.Area.min) &&
                    (below == null || FitsUnderLight(assetId, FloorTop(below.AssetId, below), below.Kind));
                return new PlacementPlan(target.Size == Vector2Int.one && Contains(target.Area) && clear &&
                    (light == null || light == moving), target.Area);
            }
            if (kind == FurnitureKind.Rug)
                return new PlacementPlan(RugFits(target.Area, moving), target.Area);
            if (kind == FurnitureKind.Oven && (target.Size != Vector2Int.one ||
                (Owns(moving) && HasHood(moving) && moving.Placement.Area.min != target.Area.min)))
                return new PlacementPlan(false, target.Area);
            if (kind == FurnitureKind.Toilet && (target.Size != Vector2Int.one || RollConflictsWith(target)))
                return new PlacementPlan(false, target.Area);

            if (kind == FurnitureKind.Toilet && ItemAt(target.Area.min) is { Kind: FurnitureKind.ToiletStall } stall)
            {
                // The enclosure already owns the four floor tiles. Only its single internal slot changes.
                bool available = stall.PrimaryMount == null || stall.PrimaryMount == moving;
                return new PlacementPlan(available, stall.OccupiedArea, stall, 0);
            }

            // TVs can also stand on the floor. Only a stand accepts a mounted screen.
            bool screen = kind == FurnitureKind.Television && ItemAt(target.Area.min)?.Surface == SurfaceType.TVStand;
            if (allowed != SurfaceType.None || screen)
            {
                var host = shelf ?? ItemAt(target.Area.min);
                if (!screen && (target.Size != Vector2Int.one || host == null || (host.Surface & allowed) == 0))
                    return new PlacementPlan(false, default);

                bool accessory = kind == FurnitureKind.SurfaceItem;
                if (!accessory) slot = 0;
                else if (slot == -1) slot = host.SlotAt(target.Area.min);
                if (slot < (accessory ? host.FirstAccessory : 0) || slot >= host.Mounts.Length)
                    return new PlacementPlan(false, default);
                var occupant = host.Mounts[slot];
                bool free = occupant == null || occupant == moving;
                if (free && host.Surface == SurfaceType.Counter && CoveredCounter(host.Placement.Area))
                    free = false;
                if (free && shelf == null && (lowerShelves.Count > 0 || lightCount > 0))
                    free = ClearsOverhead(host.Placement.Area, HeightOf(host.AssetId) + host.Offset(slot).y +
                        HeightOf(assetId, host.Surface, target.Rotation));
                return new PlacementPlan(free, host.Placement.Area, host, slot);
            }

            if (kind is FurnitureKind.Chair or FurnitureKind.DiningChair)
            {
                if (target.Size != Vector2Int.one) return new PlacementPlan(false, target.Area);
                var host = ItemAt(target.Area.min);
                bool dining = kind == FurnitureKind.DiningChair;
                if (host?.Kind == (dining ? FurnitureKind.DiningTable : FurnitureKind.Desk))
                {
                    if (!dining) slot = 0;
                    else if (slot == -1) slot = SeatLayout.NearestSide(host.Placement, target.Area.center);
                    if (slot < 0 || slot >= host.Seats.Length) return new PlacementPlan(false, target.Area);
                    var seat = new SeatLayout(host.Placement, slot);
                    bool fits = (host.Seats[slot] == null || host.Seats[slot] == moving) &&
                        IsFree(seat.ChairRow, moving, assetId) && !CrossesWall(seat.Footprint);
                    return new PlacementPlan(fits, dining ? seat.ChairRow : seat.Footprint, host, slot);
                }
            }
            if (kind.NeedsUpperClearance())
            {
                var size = kind switch
                {
                    FurnitureKind.ToiletStall or FurnitureKind.Elevator => new Vector2Int(2, 2),
                    FurnitureKind.Stairs => new Vector2Int(2, 4),
                    _ => Vector2Int.one
                };
                if (target.Size != size || !UpperSpaceFree(target.Area) ||
                    kind == FurnitureKind.Stairs && !CanBuildStair(target, assetId, moving))
                    return new PlacementPlan(false, target.Area);
            }
            if (kind == FurnitureKind.Counter && (target.Size.y != 1 || target.Size.x is < 1 or > 2 ||
                (moving?.MountedItem != null && CoveredCounter(target.Area))))
                return new PlacementPlan(false, target.Area);
            if (kind == FurnitureKind.DiningTable && target.Size != new Vector2Int(2, 2))
                return new PlacementPlan(false, target.Area);
            if (kind == FurnitureKind.Desk && target.Size != new Vector2Int(2, 1))
                return new PlacementPlan(false, target.Area);

            if (kind.NeedsFrontAccess() && (target.Size != Vector2Int.one || !FrontAccessible(target, moving)))
                return new PlacementPlan(false, target.Area);

            if (moving != null && moving.Seats.Length > 0)
            {
                // Check each occupied side independently. Empty sides and corner tiles stay free.
                bool fits = IsFree(target.Area, moving, assetId);
                var highlight = target.Area;
                for (int side = 0; side < moving.Seats.Length; side++)
                {
                    var chair = moving.Seats[side];
                    if (chair == null) continue;
                    var seat = new SeatLayout(target, side);
                    if (kind == FurnitureKind.Desk) highlight = seat.Footprint;
                    fits = fits && CanOccupy(seat.ChairRow, moving, chair.AssetId, chair) && !CrossesWall(seat.Footprint);
                }
                return new PlacementPlan(fits, highlight);
            }
            return new PlacementPlan(IsFree(target.Area, moving, assetId), target.Area);
        }

        public bool TryPlace(string assetId, decimal price, FloorPlacement placement, out PlacedItem item,
            FurnitureKind kind = FurnitureKind.Other, WallItem shelf = null, SurfaceType? surfaces = null, int slot = -1)
        {
            if (kind == FurnitureKind.SurfaceItem && surfaces == SurfaceType.None) { item = null; return false; }
            item = MakeItem(assetId, price, placement, kind, surfaces);
            if (TryPlace(item, shelf, slot)) return true;
            item = null;
            return false;
        }

        static PlacedItem MakeItem(string assetId, decimal price, FloorPlacement placement,
            FurnitureKind kind, SurfaceType? surfaces) => kind switch
            {
                FurnitureKind.SurfaceItem => new SurfaceItem(assetId, price, placement, surfaces ?? kind.AllowedSurfaces()),
                FurnitureKind.Desk => new DeskItem(assetId, price, placement),
                FurnitureKind.Chair or FurnitureKind.DiningChair => new ChairItem(assetId, price, placement, kind),
                FurnitureKind.Computer => new ComputerItem(assetId, price, placement),
                _ => new PlacedItem(assetId, price, placement, kind)
            };

        // Custom items can be placed directly without registering a new furniture kind.
        public bool TryPlace(PlacedItem item, WallItem shelf = null, int slot = -1)
        {
            if (item == null || item.Owner != null) return false;
            var plan = Plan(item.Kind, item.Placement, shelf: shelf, surfaces: item.AllowedSurfaces, assetId: item.AssetId, slot: slot);
            if (!plan.Valid) return false;
            var pose = item.Placement;
            var host = plan.TargetSurface;
            Place(item, pose, host, plan.Slot);
            RecordItem(item, () => Remove(item), () => Place(item, pose, host, plan.Slot));
            ItemPlaced?.Invoke(item);
            return true;
        }

        void Place(PlacedItem item, FloorPlacement pose, PlacedItem host, int slot = -1)
        {
            if (item is WallItem mount) IndexMount(mount, true);
            item.Owner = this;
            item.PrepareSlots();
            Put(item, pose, host, slot);
            AssetCost += item.PurchasePrice;
            ItemChanged?.Invoke(item);
        }

        public bool TryMove(PlacedItem item, FloorPlacement target, WallItem shelf = null, int slot = -1)
        {
            if (item == null) return false;
            var plan = Plan(item.Kind, target, item, shelf, slot: slot);
            if (!plan.Valid) return false;

            var previous = item.Placement;
            var oldHost = item.AttachedTo;
            int oldSlot = item.AttachmentSlot;
            var nextHost = plan.TargetSurface;
            // Surface drags and their undo records use angles relative to the host.
            if (item is SurfaceItem accessory)
                previous = new FloorPlacement(previous.Area.min, Vector2Int.one, accessory.RotationOffset);
            if (!Owns(item))
            {
                var from = item.Owner;
                Transfer(item, target, nextHost, plan.Slot);
                History?.Record(() => from.Transfer(item, previous, oldHost, oldSlot),
                    () => Transfer(item, target, nextHost, plan.Slot), from.History);
                ItemPlaced?.Invoke(item);
                return true;
            }
            if (oldHost == nextHost)
            {
                if (oldHost == null && previous.Area.Equals(target.Area) && previous.Rotation == target.Rotation) return true;
                bool sameSlot = oldSlot == plan.Slot;
                if (oldHost != null && sameSlot && (item is not SurfaceItem || previous.Rotation == target.Rotation)) return true;
            }

            Move(item, target, nextHost, plan.Slot);
            RecordItem(item, () => Move(item, previous, oldHost, oldSlot), () => Move(item, target, nextHost, plan.Slot));
            ItemPlaced?.Invoke(item);
            return true;
        }

        void Move(PlacedItem item, FloorPlacement target, PlacedItem host, int slot)
        {
            // Moving a desk carries its attachments. Moving an attachment
            // releases just its own link.
            Fill(item.OccupiedArea, item, remove: true);
            foreach (var chair in item.Seats)
                if (chair != null) Fill(chair.OccupiedArea, chair, remove: true);
            Disconnect(item);
            if (item is SurfaceItem accessory) accessory.RotationOffset = target.Rotation;
            Put(item, target, host, slot);
            ItemChanged?.Invoke(item);
        }

        void Put(PlacedItem item, FloorPlacement pose, PlacedItem host, int slot)
        {
            if (host != null)
            {
                item.AttachedTo = host;
                item.AttachmentSlot = slot;
                if (item is ChairItem)
                {
                    host.Seats[slot] = item;
                    pose = new SeatLayout(host.Placement, slot).ChairPose;
                }
                else
                {
                    host.Mounts[slot] = item;
                    host.UpdateMounts();
                    return;
                }
            }
            item.Placement = pose;
            Fill(item.OccupiedArea, item);
            item.UpdateMounts();
            for (int side = 0; side < item.Seats.Length; side++)
            {
                var chair = item.Seats[side];
                if (chair == null) continue;
                var layout = new SeatLayout(pose, side);
                chair.Placement = layout.ChairPose;
                Fill(layout.ChairRow, chair);
            }
        }

        void Disconnect(PlacedItem attachment)
        {
            var host = attachment.AttachedTo;
            if (host == null) return;
            var slots = attachment is ChairItem ? host.Seats : host.Mounts;
            slots[attachment.AttachmentSlot] = null;
            attachment.AttachmentSlot = -1;
            attachment.AttachedTo = null;
            if (attachment.Kind == FurnitureKind.Computer && host.ConnectedChair != null)
                ItemChanged?.Invoke(host.ConnectedChair);
        }

        // Swap the artwork on the existing purchase. Only resize when the new model needs it.
        public bool TryChangeAppearance(PlacedItem item, BuildCatalogue.Entry entry, int choice)
        {
            if (!Owns(item) || entry == null || !entry.HasVariants || choice < 0 || choice >= entry.ChoiceCount)
                return false;
            var source = entry.ModelAt(choice);
            if (source == null || source.name == item.AssetId ||
                !Array.Exists(entry.variants, row => row.model != null && row.model.name == item.AssetId))
                return false;

            var size = entry.SizeAt(choice);
            if (item is WallItem wall)
            {
                if (!CanMount(wall.Face, size.x, wall, assetId: source.name)) return false;
            }
            // Floor styles, including rugs, must fit the original footprint.
            else if (size != item.Placement.Size) return false;
            else if (item.Kind is FurnitureKind.CeilingLight or FurnitureKind.Stairs)
            {
                if (!Plan(item.Kind, item.Placement, item, assetId: source.name).Valid) return false;
            }
            else if ((lowerShelves.Count > 0 || lightCount > 0) && item.Kind != FurnitureKind.Rug && item.AttachedTo is not WallItem)
            {
                if (item is SurfaceItem prop && item.AttachedTo is PlacedItem host)
                {
                    if (!ClearsOverhead(host.Placement.Area, HeightOf(host.AssetId) + host.Offset(prop.MountSlot).y +
                        HeightOf(source.name, host.Surface, prop.RotationOffset))) return false;
                }
                else if (!ClearsOverhead(item.OccupiedArea, FloorTop(source.name, item))) return false;
            }

            void Apply(string id, int width)
            {
                if (item.Kind == FurnitureKind.Stairs) SetStair(item, true);
                item.AssetId = id;
                if (item.Kind == FurnitureKind.Stairs) SetStair(item, false);
                if (item is WallItem mount && mount.Width != width)
                    Relocate(mount, mount.Face, mount.Level, width);
                else ItemChanged?.Invoke(item);
            }

            string previous = item.AssetId, next = source.name;
            int oldWidth = item.Placement.Size.x;
            Apply(next, size.x);
            RecordItem(item, () => Apply(previous, oldWidth), () => Apply(next, size.x));
            return true;
        }

        public bool TryRemove(PlacedItem item)
        {
            if (!Owns(item) || HasHood(item)) return false;
            var removeItem = CaptureRemoval(item);
            removeItem(true);
            RecordItem(item, () => removeItem(false), () => removeItem(true));
            return true;
        }

        // A desk, wall shelf or a wall removal all restore the host first.
        // Each child retains its original ID, price and surface slot.
        Action<bool> CaptureRemoval(PlacedItem item)
        {
            var pose = item.Placement;
            var host = item.AttachedTo;
            var chairs = item.HasChairs ? (PlacedItem[])item.Seats.Clone() : null;
            int slot = item.AttachmentSlot;
            var contents = item.MountedItem == null ? null : (PlacedItem[])item.Mounts.Clone();
            return remove =>
            {
                if (remove) { Remove(item); return; }
                Place(item, pose, host, slot);
                if (chairs != null)
                    for (int i = 0; i < chairs.Length; i++)
                        if (chairs[i] != null) Place(chairs[i], chairs[i].Placement, item, i);
                if (contents == null) return;
                for (int i = 0; i < contents.Length; i++)
                    if (contents[i] != null) Place(contents[i], contents[i].Placement, item, i);
            };
        }

        void Remove(PlacedItem item)
        {
            // Remove only actual attachments. Nearby loose chairs are independent.
            foreach (var chair in item.Seats)
                if (chair != null) Remove(chair);
            foreach (var child in item.Mounts)
                if (child != null) Remove(child);
            if (item is WallItem mount) IndexMount(mount, false);
            Fill(item.OccupiedArea, item, remove: true);
            Disconnect(item);
            item.Owner = null;
            AssetCost -= item.PurchasePrice;
            ItemChanged?.Invoke(item);
        }

        bool Owns(PlacedItem item) => item != null && item.Owner == this;

        void Fill(RectInt area, PlacedItem item, bool remove = false)
        {
            if (item.Kind == FurnitureKind.Stairs) SetStair(item, remove);
            // Stall toilets use the enclosure's interior and never reserve an outside tile.
            if (item.Kind.NeedsFrontAccess() && !item.IsMounted)
                UpdateAccess(item.Placement.InteractionTile, remove);
            var layer = item.Kind switch
            {
                FurnitureKind.Rug => rugs,
                FurnitureKind.CeilingLight => lights,
                _ => occupied
            };
            if (item.Kind == FurnitureKind.CeilingLight) lightCount += remove ? -1 : 1;
            foreach (var cell in area.allPositionsWithin)
                layer[cell.x, cell.y] = remove ? null : item;
        }
    }
}
