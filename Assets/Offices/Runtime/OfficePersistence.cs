using System;
using System.Collections.Generic;
using System.IO;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Simulation;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        string studioId;
        internal string StudioId => studioId;
        StudioSaves saveStore;
        internal StudioSaves Saves => saveStore ??= new StudioSaves(Path.Combine(Application.persistentDataPath, "Saves"));
        internal string AutosaveStatus { get; private set; }

        // Debug office switching retains one layout per visited tier. Rebuild actual
        // GameObjects only when that office becomes visible.
        sealed class LoadedOffice
        {
            internal OfficeBuilding building;
            internal List<PlacedItem> items;
        }
        Dictionary<int, LoadedOffice> savedLocations = new();

        StudioSnapshot CaptureStudio()
        {
            if (World?.Year == null || World.AwaitingEditor || BuildMenuOpen || switchingOffice)
                throw new InvalidOperationException("Finish setting up the office before saving.");
            if (staffVersion != World.PlayerStaffVersion) SyncStations();
            var layouts = new List<TileGrid.Layout> { Grid.CaptureLayout(activeTier) };
            foreach (var pair in locations) layouts.Add(pair.Value.building[0].CaptureLayout(pair.Key));
            foreach (var pair in savedLocations) layouts.Add(pair.Value.building[0].CaptureLayout(pair.Key));
            var hires = new List<StudioSnapshot.Arrival>();
            foreach (var pair in staffModels)
                if (pair.Value.HiredWeek == Clock.AbsoluteWeek)
                    hires.Add(new StudioSnapshot.Arrival { employee = pair.Key, start = pair.Value.FirstArrival });
            return new StudioSnapshot {
                world = World.Capture(), week = Clock.AbsoluteWeek, step = Clock.WorkStep, phase = Clock.Phase,
                fraction = Clock.PositionFraction, speed = Clock.Speed, tier = activeTier,
                offices = layouts.ToArray(), hires = hires.ToArray()
            };
        }

        internal StudioSlot SaveStudio(string name, StudioSlot replace = null) =>
            Saves.Write(studioId, name, CaptureStudio(), false, replace);

        void Autosave()
        {
            if (World?.Year == null || World.AwaitingEditor || menu.StartMenuOpen) return;
            try
            {
                Saves.Write(studioId, "Monthly autosave", CaptureStudio(), true);
                AutosaveStatus = "Monthly autosave complete";
            }
            catch (Exception error)
            {
                AutosaveStatus = "Autosave failed. Use Save in the game menu to retry.";
                Debug.LogWarning("Monthly autosave failed. " + error.Message);
            }
        }

        // Validate the world, calendar and every grid off to the side. A bad save
        // must leave the current game intact and Continue free to try an older slot.
        internal bool LoadStudio(StudioSlot slot)
        {
            StudioSnapshot data;
            GameState restored;
            GameObject template = null;
            var offices = new Dictionary<int, LoadedOffice>();
            try
            {
                data = Saves.Read(slot);
                restored = data.RestoreWorld(demoCalendar ? CalendarDate.DemoEnd : CalendarDate.CampaignEnd);
                var catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
                foreach (var layout in data.offices)
                {
                    if (layout.tier < 1 || layout.tier > 5 || layout.size != 8 + 4 * layout.tier)
                        throw new InvalidDataException("Unknown office district.");
                    var building = new OfficeBuilding(layout.size, layout.size, catalogue.surfaceSlots, count: 1);
                    var items = building[0].RestoreLayout(layout);
                    foreach (var item in items)
                        if (menu.ResolveModel(item.AssetId) == null)
                            throw new InvalidDataException("Missing furniture model " + item.AssetId);
                    offices.Add(layout.tier, new LoadedOffice { building = building, items = items });
                }
                if (!offices.ContainsKey(data.tier) || !offices.ContainsKey(restored.Player.officeTier) || data.hires == null)
                    throw new InvalidDataException("Incomplete studio layout.");
                if (data.tier != 1)
                {
                    template = Resources.Load<GameObject>("OfficeDistricts/Tier" + data.tier);
                    if (template == null || !template.TryGetComponent<OfficeDistrict>(out var location) ||
                        location.Size != offices[data.tier].building[0].Width)
                        throw new InvalidDataException("Missing office district.");
                }
            }
            catch (Exception error)
            {
                Debug.LogWarning("Unable to load studio. " + error.Message);
                return false;
            }

            studioId = slot.studio;
            savedLocations = offices;
            World = restored;
            Clock.TimeLocked = false;
            data.RestoreClock(Clock);
            menuDecade = (BuildDecade)(Clock.Year / 10 * 10);
            PreviewTier = data.tier == World.Player.officeTier ? 0 : data.tier;
            if (PreviewTier != 0 && !DebugMode) ToggleDebugMode();
            AutosaveStatus = null;
            menu.StudioLoaded();
            SetOffice(data.tier, template, true);
            foreach (var hire in data.hires)
                if (staffModels.TryGetValue(hire.employee, out var actor))
                {
                    actor.HiredWeek = Clock.AbsoluteWeek;
                    actor.FirstArrival = hire.start;
                }
            UpdateEmployees();
            return true;
        }

        void RestoreFurniture(List<PlacedItem> items)
        {
            // Hosts reference their children when posing. Create every model first.
            foreach (var item in items)
            {
                menu.TryGetDecor(item.AssetId, out var row);
                var model = CreateDecorModel(row.entry, row.choice);
                model.transform.SetParent(current.Root.transform, true);
                models.Add(item, model);
            }
            foreach (var item in items)
                if (item.AttachedTo == null) ShowCommitted(item);
            RefreshKitchenEnds();
        }
    }
}
