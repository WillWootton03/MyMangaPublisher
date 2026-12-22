using System.Collections.Generic;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        // A placed item's asset ID resolves to its card and exact row, even after undo/redo.
        readonly Dictionary<string, (BuildCatalogue.Entry entry, int choice)> decor = new();
        BuildCatalogue.Entry selectedCard;
        readonly List<int> optionRows = new();
        bool ChoosingStyle => popup == Popup.Era || popup == Popup.Variant || popup == Popup.Style;
        public bool HasSelection => selectedCard != null;
        public string SelectionHint { get; private set; }

        public bool TryGetDecor(string id, out (BuildCatalogue.Entry entry, int choice) match) =>
            decor.TryGetValue(id, out match);

        public void ClearSelection()
        {
            if (ChoosingStyle) Dismiss();
            selectedCard = null;
        }

        public void Reveal(PlacedItem item)
        {
            if (TryGetDecor(item.AssetId, out var match))
            {
                choices[match.entry] = match.choice;
                RevealCard(match.entry, tab == Section.Structure && structure.Contains(match.entry) ? Section.Structure : Section.Furnish);
                return;
            }
            switch (item.Kind)
            {
                case FurnitureKind.Desk: RevealTool(BuildTool.Desk); break;
                case FurnitureKind.Computer: RevealTool(BuildTool.Computer); break;
                case FurnitureKind.Chair: RevealTool(BuildTool.Chair); break;
            }
        }

        public void RevealTool(BuildTool tool, string assetId = null)
        {
            if (assetId != null && TryGetDecor(assetId, out var match))
            {
                choices[match.entry] = match.choice;
                RevealCard(match.entry, structure.Contains(match.entry) ? Section.Structure : Section.Furnish);
                return;
            }
            bool opening = tool is BuildTool.Door or BuildTool.Window or BuildTool.Archway;
            foreach (var entry in opening ? catalogue.structure : catalogue.items)
                if (entry.tool == tool)
                {
                    RevealCard(entry, structure.Contains(entry) ? Section.Structure : Section.Furnish);
                    return;
                }
        }

        void RevealCard(BuildCatalogue.Entry entry, Section section)
        {
            Dismiss();
            selectedCard = entry;
            tab = section;
            previousPage = -1;
            int index = IndexOfCard(entry);
            if (index < 0)
            {
                if (filter.Search.Length > 0) ApplySearch("");
                filter.SetRoom(0);
                filter.SetType(BuildCategory.All);
                index = IndexOfCard(entry);
            }
            page = Mathf.Max(0, index) / Mathf.Max(1, layout.Columns);
            string action = entry.HasVariants ? "Edit appearance below" : "Drag to move";
            string removal = entry.IsWallShelf || entry.propKind is FurnitureKind.Desk or FurnitureKind.ReceptionDesk ?
                "Delete removes attached items too" : "Delete to remove";
            SelectionHint = $"{entry.DisplayName} selected   ·   {action}   ·   {removal}   ·   Esc to deselect";
        }

        int IndexOfCard(BuildCatalogue.Entry entry)
        {
            for (int i = 0; i < Entries.Count; i++)
                if (Entries[i] == entry) return i;
            return -1;
        }

        static string Value(BuildCatalogue.Variant row, Popup axis) =>
            axis == Popup.Era ? row.era : axis == Popup.Variant ? row.variant : row.style;

        // Only show combinations that exist. Choose the closest match when switching eras.
        void CollectOptions(BuildCatalogue.Entry entry, int choice, Popup axis)
        {
            optionRows.Clear();
            var current = entry.variants[choice];
            for (int i = 0; i < entry.variants.Length; i++)
            {
                var row = entry.variants[i];
                if (axis != Popup.Era && row.era != current.era) continue;
                if (axis == Popup.Style && row.variant != current.variant) continue;
                bool duplicate = false;
                foreach (int index in optionRows)
                    if (Value(entry.variants[index], axis) == Value(row, axis)) { duplicate = true; break; }
                if (duplicate) continue;
                optionRows.Add(axis == Popup.Style ? i : entry.Resolve(row.era,
                    axis == Popup.Era ? current.variant : row.variant, current.style));
            }
        }

        static (float x, float width) FieldBounds(Popup axis) => axis switch
        {
            Popup.Era => (224, 151),
            Popup.Variant => (385, 240),
            _ => (635, 173)
        };

        void AppearanceFields(BuildCatalogue.Entry entry)
        {
            choices.TryGetValue(entry, out int index);
            var row = entry.variants[index];
            Field(Popup.Era, "ERA", row.era);
            Field(Popup.Variant, "VARIANT", row.variant);
            Field(Popup.Style, "STYLE", row.style);
            var done = R(818,47,54,41);
            skin.Primary(done, Hot(done));
            skin.Text(done,"Done",15*S,skin.AccentText,true);
            if (Click(done)) { Dismiss(); office.Activate(BuildTool.Move); }

            void Field(Popup axis, string title, string value)
            {
                var (x, w) = FieldBounds(axis);
                var r = R(x,47,w,41);
                skin.CardFace(r,Hot(r) || popup == axis,false,true);
                skin.Text(R(x+11,49,w-42,15),title,12*S,skin.Ink,true,TextAnchor.MiddleLeft);
                skin.Text(R(x+11,62,w-40,24),value,17*S,skin.Ink,false,TextAnchor.MiddleLeft);
                skin.Symbol(R(x+w-26,60,15,15),Icon.Up,skin.Ink);
                if (!Click(r)) return;
                if (popup == axis) { Dismiss(); return; }
                CollectOptions(entry, index, axis);
                popup = axis;
            }
        }

        Rect StylePopup()
        {
            var (x, width) = FieldBounds(popup);
            float height = optionRows.Count * 36 + 12;
            return R(x,40-height,width,height);
        }

        void StyleOptions()
        {
            var entry = selectedCard ?? office.SelectedDecor;
            if (entry == null) { Dismiss(); return; }
            choices.TryGetValue(entry, out int current);
            var r = StylePopup();
            Box(r,skin.Edge,4*S);
            Box(Inset(r,1),skin.Paper,4*S);
            for (int i = 0; i < optionRows.Count; i++)
            {
                int index = optionRows[i];
                var row = new Rect(r.x+5*S,r.y+(6+36*i)*S,r.width-10*S,36*S);
                bool selected = index == current;
                if (selected) skin.Primary(row,false);
                else if (Hot(row)) Box(row,skin.Hover);
                skin.Thumbnail(new Rect(row.x+3*S,row.y+2*S,39*S,31*S),entry.ThumbnailAt(index));
                skin.Text(new Rect(row.x+46*S,row.y,row.width-50*S,row.height),
                    Value(entry.variants[index],popup),15*S,selected ? skin.AccentText : skin.Ink,true,TextAnchor.MiddleLeft);
                if (!GUI.Button(row, GUIContent.none, GUIStyle.none)) continue;
                Dismiss();
                if (selected) return;
                if (HasSelection)
                {
                    if (!office.ChangeAppearance(entry, index)) return;
                }
                else office.BeginDecor(entry, index);
                choices[entry] = index;
                return;
            }
        }
    }
}
