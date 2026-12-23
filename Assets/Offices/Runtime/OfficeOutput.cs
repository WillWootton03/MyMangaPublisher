using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The listener receives the entire mix, including proximity loops and traffic.
    [RequireComponent(typeof(AudioListener))]
    public sealed class OfficeOutput : MonoBehaviour
    {
        readonly OfficeLimiter limiter = new OfficeLimiter();

        // Only the final output changes. Retain each source's level and playback position.
        volatile int totalPercent = 100;
        internal int TotalPercent
        {
            get => totalPercent;
            set => totalPercent = Mathf.Clamp(value, 0, 100);
        }

        void OnAudioFilterRead(float[] data, int channels) => limiter.Process(data, channels, totalPercent);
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

        float outputLevel = 1f;

        // No allocations or Unity API calls on the audio thread.
        public void Process(float[] data, int channels, int totalPercent = 100)
        {
            if (data.Length == 0 || channels < 1) return;
            float total = Math.Clamp(totalPercent, 0, 100) / 100f;
            if (channels > MaxChannels)
            {
                for (int i = 0; i < data.Length; i++) data[i] *= total;
                return;
            }
            if (channelCount != channels)
            {
                outputLevel = total;
                if (channelCount != 0) Array.Clear(delay, 0, delay.Length);
                position = 0;
                remaining = Frames;
                step = 0;
                channelCount = channels;
                peak = pendingPeak = 0;
                gain = target = Boost;
            }

            // Ramp over one buffer to avoid clicks. Scale after limiting so the limiter
            // cannot compensate for turning the master down on loud passages.
            float levelStep = (total - outputLevel) * channels / data.Length;
            for (int i = 0; i < data.Length; i += channels)
            {
                // Use the same gain for every channel to preserve the stereo image.
                outputLevel += levelStep;
                float frameGain = gain * outputLevel;
                for (int c = 0; c < channels; c++)
                {
                    float input = data[i+c];
                    peak = Math.Max(peak, Math.Abs(input));
                    data[i+c] = delay[position] * frameGain;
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
            outputLevel = total;
        }
    }
}
