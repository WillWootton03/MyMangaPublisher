using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class TileGrid
    {
        // Store the purchases, not the occupied cells, scene objects or undo commands.
        // Submit hosts before attachments so that even a moved workstation retains its ID.
        [Serializable] internal sealed class Layout
        {
            public int tier, size;
            public Vector2Int entrance;
            public long cost;
            public List<RoomData> rooms = new();
            public List<EdgeData> edges = new();
            public List<ItemData> items = new();
            public int[] flooring;
        }

        [Serializable] internal struct RoomData
        {
            public RectInt area;
            public BuildRoom type;
            public Vector2Int[] tiles;
            public long price;
        }

        [Serializable] internal struct EdgeData
        {
            public Vector2Int origin;
            public bool horizontal, partition, door, window, positive, handle, arch;
            public string asset;
            public long price;
            public int front, back;
        }

        [Serializable] internal struct ItemData
        {
            public string id, asset, host;
            public long price;
            public FurnitureKind kind;
            public Vector2Int origin, size;
            public int rotation, slot, offset;
            public SurfaceType surfaces;
            public WallFixture fixture;
            public MountLevel level;
            public bool horizontal, positive;
        }

        static int Pack(FloorFinish finish) => finish.Pattern | (finish.Color << 8);
        static FloorFinish Unpack(int packed) => new((byte)packed, (byte)(packed >> 8));
        static long Cents(decimal amount) => decimal.ToInt64(amount * 100);

        internal Layout CaptureLayout(int tier)
        {
            var data = new Layout { tier = tier, size = Width, entrance = Entrance.Value,
                cost = Cents(AssetCost), flooring = new int[Width * Depth] };
            foreach (var area in builtRooms)
            {
                Vector2Int[] tiles = null;
                if (roomMasks.TryGetValue(area, out var mask))
                {
                    tiles = new Vector2Int[mask.Count];
                    mask.CopyTo(tiles);
                }
                data.rooms.Add(new RoomData { area = area, type = roomPlans[area], tiles = tiles });
            }
            foreach (var pair in walls)
            {
                var (p, h) = pair.Key;
                bool hasDoor = doors.TryGetValue(pair.Key, out var door);
                bool window = windows.TryGetValue(WindowFace(p, h), out var asset);
                data.edges.Add(new EdgeData {
                    origin = p, horizontal = h, partition = pair.Value == WallSource.Individual,
                    door = hasDoor, window = window, positive = door.Face.Positive, handle = door.HandleAtEnd,
                    asset = window ? asset : door.AssetId, arch = door.IsArchway, price = Cents(door.PurchasePrice),
                    front = Pack(WallFinishes.At(new WallFace(p, h, true))),
                    back = Pack(WallFinishes.At(new WallFace(p, h, false)))
                });
            }

            var seen = new HashSet<PlacedItem>();
            void Append(PlacedItem item)
            {
                if (item == null || !seen.Add(item)) return;
                Append(item.AttachedTo);
                var pose = item.Placement;
                var row = new ItemData {
                    id = item.Id.ToString("N"), asset = item.AssetId, kind = item.Kind, price = Cents(item.PurchasePrice),
                    origin = pose.Area.min, size = pose.Size, rotation = pose.Rotation, slot = item.AttachmentSlot,
                    host = item.AttachedTo?.Id.ToString("N"), surfaces = item.AllowedSurfaces
                };
                if (item is SurfaceItem prop) row.offset = prop.RotationOffset;
                if (item is WallItem wall)
                {
                    row.origin = wall.Face.Origin;
                    row.horizontal = wall.Face.Horizontal;
                    row.positive = wall.Face.Positive;
                    row.fixture = wall.Fixture;
                    row.level = wall.Level;
                }
                data.items.Add(row);
                foreach (var propItem in item.Mounts) Append(propItem);
                foreach (var seat in item.Seats) Append(seat);
            }

            for (int z = 0; z < Depth; z++)
            for (int x = 0; x < Width; x++)
            {
                data.flooring[z * Width + x] = Pack(Flooring.At(x, z));
                Append(occupied[x,z]);
                Append(rugs[x,z]);
                Append(lights[x,z]);
            }
            foreach (var item in mounts.Values) Append(item);
            return data;
        }

        // Restore into a separate, empty building before replacing the live studio.
        // Use the same indexing primitives as Build without firing purchases or history.
        internal List<PlacedItem> RestoreLayout(Layout data)
        {
            if (Width != data.size || Depth != data.size || data.flooring.Length != Width * Depth ||
                Entrance.HasValue || History != null || AssetCost != 0 ||
                data.entrance.x < 0 || data.entrance.x >= Width || (data.entrance.y != 0 && data.entrance.y != Depth))
                throw new InvalidDataException("Invalid office size or entrance.");
            Entrance = data.entrance;
            // Pre-change saves include the old room fee in the layout checksum.
            // Validate that original total but grant no resale or collateral for free designations.
            long legacyFees = 0;
            foreach (var plan in data.rooms)
            {
                if (!Contains(plan.area) || !Enum.IsDefined(typeof(BuildRoom), plan.type) || plan.price < 0)
                    throw new InvalidDataException("Invalid room.");
                builtRooms.Add(plan.area);
                roomPlans.Add(plan.area, plan.type);
                if (plan.tiles != null && plan.tiles.Length > 0)
                {
                    var mask = new HashSet<Vector2Int>();
                    foreach (var cell in plan.tiles)
                        if (!plan.area.Contains(cell) || !mask.Add(cell))
                            throw new InvalidDataException("Invalid room footprint.");
                    roomMasks.Add(plan.area, mask);
                }
                legacyFees = checked(legacyFees + plan.price);
            }
            for (int z = 0; z < Depth; z++)
            for (int x = 0; x < Width; x++)
                Flooring.Restore(x, z, Unpack(data.flooring[z * Width + x]));

            foreach (var edge in data.edges)
            {
                var p = edge.origin;
                bool h = edge.horizontal;
                if (p.x < 0 || p.y < 0 || p.x > Width || p.y > Depth || (h ? p.x == Width : p.y == Depth))
                    throw new InvalidDataException("Invalid wall.");
                if (!HasWall(p, h))
                {
                    walls.Add((p, h), edge.partition ? WallSource.Individual : WallSource.Room);
                    if (edge.partition) AssetCost += WallPrice;
                }
                if (edge.door)
                    SetDoor(new DoorPlacement(new WallFace(p, h, edge.positive), edge.handle, edge.asset,
                        edge.arch, edge.price / 100m), false);
                if (edge.window)
                {
                    windows.Add(WindowFace(p, h), edge.asset);
                    AssetCost += WindowPrice;
                }
                WallFinishes.Set(new WallFace(p, h, true), Unpack(edge.front));
                WallFinishes.Set(new WallFace(p, h, false), Unpack(edge.back));
            }
            if (!HasDoor(Entrance.Value, true)) throw new InvalidDataException("Missing front door.");
            var byId = new Dictionary<Guid,PlacedItem>();
            var restored = new List<PlacedItem>();
            foreach (var row in data.items)
            {
                if (string.IsNullOrEmpty(row.asset) || row.price < 0 || row.size.x < 1 || row.size.y < 1 ||
                    row.kind == FurnitureKind.Stairs || !Enum.IsDefined(typeof(FurnitureKind), row.kind))
                    throw new InvalidDataException("Invalid office furniture.");
                var item = row.kind == FurnitureKind.WallItem
                    ? new WallItem(row.asset, row.price / 100m, new WallFace(row.origin, row.horizontal, row.positive),
                        row.size.x, row.level, row.fixture)
                    : MakeItem(row.asset, row.price / 100m, new FloorPlacement(row.origin, row.size, row.rotation),
                        row.kind, row.surfaces);
                item.Id = Guid.ParseExact(row.id, "N");
                if (item is SurfaceItem prop) prop.RotationOffset = row.offset;
                var host = string.IsNullOrEmpty(row.host) ? null : byId[Guid.ParseExact(row.host, "N")];
                if (!Contains(item.Placement.Area) || item.Id == Guid.Empty ||
                    (host != null && (item is ChairItem ? host.Seats : host.Mounts)[row.slot] != null))
                    throw new InvalidDataException("Invalid furniture placement.");
                byId.Add(item.Id, item);
                Place(item, item.Placement, host, row.slot);
                restored.Add(item);
            }
            if (checked(Cents(AssetCost) + legacyFees) != data.cost) throw new InvalidDataException("Office asset value mismatch.");
            return restored;
        }
    }
}
