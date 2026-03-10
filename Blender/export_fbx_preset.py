# Blender 4.x / 3.6+ script: export FBX with preset for Unity pipeline
# Usage: Run from Blender (Scripting workspace) or add to File > Export > Export FBX
# Ensures consistent scale (1.0), -Z Forward / Y Up, and applied transforms for Unity import.

import bpy
import os

# Preset: match BlenderToUnityWorkflow.md
EXPORT_SCALE = 1.0
FORWARD_AXIS = '-Z'
UP_AXIS = 'Y'
APPLY_UNIT_SCALE = True
APPLY_TRANSFORMS = True
BAKE_ANIM = True
ANIM_FPS = 30

def export_fbx_unity(filepath):
    bpy.ops.export_scene.fbx(
        filepath=filepath,
        use_selection=False,
        global_scale=EXPORT_SCALE,
        apply_unit_scale=APPLY_UNIT_SCALE,
        apply_scale_options='FBX_SCALE_NONE',
        axis_forward=FORWARD_AXIS,
        axis_up=UP_AXIS,
        bake_anim=BAKE_ANIM,
        bake_anim_use_all_bones=BAKE_ANIM,
        bake_anim_step=1.0 / ANIM_FPS if BAKE_ANIM else 1.0,
        bake_anim_simplify_factor=0.0,
        path_mode='AUTO',
        embed_textures=False,
    )

if __name__ == "__main__":
    # Example: export to desktop or prompt
    blend_path = bpy.data.filepath
    if blend_path:
        base = os.path.splitext(blend_path)[0]
        out = base + ".fbx"
    else:
        out = os.path.expanduser("~/Desktop/export.fbx")
    export_fbx_unity(out)
    print("Exported:", out)
