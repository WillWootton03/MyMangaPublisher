using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The inbox cue is a single explicit reference outside the curated music and effects folders.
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
        public AudioClip inboxChime;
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
