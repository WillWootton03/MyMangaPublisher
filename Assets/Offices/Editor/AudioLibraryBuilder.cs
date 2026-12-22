using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Editor
{
    public static class AudioLibraryBuilder
    {
        const string PathToLibrary = "Assets/Offices/Resources/GameAudioLibrary.asset";
        const string Personal = "Assets/GameAssets/Audio/My Sounds/My Songs/";
        const string Music = "Assets/GameAssets/Audio/Music/";

        [MenuItem("Tools/My Manga Publisher/Refresh Audio Library")]
        public static void Refresh()
        {
            var songs = new List<GameAudioLibrary.Track>();
            var personal = new List<GameAudioLibrary.Track>();
            var effects = new List<AudioClip>();
            var ids = new HashSet<string>();
            var paths = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/GameAssets" })
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p, StringComparer.Ordinal);
            foreach (var path in paths)
            {
                bool isPersonal = path.StartsWith(Personal, StringComparison.Ordinal);
                if (!isPersonal && !path.StartsWith(Music, StringComparison.Ordinal))
                {
                    var effect = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                    if (!ids.Add(GameAudioLibrary.EffectId(effect.name)))
                        throw new InvalidDataException("Duplicate sound ID for " + path);
                    effects.Add(effect);
                    continue;
                }

                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                var settings = importer.defaultSampleSettings;
                if (settings.loadType != AudioClipLoadType.Streaming)
                {
                    settings.loadType = AudioClipLoadType.Streaming;
                    importer.defaultSampleSettings = settings;
                    importer.SaveAndReimport();
                }
                if (isPersonal)
                {
                    string title = Path.GetFileNameWithoutExtension(path).Split('_')[0];
                    personal.Add(new GameAudioLibrary.Track {
                        title = ObjectNames.NicifyVariableName(title),
                        period = "My Music",
                        clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path)
                    });
                    continue;
                }

                // Example filename: 1980s_Music_First_Issue_day.wav
                var name = Path.GetFileNameWithoutExtension(path);
                int end = name.LastIndexOf('_');
                int marker = name.IndexOf("_Music_", StringComparison.Ordinal);
                int start = marker + "_Music_".Length;
                if (marker <= 0 || end <= start || name.Substring(end + 1) is not ("day" or "night"))
                    throw new InvalidDataException("Expected decade_Music_title_day or _night for " + path);

                songs.Add(new GameAudioLibrary.Track {
                    title = name.Substring(start, end - start).Replace('_', ' '),
                    period = name.Substring(0, marker) + "  /  " + name.Substring(end + 1).ToUpperInvariant(),
                    clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path)
                });
            }

            var library = AssetDatabase.LoadAssetAtPath<GameAudioLibrary>(PathToLibrary);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<GameAudioLibrary>();
                AssetDatabase.CreateAsset(library, PathToLibrary);
            }
            library.tracks = songs.OrderBy(song => song.period, StringComparer.Ordinal).ToArray();
            library.personalTracks = personal.ToArray();
            library.effects = effects.ToArray();
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssetIfDirty(library);
            Debug.Log($"Audio library saved with {personal.Count} personal tracks, {songs.Count} decade tracks and {effects.Count} effects.");
        }
    }
}
