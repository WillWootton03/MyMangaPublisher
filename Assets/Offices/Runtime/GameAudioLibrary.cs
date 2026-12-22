using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Only the curated folder is included in the runtime library.
    public sealed class GameAudioLibrary : ScriptableObject
    {
        [Serializable]
        public struct Track
        {
            public string title;
            public string period;
            public AudioClip clip;
        }

        public const string Folder = "Assets/GameAssets/Audio/My Sounds";
        public const string Songs = Folder + "/My Songs";
        public Track[] personalTracks = Array.Empty<Track>();
        public AudioClip[] effects = Array.Empty<AudioClip>();
        Dictionary<string, AudioClip> byId;

        public AudioClip Effect(string id)
        {
            if (byId == null)
            {
                byId = new Dictionary<string, AudioClip>(StringComparer.Ordinal);
                foreach (var clip in effects)
                    if (clip != null) byId.Add(clip.name, clip);
            }
            return byId.TryGetValue(id, out var result) ? result : null;
        }

        void OnValidate() => byId = null;
    }
}
