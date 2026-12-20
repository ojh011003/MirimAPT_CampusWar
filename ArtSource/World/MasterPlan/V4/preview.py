import bpy as b, sys
s=b.context.scene
def view(name,file):
 s.camera=b.data.objects[name];s.render.filepath='//'+file+'.png';b.ops.render.render(write_still=True)
if 'night' in sys.argv:
 pref=b.context.preferences.addons['cycles'].preferences
 try:
  pref.compute_device_type='OPTIX';pref.get_devices()
  for d in pref.devices:d.use=d.type=='OPTIX'
  if any(d.use for d in pref.devices):s.cycles.device='GPU'
 except Exception as e:print(e)
 s.cycles.samples=24
 for n in sys.argv[sys.argv.index('night')+1:]:view(n,n)
else:
 s.render.engine='BLENDER_WORKBENCH'
 s.display.shading.color_type='MATERIAL';s.display.shading.show_cavity=True
 s.display.shading.show_shadows=True;s.view_settings.exposure=0
 s.render.resolution_x=1200;s.render.resolution_y=780
 view('Main','Front');view('Side','Side')
 s.render.resolution_x=1080;s.render.resolution_y=1080
 b.data.objects['Plan'].data.ortho_scale=66
 view('Plan','Site')
 for c in b.data.collections:
  if '/' in c.name and c.name[0]=='1' and not c.name.endswith('1F'):c.hide_render=True
 s.render.resolution_x=1500;s.render.resolution_y=460
 view('Floor','Units')
 for c in b.data.collections:
  if c.name in ['101','102','103','Ground']:c.hide_render=True
 s.render.resolution_x=1080;s.render.resolution_y=1080
 view('Plan','Basement')
