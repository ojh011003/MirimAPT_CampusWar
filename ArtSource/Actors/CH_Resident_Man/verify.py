from pathlib import Path
import bpy as b, sys
def snapshot(path):
 b.ops.wm.open_mainfile(filepath=str(path))
 result={}
 for o in b.data.objects:
  if o.type=='MESH':
   m=o.data
   result[o.name]=([(v.co[:],[(g.group,g.weight) for g in v.groups]) for v in m.vertices],[p.vertices[:] for p in m.polygons],[l.uv[:] for l in m.uv_layers.active.data])
  if o.type=='ARMATURE':
   result[o.name]=[(x.name,x.parent.name if x.parent else '',[r[:] for r in x.matrix_local],x.tail_local[:]) for x in o.data.bones]
 for a in b.data.actions:
  result[a.name]=[(f.data_path,f.array_index,[(k.co[:],k.handle_left[:],k.handle_right[:],k.interpolation) for k in f.keyframe_points]) for layer in a.layers for strip in layer.strips for bag in strip.channelbags for f in bag.fcurves]
 for im in b.data.images:
  if im.name.startswith(('Jacket','Sneakers','Yarn')):result[im.name]=im.packed_file.data
 for key in ['Jacket','Sneakers','Zip']:
  tree=b.data.materials[key].node_tree
  result[key+'Shader']=[(n.name,[(i.name,tuple(i.default_value) if hasattr(i.default_value,'__iter__') or hasattr(i.default_value,'__len__') else i.default_value) for i in n.inputs if hasattr(i,'default_value')]) for n in tree.nodes]
 return result
old=snapshot(sys.argv[-2]);new=snapshot(sys.argv[-1])
assert old==new,[k for k in old if old[k]!=new[k]]
print('MATCH',list(old))
for key in ['Skin','Hair','Brows','Eyes']:
 for n in b.data.materials[key].node_tree.nodes:
  if n.type=='TEX_IMAGE':
   assert n.image.packed_file
   print(key,n.image.name,n.image.size[:],n.image.colorspace_settings.name)

