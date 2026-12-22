using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public enum AudioChannel { Effects, UI, Music, Ambiance }
    public sealed class OfficeAudio : IDisposable
    {
        TileGrid grid;
        readonly GameAudioLibrary library;
        readonly GameAudioLibrary.Track[] playlist;
        const float EffectGain = 4f;
        const double DuckHold = .06, DuckRelease = .15;
        double duckEnd;
        int musicPercent = 100;
        internal const int DefaultAmbiance = 80;
        int ambiancePercent = DefaultAmbiance;
        readonly OfficeOutput output;
        readonly ProximityLoop officeLoop, natureLoop;
        readonly GameObject player;
        readonly AudioSource music, effects, ui, floorCue, pageCue;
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
            var ambience = library.Effect("Office Sounds");
            if (ambience != null) officeLoop = new ProximityLoop(player, ambience);
            var nature = library.Effect("Basic Nature Ambiance");
            if (nature != null) natureLoop = new ProximityLoop(player, nature);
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

        internal void MixAmbiance(bool active, float indoor, float officeVolume)
        {
            float gain = active ? AmbianceLevel : 0;
            officeLoop?.Set(gain * indoor * officeVolume);
            natureLoop?.Set(gain * (1f - indoor));
        }

        public int GetVolume(AudioChannel channel) => channel switch
        {
            AudioChannel.Music => musicPercent,
            AudioChannel.Ambiance => ambiancePercent,
            _ => Mathf.RoundToInt(ChannelSource(channel).volume * 100f)
        };

        public void SetVolume(AudioChannel channel, int percent)
        {
            percent = Mathf.Clamp(percent, 0, 100);
            if (channel == AudioChannel.Music) musicPercent = percent;
            else if (channel == AudioChannel.Ambiance) ambiancePercent = percent;
            else ChannelSource(channel).volume = percent / 100f;
            if (channel == AudioChannel.UI) pageCue.volume = floorCue.volume = ui.volume;
            if (channel == AudioChannel.Music || duckEnd > 0) ApplyMusicLevel();
        }

        // Only duck for audible gameplay cues. Preserve the player's slider during the dip.
        void ApplyMusicLevel()
        {
            double remaining = duckEnd - AudioSettings.dspTime;
            if (remaining <= 0 || effects.volume == 0) duckEnd = 0;
            float duck = duckEnd == 0 ? 0 : Mathf.Clamp01((float)(remaining / DuckRelease));
            music.volume = musicPercent / 100f * (1f - .5f * effects.volume * duck);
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
            if (duckEnd > 0) ApplyMusicLevel();
            if (!HasMusic || Paused || AudioListener.pause) return;
            // A stream can still be opening on the first frame.
            if (music.isPlaying) started = true;
            else if (started) Next();
        }

        // The single page turn is quieter than the book flip. Match their average levels.
        internal void PlayMonthRecap(bool opening) =>
            PlayPage(opening ? "End of Month" : "End of Month Reverse", 2.3f);

        internal void PlayNewOffice() => PlayPage("New Office", 1f);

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
            // Reuse two page turns as short swishes. Replace the previous cue
            // when the direction changes, rather than stacking several takes.
            floorCue.Stop();
            if (ui.volume <= 0) return;
            floorCue.clip = library.Effect(step > 0 ? "page_turn_02" : "page_turn_03");
            if (floorCue.clip == null) return;
            floorCue.pitch = step > 0 ? 1.5f : 1.35f;
            floorCue.Play();
        }

        public void PlayEffect(string id)
        {
            var clip = library.Effect(id);
            if (clip == null)
            {
                Debug.LogWarning($"Missing game sound '{id}'. Refresh the audio library.");
                return;
            }
            if (id.StartsWith("ui_", StringComparison.Ordinal))
            {
                ui.PlayOneShot(clip);
                return;
            }
            if (effects.volume > 0 && music.isPlaying)
            {
                duckEnd = AudioSettings.dspTime + DuckHold + DuckRelease;
                ApplyMusicLevel();
            }
            effects.PlayOneShot(clip, EffectGain);
        }

        static bool Large(FurnitureKind kind, Vector2Int size) =>
            size.x > 1 || size.y > 1 || kind is FurnitureKind.Fridge or FurnitureKind.Oven or
                FurnitureKind.Dishwasher or FurnitureKind.WaterCooler or FurnitureKind.VendingMachine or
                FurnitureKind.BathroomLocker;

        // The library has two takes per size. Reserve the first for pickup
        // and the second for the drop, including when repositioning an item.
        internal void PickUp(FurnitureKind kind, Vector2Int size) => PickUp(Large(kind, size));
        internal void PickUp(PlacedItem item) => PickUp(item.Kind, item.Placement.Size);
        internal void PickUp(BuildTool tool) => PickUp(tool != BuildTool.Window);
        void PickUp(bool large) => PlayEffect(large ? "place_large_01" : "place_small_01");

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
            Place(Large(item.Kind, item.Placement.Size));
        }
        void PlaceStructure(BuildTool tool) => Place(tool != BuildTool.Window);
        void Place(bool large) => PlayEffect(large ? "place_large_02" : "place_small_02");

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
