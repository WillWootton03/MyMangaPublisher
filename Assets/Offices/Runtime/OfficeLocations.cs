using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        // A visual tier change is not a lease transaction. Keep unfinished layouts intact
        // when cycling the debug preview and never post a sale or change company prestige.
        readonly Dictionary<int, (OfficeBuilding building, Level[] floors)> locations = new();
        int activeTier = 1;
        internal int ActiveTier => activeTier;
        internal int PreviewTier { get; private set; }
        int RequestedTier => DebugMode && PreviewTier != 0 ? PreviewTier : Mathf.Clamp(World?.Player?.officeTier ?? 1, 1, 5);
        bool switchingOffice;
        OfficeDistrict district;
        VillageTraffic villageTraffic;
        Vector3 starterPosition, starterScale;
        float normalFarClip;

        internal void PreviewOffice(int tier)
        {
            if (!DebugMode || switchingOffice || tier < 0 || tier > 5) return;
            PreviewTier = tier;
            SyncOfficeTier();
        }

        internal void NextBackground()
        {
            if (!DebugMode || switchingOffice) return;
            PreviewOffice(activeTier % 5 + 1);
        }

        void SyncOfficeTier()
        {
            int tier = RequestedTier;
            if (tier == activeTier || switchingOffice || loading.Queued) return;
            switchingOffice = true;
            loading.Show(() =>
            {
                if (tier == 1) { InstallOffice(tier, null); return; }
                var request = Resources.LoadAsync<GameObject>("OfficeDistricts/Tier" + tier);
                request.completed += operation =>
                {
                    if (this == null || returningToTitle) return;
                    var template = request.asset as GameObject;
                    if (template == null || !template.TryGetComponent<OfficeDistrict>(out _))
                    {
                        loading.Fail();
                        Debug.LogError($"Missing office district for tier {tier}.");
                        return;
                    }
                    InstallOffice(tier, template);
                };
            });
        }

        void InstallOffice(int tier, GameObject template) => SetOffice(tier, template, false);

        void SetOffice(int tier, GameObject template, bool loadingSave)
        {
            if (BuildMenuOpen) ToggleBuildMenu();
            Cancel();
            Outline(null);
            selected = hovered = None;
            hasPointer = false;
            orbitPointer = null;
            ClearEmployees();
            current.Root.SetActive(false);
            if (loadingSave)
            {
                DisposeBuilding(Building, levels);
                foreach (var old in locations.Values) DisposeBuilding(old.building, old.floors);
                locations.Clear();
            }
            else locations[activeTier] = (Building, levels);
            if (district != null)
            {
                district.gameObject.SetActive(false);
                Destroy(district.gameObject);
                district = null;
            }

            activeTier = tier;
            seasons.SetVillageActive(tier == 1);
            if (tier != 1) district = Instantiate(template).GetComponent<OfficeDistrict>();
            traffic = district != null ? district.GetComponent<VillageTraffic>() : villageTraffic;
            if (traffic != null && villageTraffic != null) traffic.DrivingClip = villageTraffic.DrivingClip;

            int size = district == null ? Mathf.RoundToInt(starterScale.x) : district.Size;
            floor.transform.localScale = new Vector3(size, starterScale.y, size);
            floor.transform.position = new Vector3(size * .5f, starterPosition.y, size * .5f);
            view.farClipPlane = tier == 3 ? 1500f : tier == 5 ? 1300f : normalFarClip;
            navigation.ChangeOffice(floor.bounds, tier);

            if (savedLocations.Remove(tier, out var layout))
            {
                Building = layout.building;
                Building.BuildCharge += PostBuildEdit;
                CreateLevels();
                RestoreFurniture(layout.items);
                SyncStations();
            }
            else if (locations.TryGetValue(tier, out var stored))
            {
                locations.Remove(tier);
                Building = stored.building;
                levels = stored.floors;
                Bind(levels[0]);
                current.Root.SetActive(true);
                SyncStations();
            }
            else
            {
                var catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
                Building = new OfficeBuilding(size, size, catalogue.surfaceSlots, count: 1);
                Building.BuildCharge += PostBuildEdit;
                CreateLevels();
                StarterOffice(catalogue);
            }
            Sound?.BindGrid(Grid);
            UpdateWallVisibility();
            Refresh();
            switchingOffice = false;
            if (!loadingSave) Sound?.PlayNewOffice();
        }

        void DisposeLocations()
        {
            foreach (var stored in locations.Values)
                DisposeBuilding(stored.building, stored.floors);
            locations.Clear();
            if (district != null) Destroy(district.gameObject);
        }
    }
}
