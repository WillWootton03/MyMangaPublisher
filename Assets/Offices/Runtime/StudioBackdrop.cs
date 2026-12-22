using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

namespace MyMangaPublisher.Offices
{
    // Keep the title animation independent of the campaign seed, date and music player.
    public sealed class StudioRotation
    {
        const int PlaysPerStudio = 5;
        readonly System.Random random;
        readonly List<string> movies = new()
        {
            "Studio_1980s.mp4", "Studio_1980s_Night.mp4",
            "Studio_1990s.mp4", "Studio_1990s_Night.mp4",
            "Studio_2000s.mp4", "Studio_2000s_Night.mp4",
            "Studio_2010s.mp4", "Studio_2010s_Night.mp4",
            "Studio_2020s.mp4", "Studio_2020s_Night.mp4"
        };
        int index, plays;
        public string Current => movies.Count == 0 ? null : movies[index];

        public StudioRotation(System.Random random)
        {
            this.random = random;
            index = random.Next(movies.Count);
        }

        public bool CompleteLoop()
        {
            if (movies.Count < 2 || ++plays < PlaysPerStudio) return false;
            plays = 0;
            // Map a uniform draw onto the remaining movies without retrying.
            int pick = random.Next(movies.Count - 1);
            index = pick < index ? pick : pick + 1;
            return true;
        }

        public void SkipUnavailable()
        {
            movies.RemoveAt(index);
            plays = 0;
            if (movies.Count > 0) index = random.Next(movies.Count);
        }
    }

    internal sealed class StudioBackdrop : System.IDisposable
    {
        readonly StudioRotation rotation = new(new System.Random());
        readonly VideoPlayer player;
        readonly RenderTexture frame;
        bool pending, visible, timedOut;
        readonly float startedAt = Time.realtimeSinceStartup;
        public Texture Image => visible ? frame : null;
        public bool Unavailable => timedOut || rotation.Current == null;

        public StudioBackdrop(GameObject host)
        {
            // One decoder and one reusable frame, even when switching studios.
            frame = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32)
            {
                name = "Main menu studio", wrapMode = TextureWrapMode.Clamp
            };
            player = host.AddComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.source = VideoSource.Url;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = frame;
            player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
            player.isLooping = true;
            player.loopPointReached += Ended;
            player.errorReceived += Failed;
            PlayCurrent();
        }

        void PlayCurrent()
        {
            player.url = Path.Combine(Application.streamingAssetsPath, "TitleStudios", rotation.Current);
            player.Play();
        }

        void Ended(VideoPlayer source)
        {
            if (!pending) pending = rotation.CompleteLoop();
        }

        void Failed(VideoPlayer source, string message)
        {
            if (pending || Unavailable) return;
            Debug.LogWarning($"Could not play {rotation.Current}. {message}");
            rotation.SkipUnavailable();
            pending = true;
        }

        public void Tick()
        {
            // Switch outside the decoder callback. The existing frame stays behind the controls.
            if (pending)
            {
                player.Stop();
                pending = false;
                if (!Unavailable) PlayCurrent();
                else visible = false;
            }
            if (timedOut || visible) return;
            if (player.isPrepared && player.frame >= 0 && frame.IsCreated()) visible = true;
            else if (Time.realtimeSinceStartup - startedAt > 8)
            {
                // A stalled decoder must not strand the player on the loading screen.
                timedOut = true;
                player.Stop();
            }
        }

        public void Dispose()
        {
            if (player != null)
            {
                player.loopPointReached -= Ended;
                player.errorReceived -= Failed;
                player.Stop();
                player.targetTexture = null;
                Object.Destroy(player);
            }
            frame.Release();
            Object.Destroy(frame);
        }
    }
}
