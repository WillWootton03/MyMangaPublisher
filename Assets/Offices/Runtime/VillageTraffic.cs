using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The road owns root motion. The vehicle prefab animates its wheels and suspension.
    public sealed class VillageTraffic : MonoBehaviour
    {
        [Serializable]
        public class Vehicle
        {
            [Tooltip("Village units, forward +Z, pivot at ground level between the axles.")]
            public GameObject prefab;
            [Min(.1f)] public float speed = 6;
            [Min(.1f)] public float wheelbase = 2.066f;
            [Min(0)] public float halfTrack, rearOverhang;
        }

        // Two trips can use the same model. Route reservations belong to the trip.
        sealed class Trip
        {
            public Vehicle model;
            public GameObject instance;
            public VillageRoute route;
            public float distance, nextPuff;
            public AudioSource engine;
            public bool passed, paused;
            public float engineGain, enginePan;
            public LODGroup detail;
            public bool overhead;
            public Behaviour wheels;
            public bool visible = true;
        }

        [SerializeField, Range(1, 5)] int tier = 1;
        [SerializeField] Shader mistShader;
        VehicleParticles mist;
        internal bool Raining { get; set; }
        [SerializeField] Vehicle[] vehicles = Array.Empty<Vehicle>();
        [Header("Average traffic frequency per model (seconds)")]
        [SerializeField, Min(1)] float minimumInterval = 45;
        [SerializeField, Min(1)] float maximumInterval = 75;
        [Header("Driving sound (village units, scaled to district road spacing)")]
        [SerializeField, Range(0, 1)] float volume = .95f;
        [SerializeField, Min(0)] float fullVolumeDistance = 4.8f;
        [SerializeField, Min(.1f)] float silentDistance = 9;

        readonly System.Random random = new();
        readonly List<Trip> active = new();
        readonly Plane[] frustum = new Plane[6];
        // Keep a small set of retired rigs for reuse on the busiest streets.
        readonly Dictionary<Vehicle, Stack<Trip>> parked = new();
        int Capacity => tier switch { 2 => 2, 3 => 5, 4 => 64, 5 => 192, _ => 1 };
        float remaining;
        internal AudioClip DrivingClip { get; set; }

        void OnEnable()
        {
            remaining = tier == 1 ? 2 : 0;
            if (tier == 1) return;
            // Populate the initial view. All subsequent arrivals start at a map edge.
            for (int i = 0; i < Capacity * 6 && active.Count < Capacity; i++)
                TryDistrictTrip(true);
        }

        void OnDisable()
        {
            foreach (var trip in active) Despawn(trip);
            active.Clear();
            foreach (var pool in parked.Values)
                foreach (var trip in pool) Despawn(trip);
            parked.Clear();
            mist?.Clear();
        }

        void OnDestroy() => mist?.Dispose();

        static void Despawn(Trip trip)
        {
            if (trip.instance == null) return;
            trip.instance.SetActive(false);
            Destroy(trip.instance);
        }

        void Retire(Trip trip)
        {
            if (tier < 4 || trip.instance == null) { Despawn(trip); return; }
            if (!parked.TryGetValue(trip.model, out var pool))
                parked[trip.model] = pool = new Stack<Trip>();
            if (pool.Count >= 6) { Despawn(trip); return; }
            if (trip.engine != null) trip.engine.Stop();
            trip.engineGain = 0;
            trip.paused = trip.passed = false;
            trip.instance.SetActive(false);
            pool.Push(trip);
        }

        bool Available(VillageRoute route)
        {
            foreach (var other in active)
            {
                // Hold the intersection longer for buses, including their rear overhang.
                float clearance = other.model.wheelbase + 2 * other.model.rearOverhang;
                if (other.route.Blocks(other.distance, route, clearance)) return false;
            }
            return true;
        }

        void TrySpawn()
        {
            remaining = .5f; // Retry a busy junction without polling every frame.
            // Sample uniformly among safe routes without allocating a list.
            int candidates = 0;
            VillageRoute chosen = default;
            for (int from = 0; from < 4; from++)
            for (int to = 0; to < 4; to++)
            {
                if (from == to) continue;
                var route = new VillageRoute((VillageExit)from, (VillageExit)to, tier);
                if (Available(route) && random.Next(++candidates) == 0) chosen = route;
            }
            if (candidates == 0) return;

            // Draw with replacement. An empty inspector slot has no weight.
            int count = 0;
            Vehicle model = null;
            foreach (var option in vehicles)
                if (option?.prefab != null && random.Next(++count) == 0) model = option;
            if (model == null) return;

            // One shared timer keeps the old average traffic density as the fleet grows.
            remaining = Mathf.Max(1, Mathf.Lerp(minimumInterval, maximumInterval, (float)random.NextDouble()) / count);
            Spawn(model, chosen, 0);
        }

        static float HalfLength(Vehicle model) =>
            model.wheelbase * .5f + Mathf.Max(1, model.rearOverhang);

        bool TryDistrictTrip(bool initial)
        {
            if (vehicles.Length == 0) return false;
            var model = vehicles[random.Next(vehicles.Length)];
            if (model?.prefab == null) return false;
            var route = VillageRoute.Draw(tier, random);
            float distance = initial ? (float)random.NextDouble() * route.Length : 0;
            foreach (var other in active)
            {
                float gap = HalfLength(model) + HalfLength(other.model) + 1.5f;
                if (route.Conflicts(distance, model.speed, other.route, other.distance, other.model.speed, gap))
                    return false;
            }
            Spawn(model, route, distance);
            return true;
        }

        void Spawn(Vehicle model, VillageRoute route, float distance)
        {
            var pose = route.PoseAt(distance, model.wheelbase);
            Trip trip;
            if (parked.TryGetValue(model, out var pool) && pool.Count > 0)
            {
                trip = pool.Pop();
                trip.instance.transform.SetLocalPositionAndRotation(pose.position, pose.rotation);
                trip.instance.SetActive(true);
            }
            else
            {
                var instance = Instantiate(model.prefab, transform.TransformPoint(pose.position),
                    transform.rotation * pose.rotation, transform);
                trip = new Trip {
                    model = model, instance = instance,
                    detail = tier >= 4 ? instance.GetComponent<LODGroup>() : null,
                    wheels = tier >= 4 ? instance.GetComponent("VehicleDriveMotion") as Behaviour : null
                };
            }
            trip.distance = distance;
            trip.route = route;
            active.Add(trip);
        }

        // At street angles let Unity use each model's screen-size thresholds.
        // In overhead views favour the simpler mesh. The gap avoids toggling on tiny camera moves.
        internal void UpdateDetail(Camera view)
        {
            if (tier < 4 || active.Count == 0) return;
            GeometryUtility.CalculateFrustumPlanes(view, frustum);
            float downward = -view.transform.forward.y;
            foreach (var trip in active)
            {
                var bounds = new Bounds(trip.instance.transform.position, Vector3.one * 12);
                bool visible = GeometryUtility.TestPlanesAABB(frustum, bounds);
                if (trip.visible != visible && trip.wheels != null) trip.wheels.enabled = visible;
                trip.visible = visible;
                if (!visible || trip.detail == null) continue;
                bool overhead = downward >= (trip.overhead ? .9063f : .9397f); // 65 and 70 degrees
                if (overhead == trip.overhead) continue;
                trip.overhead = overhead;
                trip.detail.ForceLOD(overhead ? 1 : -1);
            }
        }

        internal void MixAudio(Vector3 focus, Vector3 right, float gain)
        {
            if (DrivingClip == null) return;
            // The camera focuses on the office floor, up to 98 units above street level.
            // Scale the listening area with the distance to the nearest roads.
            float scale = tier switch { 2 => 2.8f, 3 => 3.6f, 4 => 5f, 5 => 8f, _ => 2.6f };
            float roadScale = Mathf.Abs(transform.lossyScale.z);
            float power = 0;
            foreach (var trip in active)
            {
                if (trip.instance == null || trip.passed) continue;
                if (trip.engineGain > 0 && !trip.engine.isPlaying && !trip.paused)
                {
                    trip.passed = true;
                    trip.engineGain = 0;
                    continue;
                }
                if (gain <= 0)
                {
                    if (!trip.paused && trip.engineGain > 0)
                    {
                        trip.engine.Pause();
                        trip.paused = true;
                    }
                    continue;
                }
                Vector3 offset = (trip.instance.transform.position - focus) / scale;
                offset.y = 0;
                float fade = ProximityLoop.Falloff(offset.magnitude, fullVolumeDistance, silentDistance);
                if (fade <= 0)
                {
                    if (trip.engineGain > 0)
                    {
                        trip.engine.Stop();
                        trip.passed = true;
                        trip.engineGain = 0;
                    }
                    continue;
                }
                // Car Driving contains a whole pass. Line its loudest moment
                // up with the nearest point instead of looping it down the street.
                if (trip.engineGain <= 0)
                {
                    float approach = -Vector3.Dot(offset, trip.instance.transform.forward) * scale;
                    float speed = Mathf.Max(.1f, trip.model.speed * roadScale);
                    if (approach > 2.15f * speed || approach < -speed) continue;
                }
                trip.engineGain = fade;
                trip.enginePan = Mathf.Clamp(Vector3.Dot(offset, right) / Mathf.Max(.1f, silentDistance), -1, 1);
                power += fade * fade;
            }

            // A busy street shares one volume budget. A lone passing car still fades by distance.
            if (power <= 0) return;
            float level = gain * volume / Mathf.Sqrt(Mathf.Max(1, power));
            foreach (var trip in active)
            {
                if (trip.engineGain <= 0 || trip.instance == null) continue;
                if (trip.engine == null)
                {
                    trip.engine = trip.instance.AddComponent<AudioSource>();
                    trip.engine.playOnAwake = false;
                    trip.engine.loop = false;
                    trip.engine.spatialBlend = 0;
                    trip.engine.clip = DrivingClip;
                }
                trip.engine.volume = level * trip.engineGain;
                trip.engine.panStereo = trip.enginePan;
                if (trip.paused)
                {
                    trip.engine.UnPause();
                    trip.paused = false;
                }
                else if (!trip.engine.isPlaying) trip.engine.Play();
            }
        }

        public void Advance(float seconds)
        {
            if (!isActiveAndEnabled || seconds <= 0) return;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var trip = active[i];
                trip.distance += Mathf.Max(.1f, trip.model.speed) * seconds;
                if (trip.instance == null || trip.distance >= trip.route.Length)
                {
                    Retire(trip);
                    active.RemoveAt(i);
                    continue;
                }
                var pose = trip.route.PoseAt(trip.distance, Mathf.Max(.1f, trip.model.wheelbase));
                trip.instance.transform.SetLocalPositionAndRotation(pose.position, pose.rotation);
                if (trip.visible && mistShader != null && (trip.nextPuff -= seconds) <= 0)
                {
                    mist ??= new VehicleParticles(transform, mistShader);
                    var model = trip.model;
                    mist.Emit(pose, model.wheelbase, model.halfTrack, model.rearOverhang, Raining);
                    trip.nextPuff = Raining ? .05f : .14f;
                }
            }
            remaining -= seconds;
            if (remaining > 0) return;
            if (active.Count >= Capacity) return;
            if (tier == 1) { TrySpawn(); return; }
            remaining = .05f;
            // Bound retries even when the streets are saturated.
            for (int i = 0; i < 12; i++)
                if (TryDistrictTrip(false)) break;
        }
    }
}
