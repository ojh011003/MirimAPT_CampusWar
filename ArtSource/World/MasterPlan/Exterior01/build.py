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
def view(name,c,pos,aim,lens,width,samples):
 s.camera=c;c.location=pos;c.rotation_euler=(V(aim)-V(pos)).to_track_quat('-Z','Y').to_euler();c.data.lens=lens
 s.render.resolution_x=width;s.render.resolution_y=width*9//16;s.cycles.samples=samples
 s.render.filepath=str(out/(name+'.png'))
 b.ops.render.render(write_still=True)
random.seed(10104)
U=random.uniform
col=b.data.collections.new('Exterior 01');s.collection.children.link(col)
def mat(name,rgb,rough=.55,metal=0,glow=0):
 m=b.data.materials.new(name);m.use_nodes=True
 m.diffuse_color=(*rgb,1)
 p=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
 for k,v in [('Base Color',m.diffuse_color),('Roughness',rough),('Metallic',metal),('Emission Color',m.diffuse_color),('Emission Strength',glow)]:p.inputs[k].default_value=v
 return m
for key,rgb in dict(Bark=(.066,.044,.033),Earth=(.033,.022,.014),Ochre=(.46,.19,.018),Olive=(.115,.125,.019),GoldLeaf=(.62,.355,.034),Fern=(.043,.079,.026),Dry=(.25,.089,.014)).items():mat(key,rgb)
mat('Aluminium',(.36,.38,.37),.29,.76)
mat('Opal',(.78,.87,.7),.34,0,3)
mat('Amber',(.95,.49,.16),.36,0,2.4)
dry=b.data.materials['Tile'].copy();dry.name='Dry floor'
for obj in s.objects:
 if obj.type=='MESH' and obj.active_material==b.data.materials['Tile'] and not obj.name.startswith('Ground/Paving'):obj.active_material=dry
for key in ['Tile','RedPaver','Tar','Concrete','Cream','Jade','Stone','Bark','Earth','Ink','Zinc']:
 m=b.data.materials[key];t=m.node_tree;L=t.links.new
 p=next(n for n in t.nodes if n.type=='BSDF_PRINCIPLED')
 def node(k,x,y):
  a=t.nodes.new('ShaderNode'+k);a.location=(x,y);return a
 v=node('NewGeometry',-1520,-690).outputs['Position']
 def noise(vec,f,x,y):
  n=node('TexNoise',x,y);L(vec,n.inputs[0]);n.inputs['Scale'].default_value=f;n.inputs['Detail'].default_value=5;return n.outputs[0]
 wet=key in ('Tile','RedPaver','Tar')
 a=node('VectorMath',-1300,-700);a.operation='MULTIPLY';L(v,a.inputs[0]);a.inputs[1].default_value=(1,1,1) if wet else (3,3,.29)
 n=noise(a.outputs[0],.74,-1060,-650)
 ramp=node('ValToRGB',-780,-650);L(n,ramp.inputs[0])
 for e,f,j in zip(ramp.color_ramp.elements,(.42,.58),((.12,.56) if wet else (.37,.73))):
  e.position=f;e.color=(j,j,j,1)
 L(ramp.outputs[0],p.inputs['Roughness'])
 a=node('MixRGB',-420,-950);a.blend_type='MULTIPLY';a.inputs[0].default_value= .66
 base=p.inputs['Base Color']
 if base.links:L(base.links[0].from_socket,a.inputs[1])
 else:a.inputs[1].default_value=m.diffuse_color
 L(ramp.outputs[0],a.inputs[2]);L(a.outputs[0],base)
 fine=noise(v,105 if wet else 56,-900,-1160)
 bump=node('Bump',-170,-630);L(fine,bump.inputs['Height']);bump.inputs['Distance'].default_value=.002;bump.inputs['Strength'].default_value=.32
 if p.inputs['Normal'].links:
  old=p.inputs['Normal'].links[0].from_socket;old.node.inputs['Distance'].default_value=.005;old.node.inputs['Strength'].default_value=.68
  L(old,bump.inputs['Normal'])
 L(bump.outputs[0],p.inputs['Normal'])
 if wet:
  p.inputs['Coat Weight'].default_value=.29;L(ramp.outputs[0],p.inputs['Coat Roughness'])
for o in list(s.objects):
 if o.name.startswith('Ground/Planting_'):b.data.objects.remove(o,do_unlink=True)
 elif o.type=='LIGHT':
  if o.data.type=='SUN':o.data.energy=.32;o.data.color=(.4,.61,1)
  elif 'amber' in o.name:o.data.energy*=1.32
  elif 'ice' in o.name:o.data.color=(.57,.89,.94)
  elif 'Entry' in o.name:o.data.energy*=1.55
 elif o.type=='MESH' and o.name.startswith(('101/','Ground/RampFence','Ground/Lamps')) and 'Leaf' not in o.name:
  mod=o.modifiers.new('Edge highlights','BEVEL');mod.width=.006;mod.segments=2;mod.use_clamp_overlap=False;mod.harden_normals=True
bg=next(n for n in s.world.node_tree.nodes if n.type=='BACKGROUND')
bg.inputs[0].default_value=(.018,.035,.081,1);bg.inputs[1].default_value=.39
s.view_settings.exposure=1.19
from mathutils import Matrix as M
parts={}
def area(n,x=0,y=0,r=0):
 global tag,R,P
 tag=n;R=M.Rotation(r,3,'Z');P=V((x,y,0))
def geo(v,f,m,n):
 a,d=parts.setdefault((tag,n,m),([],[]));i=len(a)
 a.extend([R@V(p)+P for p in v]);d.extend([tuple(j+i for j in face) for face in f])
def box(x,y,z,w,d,h,m='Stone',name='Solid',a=0):
 rot=M.Rotation(a,3,'X')
 geo([V((x,y,z))+rot@V((i*w/2,j*d/2,k*h/2)) for k in (-1,1) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]],[(3,2,1,0),(4,5,6,7)]+[(i,(i+1)%4,(i+1)%4+4,i+4) for i in range(4)],m,name)
def trim(x,y,z,w,d,h,m):box(x,y,z,w,d,h,m,'Art')
def rod(p,q,r,m='Ink',n='Art',end=None):
 a=V(p);c=V(q);t=(c-a).to_track_quat('Z','Y').to_matrix()
 geo([u+t@V((v*cos(i*pi/5),v*sin(i*pi/5),0)) for u,v in [(a,r),(c,end if end else r)] for i in range(10)],[tuple(reversed(range(10))),tuple(range(10,20))]+[(i,(i+1)%10,(i+1)%10+10,i+10) for i in range(10)],m,n)
def leaf(p,l,m):
 a=U(0,2*pi);u=V((cos(a),sin(a),U(-.7,.5)))*l;v=V((-sin(a),cos(a),U(-.5,.5)))*l*.51
 pts=[p,p+u*.48+v,p+u,p+u*.48-v,p+u*.54+V((0,0,l*.13))]
 if p.z<.02:
  for j,t in enumerate(pts):t.z=.007 if j!=4 else .016
 geo(pts,[(0,1,4),(1,2,4),(2,3,4),(3,0,4)],m,'Foliage')
def jitter(r):return V((U(-r,r),U(-r,r),U(-r,r)))
def branch(p,axis,r,depth):
 q=p+axis
 rod(p,q,r,'Bark','Limbs',r*.62)
 if depth:
  for i in range(3):
   a=2.094*i+U(-.55,.55);direction=axis.normalized()*.64+V((cos(a),sin(a),U(-.28,.85)))
   branch(p+axis*U(.55,1),direction.normalized()*axis.length*U(.54,.81),r*.56,depth-1)
 else:
  for j in range(22):
   leaf(q+jitter(.21),U(.06,.15),random.choice(['Ochre','GoldLeaf',tone,tone,'Dry']))
for i,(x,y) in enumerate([(-15.18,-11),(-14.81,5),(-10,8),(-3.88,6),(7.3,14.2),(15,4),(16,-7),(7.7,-16.89),(25,-20.6),(-18.4,-20.77)]):
 area('Tree%02d'%i,x,y);tone=random.choice(['Olive','GoldLeaf','Dry'])
 trim(0,0,.09,1.86,1.86,.18,'Earth')
 for k in [-1,1]:
  for j in range(4):
   trim(k*.95,j*.5-.75,.12,.1,.494,.24,'Stone');trim(j*.47-.705,k*.95,.12,.465,.1,.24,'Stone')
 p=V((0,0,.16))
 for j in range(9):
  a=j*2.4;q=p+V((U(-.105,.105),U(-.105,.105),U(.57,.8)))
  rod(p,q,.186-.017*j,'Bark','Limbs',.17-.017*j)
  if j>=3:
   for k in range(2):
    h=a+k*2.67;branch(q,V((cos(h),sin(h),U(.52,1.26)))*U(.74,1.17),.069,3)
  p=q
 for j in range(190):
  p=V((U(-.91,.91),U(-.91,.91),.18))
  for k in range(8):
   u=V((U(-.14,.14),U(-.14,.14),U(.09,.42)))
   geo([p,p+u*.6+V((.014,.008,.04)),p+u,p+u*.6-V((.014,.008,-.04))],[(0,1,2,3)],random.choice(['Olive','Fern','Fern']),'Grass')
 for j in range(250):
  a=U(0,6.28);r=U(1,3.55);u,v=r*cos(a),r*sin(a)
  if -13.5<x+u<-8.8 and y+v< -3:continue
  leaf(V((u,v,.009)),U(.05,.14),random.choice(['Dry','Ochre','GoldLeaf']))
area('101 Details',-16.92,-1,pi/2)
for f in range(6):
 z=.8+3*f
 for k in (-1,1):
  trim(k*9.4,-.021,z-.03,15.2,.055,.054,'Stone')
  for u in [1.9,6.88,11.86,16.84]:
   trim(k*u,-.026,z+1.39,.194,.06,2.84,'Stone')
  for u in [6.68,16.59]:
   x=k*u
   rod((x,-.132,z-.28),(x,-.132,z+2.72),.061,'Zinc')
   for h in [.31,2.43]:
    rod((x,-.132,z+h),(x,-.132,z+h+.07),.073,'Aluminium')
    trim(x,-.051,z+h,.22,.105,.032,'Ink')
 if f and f!=4:
  for x in [-.93,0,.93]:trim(x,-.017,z+1.75,.042,.084,1.16,'Aluminium')
  for h in [1.19,1.97,2.31]:trim(0,-.02,z+h,1.92,.095,.048,'Aluminium')
  trim(0,-.08,z+1.165,2.08,.19,.05,'Stone')
  if f in (1,3):trim(.45,.118,z+1.57,.86,.019,.72,'Amber')
for k in [-1,1]:
 trim(0,-2.045,3.29+k*.24,3.65,.145,.034,'Aluminium')
 trim(k*1.818,-.985,3.38,.052,2,.285,'Jade')
 for j in range(5):
  for h in range(3):trim(k*(.9+.33*h),-.109,1.365+j*.19,.19,.016,.026,'Ink')
 for x in [1.1,1.59]:
  trim(k*x,-.123,2.67,.37,.035,.52,'Ink')
  trim(k*x,-.147,2.67,.33,.021,.48,'White')
  for j in range(9):trim(k*x,-.16,2.854-j*.042,U(.13,.29),.006,.024 if not j else .007,'Blue' if j==0 else 'Stone')
for x,y in [(-7.96,-14),(-7,4),(10,-9),(13,7),(-2.65,12.92),(2,-18),(-15,9),(22.6,-20.5)]:
 area('Lantern',x,y)
 for z,r,h in [(0,.164,.13),(.13,.115,.54),(.67,.126,.038),(3.85,.12,.11),(3.96,.238,.055),(4.4,.246,.055),(4.67,.062,.099)]:
  rod((0,0,z),(0,0,z+h),r,'Ink')
 for j in range(6):
  a=j*pi/3;rod((.222*cos(a),.222*sin(a),4),(.222*cos(a),.222*sin(a),4.43),.012,'Ink')
area('Channel')
for j in range(16):
 y=-2.6+j*.2
 trim(-14.82,y,.004,.144,.198,.007,'Zinc')
 for k in range(6):trim(-14.82,y-.08+.032*k,.008,.105,.015,.003,'Ink')
mat('Haze',(.021,.031,.052),.85,0,.21)
mat('Distant',(.64,.43,.21),.6,0,.65)
area('Skyline')
for x,y,z in [(-54,46,27),(-33,52,21),(-10,64,38),(18,58,26),(-62,15,30)]:
 trim(x,y,z*.5,18,11,z,'Haze')
 trim(x+2,y,z+1,5,5,2,'Haze')
 for j in range(1,int(z/3)):
  for i in range(6):
   if U(0,1)<.19:trim(x-7.5+i*3,y-5.55,j*3,1.46,.12,1.15,'Distant')
  for i in range(4):
   if U(0,1)<.22:trim(x+9.04,y-3.9+i*2.6,j*3,.1,1.3,1,'Distant')
for (group,part,m),(v,f) in parts.items():
 mesh=b.data.meshes.new(group+' '+part+' '+m);mesh.from_pydata(v,[],f);mesh.update()
 o=b.data.objects.new(mesh.name,mesh);col.objects.link(o);mesh.materials.append(b.data.materials[m])
 if part=='Art':
  mod=o.modifiers.new('Edge radius','BEVEL');mod.width=.002;mod.segments=2
 if part=='Foliage':o.visible_shadow=True
assert len([o for o in s.objects if 'hinge' in o])>0
b.context.preferences.filepaths.save_version=0
# Retain V4 camera transforms and create separate views.
def shot(name,*args):
 c=b.data.objects['West'].copy();c.data=c.data.copy();c.name=name;col.objects.link(c)
 view(name,c,*args)
shot('Guard',(-6.5,-19.5,1.62),(-16.92,-1,6.4),23,1280,12)
shot('Approach',(-3.3,-12.7,1.62),(-16.92,-1,6.35),21,1600,24)
shot('Entrance',(-5.4,-.35,1.62),(-16.92,-1,3.12),22,1600,24)
shot('Courtyard',(-2.3,2.1,1.62),(-16.92,-1,4.85),21,1600,24)
s.camera=b.data.objects['Approach']
s.render.filepath='//Preview.png'
b.ops.wm.save_as_mainfile(filepath=str(out/'Mirim_Exterior01.blend'),compress=True)
