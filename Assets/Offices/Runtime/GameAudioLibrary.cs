using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // One set of references for the Editor and standalone builds. WAV files stay in GameAssets.
    public sealed class GameAudioLibrary : ScriptableObject
    {
        [Serializable]
        public struct Track
        {
            public string title;
            public string period;
            public AudioClip clip;
        }

        [Range(0, 1)] public float musicVolume = .22f;
        [Range(0, 1)] public float effectsVolume = .8f;
        public Track[] tracks = Array.Empty<Track>();
        public AudioClip[] effects = Array.Empty<AudioClip>();
        Dictionary<string, AudioClip> byId;

        public static string EffectId(string name)
        {
            const string shared = "Shared_Sound_", ui = "Shared_UISound_";
            if (name.StartsWith(shared, StringComparison.Ordinal)) return name.Substring(shared.Length);
            if (name.StartsWith(ui, StringComparison.Ordinal)) return "ui_" + name.Substring(ui.Length);
            return name;
        }

        public AudioClip Effect(string id)
        {
            if (byId == null)
            {
                byId = new Dictionary<string, AudioClip>(StringComparer.Ordinal);
                foreach (var clip in effects)
                    if (clip != null) byId.Add(EffectId(clip.name), clip);
            }
            return byId.TryGetValue(id, out var result) ? result : null;
        }

        void OnValidate() => byId = null;
    }
}
