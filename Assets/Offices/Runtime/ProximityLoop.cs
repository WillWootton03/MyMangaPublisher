using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Each long recording gets a separate 2D source. Its fixed trim brings quieter
    // recordings up to the same range before the final listener limiter.
    internal sealed class ProximityLoop : MonoBehaviour
    {
        AudioSource source;
        float trim = 1;
        bool started, playing;

        internal static ProximityLoop Create(GameObject parent, AudioClip clip, float trim)
        {
            if (clip == null) return null;
            var owner = new GameObject(clip.name);
            owner.transform.SetParent(parent.transform, false);
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.loop = true;
            source.spatialBlend = 0;
            source.priority = 32;
            source.volume = 0;
            var loop = owner.AddComponent<ProximityLoop>();
            loop.source = source;
            loop.trim = trim;
            return loop;
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            float gain = trim;
            for (int i = 0; i < data.Length; i++) data[i] *= gain;
        }

        internal static float Falloff(float distance, float full, float silent) =>
            Mathf.SmoothStep(1, 0, Mathf.InverseLerp(full, Mathf.Max(full + .01f, silent), distance));

        internal void Set(float gain, float pan = 0)
        {
            source.volume = Mathf.Clamp01(gain);
            source.panStereo = Mathf.Clamp(pan, -1, 1);
            bool audible = gain > 0;
            if (audible == playing) return;
            playing = audible;
            if (!playing) source.Pause();
            else if (started) source.UnPause();
            else
            {
                source.Play();
                started = true;
            }
        }
    }
}
