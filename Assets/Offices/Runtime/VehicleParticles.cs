using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // One bounded pool for the whole street. Particles stay behind as the cars move on.
    internal sealed class VehicleParticles
    {
        readonly ParticleSystem particles;
        readonly Material material;

        public VehicleParticles(Transform parent, Shader shader)
        {
            var emitter = new GameObject("Street mist");
            emitter.transform.SetParent(parent, false);
            particles = emitter.AddComponent<ParticleSystem>();
            Clear();
            var main = particles.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 2048;
            var emission = particles.emission;
            emission.enabled = false;
            var shape = particles.shape;
            shape.enabled = false;
            var size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .3f, 1, 1));
            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) });
            fade.color = gradient;
            var display = emitter.GetComponent<ParticleSystemRenderer>();
            display.sharedMaterial = material = new Material(shader);
            display.shadowCastingMode = ShadowCastingMode.Off;
            display.receiveShadows = false;
        }

        public void Clear() => particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        public void Dispose() => Object.Destroy(material);

        public void Emit(Pose pose, float wheelbase, float track, float overhang, bool rain)
        {
            if (!particles.isPlaying) particles.Play();
            float axle = -.5f * wheelbase;
            Puff(-track * .65f, .28f, axle - overhang, new Vector3(0, .55f, -.7f),
                new Color32(222, 224, 220, 66), .75f, .64f);
            if (!rain) return;
            for (int side = -1; side <= 1; side += 2)
                Puff(side * track, .07f, axle - .2f, new Vector3(side * 1.1f, .75f, -2),
                    new Color32(192, 223, 247, 115), .38f, .72f);

            void Puff(float x, float y, float z, Vector3 drift, Color32 tint, float life, float size)
            {
                particles.Emit(new ParticleSystem.EmitParams
                {
                    position = pose.position + pose.rotation * new Vector3(x, y, z),
                    velocity = pose.rotation * drift,
                    startLifetime = life,
                    startSize = size,
                    startColor = tint
                }, 1);
            }
        }
    }
}
