using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public enum VillageSeason { Spring, Summer, Fall, Winter }

    [Serializable]
    public sealed class VillageSeasons
    {
        [SerializeField] Transform village;
        [SerializeField] GameObject spring, summer, fall, winter;
        VillageSeason? current;

        public static VillageSeason ForMonth(int month)
        {
            if (month < 1 || month > 12) throw new ArgumentOutOfRangeException(nameof(month));
            return (VillageSeason)((month - 1) / 3);
        }

        public static WeatherMode WeatherForMonth(int month) => month switch
        {
            2 or 3 => WeatherMode.Rain,
            11 or 12 => WeatherMode.Snow,
            >= 1 and <= 12 => WeatherMode.Clear,
            _ => throw new ArgumentOutOfRangeException(nameof(month))
        };

        bool sceneryLoaded;
        internal bool VillageReady => sceneryLoaded && !locationChanged &&
            village != null && village.gameObject.activeInHierarchy;

        bool locationChanged;

        internal void SetVillageActive(bool active)
        {
            if (village != null) village.gameObject.SetActive(active);
            locationChanged = true;
        }

        internal void Sync(int month, CameraWeather weather, OfficeDistrict district)
        {
            var season = ForMonth(month);
            // Precipitation can change even when the scenery stays the same.
            weather.SyncMonth(month, season);
            if (season == current && !locationChanged) return;
            current = season;
            locationChanged = false;
            sceneryLoaded = false;
            if (district != null)
            {
                district.SetSeason(season);
                return;
            }
            if (village == null) return;

            var variant = season switch
            {
                VillageSeason.Spring => spring,
                VillageSeason.Summer => summer,
                VillageSeason.Fall => fall,
                _ => winter
            };
            if (variant == null)
            {
                Debug.LogError($"Missing {season} village prefab.", village);
                return;
            }

            // Only swap scenery. Traffic, active trips, audio and office state stay in place.
            CopyScenery(variant.transform, village);
            village.GetComponentInChildren<VillageLeaves>()?.SetSeason(season);
            sceneryLoaded = true;
        }

        // These distant meshes surround the play area. Show the far side of the
        // ring without drawing mountains or high-rises between the player and office.
        internal static void BindBackdrop(MeshFilter part)
        {
            if (part.sharedMesh == null) return;
            string label = part.sharedMesh.name;
            bool hills = label.EndsWith(" - Hills", StringComparison.Ordinal);
            if (!hills && label != "Ridges" && label != "Cedar forest" && label != "Apartments"
                && !label.EndsWith(" - Rooftops", StringComparison.Ordinal)) return;
            var renderer = part.GetComponent<MeshRenderer>();
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            // The town's hill mesh also fills the ground just past the last street.
            block.SetFloat("_Backdrop", hills ? 2 : 1);
            renderer.SetPropertyBlock(block);
        }

        static void CopyScenery(Transform source, Transform target)
        {
            foreach (Transform part in source)
            {
                var live = target.Find(part.name);
                if (live == null)
                {
                    Debug.LogError($"Missing village scenery {part.name}.", target);
                    continue;
                }
                if (part.TryGetComponent<MeshFilter>(out var mesh))
                {
                    var liveMesh = live.GetComponent<MeshFilter>();
                    liveMesh.sharedMesh = mesh.sharedMesh;
                    BindBackdrop(liveMesh);
                    live.GetComponent<MeshRenderer>().sharedMaterial = part.GetComponent<MeshRenderer>().sharedMaterial;
                }
                if (part.childCount > 0) CopyScenery(part, live);
            }
        }
    }
}
