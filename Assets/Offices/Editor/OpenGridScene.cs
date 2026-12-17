using UnityEditor;
using UnityEditor.SceneManagement;

namespace MyMangaPublisher.Offices.Editor
{
    static class OpenGridScene
    {
        [MenuItem("Tools/My Manga Publisher/Office Grid")]
        static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene("Assets/Offices/Scenes/OfficeGrid.unity");
        }

        [MenuItem("Tools/My Manga Publisher/Office Grid", true)]
        static bool CanOpen() => !EditorApplication.isPlayingOrWillChangePlaymode;
    }
}
