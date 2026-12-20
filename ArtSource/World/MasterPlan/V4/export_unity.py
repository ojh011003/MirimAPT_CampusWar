import bpy, pathlib, csv
src=pathlib.Path(__file__).resolve().parent
assert bpy.app.background and pathlib.Path(bpy.data.filepath).resolve()==src/'Mirim_V4.blend'
dest=src.parents[3]/'Assets/World/Models'
dest.mkdir(parents=True,exist_ok=True)
with (src/'Lights.csv').open('w',newline='') as fp:
 writer=csv.writer(fp)
 for o in bpy.context.scene.objects:
  if o.type=='LIGHT' and o.data.type=='POINT':
   writer.writerow([round(v,5) for v in [*o.location,*o.data.color,o.data.energy]])
  if o.type=='MESH':
   o.name=o.name.replace('/','-')
   # Keep the pivot at each hinge while baking the Blender axis conversion.
   if o.name.startswith(('101-','102-','103-')) and '_Leaf' in o.name and 'Roof' not in o.name:
    assert o.location.length>0 and abs(o.rotation_euler.z)<.001
bpy.ops.export_scene.fbx(filepath=str(dest/'MirimV4.fbx'),object_types={'MESH'},apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_anim=False,use_mesh_modifiers=True,mesh_smooth_type='FACE')

