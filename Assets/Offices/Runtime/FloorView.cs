using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // One floor renderer. A texel per tile stores the tint in RGB and pattern ID in A.
    // While dragging only the shader's brush and rectangle change.
    internal sealed class FloorView
    {
        static readonly int Map = Shader.PropertyToID("_FloorMap");
        static readonly int RoomMask = Shader.PropertyToID("_RoomMask");
        static readonly int ZoneMap = Shader.PropertyToID("_ZoneMap");
        static readonly int RemoveZone = Shader.PropertyToID("_RemoveZone");
        static readonly int Patterns = Shader.PropertyToID("_FloorPatterns");
        static readonly int Brush = Shader.PropertyToID("_FloorBrush");
        static readonly int Settings = Shader.PropertyToID("_FloorSettings");

        readonly FloorPalette palette;
        readonly TileGrid grid;
        readonly Texture2D map, roomMask, zoneMap;
        bool dirtyZones = true;
        readonly Color32[] roomPixels;
        FloorRoom displayedRoom;
        readonly Texture2DArray patterns;
        readonly bool ownsPatterns;
        readonly Vector2 settings;

        public FloorView(TileGrid grid, FloorPalette palette, MaterialPropertyBlock properties, FloorView shared = null)
        {
            this.grid = grid;
            this.palette = palette;
            var sample = palette.TextureAt(0);
            // All imported grid finishes use the same dimensions, repeat and guide opacity.
            var material = palette.patterns[0].material;
            settings = new Vector2(material.GetFloat("_RepeatMetres"), material.GetFloat("_GuideOpacity"));
            ownsPatterns = shared == null;
            if (ownsPatterns)
            {
                patterns = new Texture2DArray(sample.width, sample.height, palette.patterns.Length,
                    sample.format, sample.mipmapCount > 1, false)
                {
                    name = "Office floor patterns", wrapMode = TextureWrapMode.Repeat,
                    filterMode = FilterMode.Trilinear
                };
                patterns.Apply(false, true);
                for (int i = 0; i < palette.patterns.Length; i++)
                    Graphics.CopyTexture(palette.TextureAt(i), 0, patterns, i);
            }
            else patterns = shared.patterns;

            map = new Texture2D(grid.Width, grid.Depth, TextureFormat.RGBA32, false, true)
            {
                name = "Floor tile finishes", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            roomPixels = new Color32[grid.Width * grid.Depth];
            Paint(new RectInt(0, 0, grid.Width, grid.Depth));
            roomMask = new Texture2D(grid.Width, grid.Depth, TextureFormat.RGBA32, false, true)
            {
                name = "Room preview", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            properties.SetTexture(RoomMask, roomMask);
            zoneMap = new Texture2D(grid.Width, grid.Depth, TextureFormat.RGBA32, false, false)
            {
                name = "Build room colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            properties.SetTexture(ZoneMap, zoneMap);
            grid.WallsChanged += ZonesChanged;
            BindFinishes(properties);
        }

        internal void BindFinishes(MaterialPropertyBlock properties)
        {
            properties.SetTexture(Map, map);
            properties.SetTexture(Patterns, patterns);
            properties.SetVector(Settings, new Vector4(settings.x, settings.y, 0, 0));
        }

        Color32 Encode(FloorFinish finish)
        {
            // Pattern zero is a free base finish. Erase and undo resolve to it too.
            if (finish.Pattern == 0) finish = FloorPalette.BaseFloor;
            Color32 tint = palette.colors[finish.Color].color;
            tint.a = finish.Pattern;
            return tint;
        }

        public void Paint(RectInt area)
        {
            // Read the committed tiles so a subroom inside this rectangle is preserved.
            foreach (var cell in area.allPositionsWithin)
                map.SetPixel(cell.x, cell.y, Encode(grid.Flooring.At(cell.x, cell.y)));
            map.Apply(false);
        }

        void ShowRoom(FloorRoom room)
        {
            // Each channel records one edge. Zero means outside the room, 1 means
            // inside, and 255 marks an edge to outline beside a wall.
            byte Edge(Vector2Int origin, bool horizontal) =>
                grid.HasWall(origin, horizontal) ? (byte)255 : (byte)1;

            System.Array.Clear(roomPixels, 0, roomPixels.Length);
            foreach (var tile in room.Tiles)
            {
                roomPixels[tile.y * grid.Width + tile.x] = new Color32(
                    Edge(tile, false), Edge(tile, true),
                    Edge(tile + Vector2Int.right, false), Edge(tile + Vector2Int.up, true));
            }
            roomMask.SetPixels32(roomPixels);
            roomMask.Apply(false);
            displayedRoom = room;
        }

        void ZonesChanged() => dirtyZones = true;

        // One texel per floor tile. Alpha identifies the exact room for the
        // removal preview, so it never highlights a neighbour inside a cutout.
        void UploadZones()
        {
            for (int y=0; y<grid.Depth; y++)
            for (int x=0; x<grid.Width; x++)
            {
                var cell = new Vector2Int(x,y);
                var area = grid.BuiltRoomAt(cell);
                byte id = grid.ZoneId(area);
                Color32 value = grid.RoomTypeAt(cell) switch {
                    BuildRoom.Office => new Color32(106,191,152,id),
                    BuildRoom.Research => new Color32(128,187,201,id),
                    BuildRoom.Kitchen => new Color32(239,186,98,id),
                    BuildRoom.Bathroom => new Color32(185,156,228,id),
                    _ => new Color32(0,0,0,0)
                };
                zoneMap.SetPixel(x,y,value);
            }
            zoneMap.Apply(false);
            dirtyZones = false;
        }

        public void SetBrush(MaterialPropertyBlock properties, bool painting, FloorRoom fill = null,
            RectInt removal = default)
        {
            if (dirtyZones) UploadZones();
            properties.SetFloat(RemoveZone,grid.ZoneId(removal));
            var room = painting ? grid.Flooring.PreviewRoom : fill;
            if (room != null && room != displayedRoom) ShowRoom(room);
            properties.SetVector(Settings, new Vector4(settings.x, settings.y, painting ? 1 : 0,
                room == null ? 0 : WallView.Thickness * .5f));
            properties.SetVector(Brush, (Color)Encode(grid.Flooring.Brush));
        }

        public void Dispose()
        {
            if (ownsPatterns) Object.Destroy(patterns);
            Object.Destroy(map);
            grid.WallsChanged -= ZonesChanged;
            Object.Destroy(zoneMap);
            Object.Destroy(roomMask);
        }
    }
}
