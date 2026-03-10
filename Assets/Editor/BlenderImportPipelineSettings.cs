using UnityEngine;
using UnityEditor;

namespace TechnicalArtPipeline.Editor
{
    /// <summary>
    /// Configure default FBX import settings for the Blender-to-Unity pipeline
    /// (scale factor, normals, materials). Use with AssetPostprocessor or Apply Import Preset.
    /// </summary>
    public class BlenderImportPipelineSettings : EditorWindow
    {
        private float _scaleFactor = 1f;
        private int _normalSource = 0; // 0=Import, 1=Calculate
        private bool _importBlendShapes = true;
        private bool _readOnlyFromPipeline = true;

        [MenuItem("Technical Art/Blender Import Pipeline Settings")]
        public static void ShowWindow()
        {
            var w = GetWindow<BlenderImportPipelineSettings>("Pipeline Settings");
            w.minSize = new Vector2(300, 160);
        }

        private void OnGUI()
        {
            GUILayout.Label("Default FBX (Blender) Import", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            _scaleFactor = EditorGUILayout.FloatField("Scale factor", _scaleFactor);
            _normalSource = EditorGUILayout.Popup("Normals", _normalSource, new[] { "Import", "Calculate" });
            _importBlendShapes = EditorGUILayout.Toggle("Import blend shapes", _importBlendShapes);
            _readOnlyFromPipeline = EditorGUILayout.Toggle("Pipeline controls new imports", _readOnlyFromPipeline);

            EditorGUILayout.HelpBox(
                "BlenderImportPipeline.cs applies these concepts on import. Use 'Apply Import Preset' to re-apply to selected FBX.",
                MessageType.Info);
        }
    }
}
