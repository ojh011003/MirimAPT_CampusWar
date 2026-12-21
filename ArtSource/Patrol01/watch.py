import bpy as b,math,random,pathlib,sys
from mathutils import Vector as V,Matrix as M
from math import sin,cos,pi,tau
assert b.app.background
out=pathlib.Path(__file__).parent
name=sys.argv[-1]
random.seed(375)
U=random.uniform
b.ops.wm.read_homefile(use_empty=True)
s=b.context.scene
palette=dict(zip("Oak Chestnut Cedar Iron Steel Bolt Rubber Teal Blue Red Gold Ivory Leaf Clay Aqua Sand Grass Paper Box Glass Lamp Screen Black Roof".split(),"ac6031 804328 bf743c 293334 66787c bfc3bb 20252b 247876 326183 ae4032 e0a337 d7d3bf 586839 934f42 559994 c3a47c 39574b e8e3d2 9b774e 829fa3 ffe3ab 66a3b0 12161a 364451".split()))
groups={};pivots={}
def origin(x,y,z=0,a=0):
 global P,R
 P=V((x,y,z));R=M.Rotation(a,3,'Z')
origin(0,0)
def geo(v,f,m,bevel=0,g='Fixed'):
 vs,fs=groups.setdefault((g,m,bevel),([],[]));i=len(vs)
 vs.extend([P+R@V(q) for q in v]);fs.extend([tuple(i+j for j in face) for face in f])
def box(x,y,z,w,d,h,m,e=.005,ax=0,ay=0,az=0,g='Fixed'):
 mat=M.Rotation(az,3,'Z')@M.Rotation(ay,3,'Y')@M.Rotation(ax,3,'X')
 geo([V((x,y,z))+mat@V((i*w/2,j*d/2,k*h/2)) for k in [-1,1] for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]],[(3,2,1,0),(4,5,6,7)]+[(i,(i+1)%4,4+(i+1)%4,i+4) for i in range(4)],m,min(e,w*.24,d*.24,h*.24),g)
def rod(a,b,r,m,n=12,r2=None,g='Fixed'):
 a=V(a);b=V(b);t=(b-a).to_track_quat('Z','Y').to_matrix()
 geo([p+t@V((q*cos(tau*i/n),q*sin(tau*i/n),0)) for p,q in [(a,r),(b,r if r2 is None else r2)] for i in range(n)],[tuple(reversed(range(n))),tuple(range(n,2*n))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)],m,0,g)
def pipe(points,r,m,n=10,g='Fixed'):
 for a,b in zip(points,points[1:]):rod(a,b,r,m,n,g=g)
def ring(p,u,v,r,m,N=24,n=8,g='Fixed'):
 p,u,v=map(V,(p,u,v));z=u.cross(v).normalized()
 pts=[];fs=[]
 for i in range(N):
  h=u*cos(tau*i/N)+v*sin(tau*i/N)
  for j in range(n):
   pts.append(p+h+r*(h.normalized()*cos(tau*j/n)+z*sin(tau*j/n)))
   k=i*n+j;l=i*n+(j+1)%n
   fs.append((k,(k+n)%(N*n),(l+n)%(N*n),l))
 geo(pts,fs,m,0,g)
def pole(x,y,h,r=.053,m='Teal',z=0):
 rod((x,y,z),(x,y,h),r,m,16)
 rod((x,y,z),(x,y,z+.055),r*1.62,'Iron')
 rod((x,y,h),(x,y,h+.018),r*1.05,'Rubber')
 for i in range(4):
  a=tau*i/4;u=x+r*1.3*cos(a);v=y+r*1.3*sin(a)
  rod((u,v,z+.05),(u,v,z+.068),.011,'Bolt',6)
def ball(p,r,m,g='Fixed'):
 vs=[];fs=[]
 for i in range(9):
  a=pi*(i/8-.5)
  for j in range(12):
   t=tau*j/12;vs.append(V(p)+V((r[0]*cos(a)*cos(t),r[1]*cos(a)*sin(t),r[2]*sin(a))))
   if i<8:
    k=i*12+j;l=i*12+(j+1)%12;fs.append((k,l,l+12,k+12))
 geo(vs,fs,m,0,g)

palette.update(Paint='456482',Tyre='22232a',Alloy='b6c1c9',Tint='526471',Lens='bed8e1',Tail='b52218',Gold='f69c23',LCD='111515',Vinyl='43464a',Log='dcd4b3',Walnut='694632',Coffee='4a2a18',LED='63f7bf',Label='e9e6ce',Dirt='65615c')
def quad(a,b,c,d,m):
 geo([a,b,c,d],[(0,1,2,3),(3,2,1,0)],m)
# Build the camera kit from the same optical centers and angles used by Unity.
import re
code=(out.parents[1]/'Assets/Game/Interaction/PatrolFeeds.cs').read_text(encoding='utf8')
def data(key):
 text=code.split(key+' = {',1)[1].split('};',1)[0]
 return [tuple(float(x.strip().rstrip('f')) for x in p.split(',')) for p in re.findall(r'new\(([^)]+)\)',text)]
sites=data('mounts');directions=data('angles')
assert len(sites)==len(directions)==6
for i,((x,h,y),(tilt,yaw)) in enumerate(zip(sites,directions)):
 a=-math.radians(yaw);pitch=math.radians(tilt)
 # The housing is behind the optical center, including the sun shield.
 origin(x,y,h,a)
 R=R@M.Rotation(-pitch,3,'X')
 box(0,-.214,0,.199,.326,.169,'Ivory',.022)
 box(0,-.384,0,.172,.035,.15,'Steel',.008)
 box(0,-.049,0,.184,.026,.155,'Iron',.006)
 box(0,-.197,.095,.235,.386,.014,'Ivory')
 for k in [-1,1]:
  box(k*.112,-.193,.074,.012,.371,.043,'Ivory')
  for n in range(6):box(k*.1,-.319+n*.017,.021,.003,.008,.033,'Steel',0)
  box(k*.101,-.133,-.019,.004,.096,.025,'Iron',0)
  for xx in [-.069,.069]:
   rod((xx,-.038,k*.053),(xx,-.03,k*.053),.006,'Bolt',8)
 for rad,depth,m in [(.068,-.031,'Steel'),(.058,-.023,'Black'),(.045,-.019,'Alloy'),(.04,-.012,'Black'),(.028,-.009,'Paint')]:
  rod((0,depth-.011,0),(0,depth,0),rad,m,28)
 for n in range(14):
  ang=tau*n/14
  ball((.053*cos(ang),-.022,.053*sin(ang)),(.004,.003,.004),'Tail' if n==4 else 'Bolt')
 # Anchor the pivot just behind the lens.
 origin(x,y,h,a)
 joint=h+.255*sin(pitch);back=-.255*cos(pitch)
 sign=1 if i<3 else -1
 ball((0,back,joint-h+sign*.107),(.051,.046,.05),'Iron')
 rod((-.062,back,joint-h+sign*.109),(.062,back,joint-h+sign*.109),.023,'Alloy',12)
 level=joint+sign*.203
 rod((0,back,joint-h+sign*.106),(0,back,level-h),.027,'Steel')
 if i<3:
  ceiling=-.14 if i<2 else 3.6
  rod((0,back,level-h-.015),(0,back,ceiling-h),.036,'Ivory')
  rod((0,back,ceiling-h-.045),(0,back,ceiling-h),.101,'Steel',24)
  for n in range(4):
   u=.076*cos(n*pi/2);v=back+.076*sin(n*pi/2)
   rod((u,v,ceiling-h-.054),(u,v,ceiling-h-.044),.009,'Bolt',6)
  pipe([(.055,-.377,.1),(.067,-.43,.14),(.054,-.419,.233),(.035,back,.306)],.009,'Black')
  continue
 origin(x,y,0,a)
 Y=-.86
 box(0,Y,.063,.408,.408,.126,'Steel',.012)
 box(0,Y,.146,.308,.308,.04,'Iron')
 for k in [-1,1]:
  for l in [-1,1]:
   u=.12*k;v=Y+l*.12
   rod((u,v,.164),(u,v,.188),.021,'Alloy',6)
   rod((u,v,.188),(u,v,.203),.011,'Iron',10)
 top=level+.22
 rod((0,Y,.166),(0,Y,top),.091,'Steel',24,.06)
 for z,r0,d0,m in [(.167,.12,.101,'Iron'),(.265,.104,.38,'Steel'),(.645,.106,.031,'Alloy'),(level-.086,.083,.168,'Iron'),(top,.071,.03,'Alloy')]:
  rod((0,Y,z),(0,Y,z+d0),r0,m,24)
 for n in range(3):
  rod((0,Y,.304+n*.12),(0,Y,.371+n*.12),.105,'Gold',24)
 box(0,(Y+back)/2,level,.077,back-Y+.067,.071,'Steel')
 rod((0,Y,level-.362),(0,back-.146,level-.023),.025,'Steel')
 pipe([(.061,-.369,joint+.012),(.082,-.46,joint-.047),(.081,-.521,level+.064),(.063,-.59,level+.047),(.048,Y,level+.043)],.011,'Black')
 for z in [1.176,1.526,1.977,2.174]:
  rod((0,Y,z),(0,Y,z+.024),.091,'Alloy',18)
 box(0,Y+.148,1.361,.29,.166,.467,'Ivory',.012)
 box(0,Y+.235,1.361,.271,.023,.442,'Steel')
 box(0,Y+.251,1.361,.254,.017,.421,'Ivory')
 for n in range(5):box(0,Y+.263,1.216+.018*n,.121,.009,.006,'Steel',0)
 box(.101,Y+.266,1.396,.015,.015,.056,'Iron')
 pipe([(.08,Y+.139,1.139),(.08,Y+.136,1.019),(.058,Y+.083,.991),(.052,Y+.019,1.003)],.015,'Black')
 # Yellow surveillance sign with dark camera pictogram.
 box(0,Y+.098,2.086,.401,.027,.27,'Iron')
 box(0,Y+.115,2.086,.38,.011,.249,'Gold')
 box(.012,Y+.125,2.126,.187,.013,.079,'Black',0,ay=-.29)
 box(-.103,Y+.125,2.091,.034,.014,.062,'Black',0,ay=-.29)
 pipe([(.039,Y+.13,2.105),(.039,Y+.13,2.023),(.111,Y+.13,2.023)],.012,'Iron',8)
for (g,m,e),(v,f) in groups.items():
 mesh=b.data.meshes.new(g+'_'+m);mesh.from_pydata(v,[],f);mesh.update()
 obj=b.data.objects.new(g+'_'+m,mesh);s.collection.objects.link(obj)
 mat=b.data.materials.get(m)
 if not mat:
  mat=b.data.materials.new(m);mat.diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(palette[m]))+(1,)
 mesh.materials.append(mat)
 if g=='Coach':
  for polygon in mesh.polygons:polygon.use_smooth=True
 uv=mesh.uv_layers.new()
 for face in mesh.polygons:
  axis=max(range(3),key=lambda i:abs(face.normal[i]))
  for idx in face.loop_indices:
   p=mesh.vertices[mesh.loops[idx].vertex_index].co
   uv.data[idx].uv=(p[(axis+1)%3],p[(axis+2)%3])
 if g in pivots:
  obj.location=pivots[g];mesh.transform(M.Translation(-V(obj.location)))
 if e:
  mod=obj.modifiers.new('Rounded edges','BEVEL');mod.width=e;mod.segments=2;mod.harden_normals=True
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(out/(name+'.blend')),compress=True)
b.ops.export_scene.fbx(filepath=str(out/(name+'.fbx')),object_types={'MESH'},apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_anim=False,use_mesh_modifiers=True,mesh_smooth_type='FACE')
print(name,'OK',len(groups))
