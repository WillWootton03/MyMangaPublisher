using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public enum AudioChannel { Effects, UI, Music, Ambiance, Total }
    public sealed class OfficeAudio : IDisposable
    {
        TileGrid grid;
        readonly GameAudioLibrary library;
        readonly GameAudioLibrary.Track[] playlist;
        int musicPercent = 100;
        internal const int DefaultAmbiance = 100;
        int ambiancePercent = DefaultAmbiance;
        readonly OfficeOutput output;
        readonly ProximityLoop officeLoop, natureLoop, keyboard;
        float indoorMix;
        bool mixing;
        readonly GameObject player;
        readonly AudioSource music, effects, ui, floorCue, pageCue, inboxCue;
        bool started;

        public int TrackIndex { get; private set; }
        public bool Paused { get; private set; }
        public bool HasMusic => playlist.Length > 0;
        public GameAudioLibrary.Track Current => HasMusic ? playlist[TrackIndex] : default;
        public float Progress => music.clip == null ? 0 : Mathf.Clamp01(music.time / music.clip.length);

        internal OfficeAudio(GameObject host, TileGrid grid, GameAudioLibrary library)
        {
            this.library = library;
            // Shuffle a private copy once per session so Previous retraces the same order.
            playlist = (GameAudioLibrary.Track[])library.personalTracks.Clone();
            var random = new System.Random();
            for (int i = playlist.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (playlist[i], playlist[j]) = (playlist[j], playlist[i]);
            }
            var listener = UnityEngine.Object.FindAnyObjectByType<AudioListener>();
            if (listener == null) listener = host.AddComponent<AudioListener>();
            // A listener filter cannot share its GameObject with the sources it processes.
            output = listener.gameObject.AddComponent<OfficeOutput>();
            player = new GameObject("Office Audio");
            player.transform.SetParent(host.transform, false);
            music = Source();
            music.loop = playlist.Length == 1;
            effects = Source();
            ui = Source();
            pageCue = Source();
            inboxCue = Source();
            // Use a shorter, higher pop for menu feedback.
            ui.pitch = 1.35f;
            music.priority = 0;
            // The nature bed averages about 6.5 dB below the office recording.
            officeLoop = ProximityLoop.Create(player, library.Effect("Office Sounds"), 1.05f);
            natureLoop = ProximityLoop.Create(player, library.Effect("Basic Nature Ambiance"), 2.25f);
            keyboard = ProximityLoop.Create(player, library.Effect("Old Keyboard Typing"), 2.1f);
            // Keep pitch and filtering local to navigation so clicks and music stay untouched.
            var slide = new GameObject("Floor slide");
            slide.transform.SetParent(player.transform, false);
            floorCue = slide.AddComponent<AudioSource>();
            floorCue.playOnAwake = false;
            floorCue.spatialBlend = 0;
            slide.AddComponent<AudioLowPassFilter>().cutoffFrequency = 2100;
            BindGrid(grid);
            if (HasMusic) SelectTrack(0);

            AudioSource Source()
            {
                var source = player.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0;
                source.volume = 1f;
                source.priority = 32;
                return source;
            }
        }

        AudioSource ChannelSource(AudioChannel channel) => channel switch
        {
            AudioChannel.Music => music,
            AudioChannel.UI => ui,
            AudioChannel.Effects => effects,
            _ => throw new ArgumentOutOfRangeException(nameof(channel))
        };

        internal float AmbianceLevel => ambiancePercent / 100f;

        internal static Vector2 AmbianceGains(float indoor)
        {
            indoor = Mathf.Clamp01(indoor);
            return new Vector2(Mathf.Sqrt(indoor), Mathf.Sqrt(1f - indoor));
        }

        internal void MixAmbiance(bool active, float indoor, float officeVolume)
        {
            // Smooth abrupt camera resets as well as mouse-wheel zoom. Gain is
            // equal-power so the transition does not create a quiet gap.
            indoor = Mathf.Clamp01(indoor);
            indoorMix = active && mixing
                ? Mathf.MoveTowards(indoorMix, indoor, Time.unscaledDeltaTime / .45f) : indoor;
            mixing = active;
            var levels = AmbianceGains(indoorMix) * (active ? AmbianceLevel : 0);
            officeLoop?.Set(levels.x * officeVolume);
            natureLoop?.Set(levels.y);
            if (!active) keyboard?.Set(0);
        }

        internal void MixTyping(float level, float pan)
        {
            keyboard?.Set(mixing ? level * effects.volume * Mathf.Sqrt(indoorMix) : 0, pan);
        }

        public int GetVolume(AudioChannel channel) => channel switch
        {
            AudioChannel.Total => output.TotalPercent,
            AudioChannel.Music => musicPercent,
            AudioChannel.Ambiance => ambiancePercent,
            _ => Mathf.RoundToInt(ChannelSource(channel).volume * 100f)
        };

        public void SetVolume(AudioChannel channel, int percent)
        {
            percent = Mathf.Clamp(percent, 0, 100);
            if (channel == AudioChannel.Total) output.TotalPercent = percent;
            else if (channel == AudioChannel.Music)
            {
                musicPercent = percent;
                music.volume = percent / 100f;
            }
            else if (channel == AudioChannel.Ambiance) ambiancePercent = percent;
            else ChannelSource(channel).volume = percent / 100f;
            if (channel == AudioChannel.UI) inboxCue.volume = pageCue.volume = floorCue.volume = ui.volume;
        }

        public void Previous() => SelectTrack(music.time > 5f ? 0 : -1);
        public void Next() => SelectTrack(1);

        void SelectTrack(int step)
        {
            if (!HasMusic) return;
            int count = playlist.Length;
            TrackIndex = (TrackIndex + step + count) % count;
            music.Stop();
            music.clip = Current.clip;
            started = false;
            if (!Paused) music.Play();
        }

        public void TogglePlayback()
        {
            if (!HasMusic) return;
            Paused = !Paused;
            if (Paused) music.Pause();
            else
            {
                // A skip during pause selects a fresh track without starting it.
                music.UnPause();
                if (!music.isPlaying) music.Play();
            }
        }

        internal void Tick()
        {
            if (!HasMusic || Paused || AudioListener.pause) return;
            // A stream can still be opening on the first frame.
            if (music.isPlaying) started = true;
            else if (started) Next();
        }

        // The month recordings are much quieter than the placement sounds.
        internal void PlayMonthRecap(bool opening) =>
            PlayPage(opening ? "End of Month" : "End of Month Reverse", 6f);

        internal void PlayNewOffice() => PlayPage("New Office", 2f);

        // The month recap can open on the same frame. Its page turn must not stop this cue.
        internal void PlayInboxChime()
        {
            if (inboxCue.volume>0 && library.inboxChime!=null)
                inboxCue.PlayOneShot(library.inboxChime);
        }

        void PlayPage(string id, float gain)
        {
            // A quick close replaces the opening sound without interrupting other UI audio.
            pageCue.Stop();
            if (pageCue.volume <= 0) return;
            var clip = library.Effect(id);
            if (clip != null) pageCue.PlayOneShot(clip, gain);
            else Debug.LogWarning($"Missing game sound '{id}'. Refresh the audio library.");
        }

        internal void PlayFloorSlide(int step)
        {
            floorCue.Stop();
            if (ui.volume <= 0) return;
            var clip = library.Effect(step > 0 ? "End of Month" : "End of Month Reverse");
            floorCue.pitch = step > 0 ? 1.5f : 1.25f;
            if (clip != null) floorCue.PlayOneShot(clip, 5f);
        }

        public void PlayEffect(string id)
        {
            if (id == "ui_key")
            {
                var click = library.Effect("Item Place");
                if (click != null && ui.volume > 0) ui.PlayOneShot(click, .58f);
                return;
            }
            var clip = library.Effect(id);
            if (clip == null) Debug.LogWarning($"Missing game sound '{id}'. Refresh the audio library.");
            else if (effects.volume > 0) effects.PlayOneShot(clip, id == "Sell Item_Room" ? 2f : 1f);
        }

        internal void PickUp(FurnitureKind kind, Vector2Int size) => PlaySwing();
        internal void PickUp(PlacedItem item) => PlaySwing();
        internal void PickUp(BuildTool tool) => PlaySwing();

        internal Func<PlacedItem, bool> TryAnimateDrop;
        internal void PlaySwing()
        {
            var clip = library.Effect("Item Swing");
            if (clip != null && effects.volume > 0) effects.PlayOneShot(clip, .66f);
        }

        internal void PlayLanding()
        {
            var clip = library.Effect("Item Place");
            if (clip != null) effects.PlayOneShot(clip);
        }

        void PlaceItem(PlacedItem item)
        {
            if (TryAnimateDrop?.Invoke(item) == true) return;
            PlayLanding();
        }
        void PlaceStructure(BuildTool tool) => PlayLanding();

        internal void BindGrid(TileGrid next)
        {
            if (grid != null)
            {
                grid.ItemPlaced -= PlaceItem;
                grid.StructurePlaced -= PlaceStructure;
            }
            grid = next;
            if (grid == null) return;
            grid.ItemPlaced += PlaceItem;
            grid.StructurePlaced += PlaceStructure;
        }

        public void Dispose()
        {
            BindGrid(null);
            if (output != null) UnityEngine.Object.Destroy(output);
            if (player != null) UnityEngine.Object.Destroy(player);
        }
    }
}
