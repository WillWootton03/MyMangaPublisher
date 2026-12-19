using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public enum AudioChannel { Effects, UI, Music }
    public sealed class OfficeAudio : IDisposable
    {
        TileGrid grid;
        readonly GameAudioLibrary library;
        const float EffectGain = 4f;
        const double DuckHold = .06, DuckRelease = .15;
        double duckEnd;
        int musicPercent = 100;
        readonly OfficeOutput output;
        readonly GameObject player;
        readonly AudioSource music, effects, ui, floorCue;
        bool started;

        public int TrackIndex { get; private set; }
        public bool Paused { get; private set; }
        public bool HasMusic => library.tracks.Length > 0;
        public GameAudioLibrary.Track Current => HasMusic ? library.tracks[TrackIndex] : default;
        public float Progress => music.clip == null ? 0 : Mathf.Clamp01(music.time / music.clip.length);

        internal OfficeAudio(GameObject host, TileGrid grid, GameAudioLibrary library)
        {
            this.library = library;
            var listener = UnityEngine.Object.FindAnyObjectByType<AudioListener>();
            if (listener == null) listener = host.AddComponent<AudioListener>();
            // A listener filter cannot share its GameObject with the sources it processes.
            output = listener.gameObject.AddComponent<OfficeOutput>();
            player = new GameObject("Office Audio");
            player.transform.SetParent(host.transform, false);
            music = Source();
            effects = Source();
            ui = Source();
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

        public int GetVolume(AudioChannel channel) =>
            channel == AudioChannel.Music ? musicPercent : Mathf.RoundToInt(ChannelSource(channel).volume * 100f);

        public void SetVolume(AudioChannel channel, int percent)
        {
            percent = Mathf.Clamp(percent, 0, 100);
            if (channel == AudioChannel.Music) musicPercent = percent;
            else ChannelSource(channel).volume = percent / 100f;
            if (channel == AudioChannel.UI) floorCue.volume = ui.volume;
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
            int count = library.tracks.Length;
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

        void PlaceItem(PlacedItem item) => Place(Large(item.Kind, item.Placement.Size));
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
