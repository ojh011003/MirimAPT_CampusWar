import bpy as b,pathlib
assert b.app.background
d=pathlib.Path(__file__).resolve().parent
def moving():
 return {o.name:tuple(o.location) for o in b.context.scene.objects if 'motion' in o or 'hinge' in o}
v4=moving()
b.ops.wm.open_mainfile(filepath=str(d/'Mirim_Exterior01.blend'))
assert v4==moving() and len(v4)>100
s=b.context.scene
assert s.camera.name=='Approach'
print('Moving pivots unchanged',len(v4),'added polygons',sum(len(o.data.polygons) for o in b.data.collections['Exterior 01'].objects if o.type=='MESH'))
for name in ['Entrance','Approach','Courtyard','Guard']:
 im=b.data.images.load(str(d/(name+'.png')))
 print(name,tuple(im.size))
 assert im.size[0]==(1280 if name=='Guard' else 1600)
print('OK')
