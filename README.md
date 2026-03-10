# Technical Art Pipeline Optimization | Unity & Blender 2024

A **Blender-to-Unity asset pipeline** with consistent scale, pivots, and materials; reusable animation controllers; build-size reduction tools; and documented performance guidelines.

## Highlights

- **Blender–Unity import pipeline** – AssetPostprocessor and editor tools for consistent scale, pivots, and material assignment on import.
- **Animation** – Reusable Animator Controller templates and state-machine optimization for mobile (fewer states, clear transitions).
- **Build size** – Texture compression presets and shader variant cleanup to reduce build size.
- **Documentation** – Performance guidelines and best-practice integration workflows.

## Requirements

- **Unity 2021.3 LTS** or **2022.3 LTS**
- **Blender 4.x** or **3.6+** (for export presets; pipeline works with any FBX source)

## Project Structure

```
Assets/
├── Editor/           # Import pipeline, texture compression, shader cleanup
├── Documentation/    # Performance guidelines, Blender→Unity workflow
├── Animations/       # Controller templates, state machine notes
├── Scripts/          # Optional runtime helpers
Blender/              # Export presets / scripts for Blender
```

## Quick Start

1. Open the project in Unity.
2. **Import pipeline:** Place FBX (or other 3D) in `Assets/Art/Models`; use **Technical Art > Apply Import Preset** or rely on the post-processor for scale/pivot/material.
3. **Textures:** Select textures → **Technical Art > Texture Compression (Mobile)**.
4. **Shaders:** **Technical Art > Shader Variant Report** to find unused variants before build.
5. Read **Assets/Documentation/** for workflows and performance guidelines.

## Key Tools (Technical Art menu)

| Tool | Purpose |
|------|--------|
| **Apply Import Preset** | Apply consistent scale, pivot, and material settings to selected models. |
| **Blender Import Pipeline** | Configure default FBX import (scale factor, normals, materials). |
| **Texture Compression (Mobile)** | Set ASTC/ETC2 and max size for selected textures. |
| **Shader Variant Report** | List shaders and variant count; strip or document for smaller builds. |
| **Animation Controller Optimizer** | Report on animator parameters and state count (mobile audit). |

## Documentation

- [Performance Guidelines](Assets/Documentation/PerformanceGuidelines.md)
- [Blender to Unity Workflow](Assets/Documentation/BlenderToUnityWorkflow.md)
- [Integration Best Practices](Assets/Documentation/IntegrationBestPractices.md)

## License

Portfolio / demo use.
