# Performance Guidelines

Technical art guidelines for mobile and consistent performance in Unity projects using assets from Blender (or other DCC tools).

## Target: Mobile

- **Frame budget:** 16.6 ms per frame (60 FPS); 33 ms for 30 FPS.
- **Draw calls:** Aim for < 100 per frame on mid-range devices; use batching and atlases.
- **Triangles:** Keep visible tris per frame reasonable (e.g. < 100k for complex scenes).
- **Textures:** Compress all textures (ASTC/ETC2); cap resolution (e.g. 1024 or 2048) unless needed.
- **Shaders:** Prefer few variants; use Shader Stripping and avoid unnecessary keywords.
- **Animations:** Reuse Animator Controllers; keep state count and transition count low.

## Asset Pipeline

1. **Scale:** One consistent scale from DCC to Unity (e.g. 1 unit = 1 m). Apply via import preset.
2. **Pivots:** Export with predictable pivot (e.g. origin or foot); fix in Blender before export if needed.
3. **Materials:** Use a small set of shared materials; assign in pipeline or at import.
4. **LODs:** Provide LODs for large meshes; use Unity LOD Group and culling.

## Build Size

- **Textures:** Use Technical Art > Texture Compression (Mobile) on all runtime textures.
- **Shaders:** Run Shader Variant Report; remove unused shaders/variants and use stripping.
- **Models:** Prefer FBX with compression; avoid unnecessary blend shapes or extra meshes.
- **Audio:** Compress and use appropriate load type (Streaming vs Decompress).

## Profiling

- Use **Window > Analysis > Profiler** for CPU/GPU and memory.
- Use **Window > Analysis > Frame Debugger** for overdraw and draw-call inspection.
- Use **Window > Analysis > Build Report** (or equivalent) to audit build size.

## References

- [Blender to Unity Workflow](BlenderToUnityWorkflow.md)
- [Integration Best Practices](IntegrationBestPractices.md)
