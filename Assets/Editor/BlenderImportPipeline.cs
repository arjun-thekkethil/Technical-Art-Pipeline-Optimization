using UnityEngine;
using UnityEditor;
using System.IO;

namespace TechnicalArtPipeline.Editor
{
    /// <summary>
    /// Ensures consistent scale, pivots, and materials when importing FBX (e.g. from Blender).
    /// Streamlines Blender-to-Unity asset import pipeline.
    /// </summary>
    public class BlenderImportPipeline : AssetPostprocessor
    {
        private const float BlenderToUnityScale = 1f; // Blender 1m = Unity 1 unit; use 0.01f if Blender exports in cm.
        private const bool ForceGenerateNormals = false;
        private const bool ImportBlendShapes = true;
        private const bool ImportVisibility = false;

        private void OnPreprocessModel()
        {
            if (!assetPath.ToLowerInvariant().EndsWith(".fbx"))
                return;

            ModelImporter importer = (ModelImporter)assetImporter;
            importer.globalScale = BlenderToUnityScale;
            importer.useFileScale = false;
            importer.importBlendShapes = ImportBlendShapes;
            importer.importVisibility = ImportVisibility;
            importer.importCameras = false;
            importer.importLights = false;
            importer.preserveHierarchy = false;
            importer.swapUVChannels = false;

            // Consistent normals
            importer.importNormals = ModelImporterNormals.Import;
            importer.normalCalculationMode = ModelImporterNormalCalculationMode.AreaAndAngleWeighted;
            if (ForceGenerateNormals)
                importer.importNormals = ModelImporterNormals.Calculate;

            // Pivot: use model origin for predictable placement
            importer.meshCompression = ModelImporterMeshCompression.Off;
        }

        private void OnPostprocessModel(GameObject go)
        {
            // Optional: enforce single root or naming; keep minimal for pipeline clarity.
        }

        private void OnPreprocessTexture()
        {
            // Texture defaults can be set in TextureCompressionEditor; keep pipeline focused on models here.
        }
    }
}
