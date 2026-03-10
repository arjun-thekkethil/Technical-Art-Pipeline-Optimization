# Blender to Unity Workflow

Streamlined workflow for bringing Blender 2024 (or 3.6+) assets into Unity with consistent scale, pivots, and materials.

## 1. Blender Setup

- **Units:** Metric, scale 1.0 (1 Blender unit = 1 m). Match Unity’s 1 unit = 1 m.
- **Origin:** Place object origin where you want the pivot in Unity (e.g. base of character, center of prop).
- **Apply transforms:** Before export, apply Scale (Ctrl+A > Scale) so mesh is in world scale and origin is correct.

## 2. Export from Blender (FBX)

- **File > Export > FBX.**
- **Scale:** 1.00 (or match pipeline; see below).
- **Forward / Up:** -Z Forward, Y Up (Unity default).
- **Apply Transform:** Export with “Apply Transform” so scale/origin are baked.
- **Geometry:** Normals exported; Tangents can be generated in Unity if needed.
- **Armature:** If animated, export with “Bake Anim” and desired sample rate (e.g. 30 fps).

Optional: use the provided **Blender/export_fbx_preset.py** (or the Export FBX dialog presets) to keep settings consistent.

## 3. Unity Import Pipeline

This project uses:

- **BlenderImportPipeline.cs** – Runs on FBX import and sets:
  - Global scale (e.g. 1.0)
  - Normals import/calculation
  - No file scale (use our scale)
  - Blend shapes / visibility as needed

- **Technical Art > Apply Import Preset** – Select FBX in Project, run to re-apply scale and material import (e.g. “In Prefab”) for consistency.

- **Technical Art > Blender Import Pipeline Settings** – View/defaults for scale factor and normals (pipeline applies these on import).

## 4. Materials

- In Blender, use a simple naming or single material per mesh if you want 1:1 in Unity.
- In Unity, either:
  - Let FBX create materials in the prefab, then replace with project materials, or
  - Use “Use External Materials” and assign a shared material in an import preset or post-process.

## 5. Pivots

- Pivot is defined by the mesh origin in Blender at export time.
- For correct pivot: set origin in Blender (Object > Set Origin) and Apply Scale before exporting.

## Checklist

- [ ] Blender: Units = Metric, scale 1.
- [ ] Blender: Origin set and transforms applied before export.
- [ ] Blender: FBX export scale 1, -Z Forward, Y Up.
- [ ] Unity: Pipeline or “Apply Import Preset” applied to new FBX.
- [ ] Unity: Materials assigned or updated as per project standards.
