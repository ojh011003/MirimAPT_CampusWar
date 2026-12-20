# Blender 5.3: blender -b --factory-startup -t 3 --python-exit-code 1 -P make_key.py
import bpy as b, math, pathlib
from math import sin,cos,pi
from mathutils import Vector, Matrix
assert b.app.background
out=pathlib.Path(__file__).parent
b.ops.object.select_all(action='SELECT')
b.ops.object.delete(use_global=False)
colors=dict(ABS=('24272B',0,.43),Rubber=('101317',0,.66),Nickel=('C4C3B8',.82,.28),Groove=('6A6961',.72,.39),Bezel=('757B80',.68,.29),Button=('383C40',0,.51),Print=('E3E4DB',0,.35),Red=('A62121',.12,.27),Tag=('E1A336',.04,.44),Paper=('F1E5BE',0,.59))
mats={}
for name,(c,m,r) in colors.items():
 mat=b.data.materials.new(name)
 mat.use_nodes=True
 rgb=tuple((a/255)**2.2 for a in bytes.fromhex(c))+(1,)
 bs=next(t for t in mat.node_tree.nodes if t.type=='BSDF_PRINCIPLED')
 bs.inputs['Base Color'].default_value=rgb
 bs.inputs['Metallic'].default_value=m
 bs.inputs['Roughness'].default_value=r
 mat.diffuse_color=rgb;mat.metallic=m;mat.roughness=r
 mats[name]=mat
(out/'palette.txt').write_text('\n'.join(f'{n} {v[0]} {v[1]} {1-v[2]:.3f}' for n,v in colors.items()))
tr=Matrix.Identity(4)
def finish(obj,mat,bevel=0):
 obj.data.materials.append(mats[mat])
 obj.matrix_world=tr@obj.matrix_world
 if bevel:
  mod=obj.modifiers.new('Rim','BEVEL');mod.width=bevel;mod.segments=3
  mod.harden_normals=True
  obj.modifiers.new('Normals','WEIGHTED_NORMAL')
 return obj
def poly(mat,points,z,h,bevel=0):
 n=len(points)
 if sum(x*points[(i+1)%n][1]-y*points[(i+1)%n][0] for i,(x,y) in enumerate(points))<0:points=points[::-1]
 data=b.data.meshes.new(mat)
 data.from_pydata([(x,y,t) for t in (z-h/2,z+h/2) for x,y in points],[],[tuple(reversed(range(n))),tuple(range(n,n*2))]+[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)])
 data.update()
 o=b.data.objects.new(mat,data);b.context.collection.objects.link(o)
 return finish(o,mat,bevel)
def pad(mat,x,y,z,w,d,h,r,bv=.1):
 p=[]
 for k,(a,c) in enumerate([(1,1),(-1,1),(-1,-1),(1,-1)]):
  for j in range(7):
   t=pi*(k+j/6)/2
   p.append((x+a*(w/2-r)+r*cos(t),y+c*(d/2-r)+r*sin(t)))
 poly(mat,p,z,h,bv)
def disk(mat,x,y,z,r,h,bv=.1):
 poly(mat,[(x+r*cos(i*pi/16),y+r*sin(i*pi/16)) for i in range(32)],z,h,bv)
def tube(mat,pts,r):
 v=[];f=[]
 for i,p in enumerate(pts):
  d=(Vector(pts[min(i+1,len(pts)-1)])-Vector(pts[max(0,i-1)])).normalized()
  u=d.cross(Vector((0,0,1)) if abs(d.z)<.95 else Vector((0,1,0))).normalized()
  w=d.cross(u)
  for j in range(8):
   v.append(Vector(p)+r*(u*cos(j*pi/4)+w*sin(j*pi/4)))
   if i:f.append(((i-1)*8+j,(i-1)*8+(j+1)%8,i*8+(j+1)%8,i*8+j))
 data=b.data.meshes.new(mat);data.from_pydata(v,[],f+[tuple(reversed(range(8))),tuple(range(len(v)-8,len(v)))])
 data.update();o=b.data.objects.new(mat,data);b.context.collection.objects.link(o);finish(o,mat)
def ring(mat,x,y,z,r,wire,angle=0):
 b.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=wire,major_segments=48,minor_segments=10,location=(x,y,z),rotation=(angle,0,0))
 o=b.context.object
 for f in o.data.polygons:f.use_smooth=True
 finish(o,mat)
# Two-part remote with a satin seam and a brushed tip
pad('Rubber',0,0,0,63,34,3.8,13,.7)
pad('Bezel',0,0,0,63.25,34.25,1.15,13,.24)
for s in [-1,1]:
 pad('ABS',0,0,s*4,63,34,6.8,13,2.45)
pad('Bezel',-1,0,7.26,48,26,1,9,.32)
pad('Rubber',-1,0,7.71,46.6,24.5,.9,8,.36)
for index,x in enumerate([-15,0,14]):
 pad('Button',x,0,8.44,13.1,20.4,1.7,5,.77)
 if index<2:
  pad('Print',x-1,0,9.32,5,7,.16,.92,.045)
  disk('Rubber',x-.6,0,9.43,.82,.08,.02)
  pad('Rubber',x-1.6,0,9.43,1.9,.64,.08,.22,.015)
  off=0 if index==0 else -2
  tube('Print',[(x+1,2.24,9.33),(x+3,2.24,9.33)]+[(x+3+2.24*sin(q*pi/16),2.24*cos(q*pi/16),9.33) for q in range(1,17)]+[(x+1-off,-2.24,9.33)],.43)
 else:
  poly('Print',[(x-2.4,-1.8),(x-.3,-1.8),(x+2.45,-4),(x+2.45,4),(x-.3,1.8),(x-2.4,1.8)],9.33,.12,.03)
  for k in [0,1]:
   tube('Print',[(x+4+k+cos(t*.21),sin(t*.21)*3,9.35) for t in range(-4,5)],.25)
disk('Rubber',26,0,7.37,1.45,.34)
disk('Red',26,0,7.59,1,.33)
pad('Red',0,-16.85,3.18,12,1.55,3.5,.65,.29)
for i in range(5):pad('Rubber',-5+2.5*i,0,-7.41,.68,14,.18,.28,.05)
for x in [-23,23]:
 disk('Rubber',x,0,-7.32,2.5,.28)
 disk('Groove',x,0,-7.55,1.78,.26)
 pad('Rubber',x,0,-7.7,2.5,.48,.1,.16,.02)
# Notched metal blade, milled channels
pad('Groove',32,0,0,7,15,6,1.4,.65)
pad('Nickel',35,0,0,5,13,4.4,.85,.37)
edge=[(36,5.05),(45,5.05),(47,3.1),(50,3.1),(52,5.05),(54,5.05),(56,2.8),(58,2.8),(60,4.35),(62,4.35),(64,3.1),(67,5.05),(69,5.05),(72,2.65),(75,4.8),(78,4.8),(82,1.7)]
poly('Nickel',edge+[(x,-y) for x,y in reversed(edge)],0,2.6,.28)
for s in [-1,1]:
 pad('Groove',57,0,s*1.31,41,2.2,.14,.95,.045)
 pad('Nickel',57,-.65,s*1.41,40,.62,.12,.24,.03)
 pad('Bezel',58,1.96,s*1.31,39,.45,.12,.18,.03)
# Split ring and numbered sleeve
ring('Bezel',-32,0,0,4.9,1.55,pi/2)
ring('Nickel',-48,0,.93,14,1)
ring('Nickel',-48,0,-.93,14,1)
ring('Groove',-64,0,0,4.5,1,pi/2)
tr=Matrix.Translation((-66,0,0))@Matrix.Rotation(.46,4,'Z')
pad('Tag',-17,0,0,35,17,3.8,4,.76)
disk('Groove',-3.4,0,1.9,2.2,.32)
disk('Rubber',-3.4,0,2.1,1.45,.13)
pad('Groove',-19.4,0,1.91,26,13,.43,1.9,.15)
pad('Paper',-19.4,0,2.17,24.9,11.8,.31,1.55,.13)
font=b.data.fonts.load('C:/Windows/Fonts/malgunbd.ttf')
b.ops.object.text_add(location=(-19.4,0,2.35))
o=b.context.object;o.data.body='07';o.data.align_x='CENTER';o.data.align_y='CENTER';o.data.font=font;o.data.size=11;o.data.extrude=.048
finish(o,'Ink' if 'Ink' in mats else 'ABS')
b.ops.object.select_all(action='SELECT')
b.context.view_layer.objects.active=o
b.ops.object.convert(target='MESH')
b.ops.object.join()
o=b.context.object;o.name='MirimCarKey';o.data.name='MirimCarKey'
b.ops.object.transform_apply(location=True,rotation=True,scale=True)
o.data.transform(Matrix.Scale(.001,4))
b.ops.object.mode_set(mode='EDIT')
b.ops.mesh.select_all(action='SELECT')
b.ops.uv.smart_project(island_margin=.004)
b.ops.object.mode_set(mode='OBJECT')
b.context.view_layer.update()
print('Size',o.dimensions[:],len(o.data.polygons))
b.ops.wm.save_as_mainfile(filepath=str(out/'MirimCarKey.blend'))
b.ops.export_scene.fbx(filepath=str(out/'MirimCarKey.fbx'),use_selection=True,object_types={'MESH'},use_mesh_modifiers=True,add_leaf_bones=False,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_anim=False)
