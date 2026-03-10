# Integration Best Practices

Best-practice integration workflows for technical art: reusing controllers, controlling build size, and keeping the pipeline consistent.

## Reusable Animation Controllers

- **One controller, many prefabs:** Use the same Animator Controller asset on multiple prefabs (e.g. same character type) to reduce duplication and variant count.
- **Parameters:** Keep a small set of parameters (e.g. Speed, Trigger names); use hash or enum in code for consistency.
- **Layers:** Use layers for override (e.g. upper body) rather than duplicating full state machines.
- **Mobile:** Use **Technical Art > Animation Controller Optimizer** to audit state count, parameters, and transitions; keep numbers low.

## State Machine Optimization (Mobile)

- Prefer **fewer states** and **fewer transitions** to reduce runtime and build cost.
- Use **Any State** sparingly; prefer explicit transitions from specific states.
- **Exit time:** Disable when not needed to avoid unnecessary delay.
- **Transition duration:** Short (e.g. 0.1–0.2 s) for snappy response; longer only where needed.
- Share **animation clips** across states where motion is identical.

## Texture and Build Size

- **Texture Compression (Mobile):** Run on all runtime textures; set max size (e.g. 1024) per asset type.
- **Atlases:** Combine UI or small sprites into atlases to reduce draw calls and build size.
- **Shader variants:** Run **Technical Art > Shader Variant Report**; remove unused shaders and use Project Settings > Graphics > Shader stripping to reduce build size.
- **Build report:** After a build, inspect size by category (textures, meshes, shaders) and trim as needed.

## Pipeline Consistency

- **Naming:** Consistent naming for meshes, materials, and anims (e.g. `Char_Name_Action`).
- **Folders:** Clear structure (e.g. Art/Models, Art/Materials, Animations/Controllers).
- **Import once:** Rely on the Blender–Unity pipeline so re-imports keep scale/pivot/materials consistent; avoid manual overrides unless necessary.
- **Document:** Keep Performance Guidelines and this workflow in version control so the team can follow the same steps.

## Version Control

- Commit **Editor scripts** and **Documentation** so pipeline and guidelines are reproducible.
- Avoid committing **Library/** and **Temp/**; use .gitignore.
- Prefer **prefab and controller assets** in the repo so others get the same setup.
