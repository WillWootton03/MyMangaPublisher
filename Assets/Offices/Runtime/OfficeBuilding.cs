using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed class OfficeBuilding
    {
        public const int DemoFloors = 2;
        readonly TileGrid[] floors;
        public int Count => floors.Length;
        public TileGrid this[int index] => floors[index];
        public decimal AssetCost
        {
            get
            {
                decimal total = 0;
                foreach (var grid in floors) total += grid.AssetCost;
                return total;
            }
        }

        internal event Action<TileGrid, PlacedItem> Transferred;
        internal void NotifyTransfer(TileGrid from, PlacedItem item) => Transferred?.Invoke(from, item);

        public OfficeBuilding(int width, int depth, SurfaceSlots slots = null, int count = DemoFloors)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            floors = new TileGrid[count];
            slots ??= new SurfaceSlots();
            for (int i = 0; i < count; i++)
            {
                var grid = floors[i] = new TileGrid(width, depth, slots);
                grid.Join(this, i);
            }
        }

        public event Action<decimal> BuildCharge;
        decimal lastCost;
        public void StartBuildHistory()
        {
            lastCost = AssetCost;
            foreach (var grid in floors) grid.EnsureHistory();
        }

        public void EndBuildHistory()
        {
            foreach (var grid in floors) grid.EndHistory();
        }

        // A recorded edit includes its attachments and any shared floor transfer.
        // Charge each edit separately, even when purchases and sales cancel in asset value.
        internal decimal AccountForEdit()
        {
            var difference = AssetCost - lastCost;
            var charge = difference < 0 ? difference * .60m : difference;
            Post(charge);
            return charge;
        }

        internal void Post(decimal charge)
        {
            lastCost = AssetCost;
            if (charge != 0) BuildCharge?.Invoke(charge);
        }
    }

    public sealed partial class TileGrid
    {
        public int FloorIndex { get; private set; }
        OfficeBuilding building;
        TileGrid Above => building != null && FloorIndex + 1 < building.Count ? building[FloorIndex + 1] : null;
        readonly Dictionary<Vector2Int, PlacedItem> openings = new();
        public bool IsStairOpening(Vector2Int cell) => openings.ContainsKey(cell);

        internal void Join(OfficeBuilding owner, int index)
        {
            building = owner;
            FloorIndex = index;
            heights = owner[0].heights;
        }

        bool CanReceive(PlacedItem item) => Owns(item) || (building != null &&
            item?.Owner?.building == building && item.Kind != FurnitureKind.Stairs && !item.Owner.HasHood(item));

        // Move the actual purchase and its attachment graph in a single reversible edit.
        void Transfer(PlacedItem item, FloorPlacement target, PlacedItem host, int slot,
            WallFace face = default, MountLevel level = MountLevel.Full)
        {
            var from = item.Owner;
            void ChangeOwner(PlacedItem piece)
            {
                from.AssetCost -= piece.PurchasePrice;
                AssetCost += piece.PurchasePrice;
                piece.Owner = this;
            }
            if (item is WallItem wall)
            {
                from.IndexMount(wall, false);
                wall.SetPose(face, level);
                IndexMount(wall, true);
            }
            else
            {
                from.Fill(item.OccupiedArea, item, true);
                foreach (var chair in item.Seats)
                    if (chair != null) from.Fill(chair.OccupiedArea, chair, true);
                Disconnect(item);
                if (item is SurfaceItem accessory) accessory.RotationOffset = target.Rotation;
                Put(item, target, host, slot);
            }
            ChangeOwner(item);
            foreach (var chair in item.Seats) if (chair != null) ChangeOwner(chair);
            foreach (var child in item.Mounts) if (child != null) ChangeOwner(child);
            building.NotifyTransfer(from, item);
        }

        // A stair edits two grids. Its upper footprint has no extra purchase or selectable item.
        void RecordItem(PlacedItem item, Action undo, Action redo)
        {
            History?.Record(undo, redo, item.Kind == FurnitureKind.Stairs ? Above.History : null);
        }

        static Vector2Int Landing(FloorPlacement pose, string id, bool upper)
        {
            // B turns back to the entrance end, C exits to the right.
            var forward = pose.Forward;
            var right = new Vector2Int(forward.y, -forward.x);
            Vector2 center = pose.Area.center;
            var side = (Vector2)right * .5f;
            var end = (Vector2)forward * 2.5f;
            if (!upper) return Vector2Int.FloorToInt(center - end - side);
            if (id?.Contains("_B_") == true) return Vector2Int.FloorToInt(center - end + side);
            if (id?.Contains("_C_") == true) return Vector2Int.FloorToInt(center + side*3 + (Vector2)forward*1.5f);
            return Vector2Int.FloorToInt(center + end - side);
        }

        static Vector2Int LandingEdge(RectInt area, Vector2Int tile) => new Vector2Int(
            Mathf.Clamp(tile.x, area.xMin, area.xMax-1), Mathf.Clamp(tile.y, area.yMin, area.yMax-1));

        bool ClearLanding(FloorPlacement pose, string id, bool upper, PlacedItem moving)
        {
            var tile = Landing(pose, id, upper);
            var edge = LandingEdge(pose.Area, tile);
            return TryGetTile(tile, out _) && !UnderShelf(tile) &&
                (ItemAt(tile) == null || ItemAt(tile) == moving) &&
                (!openings.TryGetValue(tile, out var stair) || stair == moving) &&
                !HasWall(Vector2Int.Max(edge, tile), edge.x == tile.x);
        }

        bool CanBuildStair(FloorPlacement pose, string id, PlacedItem moving)
        {
            var next = Above;
            if (next == null || !Contains(pose.Area) || next.CrossesWall(pose.Area) ||
                !ClearLanding(pose, id, false, moving) || !next.ClearLanding(pose, id, true, moving)) return false;
            foreach (var cell in pose.Area.allPositionsWithin)
            {
                if (next.ItemAt(cell) != null || next.RugAt(cell) != null ||
                    next.openings.TryGetValue(cell, out var stair) && stair != moving ||
                    next.BlocksAccess(cell, moving) || next.LightAt(cell) != null) return false;
                // Match CanMount in the reverse build order, including a lone lower shelf.
                if (next.HasWallItems && (next.MountAt(new WallFace(cell, true, true)) != null ||
                    next.MountAt(new WallFace(cell, false, true)) != null ||
                    next.MountAt(new WallFace(cell + Vector2Int.up, true, false)) != null ||
                    next.MountAt(new WallFace(cell + Vector2Int.right, false, false)) != null)) return false;
            }
            return true;
        }

        void SetStair(PlacedItem item, bool remove)
        {
            var next = Above;
            UpdateAccess(Landing(item.Placement, item.AssetId, false), remove);
            next.UpdateAccess(Landing(item.Placement, item.AssetId, true), remove);
            foreach (var tile in item.Placement.Area.allPositionsWithin)
                if (remove) next.openings.Remove(tile);
                else next.openings.Add(tile, item);
        }

        bool StairAccess(PlacedItem item, Vector2Int tile)
        {
            if (item?.Kind != FurnitureKind.Stairs) return false;
            bool upper = item.Owner != this;
            return (!upper || item.Owner?.Above == this) && Landing(item.Placement, item.AssetId, upper) == tile;
        }

        bool CutsOpening(Vector2Int a, Vector2Int b) => openings.TryGetValue(a, out var stair) &&
            (stair.Placement.Area.Contains(b) || StairAccess(stair, b));
    }
}
