using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The office camera zooms by changing its field of view and sits far above the map.
    // Mix relative to its floor focus instead of Unity's listener-to-source distance.
    internal sealed class ProximityLoop
    {
        readonly AudioSource source;
        bool started, playing;

        internal ProximityLoop(GameObject owner, AudioClip clip)
        {
            source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.loop = true;
            source.spatialBlend = 0;
            source.volume = 0;
        }

        internal static float Falloff(float distance, float full, float silent) =>
            Mathf.SmoothStep(1, 0, Mathf.InverseLerp(full, Mathf.Max(full + .01f, silent), distance));

        // Deactivating a pooled car stops its AudioSource. Its next trip needs Play again.
        internal void ResetForPool()
        {
            source.Stop();
            started = playing = false;
        }

        internal void Set(float gain, float pan = 0)
        {
            source.volume = Mathf.Clamp01(gain);
            source.panStereo = Mathf.Clamp(pan, -1, 1);
            bool audible = gain > 0;
            if (audible == playing) return;
            playing = audible;
            // Pause retains the stream cursor. Only start the recording once per session.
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
