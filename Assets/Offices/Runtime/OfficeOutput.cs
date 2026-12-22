using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Runs on the listener after the music, effects and UI sources have mixed.
    [RequireComponent(typeof(AudioListener))]
    public sealed class OfficeOutput : MonoBehaviour
    {
        readonly OfficeLimiter limiter = new OfficeLimiter();

        void OnAudioFilterRead(float[] data, int channels) => limiter.Process(data, channels);
    }

    // Keep two short windows so a loud transient can lower the gain smoothly
    // just before it arrives. At 48 kHz this adds 2 ms of latency.
    public sealed class OfficeLimiter
    {
        // A little more level for music and quiet cues. The ceiling stays fixed.
        internal const float Boost = 2.7f;
        const float Ceiling = .92f;
        const int Frames = 48;
        const int MaxChannels = 8;
        readonly float[] delay = new float[2 * Frames * MaxChannels];
        int position, channelCount, remaining;
        float gain = Boost, target = Boost, step, peak, pendingPeak;

        // No allocations or Unity API calls on the audio thread.
        public void Process(float[] data, int channels)
        {
            if (channels < 1 || channels > MaxChannels) return;
            if (channelCount != channels)
            {
                if (channelCount != 0) Array.Clear(delay, 0, delay.Length);
                position = 0;
                remaining = Frames;
                step = 0;
                channelCount = channels;
                peak = pendingPeak = 0;
                gain = target = Boost;
            }

            for (int i = 0; i < data.Length; i += channels)
            {
                // Use the same gain for every channel to preserve the stereo image.
                for (int c = 0; c < channels; c++)
                {
                    float input = data[i+c];
                    peak = Math.Max(peak, Math.Abs(input));
                    data[i+c] = delay[position] * gain;
                    delay[position++] = input;
                }
                gain += step;
                if (--remaining > 0) continue;
                remaining = Frames;

                gain = target;
                if (position == 2 * Frames * channels) position = 0;
                // Both ends of the ramp must be safe for the window being played.
                float loudest = Math.Max(pendingPeak, peak);
                float safe = loudest * Boost > Ceiling ? Ceiling / loudest : Boost;
                target = Math.Min(safe, gain + (Boost - gain) * .1f);
                step = (target - gain) / Frames;
                pendingPeak = peak;
                peak = 0;
            }
        }
    }
}
