"""Capture identical orthographic views, plus data for UV-space baking."""
from pathlib import Path
import sys, bpy as b, numpy as np
from mathutils import Vector
home=Path(__file__).resolve().parent
tmp=home.parents[2]/'Temp/ManFace'
tmp.mkdir(exist_ok=True,parents=True)
mode=sys.argv[-1]
sc=b.context.scene
if mode=='apply':
 exec((home/'shaders.py').read_text(encoding='utf8'))
 sys.exit(0)
if mode=='before':
 for im in b.data.images:
  if im.packed_file and im.name.startswith(('Skin','Hair','Brows','Eyes')):
   (tmp/im.name).write_bytes(im.packed_file.data)
 for k in ('Skin','Hair','Brows','Eyes'):
  o=b.data.objects[k];me=o.data;me.calc_loop_triangles()
  verts=np.array([v.co[:] for v in me.vertices]);uv=np.array([l.uv[:] for l in me.uv_layers.active.data])
  tris=np.array([tr.vertices[:] for tr in me.loop_triangles]);loops=np.array([tr.loops[:] for tr in me.loop_triangles])
  normals=np.array([v.normal[:] for v in me.vertices])
  np.savez(tmp/(k+'.npz'),v=verts[tris],uv=uv[loops],norm=normals[tris],ids=tris)
  print(k,verts.min(0),verts.max(0),flush=True)
cam=sc.camera
sc.render.engine='CYCLES';sc.cycles.samples=18;sc.cycles.use_denoising=True;sc.cycles.seed=0
sc.render.resolution_percentage=100;sc.render.use_persistent_data=True
sc.render.resolution_x=896;sc.render.resolution_y=1024
cam.data.type='ORTHO'
lights=[o for o in sc.objects if o.type=='LIGHT']
def aim(o,at):o.rotation_euler=(Vector(at)-o.location).to_track_quat('-Z','Y').to_euler()
sc.world.color=(.072,.078,.093)
for o,loc,power,size,c in zip(lights,[(-1.2,-1.7,2.6),(1.9,-1.3,1.94),(.7,1.1,2.55)],[82,31,46],[1.25,1.4,.9],[(1,.904,.824),(.87,.94,1),(.89,.925,1)]):
 o.location=loc;o.data.energy=power;o.data.size=size;o.data.color=c;aim(o,(0,0,1.61))
for title,where,target,span in [('Face',(0,-3,1.606),(0,0,1.606),.28),('Angle',(1.92,-2.6,1.74),(0,.009,1.604),.302),('Profile',(-3,-.38,1.636),(0,.02,1.605),.297),('Eyes',(.39,-2,1.63),(.024,-.069,1.604),.119),('Night',(-1.22,-2.8,1.682),(0,0,1.563),.412)]:
 if mode=='quick' and title not in ('Face','Angle'):continue
 if title=='Night':
  sc.world.color=(.009,.014,.021)
  for o,c,p in zip(lights,[(1,.8,.55),(.45,.7,1),(.68,.92,1)],[14,8,12]):
   o.data.energy=p;o.data.color=c
  lights[0].location=(-.62,-.79,2.74);lights[0].data.size=.42;aim(lights[0],target)
 cam.location=where;aim(cam,target);cam.data.ortho_scale=span
 sc.render.filepath=str(tmp/(mode+title+'.png'));b.ops.render.render(write_still=True)

