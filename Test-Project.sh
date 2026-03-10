#!/usr/bin/env bash
# Run from project root to verify Technical Art Pipeline structure and references.
# For full tests, open in Unity and use Technical Art menu tools.

set -e
ROOT="$(cd "$(dirname "$0")" && pwd)"
cd "$ROOT"
FAILED=0
PASSED=0

pass() { echo "  PASS: $1"; ((PASSED++)) || true; }
fail() { echo "  FAIL: $1"; ((FAILED++)) || true; }

echo "=== Technical Art Pipeline project checks ==="
echo ""

for dir in Assets Assets/Editor Assets/Documentation Assets/Animations Assets/Art Assets/Art/Models Blender ProjectSettings Packages; do
  if [[ -d "$dir" ]]; then pass "Directory: $dir"; else fail "Missing: $dir"; fi
done

for script in BlenderImportPipeline ImportPresetEditor BlenderImportPipelineSettings TextureCompressionEditor ShaderVariantCleanup AnimationControllerOptimizer; do
  if grep -ql "class $script" Assets/Editor/*.cs 2>/dev/null; then pass "Editor: $script"; else fail "Missing: $script"; fi
done

if grep -q "namespace TechnicalArtPipeline.Editor" Assets/Editor/*.cs 2>/dev/null; then pass "Namespace TechnicalArtPipeline.Editor"; else fail "Namespace"; fi

for doc in PerformanceGuidelines BlenderToUnityWorkflow IntegrationBestPractices; do
  if [[ -f "Assets/Documentation/${doc}.md" ]]; then pass "Doc: $doc"; else fail "Doc: $doc"; fi
done

if [[ -f "Blender/export_fbx_preset.py" ]] && grep -q "export_scene.fbx" Blender/export_fbx_preset.py; then
  pass "Blender export script"
else
  fail "Blender export script"
fi

if [[ -f "README.md" ]] && grep -q "Technical Art Pipeline" README.md; then pass "README.md"; else fail "README.md"; fi

echo ""
echo "--- Result: $PASSED passed, $FAILED failed ---"
if [[ $FAILED -gt 0 ]]; then exit 1; fi
echo "Project structure OK. Open in Unity and use Technical Art menu for tools."
exit 0
