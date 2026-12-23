using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MyMangaPublisher.Offices;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Editor
{
    public static class AudioLibraryBuilder
    {
        const string PathToLibrary = "Assets/Offices/Resources/GameAudioLibrary.asset";

        [MenuItem("Tools/My Manga Publisher/Refresh Audio Library")]
        public static void Refresh()
        {
            var tracks = new List<GameAudioLibrary.Track>();
            var effects = new List<AudioClip>();
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var paths = AssetDatabase.FindAssets("t:AudioClip", new[] { GameAudioLibrary.Folder })
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p, StringComparer.Ordinal);
            foreach (var path in paths)
            {
                if (!path.StartsWith(GameAudioLibrary.Songs + "/", StringComparison.Ordinal))
                {
                    var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                    if (!ids.Add(clip.name)) throw new InvalidDataException("Duplicate sound name in " + path);
                    effects.Add(clip);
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
                var title = Path.GetFileNameWithoutExtension(path).Split('_')[0];
                tracks.Add(new GameAudioLibrary.Track {
                    title = ObjectNames.NicifyVariableName(title),
                    period = "My Music",
                    clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path)
                });
            }

            var library = AssetDatabase.LoadAssetAtPath<GameAudioLibrary>(PathToLibrary);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<GameAudioLibrary>();
                AssetDatabase.CreateAsset(library, PathToLibrary);
            }

            library.inboxChime = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/FreeSounds/music_box_chime_quick.wav");
            library.personalTracks = tracks.ToArray();
            library.effects = effects.ToArray();
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssetIfDirty(library);
            Debug.Log($"My Sounds library saved with {tracks.Count} songs and {effects.Count} effects.");
        }
    }
}
