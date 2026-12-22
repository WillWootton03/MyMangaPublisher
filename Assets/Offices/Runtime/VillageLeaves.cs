using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // All the deciduous trees share one emitter in the village's local coordinates.
    public sealed class VillageLeaves : MonoBehaviour
    {
        [Serializable]
        struct Canopy
        {
            public Vector3 center;
            public float radius;
            public float ground;
            public bool springBlossoms;
        }

        [SerializeField] Shader leafShader;
        [SerializeField] Canopy[] canopies;
        [SerializeField, Min(.5f)] float secondsPerTree = .78f;
        [SerializeField] Color green = new Color32(130, 168, 62, 255);
        [SerializeField] Color pink = new Color32(255, 157, 192, 255);
        [SerializeField] Color orange = new Color32(234, 101, 43, 255);

        readonly System.Random random = new();
        VillageSeason season;
        ParticleSystem leaves;
        Mesh mesh;
        Material material;
        float remaining;
        int next;

        void Awake()
        {
            var child = new GameObject("Falling leaves");
            child.transform.SetParent(transform, false);
            leaves = child.AddComponent<ParticleSystem>();
            leaves.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = leaves.main;
            main.playOnAwake = false;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = 96;
            var emission = leaves.emission;
            emission.enabled = false;
            var shape = leaves.shape;
            shape.enabled = false;

            // Flutter sideways without changing the time the leaf takes to reach the ground.
            var noise = leaves.noise;
            noise.enabled = true;
            noise.separateAxes = true;
            noise.strengthX = .31f;
            noise.strengthY = 0;
            noise.strengthZ = .22f;
            noise.frequency = .65f;
            noise.scrollSpeed = .36f;
            noise.quality = ParticleSystemNoiseQuality.Low;
            var spin = leaves.rotationOverLifetime;
            spin.enabled = true;
            spin.separateAxes = true;
            spin.x = new ParticleSystem.MinMaxCurve(-2.2f, 2.2f);
            spin.y = new ParticleSystem.MinMaxCurve(-1.6f, 1.6f);
            spin.z = new ParticleSystem.MinMaxCurve(-2.7f, 2.7f);
            var size = leaves.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(
                new Keyframe(0, 0), new Keyframe(.08f, 1), new Keyframe(.86f, 1), new Keyframe(1, 0)));

            var display = child.GetComponent<ParticleSystemRenderer>();
            display.renderMode = ParticleSystemRenderMode.Mesh;
            display.mesh = mesh = FoldedLeaf();
            display.sharedMaterial = material = new Material(leafShader);
            display.shadowCastingMode = ShadowCastingMode.Off;
            display.receiveShadows = false;
        }

        static Mesh FoldedLeaf()
        {
            var result = new Mesh { name = "Folded leaf" };
            result.vertices = new[] {
                new Vector3(0, .55f, 0), new Vector3(-.31f, -.08f, .13f),
                new Vector3(0, -.45f, 0), new Vector3(.31f, -.08f, .13f)
            };
            result.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            result.RecalculateNormals();
            return result;
        }

        internal void SetSeason(VillageSeason value)
        {
            if (season == value) return;
            season = value;
            remaining = 0;
            // Clear airborne leaves so the previous canopy color never carries over.
            leaves.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (season != VillageSeason.Winter && isActiveAndEnabled) leaves.Play();
        }

        void OnEnable()
        {
            if (season != VillageSeason.Winter) leaves.Play();
        }
        void OnDisable() => leaves.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        float Range(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());

        void Update()
        {
            if (season == VillageSeason.Winter || canopies.Length == 0) return;
            remaining -= Time.deltaTime;
            if (remaining > 0) return;
            remaining = secondsPerTree * Range(.7f, 1.3f) / canopies.Length;
            var tree = canopies[next];
            next = (next + 1) % canopies.Length;
            float angle = Range(0, 2 * Mathf.PI);
            var outward = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            var start = tree.center + outward * (tree.radius * Range(.71f, .99f));
            float speed = Range(.86f, 1.15f);
            var tint = season switch
            {
                VillageSeason.Spring when tree.springBlossoms => pink,
                VillageSeason.Fall => orange,
                _ => green
            };
            var color = tint * Range(.85f, 1.08f);
            color.a = 1;
            leaves.Emit(new ParticleSystem.EmitParams {
                position = start,
                velocity = outward * Range(.12f, .30f) + new Vector3(.1f, -speed, 0),
                startLifetime = (start.y - tree.ground) / speed,
                startSize = Range(.23f, .33f),
                startColor = color,
                rotation3D = new Vector3(Range(-60, 60), Range(0, 360), Range(0, 360))
            }, 1);
        }

        void OnDestroy()
        {
            Destroy(mesh);
            Destroy(material);
        }
    }
}
