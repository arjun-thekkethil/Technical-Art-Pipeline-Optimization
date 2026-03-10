using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
namespace TechnicalArtPipeline.Editor
{
    /// <summary>
    /// Shader variant report and cleanup to reduce build size. Lists shaders and variant counts;
    /// use with Build Report or Strip variant collections for smaller builds.
    /// </summary>
    public class ShaderVariantCleanup : EditorWindow
    {
        private Vector2 _scroll;
        private List<ShaderEntry> _shaders = new List<ShaderEntry>();
        private bool _dirty = true;

        private struct ShaderEntry
        {
            public string Name;
            public int VariantCount;
            public string Path;
        }

        [MenuItem("Technical Art/Shader Variant Report")]
        public static void ShowWindow()
        {
            var w = GetWindow<ShaderVariantCleanup>("Shader Variant Report");
            w.minSize = new Vector2(420, 280);
        }

        private void OnGUI()
        {
            GUILayout.Label("Shader Variant Report", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Lists shaders in the project. Use Build Report (Window > Analysis > Build Report) and " +
                "Edit > Project Settings > Graphics > Shader stripping to reduce build size.",
                MessageType.Info);
            EditorGUILayout.Space(4);

            if (GUILayout.Button("Refresh") || _dirty)
            {
                Refresh();
                _dirty = false;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var e in _shaders.OrderByDescending(x => x.VariantCount))
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(e.Name, GUILayout.Width(220));
                EditorGUILayout.LabelField($"Variants: {e.VariantCount}", GUILayout.Width(100));
                if (GUILayout.Button("Select", GUILayout.Width(50)))
                {
                    var shader = AssetDatabase.LoadAssetAtPath<Shader>(e.Path);
                    if (shader != null) Selection.activeObject = shader;
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(6);
            if (GUILayout.Button("Open Graphics Settings (Shader Stripping)"))
                SettingsService.OpenProjectSettings("Project/Graphics");
        }

        private void Refresh()
        {
            _shaders.Clear();
            var guids = AssetDatabase.FindAssets("t:Shader");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
                if (shader == null) continue;
                int count = GetVariantCount(shader);
                _shaders.Add(new ShaderEntry
                {
                    Name = shader.name,
                    VariantCount = count,
                    Path = path
                });
            }
        }

        private static int GetVariantCount(Shader shader)
        {
            try
            {
                return ShaderUtil.GetVariantCount(shader, true);
            }
            catch
            {
                return 0;
            }
        }
    }
}
