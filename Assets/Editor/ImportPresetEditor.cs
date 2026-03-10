using UnityEngine;
using UnityEditor;
using System.Linq;

namespace TechnicalArtPipeline.Editor
{
    /// <summary>
    /// Apply consistent scale, pivot, and material settings to selected models (FBX).
    /// Part of the Blender-to-Unity pipeline for consistent scale and pivots.
    /// </summary>
    public class ImportPresetEditor : EditorWindow
    {
        private float _globalScale = 1f;
        private bool _applyToSelection = true;
        private bool _createMaterialSlots = true;

        [MenuItem("Technical Art/Apply Import Preset")]
        public static void ShowWindow()
        {
            var w = GetWindow<ImportPresetEditor>("Import Preset");
            w.minSize = new Vector2(320, 180);
        }

        private void OnGUI()
        {
            GUILayout.Label("Blender / FBX Import Preset", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            _globalScale = EditorGUILayout.FloatField("Global scale", _globalScale);
            _applyToSelection = EditorGUILayout.Toggle("Apply to selected assets", _applyToSelection);
            _createMaterialSlots = EditorGUILayout.Toggle("Ensure material slots", _createMaterialSlots);

            EditorGUILayout.Space(8);
            if (GUILayout.Button("Apply to Selected FBX"))
                ApplyToSelection();
        }

        private void ApplyToSelection()
        {
            var paths = Selection.objects
                .Where(o => o != null)
                .Select(AssetDatabase.GetAssetPath)
                .Where(p => !string.IsNullOrEmpty(p) && p.ToLowerInvariant().EndsWith(".fbx"))
                .Distinct()
                .ToArray();
            if (paths.Length == 0)
            {
                Debug.LogWarning("Select one or more FBX assets in the Project window.");
                return;
            }
            ApplyToPaths(paths);
        }

        private void ApplyToPaths(string[] paths)
        {
            int count = 0;
            foreach (string path in paths)
            {
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null) continue;

                importer.globalScale = _globalScale;
                importer.useFileScale = false;
                if (_createMaterialSlots)
                    importer.importMaterial = ModelImporterMaterialImportLocation.InPrefab;
                importer.SaveAndReimport();
                count++;
            }
            Debug.Log($"[Technical Art] Applied import preset to {count} FBX asset(s).");
        }
    }
}
