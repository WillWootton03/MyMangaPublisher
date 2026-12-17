using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Names.Editor
{
    public sealed class NameGeneratorWindow : EditorWindow
    {
        private readonly NameGenerator generator = new NameGenerator();
        private Gender gender;
        private PersonName result;
        private bool familyFirst = true;

        [MenuItem("Tools/My Manga Publisher/Name Generator")]
        public static void Open()
        {
            var window = GetWindow<NameGeneratorWindow>("Name Generator");
            window.minSize = new Vector2(340, 230);
        }

        private void OnEnable() => result = generator.Generate(gender);

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Japanese name generator", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            gender = (Gender)EditorGUILayout.EnumPopup("Gender", gender);
            if (EditorGUI.EndChangeCheck()) result = generator.Generate(gender);
            familyFirst = EditorGUILayout.Toggle("Family name first", familyFirst);
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("First name", result.FirstName);
            EditorGUILayout.LabelField("Last name", result.LastName);
            var display = familyFirst ? result.FamilyNameFirst : result.ToString();
            EditorGUILayout.SelectableLabel(display, EditorStyles.boldLabel, GUILayout.Height(24));
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Generate name", GUILayout.Height(28))) result = generator.Generate(gender);
                if (GUILayout.Button("Copy", GUILayout.Width(75), GUILayout.Height(28)))
                    EditorGUIUtility.systemCopyBuffer = display;
            }
        }
    }
}
