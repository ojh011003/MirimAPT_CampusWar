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
if name in ('Left','Right'):
 k=1 if name=='Left' else -1
 for a in [-1,1]:
  box(.505*a,0,0,.05,.04,2.16,'Iron')
  box(0,0,1.047*a,.967,.04,.066,'Iron')
  box(.472*a,0,0,.012,.026,2.026,'Brass',.002)
 box(0,0,-.874,.965,.031,.294,'Sage')
 for z in [-.719,.518]:box(0,0,z,.965,.033,.034,'Iron')
 for z in [-.631,-.608,.404]:box(0,0,z,.945,.012,.009,'Linen',.001)
 for z,h in [(-.092,1.2),(.774,.48)]:box(0,0,z,.95,.008,h,'Glass',0)
 for a in [-1,1]:
  x=.396*k
  for z in [-.276,.092]:rod((x,0,z),(x,a*.072,z),.013,'Brass')
  rod((x,a*.072,-.305),(x,a*.072,.127),.016,'Brass',16)
if name in ('Compact','Wide','Deep'):
 w=4.333333 if name=='Compact' else 5.166667
 depth=8 if name!='Wide' else 6.344
 div=depth*.524; rear=depth-.89; mid=w/2
 origin(0,0)
 for k in [-1,1]:
  box(mid+k*1.041,div,1.103,.078,.172,2.206,'Walnut')
  box(mid,div+k*.05,.008,2.06,.012,.016,'Steel')
  box(mid,div+k*.05,2.18,2.09,.027,.034,'Steel')
 box(mid,div,2.237,2.176,.183,.113,'Walnut')
 for x in [.084,w-.084]:
  box(x,depth/2,.056,.031,depth-.19,.112,'Walnut')
  box(x,depth/2,2.739,.051,depth-.19,.098,'Linen')
 for k in [-1,1]:
  x=mid+k*(1.05+(mid-1.13)/2)
  for p in [-1,1]:box(x,div+p*.064,.05,mid-1.13,.026,.1,'Walnut')
 # Engineered oak plank floor, keep the entry and wet room tiles exposed
 for i in range(int((rear-.1)/.164)+1):
  y=.1+.164*i;end=min(y+.163,rear)
  if end-y<.01:continue
  start=1.68 if end<1.45 else .074;right=w-1.69 if end<1.95 else w-.074
  xx=start
  while xx<right-.003:
   length=min(right-xx,U(.54,1.78))
   box(xx+length/2,(y+end)/2,.003,length-.001,end-y,.0055,random.choice(['Plank','Plank','Plank','Honey']),0)
   xx+=length
 # Shoe storage, entry switch and key tray
 box(.263,.737,.533,.359,1.093,1.025,'Walnut')
 for a in [.475,1.01]:
  box(.453,a,.541,.024,.526,.934,'Cream')
  pull(.465,a,.916)
 box(.279,.736,1.06,.397,1.127,.04,'Plank')
 pot(.284,1.094,1.083,.82)
 box(.307,.563,1.099,.184,.298,.03,'Iron')
 ring((.322,.552,1.12),(.033,0,0),(0,.033,0),.004,'Brass')
 box(.31,.604,1.12,.012,.066,.007,'Brass')
 for i in range(2):
  x=.586+.145*i
  ball((x,1.331,.04),(.062,.132,.021),'Shadow')
  ball((x,1.283,.069),(.063,.079,.042),'Sage')
 for i in range(2):
  box(1.78,.119,1.26+i*.116,.103,.032,.103,'Porcelain')
  box(1.78,.144,1.26+i*.116,.068,.025,.063,'Cream')
 # ceiling fixtures
 for x,y in [(mid,2.4),(mid,div+.82)]:
  box(x,y,2.729,.84,.352,.064,'Walnut')
  box(x,y,2.683,.769,.303,.052,'Lamp',.012)

 # Cabinet doors, subway backsplash, inset sink, cooker
 for i in range(4):
  y=1.792+i*.434
  box(.622,y,.474,.028,.424,.751,'Sage')
  pull(.636,y,.762)
 for i in range(3):
  y=1.88+.54*i
  box(.605,y,1.89,.042,.531,.634,'Linen')
  pull(.626,y,1.639)
 box(.38,2.42,1.551,.392,1.62,.034,'Walnut')
 for i in range(6):
  for j in range(8):box(.084,1.665+j*.219,.98+i*.101,.019,.215,.097,'Porcelain' if (i+j)%5 else 'Linen',.002)
 box(.36,2.01,.952,.359,.451,.013,'Steel')
 box(.36,2.01,.96,.329,.419,.008,'Shadow')
 can(.365,2,.965,.046,.004,'Bolt')
 pipe([(.149,2.02,.943),(.149,2.02,1.177)]+[(.24-.091*cos(a*pi/10),2.02,1.177+.091*sin(a*pi/10)) for a in range(1,11)]+[(.331,2.02,1.12)],.016,'Bolt')
 can(.148,2.02,.935,.033,.053,'Steel')
 box(.352,2.854,.94,.434,.724,.038,'Black')
 for j in [-1,1]:
  y=2.854+j*.166
  ring((.35,y,.966),(.132,0,0),(0,.132,0),.006,'Steel')
  can(.534,y,.966,.021,.019,'Bolt')
 can(.34,3.02,.969,.113,.143,'Teal')
 can(.34,3.02,1.113,.119,.018,'Bolt')
 can(.34,3.02,1.131,.036,.03,'Rubber')
 for k in [-1,1]:box(.34+.141*k,3.02,1.084,.076,.052,.027,'Rubber')
 for i in range(3):
  y=2.32+i*.066
  can(.132,y,.924,.029,.123+.028*i,['Clay','Grass','Gold'][i]);can(.132,y,1.047+.028*i,.023,.037,'Walnut')
 box(.11,1.73,1.099,.044,.213,.328,'Honey',.011)
 # Kitchen calendar and switch plate
 box(.101,1.021,1.784,.042,.428,.584,'Walnut')
 box(.13,1.021,1.756,.022,.398,.492,'Paper')
 for i in range(5):
  for j in range(7):box(.146,.865+j*.052,1.768-i*.051,.008,.024,.024,'Wine' if j==0 else 'Shadow',0)
 box(.146,1.022,1.891,.009,.282,.078,'Teal')
 # table setting, rice bowl, chopsticks, books and wall clock 
 box(w-.483,2.514,.793,.724,.92,.018,'Plank')
 box(w-.462,2.44,.808,.449,.491,.009,'Flax')
 for j in [-1,1]:box(w-.47,2.44+j*.217,.814,.448,.011,.004,'Linen',0)
 rod((w-.5,2.393,.816),(w-.5,2.393,.915),.048,'Porcelain',24,.091)
 can(w-.5,2.393,.916,.083,.004,'Cream')
 for k in [-1,1]:rod((w-.606,2.535+k*.008,.82),(w-.388,2.535+k*.008,.82),.004,'Brass')
 mug(w-.56,2.805,.806,'Teal')
 pot(w-.227,2.79,.805,.94)
 for k in range(3):box(w-.22,2.255,.823+k*.041,.189,.243,.038,['Denim','Paper','Wine'][k],az=k*.044)
 rod((w-.143,2.53,1.57),(w-.18,2.53,1.57),.211,'Walnut',36)
 rod((w-.18,2.53,1.57),(w-.189,2.53,1.57),.184,'Linen',36)
 for j in range(12):
  t=j*pi/6
  rod((w-.193,2.53+.141*sin(t),1.57+.141*cos(t)),(w-.193,2.53+.166*sin(t),1.57+.166*cos(t)),.006,'Iron')
 for t in [2.46,4.5]:rod((w-.2,2.53,1.57),(w-.2,2.53+.121*sin(t),1.57+.121*cos(t)),.007,'Black')
 # bedroom, soft duvet over original mattress
 x=w-.92;y=(div+rear)/2
 box(x,y,.257,1.44,1.947,.473,'Walnut',.022)
 box(x,y,.448,1.456,1.958,.129,'Linen',.026)
 box(x,y+.975,.614,1.474,.067,.906,'Plank',.015)
 for i in range(9):box(x-.64+.16*i,y+.927,.799,.138,.036,.478,'Walnut')
 linen(x,y-.218,.553,1.532,1.486,.193,'Sage' if name!='Compact' else 'Denim',3)
 linen(x,y+.346,.646,1.534,.24,.106,'Linen',1)
 for k in [-1,1]:linen(x+.332*k,y+.705,.613,.682,.463,.223,'Porcelain',k)
 box(x-.944,y+.592,.287,.409,.524,.54,'Walnut')
 for i in range(2):
  box(x-.944,y+.319,.174+.241*i,.369,.031,.207,'Plank')
  ball((x-.944,y+.291,.174+.241*i),(.023,.018,.023),'Brass')
 can(x-.945,y+.649,.562,.111,.032,'Brass')
 can(x-.945,y+.649,.593,.015,.261,'Brass')
 rod((x-.945,y+.649,.802),(x-.945,y+.649,1.046),.157,'Lamp',24,.089)
 for k in range(2):box(x-.956,y+.408,.576+.037*k,.235,.139,.036,['Wine','Linen'][k],az=.11*k)
 # woven bedside rug and wardrobe on left wall; preserve left balcony passage
 box(mid-.33,y-.041,.016,1.26,1.694,.016,'Denim')
 for k in [-1,1]:
  for j in [0,.037]:box(mid-.33,y-.041+k*(.765-j),.025,1.235,.014,.003,'Flax',0)
 box(.327,y,1.11,.498,1.543,2.205,'Walnut')
 for i in range(3):
  y1=y-.505+i*.505
  box(.591,y1,1.114,.04,.497,2.105,'Cream')
  box(.615,y1,1.18,.016,.415,1.802,'Linen')
  rod((.651,y1+.163,.956),(.651,y1+.163,1.379),.012,'Brass')
  for z in [.966,1.37]:rod((.621,y1+.163,z),(.651,y1+.163,z),.01,'Brass')
 for i in range(6):
  yy=rear-.112-.019*(i%2)
  box(w-.203-i*.082,yy,1.126,.099,.067,2.21,'Flax' if i%2 else 'Linen',.016)
 # small washroom fittings
 x=w-.484
 box(x,.49,.773,.654,.481,.034,'Porcelain')
 ball((x,.49,.787),(.24,.158,.026),'Steel')
 pipe([(x,.3,.79),(x,.3,1.023),(x,.443,1.023),(x,.443,.973)],.016,'Bolt')
 can(x-.232,.343,.796,.041,.177,'Teal')
 box(w-.189,1.34,.611,.172,.431,.409,'Porcelain',.04)
 ball((w-.494,1.34,.436),(.261,.206,.041),'Linen')
 ball((w-.494,1.34,.469),(.169,.133,.012),'Steel')

 box(.876,1.461,.014,1.61,.034,.022,'Brass')
 box(1.689,.781,.014,.026,1.363,.021,'Brass')
 # Framed cut-paper mountain landscape on the bedside wall
 yc=y+.02
 box(w-.103,yc,1.691,.053,1.247,.781,'Walnut')
 box(w-.134,yc,1.691,.016,1.188,.721,'Linen')
 box(w-.146,yc,1.691,.012,1.029,.573,'Cream')
 rod((w-.154,yc-.248,1.782),(w-.16,yc-.248,1.782),.119,'Wine',36)
 for j,m in enumerate(['Flax','Sage','Denim']):
  xx=w-.165-.006*j
  def hill(i):return 1.779-.115*j+.06*cos(.42*i+j*2)+.024*sin(.69*i)
  for i in range(32):
   yy=yc-.51+i*.031875
   geo([(xx,yy,1.411),(xx,yy,hill(i)),(xx,yy+.031875,hill(i+1)),(xx,yy+.031875,1.411)],[(0,1,2,3)],m)
 # folded throw and woven piping
 for j in range(2):
  linen(w-.92,y-.672,.665+.039*j,1.411,.286,.054,'Flax' if j==0 else 'Denim',2)
 for k in [-1,1]:box(w-.92,y-.672+.093*k,.735,1.232,.011,.004,'Linen',.001)
 box(w-.115,y+.528,1.189,.053,.159,.096,'Porcelain')
 for j in [-1,1]:rod((w-.14,y+.528+.034*j,1.189),(w-.148,y+.528+.034*j,1.189),.025,'Shadow')
 # entry wall intercom
 box(2.066,.143,1.457,.278,.087,.25,'Cream')
 box(2.097,.192,1.483,.143,.013,.106,'Black')
 box(1.967,.201,1.457,.052,.069,.227,'Linen',.012)
 for j in range(3):box(2.047+.046*j,.194,1.384,.028,.019,.023,'Iron')
 # small storage shelf in deeper layouts
 if name!='Wide':
  box(.234,3.723,1.48,.324,.633,.037,'Walnut')
  for i in range(4):box(.225,3.516+.052*i,1.63,.164,.045,.259-.014*i,['Denim','Linen','Wine','Sage'][i])
  pot(.242,3.9,1.508,.74)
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
