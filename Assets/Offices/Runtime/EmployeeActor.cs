using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Object = UnityEngine.Object;

namespace MyMangaPublisher.Offices
{
    // No gameplay random draws or extra save data. A rehire or reload recreates
    // the same outfit and palette from the employee's persistent identifier.
    internal sealed class EmployeeActor : IDisposable
    {
        readonly EmployeeModelLibrary library;
        readonly SkinnedMeshRenderer skin;
        readonly MaterialPropertyBlock palette = new();
        static readonly int Opacity = Shader.PropertyToID("_Opacity");
        float opacity = 1;
        readonly PlayableGraph graph;
        readonly AnimationPlayableOutput output;
        AnimationClipPlayable motion;
        AnimationClip current;
        readonly float workOffset;
        internal readonly GameObject Model;
        internal EmployeeRoute Route;
        internal bool Walking { get; private set; }
        internal bool Typing => current == library.type && Route?.Chair != null && Model.activeInHierarchy;
        internal float StartTime, Speed, FirstArrival;
        internal int HiredWeek;

        internal static uint Appearance(string id)
        {
            unchecked
            {
                uint value = 2166136261u;
                foreach (char letter in id) value = (value ^ letter) * 16777619;
                value ^= value >> 16;
                value *= 0x21f0aaadu;
                return value ^ (value >> 15);
            }
        }

        internal EmployeeActor(EmployeeModelLibrary library, Transform parent, string id, string name)
        {
            this.library = library;
            uint look = Appearance(id);
            Model = Object.Instantiate(library.rig, parent, false);
            Model.name = name;
            Model.transform.localScale = Vector3.one * .95f;
            skin = Model.GetComponentInChildren<SkinnedMeshRenderer>();
            skin.sharedMesh = library.outfits[(int)(((ulong)look * (uint)library.outfits.Length) >> 32)];
            skin.sharedMaterial = library.finish;
            // Bounds are relative to the hip and include the extended feet in seated poses.
            skin.localBounds = new Bounds(Vector3.zero, new Vector3(1.5f, 2.45f, 2.2f));
            float Row(int column) => (look >> (3 * column)) & 7u;
            palette.SetVector("_RowsA", new Vector4(Row(0), Row(1), Row(2), Row(3)));
            palette.SetVector("_RowsB", new Vector4(Row(4), Row(5), Row(6), 0));
            skin.SetPropertyBlock(palette);
            workOffset = (look % 1000) * .013f;

            if (!Model.TryGetComponent(out Animator animator)) animator = Model.AddComponent<Animator>();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create("Office employee");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            output = AnimationPlayableOutput.Create(graph, "Employee", animator);
            graph.Play();
            Model.SetActive(false);
        }

        void Play(AnimationClip clip, float time)
        {
            if (current != clip)
            {
                if (motion.IsValid()) motion.Destroy();
                motion = AnimationClipPlayable.Create(graph, clip);
                output.SetSourcePlayable(motion);
                current = clip;
            }
            motion.SetTime(time);
            graph.Evaluate(0);
        }

        internal void Hide()
        {
            Walking = false;
            Route?.ResetChair();
            if (Model.activeSelf) Model.SetActive(false);
        }

        // Travel time runs forwards in the morning and backwards in the evening.
        // The walking and stand-up animations themselves always play forwards.
        internal void Sample(float elapsed, float sitDuration, bool leaving, float dayTime)
        {
            if (Route == null || elapsed < 0) { Hide(); return; }
            if (!Model.activeSelf) Model.SetActive(true);
            // Use the same envelope both ways. Keep the fade near the doorway
            // even when a long route compresses the time between employees.
            float fadeSeconds = Mathf.Min(.32f, .96f / Speed);
            float alpha = Mathf.SmoothStep(0, 1, elapsed / fadeSeconds);
            if (opacity != alpha)
            {
                opacity = alpha;
                palette.SetFloat(Opacity, opacity);
                skin.SetPropertyBlock(palette);
            }
            float distance = elapsed * Speed;
            Walking = distance < Route.Length;
            if (Walking)
            {
                Route.Walk(Model.transform, distance, leaving);
                float left = Route.Length - distance;
                Route.PullOut(Mathf.SmoothStep(0, 1, (2.25f - left) / 1.5f));
                // Long city commutes have to fit the same clock. Limit the leg
                // cadence so the walk cycle remains legible on those routes.
                float cycles = (leaving ? left : distance) / Mathf.Max(1.65f, Speed / 1.65f);
                Play(library.walk, Mathf.Repeat(cycles, 1) * library.walk.length);
                return;
            }

            Model.transform.SetPositionAndRotation(Route.End, Route.Facing);
            float seated = (elapsed - Route.Length / Speed) / sitDuration;
            if (Route.Chair == null)
            {
                Play(library.idle, Mathf.Repeat(dayTime + workOffset, library.idle.length));
                return;
            }
            if (seated < 1)
            {
                // The shared clips pull the hips backwards, then tuck the chair in.
                float t = Mathf.Clamp01(seated);
                Route.PlaceChair(.36f * (1 - Mathf.SmoothStep(0, 1, (t - .54f) / .46f)));
                var transition = leaving ? library.standUp : library.sitDown;
                // Imported transition clips loop, so never sample the wrapped end frame.
                Play(transition, Mathf.Min(.9999f, leaving ? 1 - t : t) * transition.length);
                return;
            }
            Route.PlaceChair(0);
            float typing = library.type.length * 3;
            float cycle = Mathf.Repeat(dayTime + workOffset, typing + library.mouse.length);
            if (cycle < typing) Play(library.type, cycle % library.type.length);
            else Play(library.mouse, cycle - typing);
        }

        public void Dispose()
        {
            Route?.ResetChair();
            if (graph.IsValid()) graph.Destroy();
            if (Model == null) return;
            Model.SetActive(false);
            if (Application.isPlaying) Object.Destroy(Model);
            else Object.DestroyImmediate(Model);
        }
    }
}
