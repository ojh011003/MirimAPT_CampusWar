import bpy,pathlib,json
assert bpy.app.background
d=pathlib.Path(__file__).resolve().parent
assert pathlib.Path(bpy.data.filepath)==d/'Mirim_Exterior01.blend'
bpy.ops.object.select_all(action='DESELECT')
colors={}
for o in bpy.data.collections['Exterior 01'].objects:
 if o.type!='MESH': continue
 o.select_set(True)
 m=o.active_material
 colors[m.name]=list(m.diffuse_color[:3])
(d/'colors.json').write_text(json.dumps(colors))
bpy.ops.export_scene.fbx(filepath=str(d/'Exterior01.fbx'),use_selection=True,object_types={'MESH'},apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_anim=False,use_mesh_modifiers=True,mesh_smooth_type='FACE')
