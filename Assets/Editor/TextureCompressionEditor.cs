using UnityEngine;
using UnityEditor;
using System.Linq;

namespace TechnicalArtPipeline.Editor
{
    /// <summary>
    /// Reduce build size via texture compression. Sets mobile-friendly formats
    /// (ASTC/ETC2) and max size for selected textures.
    /// </summary>
    public class TextureCompressionEditor : EditorWindow
    {
        private int _maxSize = 1024;
        private int _maxSizeIndex = 3; // 1024
        private static readonly int[] MaxSizeOptions = { 256, 512, 1024, 2048, 4096 };
        private bool _applyToSelection = true;

        [MenuItem("Technical Art/Texture Compression (Mobile)")]
        public static void ShowWindow()
        {
            var w = GetWindow<TextureCompressionEditor>("Texture Compression");
            w.minSize = new Vector2(340, 200);
        }

        private void OnEnable()
        {
            _maxSize = MaxSizeOptions[Mathf.Clamp(_maxSizeIndex, 0, MaxSizeOptions.Length - 1)];
        }

        private void OnGUI()
        {
            GUILayout.Label("Mobile Texture Compression", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            _maxSizeIndex = EditorGUILayout.Popup("Max size", _maxSizeIndex, new[] { "256", "512", "1024", "2048", "4096" });
            _maxSize = MaxSizeOptions[_maxSizeIndex];
            _applyToSelection = EditorGUILayout.Toggle("Apply to selected textures", _applyToSelection);

            EditorGUILayout.HelpBox(
                "Sets max size and platform overrides for Android (ASTC) / iOS (ASTC). Use on selected texture assets.",
                MessageType.Info);

            EditorGUILayout.Space(6);
            if (GUILayout.Button("Apply to Selected Textures"))
                ApplyToSelection();
        }

        private void ApplyToSelection()
        {
            var paths = Selection.objects
                .Where(o => o != null)
                .Select(AssetDatabase.GetAssetPath)
                .Where(p => !string.IsNullOrEmpty(p))
                .Distinct()
                .ToArray();

            var texturePaths = paths.Where(p =>
            {
                var t = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                return t != null || p.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) ||
                       p.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase) ||
                       p.EndsWith(".tga", System.StringComparison.OrdinalIgnoreCase);
            }).ToArray();

            if (texturePaths.Length == 0)
            {
                Debug.LogWarning("Select one or more texture assets (e.g. PNG, JPG) in the Project window.");
                return;
            }

            int count = 0;
            foreach (string path in texturePaths)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                importer.maxTextureSize = _maxSize;
                importer.textureCompression = TextureImporterCompression.Compressed;

                var android = importer.GetPlatformTextureSettings("Android");
                android.overridden = true;
                android.format = TextureImporterFormat.ASTC_6x6;
                android.maxTextureSize = _maxSize;
                importer.SetPlatformTextureSettings(android);

                var ios = importer.GetPlatformTextureSettings("iPhone");
                ios.overridden = true;
                ios.format = TextureImporterFormat.ASTC_6x6;
                ios.maxTextureSize = _maxSize;
                importer.SetPlatformTextureSettings(ios);

                importer.SaveAndReimport();
                count++;
            }
            Debug.Log($"[Technical Art] Applied mobile texture compression to {count} texture(s). Max size: {_maxSize}.");
        }
    }
}
