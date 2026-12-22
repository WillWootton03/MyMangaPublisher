using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The district root sits at street level beneath the centre of the playable floor.
    // Seasonal artwork is separate from its running traffic and particle emitters.
    public sealed class OfficeDistrict : MonoBehaviour
    {
        [SerializeField] int size;
        [SerializeField] int entranceColumn;
        [SerializeField] bool northEntrance;
        [SerializeField] GameObject spring, summer, fall, winter;
        GameObject artwork, source;
        MeshRenderer terrace, boulevard;
        MeshRenderer rail;
        MaterialPropertyBlock train;
        float offset, wait, speed, exit;
        static readonly int TrainOffset = Shader.PropertyToID("_TrainOffset");
        public int Size => size;
        internal bool Ready => artwork != null && artwork.activeInHierarchy;
        internal WallFace Entrance => new(new Vector2Int(entranceColumn, northEntrance ? size : 0), true, !northEntrance);

        internal void SetSeason(VillageSeason season)
        {
            var prefab = season switch
            {
                VillageSeason.Spring => spring,
                VillageSeason.Summer => summer,
                VillageSeason.Fall => fall,
                _ => winter
            };
            if (prefab != source)
            {
                if (artwork != null)
                {
                    artwork.SetActive(false);
                    Destroy(artwork);
                }
                rail = null;
                source = prefab;
                artwork = Instantiate(prefab, transform, false);
                artwork.transform.position = Vector3.zero;
                foreach (var part in artwork.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (size <= 20) VillageSeasons.BindBackdrop(part);
                    var label = part.name;
                    var mesh = part.sharedMesh;
                    if (mesh != null && (mesh.name == "Railway" || mesh.name == "08 Yamanote viaduct"))
                    {
                        // Half the track span plus room for the last carriage to leave.
                        (exit, speed) = mesh.name == "Railway" ? (116f, 15f) : (360f, 32f);
                        rail = part.GetComponent<MeshRenderer>();
                        train ??= new MaterialPropertyBlock();
                        ApplyTrainOffset();
                    }
                    if (label == "04 Terrace and furnishings") terrace = part.GetComponent<MeshRenderer>();
                    if (label == "07 Boulevard trees") boulevard = part.GetComponent<MeshRenderer>();
                    if (label.Contains("Floor tiles") || label.Contains("Playable surface") ||
                        label.Contains("Optional 32x32 floor") || label == "Sample traffic" ||
                        label == "06 Left-hand traffic" || label == "Studio layout example")
                        part.gameObject.SetActive(false);
                }
            }
            // The Tokyo model shares its geometry across seasons. Tint the two
            // canopy groups independently without editing the shared city material.
            TintFoliage(terrace, season, true);
            TintFoliage(boulevard, season, false);
            GetComponent<VillageLeaves>().SetSeason(season);
        }

        internal void AdvanceTrain(float seconds)
        {
            if (rail == null || seconds <= 0) return;
            if (wait > 0)
            {
                wait -= seconds;
                if (wait > 0) return;
                seconds = -wait;
                offset = -exit;
            }
            offset = Mathf.Min(exit, offset + seconds * speed);
            if (offset >= exit) wait = Random.Range(8f, 15f);
            ApplyTrainOffset();
        }

        void ApplyTrainOffset()
        {
            train.SetFloat(TrainOffset, offset);
            rail.SetPropertyBlock(train);
        }

        static void TintFoliage(MeshRenderer part, VillageSeason season, bool blossoms)
        {
            if (part == null) return;
            Vector3 tint = season switch
            {
                VillageSeason.Spring when blossoms => new Vector3(1, .58f, .72f),
                VillageSeason.Fall => new Vector3(1, .45f, .18f),
                VillageSeason.Winter => new Vector3(.76f, .83f, .93f),
                _ => new Vector3(.44f, .84f, .38f)
            };
            var props = new MaterialPropertyBlock();
            part.GetPropertyBlock(props);
            props.SetVector("_Foliage", new Vector4(tint.x, tint.y, tint.z, blossoms ? 1 : -1));
            part.SetPropertyBlock(props);
        }
    }
}
