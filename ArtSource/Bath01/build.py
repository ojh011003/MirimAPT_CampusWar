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

palette.update(Walnut='644332',Brass='bd9056',Linen='ddd4bf',Sage='768b80',Denim='445c69',Porcelain='eee9dd',Cream='c8b89e',Plank='be946b',Honey='bd8252',Shadow='3b3935',Flax='ae947b',Wine='8a4d44')
def can(x,y,z,r,h,m,n=18):
 rod((x,y,z),(x,y,z+h),r,m,n)
def pull(x,y,z,l=.16):
 for k in [-1,1]:rod((x,y+k*l/2,z),(x+.032,y+k*l/2,z),.007,'Brass')
 rod((x+.032,y-l/2,z),(x+.032,y+l/2,z),.009,'Brass')
def pot(x,y,z,t=1):
 rod((x,y,z),(x,y,z+.152*t),.069*t,'Clay',16,.095*t)
 can(x,y,z+.146*t,.101*t,.022*t,'Clay')
 can(x,y,z+.168*t,.084*t,.003,'Walnut')
 for i in range(13):
  a=2.4*i;h=U(.18,.35)*t
  p=V((x,y,z+.17*t));v=V((cos(a),sin(a),0))*U(.07,.18)*t;w=V((-sin(a),cos(a),0))*.037*t
  q=p+v*.61+V((0,0,h*.75));end=p+v+V((0,0,h))
  geo([p,q+w,end,q-w,q+V((0,0,.023))],[(0,1,4),(1,2,4),(2,3,4),(3,0,4)],'Leaf' if i%2 else 'Grass')
def mug(x,y,z,m):
 can(x,y,z,.041,.093,m);can(x,y,z+.093,.035,.001,'Walnut')
 ring((x+.043,y,z+.05),(.024,0,0),(0,0,.031),.006,m,14,6)
def linen(x,y,z,w,d,h,m,seed):
 # rounded cushion with a piped seam and compressed edge
 vs=[];fs=[];N=48
 for i in range(13):
  v=(i/12-.5)*pi
  def power(t,e):return math.copysign(abs(t)**e,t)
  for j in range(N):
   a=tau*j/N; f=power(cos(v),.34)*(1+.014*sin(7*a+seed))
   vs.append((x+w*.5*f*power(cos(a),.38),y+d*.5*f*power(sin(a),.38),z+h*.5*power(sin(v),.52)+.009*sin(a*6+seed)*f))
   if i<12:
    k=i*N+j;l=i*N+(j+1)%N;fs.append((k,l,l+N,k+N))
 geo(vs,fs,m)
 pipe(vs[6*N:7*N]+[vs[6*N]],.003,'Linen',5)

palette.update(Mint='81a9a2',Salt='e4e5d9',Water='799696',Chrome='acbcc2',Mirror='87a6ab',Grout='576362',Mist='b7c3b7',Bottle='995121',Stripe='254947',Tile='798883',Glaze='f5f4e8',Petrol='387071')
def lathe(x,y,profile,m,n=40,s=1):
 vs=[];fs=[]
 for i,(h,r,t) in enumerate(profile):
  for j in range(n):
   a=tau*j/n
   def f(x):return math.copysign(abs(x)**s,x)
   vs.append((x+r*f(cos(a)),y+t*f(sin(a)),h))
   k=i*n+j;l=i*n+(j+1)%n
   if i:fs.append((k-n,l-n,l,k))
 geo(vs,fs,m)
def bottle(x,y,z,h,m):
 r=h*.208
 lathe(x,y,[(z,.001,.001),(z,r,r),(z+h*.76,r,r),(z+h*.84,r*.82,r*.82),(z+h*.86,r*.4,r*.4)],m,16)
 can(x,y,z+h*.27,r+.001,h*.32,'Linen')
 can(x,y,z+h*.85,.014,h*.15,'Black')
 box(x-.016,y,z+h,.05,.013,.009,'Iron')
if name=='Vanity':
 # 1.64m bath, long wall at x=1.57. Backplate meets the tile face.
 y=.613
 box(1.538,y,1.591,.038,.822,1.036,'Stripe',.008)
 box(1.515,y,1.591,.016,.795,1.012,'Chrome',.003)
 box(1.502,y,1.591,.011,.771,.988,'Mirror',0)
 box(1.484,y,2.135,.127,.793,.045,'Steel')
 box(1.442,y,2.128,.049,.738,.034,'Lamp')
 box(1.482,y,1.039,.144,.874,.021,'Chrome')
 box(1.482,y,1.055,.14,.864,.013,'Salt')
 for j,m in enumerate(['Bottle','Petrol']):bottle(1.467,.904-j*.079,1.063,.148-.021*j,m)
 can(1.457,.278,1.062,.043,.089,'Porcelain')
 for j in [-1,1]:
  rod((1.46,.277,1.129),(1.457,.278+j*.042,1.247),.005,'Blue' if j==1 else 'Wine')
  box(1.455,.278+j*.042,1.245,.016,.011,.031,'Linen')
 # wall mounted slatted vanity with inset handles
 box(1.334,y,.475,.428,.813,.446,'Walnut',.013)
 for z in [.371,.59]:
  box(1.112,y,z,.021,.798,.198,'Plank')
  for j in range(20):box(1.097,.24+j*.0393,z,.011,.031,.19,'Honey',.002)
  rod((1.061,.517,z+.039),(1.061,.709,z+.039),.009,'Brass')
  for t in [.517,.709]:rod((1.061,t,z+.039),(1.103,t,z+.039),.009,'Brass')
 box(1.291,y,.733,.525,.865,.064,'Salt',.015)
 lathe(1.254,y,[(.765,.108,.155),(.78,.148,.224),(.824,.177,.25),(.894,.191,.273),(.907,.188,.271),(.908,.175,.257),(.89,.174,.254),(.819,.125,.187),(.799,.059,.083),(.797,.018,.018)],'Glaze',48,.8)
 can(1.254,y,.793,.033,.009,'Chrome')
 can(1.254,y,.802,.017,.002,'Shadow')
 can(1.481,y,.765,.029,.203,'Chrome')
 box(1.396,y,.951,.204,.042,.029,'Chrome')
 box(1.444,y,.984,.118,.027,.012,'Chrome')
 can(1.312,y,.92,.015,.021,'Steel')
 bottle(1.338,.953,.765,.168,'Teal')
if name=='Sanitary':
 y=1.392
 box(1.437,y,.552,.211,.416,.514,'Glaze',.049)
 box(1.437,y,.816,.223,.426,.046,'Porcelain',.011)
 can(1.43,y,.839,.045,.006,'Chrome');can(1.43,y,.845,.03,.005,'Steel')
 lathe(1.182,y,[(.027,.21,.137),(.069,.206,.133),(.176,.153,.114),(.276,.223,.154),(.33,.278,.183),(.391,.288,.19),(.411,.267,.174),(.407,.204,.122),(.295,.128,.087),(.265,.057,.061)],'Glaze',40,.94)
 lathe(1.159,y,[(.413,.204,.117),(.412,.263,.169),(.426,.272,.177),(.444,.263,.17),(.445,.202,.123),(.437,.186,.112),(.413,.204,.117)],'Linen',40)
 lathe(1.182,y,[(.301,.001,.001),(.301,.148,.101)],'Water')
 box(1.33,y,.644,.049,.346,.434,'Porcelain',.012,ay=.055)
 for k in [-1,1]:box(1.295,y+.101*k,.449,.075,.047,.044,'Chrome')
 rod((1.132,1.754,.801),(.966,1.754,.801),.069,'Paper',32)
 rod((1.134,1.754,.801),(.957,1.754,.801),.022,'Walnut')
 box(1.05,1.689,.74,.139,.009,.126,'Paper')
 rod((1.132,1.746,.801),(1.132,1.85,.801),.018,'Chrome')
 box(1.05,1.775,.882,.204,.162,.018,'Chrome')
 # shower rail, handset, flexible hose and mixer
 for z in [.959,2.031]:rod((.302,1.84,z),(.302,1.774,z),.026,'Chrome')
 rod((.302,1.77,.96),(.302,1.77,2.059),.014,'Chrome')
 rod((.302,1.772,1.74),(.302,1.676,1.74),.033,'Steel')
 rod((.302,1.677,1.612),(.302,1.619,1.948),.021,'Chrome')
 rod((.302,1.649,1.94),(.302,1.584,1.906),.084,'Chrome',24)
 rod((.302,1.58,1.904),(.302,1.574,1.901),.073,'Iron',24)
 for j in range(16):
  a=tau*j/16;ball((.302+.055*cos(a),1.567-.026*sin(a),1.9+.049*sin(a)),(.004,.004,.004),'Ivory')
 pipe([(.302+.262*i/28+.087*sin(tau*i/28),1.677-.097*sin(pi*i/28),1.612-.71*i/28-.988*sin(pi*i/28)) for i in range(29)],.009,'Chrome')
 rod((.381,1.714,.91),(.663,1.714,.91),.039,'Chrome')
 for x in [.422,.564]:rod((x,1.847,.91),(x,1.683,.91),.026,'Steel')
 box(.697,1.755,1.293,.39,.188,.023,'Chrome')
 for i,m in enumerate(['Teal','Bottle','Ivory']):bottle(.588+i*.112,1.733,1.306,.198+i*.032,m)

if name=='Tiles':
 # backing, skirting, ceramic field and grout
 box(.807,.981,.018,1.522,1.754,.009,'Grout',0)
 for i in range(10):
  for j in range(12):box(.122+.152*i,.176+.146*j,.025,.149,.143,.005,'Tile' if (i+j)%5 else 'Mist',0)
 for axis,length,x,y in [(0,1.756,1.556,.104),(1,1.521,.046,1.847),(2,1.756,.055,.104),(3,1.521,.046,.113)]:
  count=6 if axis%2==0 else 5
  def tile(t,l,z,h,m):
   box(x+(t if axis%2 else 0),y+(0 if axis%2 else t),z,l if axis%2 else .018,.018 if axis%2 else l,h,m,0)
  for j in range(14):
   z=.1+.2*j
   for i in range(count):
    t=length*(i+.5)/count;start=t-length/count/2;end=t+length/count/2
    if axis==2 and j<=10:
     if start<.296:end=min(.296,end)
     elif end>1.106:start=max(start,1.106)
     else:continue
    if axis==3 and 5<=j<=11:
     if j==5:
      tile((start+end)/2,end-start-.0035,1.048,.096,'Mint')
     if j==11:
      tile((start+end)/2,end-start-.0035,2.321,.154,'Porcelain')
     start=max(start,1.186)
     if end-start<.015:continue
     low=max(1.1,z-.1);high=min(2.24,z+.1)
     tile((start+end)/2,end-start-.0035,(low+high)/2,high-low-.003,'Salt' if j>6 else 'Petrol')
     continue
    tile((start+end)/2,end-start-.0035,z,.196,['Stripe','Mint','Mint','Mint','Mint','Mint','Petrol'][j] if j<7 else ('Salt' if (i+j)%6 else 'Porcelain'))
  if axis==0:box(1.546,.982,1.33,.008,1.748,.036,'Brass',0)
  if axis==1:box(.806,1.837,1.33,1.503,.008,.036,'Brass',0)
 for y in [.378,1.233]:box(.058,y,1.052,.089,.051,2.104,'Stripe')
 box(.062,.805,2.113,.095,.912,.071,'Stripe')
 box(.046,.805,.024,.091,.811,.021,'Steel')
 box(.82,.895,2.743,.53,.313,.062,'Stripe')
 box(.82,.895,2.698,.49,.282,.041,'Lamp')
 box(.545,1.414,.03,.188,.188,.007,'Steel',0)
 for i in range(8):box(.475+i*.02,1.414,.034,.011,.136,.002,'Black',0)
 # towel rail clear of door and shower
 for y in [1.312,1.691]:rod((.055,y,1.491),(.153,y,1.491),.016,'Chrome')
 rod((.153,1.288,1.491),(.153,1.721,1.491),.013,'Chrome')
 for i in range(12):
  x=.167+.008*sin(i*1.66)
  box(x,1.356+i*.024,1.248,.033,.029,.534,'Linen',.007)
  for z in [1.04,1.067]:box(x+.017,1.356+i*.024,z,.005,.026,.011,'Teal',0)
if name=='BathDoor':
 box(0,0,0,.039,.801,2.06,'Sage')
 for k in [-1,1]:
  box(.021*k,0,.195,.007,.685,1.436,'Mint',.001)
  box(.023*k,0,-.735,.008,.685,.352,'Stripe',.001)
  for i in range(6):box(.028*k,0,-.82+i*.036,.008,.509,.014,'Iron',0)
  box(.026*k,-.303,-.051,.006,.053,.259,'Brass',0)
  box(.03*k,-.303,-.051,.004,.03,.206,'Iron',0)
for (g,m,e),(v,f) in groups.items():
 mesh=b.data.meshes.new(g+'_'+m);mesh.from_pydata(v,[],f);mesh.update()
 obj=b.data.objects.new(g+'_'+m,mesh);s.collection.objects.link(obj)
 mat=b.data.materials.get(m)
 if not mat:
  mat=b.data.materials.new(m);mat.diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(palette[m]))+(1,)
 mesh.materials.append(mat)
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
