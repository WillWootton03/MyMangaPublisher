using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Background music and game events have independent playback and volume.
    public sealed class OfficeAudio : IDisposable
    {
        readonly TileGrid grid;
        readonly GameAudioLibrary library;
        readonly AudioSource music, effects;
        bool started;

        public int TrackIndex { get; private set; }
        public bool Paused { get; private set; }
        public bool HasMusic => library.tracks.Length > 0;
        public GameAudioLibrary.Track Current => HasMusic ? library.tracks[TrackIndex] : default;
        public float Progress => music.clip == null ? 0 : Mathf.Clamp01(music.time / music.clip.length);

        internal OfficeAudio(GameObject host, TileGrid grid, GameAudioLibrary library)
        {
            this.grid = grid;
            this.library = library;
            if (UnityEngine.Object.FindAnyObjectByType<AudioListener>() == null)
                host.AddComponent<AudioListener>();
            music = Source(library.musicVolume);
            effects = Source(library.effectsVolume);
            grid.ItemPlaced += PlaceItem;
            grid.StructurePlaced += PlaceStructure;
            if (HasMusic) SelectTrack(0);

            AudioSource Source(float volume)
            {
                var source = host.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0;
                source.volume = volume;
                return source;
            }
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
            if (!HasMusic || Paused || AudioListener.pause) return;
            // A stream can still be opening on the first frame.
            if (music.isPlaying) started = true;
            else if (started) Next();
        }

        public void PlayEffect(string id)
        {
            var clip = library.Effect(id);
            if (clip != null) effects.PlayOneShot(clip);
            else Debug.LogWarning($"Missing game sound '{id}'. Refresh the audio library.");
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

        public void Dispose()
        {
            grid.ItemPlaced -= PlaceItem;
            grid.StructurePlaced -= PlaceStructure;
            if (music != null) UnityEngine.Object.Destroy(music);
            if (effects != null) UnityEngine.Object.Destroy(effects);
        }
    }
}
