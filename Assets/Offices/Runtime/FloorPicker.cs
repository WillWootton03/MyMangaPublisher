namespace MyMangaPublisher.Offices
{
    // State for one brush. BuildMenu draws both palettes in the Finishes tab.
    internal sealed class FloorPicker
    {
        public FloorPalette Palette { get; }
        public bool Walls { get; }
        public bool Open { get; set; }
        int pattern, color;
        public FloorFinish Finish => new FloorFinish((byte)(pattern + 1), (byte)color);
        public int Group => pattern / Palette.PatternsPerCategory;
        public string PatternName => (Walls ? Palette.walls : Palette.patterns)[pattern].label;
        public string ColorName => Palette.colors[color].label;

        public FloorPicker(FloorPalette palette, bool walls = false)
        {
            Palette = palette;
            Walls = walls;
        }

        public void SelectPattern(int index) => pattern = index;
        public void SelectColor(int index) => color = index;
    }
}
