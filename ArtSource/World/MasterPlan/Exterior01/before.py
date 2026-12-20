import bpy as b, pathlib,random,math
from mathutils import Vector as V
from math import sin,cos,pi
assert b.app.background and pathlib.Path(b.data.filepath).name=='Mirim_V4.blend'
out=pathlib.Path(__file__).resolve().parent
s=b.context.scene
pref=b.context.preferences.addons['cycles'].preferences
try:
 pref.compute_device_type='OPTIX';pref.get_devices()
 if any(i.type=='OPTIX' for i in pref.devices):
  for i in pref.devices:i.use=i.type=='OPTIX'
  s.cycles.device='GPU'
except Exception:pass
def view(name,pos,aim,lens,width,samples):
 c=b.data.objects['West'];s.camera=c;c.location=pos;c.rotation_euler=(V(aim)-V(pos)).to_track_quat('-Z','Y').to_euler();c.data.lens=lens
 s.render.resolution_x=width;s.render.resolution_y=width*9//16;s.cycles.samples=samples
 s.render.filepath=str(out/(name+'.png'))
 b.ops.render.render(write_still=True)
view('Gate',(-5,-17,1.62),(-16.92,-1,4.8),22,800,5)
view('Front',(-2,-2,1.62),(-16.92,-1,4.4),20,800,5)