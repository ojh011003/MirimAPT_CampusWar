import bpy as b,pathlib
from mathutils import Vector
s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=6;s.cycles.use_denoising=True
s.render.resolution_x=820;s.render.resolution_y=320;s.render.resolution_percentage=100
s.world.node_tree.nodes.get('Background').inputs[0].default_value=(.38,.42,.48,1)
s.world.node_tree.nodes.get('Background').inputs[1].default_value=.56
at=Vector((-.006,-.005,0))
def orient(o):o.rotation_euler=(at-o.location).to_track_quat('-Z','Y').to_euler()
b.ops.object.camera_add(location=(.015,-.16,.40));cam=b.context.object;orient(cam);s.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=.205;cam.data.clip_start=.005
for p,w in [((-.05,.11,.18),1.5),((.09,-.09,.11),.45)]:
 b.ops.object.light_add(type='AREA',location=p);l=b.context.object;orient(l);l.data.energy=w;l.data.size=.14
b.ops.mesh.primitive_plane_add(size=2,location=(0,0,-.010));m=b.data.materials.new('ground');m.diffuse_color=(.125,.143,.157,1);b.context.object.data.materials.append(m)
s.render.filepath=str(pathlib.Path(__file__).parent/'Preview.png')
b.ops.render.render(write_still=True)