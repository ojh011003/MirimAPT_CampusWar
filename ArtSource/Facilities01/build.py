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
def bench():
 for k in range(6):
  x=-.232+k*.093
  box(x,0,.465+.033*(x/.25)**2,.083,1.94,.042,random.choice(['Oak','Chestnut','Cedar']),.008,ay=-x*.93)
  for y in [-.754,.754]:rod((x,y,.478+.033*(x/.25)**2),(x,y,.492+.033*(x/.25)**2),.009,'Bolt',8)
 for k in range(5):
  z=.566+.094*k;x=-.247-.206*(z-.55)
  box(x,0,z,.043,1.94,.082,['Oak','Cedar','Oak','Chestnut','Oak'][k],.008,ay=-.204)
  for y in [-.754,.754]:rod((x,y,z),(x+.026,y,z),.009,'Bolt',8)
 for y in (-.754,.754):
  for k in (-1,1):
   box(.224*k,y,.068,.19,.115,.04,'Iron')
   for v in [-1,1]:rod((.224*k+.066*v,y,.084),(.224*k+.066*v,y,.104),.015,'Steel',6)
   pipe([(.224*k,y,.086),(.14*k,y,.298),(.171*k,y,.423)],.034,'Iron')
  pipe([(-.38,y,.99),(-.292,y,.497),(-.248,y,.433),(0,y,.401),(.26,y,.435)],.032,'Iron')
  pipe([(-.32,y,.674),(-.225,y,.711),(.135,y,.711)]+[(.135+.099*sin(i*pi/16),y,.612+.099*cos(i*pi/16)) for i in range(1,9)]+[(.234,y,.424)],.023,'Iron')
  box(-.043,y,.732,.357,.065,.025,'Chestnut',.009)
  for k in [-1,1]:rod((.16*k,y,.425),(.16*k,y,.465),.024,'Iron')
 rod((0,-.78,.401),(0,.78,.401),.026,'Iron')
if name=='Benches':
 for x in [-5.12,9.12]:
  for y in [-4.7,2]:
   origin(x,y,-.045,0 if x<0 else pi);bench()

if name=='Play':
 origin(2,-2)
 for i in range(13):
  for j in range(13):
   x=i-6;y=j-6
   m='Teal' if max(abs(x),abs(y))==6 else 'Sand' if (x-3)**2+y*y<5 or (abs(x)<2 and abs(y-2)<2) else random.choice(['Red','Clay','Clay'])
   box(x,y,.023,.998,.998,.046,m,.01)
 for x in [-4,0]:
  for k in [-1,1]:
   rod((x,-2+k,.05),(x,-2,2.61),.063,'Teal')
   rod((x,-2+k,.05),(x,-2+.85*k,.43),.082,'Gold')
  rod((x,-2.66,.94),(x,-1.34,.94),.039,'Gold')
  ball((x,-2,2.61),(.13,.13,.14),'Red')
 rod((-4.13,-2,2.61),(.13,-2,2.61),.087,'Gold',20)
 for x in [-3,-1]:
  g='Swing'+str(-x);pivots[g]=P+V((x,-2,2.61))
  box(x,-2,.55,.71,.36,.078,'Rubber',.017,g=g)
  for k in [-1,1]:
   u=x+k*.316
   rod((u-.06,-2,2.61),(u+.06,-2,2.61),.105,'Steel')
   for i in range(35):ring((u,-2,.605+i*.056),(0,0,.037),(.019,0,0) if i%2 else (0,.019,0),.005,'Bolt',10,5,g)
   for f in [-1,1]:rod((u,-2,.657),(u,-2+.136*f,.55),.013,'Steel',g=g)
 for k in [-1,1]:
  pole(3+k*.46,2,2.58,.048,'Red',.04)
  pipe([(3+k*.46,2,2.58),(3+k*.46,1.64,2.58),(3+k*.46,1.38,2.06)],.04,'Gold')
 for j in range(8):box(3,2,.22+.239*j,.92,.155,.06,'Blue',.013)
 box(3,1.83,1.984,1,.52,.095,'Red')
 for i in range(22):
  def slope(t):return (-2.12+t*3.74,.232+1.8*(3*t*t-2*t**3))
  y,z=slope(i/22);yy,zz=slope((i+1)/22);a=math.atan2(zz-z,yy-y)
  box(3,(y+yy)/2,(z+zz)/2,.87,math.hypot(yy-y,zz-z)+.012,.052,'Steel',.004,ax=a)
  for k in [-1,1]:
   x=3+k*.442
   box(x,(y+yy)/2,(z+zz)/2+.06,.054,yy-y+.025,.198,'Blue',.009,ax=a)
   rod((x,y,z+.16),(x,yy,zz+.16),.037,'Blue')
 for x in (-.19,.19):pole(x,2,.614,.094,'Teal')
 rod((-.3,2,.59),(.3,2,.59),.103,'Bolt')
 g='Rocker';pivots[g]=P+V((0,2,.59))
 box(0,2,.59,3.4,.19,.16,'Gold',.026,g=g)
 for k in [-1,1]:
  box(1.42*k,2,.705,.5,.38,.094,'Red',.02,g=g)
  pipe([(1.08*k,1.85,.61),(1.08*k,1.85,1),(1.08*k,2.15,1),(1.08*k,2.15,.61)],.024,'Teal',g=g)
  ring((1.48*k,2,.08),(.232,0,0),(0,0,.232),.067,'Rubber')
  for l in [-1,1]:pole(3+k,4+l,2.12,.052,'Blue',.046)
  for i in range(1,7):rod((2,4+k,i*.32),(4,4+k,i*.32),.029,'Gold')
 for i in range(7):rod((2+i/3,3,2.06),(2+i/3,5,2.06),.03,'Red')
if name=='Bikes':
 origin(-8.5,15.65)
 box(0,1.1,2.25,9,.097,.34,'Iron')
 for i in range(18):
  x=-4.25+i*.5
  for k in [-1,1]:
   box(x,k*.643,2.55,.498,1.315,.048,'Aqua',.006,ax=-k*.19)
   rod((x-.25,0,2.69),(x-.25,k*1.3,2.44),.021,'Steel')
 for k in [-1,1]:rod((-4.5,k*1.27,2.4),(4.5,k*1.27,2.4),.046,'Steel')
 for i,x in enumerate([-3,-1,1,3]):
  origin(x-8.5,15.65,0,U(-.2,.2))
  c=['Red','Blue','Ivory','Teal'][i]
  for k in [-1,1]:
   u=k*.586
   for radius,r,m in [(.348,.029,'Rubber'),(.317,.014,'Bolt')]:ring((u,0,.38),(radius,0,0),(0,0,radius),r,m,40)
   for j in range(24):
    a=tau*j/24;rod((u,(-1)**j*.042,.38),(u+.31*cos(a),0,.38+.31*sin(a)),.0028,'Steel',5)
   rod((u,-.068,.38),(u,.068,.38),.028,'Steel')
   pipe([(u,-.043,.38),(-.092,-.043,.334),(-.214,0,.905),(u,-.043,.38)] if k<0 else [(u,k*.04,.38),(.367,0,1.015),(.455,0,1.09)],.019,c)
  pipe([(-.215,0,.89),(.4,0,.786),(-.092,0,.334)],.025,c)
  rod((-.212,0,.88),(-.24,0,1.016),.017,'Bolt')
  ball((-.229,0,1.02),(.151,.088,.042),'Chestnut' if i%2 else 'Rubber')
  rod((.455,-.31,1.09),(.455,.31,1.09),.016,'Bolt')
  ring((-.092,-.069,.334),(.089,0,0),(0,0,.089),.011,'Steel')
  for k in [-1,1]:
   rod((.455,k*.19,1.09),(.455,k*.33,1.09),.022,'Rubber')
   rod((-.092,-.064,.334+k*.089),(-.586,-.064,.38+k*.047),.006,'Iron')
   rod((-.092,k*.083,.334),(-.092,k*.083,.334+.155*k),.013,'Steel')
   box(-.092,.127*k,.334+.155*k,.086,.106,.023,'Rubber')
  if i%2:
   for j in range(6):ring((.638,0,.832+j*.039),(.124,0,0),(0,.184,0),.005,'Steel',18,5)
   for j in range(12):
    a=j*tau/12;u=.638+.124*cos(a);v=.184*sin(a);rod((u,v,.831),(u,v,1.032),.005,'Steel',5)
  pipe([(.666,-.094,0),(.666,-.094,.51),(.666,.094,.51),(.666,.094,0)],.024,'Steel')

if name=='Gym':
 for x in [-2.8,-1.2,1.2,2.8]:
  origin(2.5+x,10.5)
  pole(0,0,1.65,.08,'Teal',.026)
  for z in [.16,1.29,1.55]:rod((0,0,z),(0,0,z+.068),.093,'Gold')
  box(0,-.097,.89,.235,.035,.337,'Ivory')
  for j in range(5):box(0,-.118,1-j*.049,.178,.008,.024 if not j else .009,'Blue')
  if x<0:
   for k in [-1,1]:
    ring((0,.186*k,1.56),(.471,0,0),(0,0,.471),.033,'Gold',36)
    rod((0,0,1.56),(0,.232*k,1.56),.092,'Steel')
    for i in range(6):
     h=i*pi/3;rod((0,.186*k,1.56),(.47*cos(h),.186*k,1.56+.47*sin(h)),.018,'Teal')
    rod((.42*k,.186*k,1.56),(.42*k,.356*k,1.56),.027,'Rubber')
  else:
   for z,r,h,m in [(.03,.395,.046,'Iron'),(.076,.17,.072,'Bolt'),(.148,.402,.054,'Gold')]:rod((0,-.55,z),(0,-.55,z+h),r,m,32)
   for k in [-1,1]:
    for i in range(8):box(.142*k,-.69+i*.039,.208,.139,.021,.019,'Rubber')
    pipe([(0,0,1.42),(.434*k,0,1.42),(.434*k,-.23,1.42)],.031,'Steel')
    rod((.434*k,-.19,1.42),(.434*k,-.42,1.42),.04,'Rubber')
if name=='Pavilion':
 origin(10.5,10.5)
 for i in range(32):box(0,-2.422+i*.156,.584,5,.151,.072,random.choice(['Oak','Chestnut']),.007)
 for k in [-1,1]:
  for i in range(4):
   box(0,2.463*k,.098+i*.13,4.99,.071,.121,'Chestnut')
   box(2.463*k,0,.098+i*.13,.071,4.87,.121,'Oak')
 for i in range(6):
  a=i*pi/3;origin(10.5+2.3*cos(a),10.5+2.3*sin(a),0,a)
  rod((0,0,.62),(0,0,3.4),.138,'Chestnut',20)
  for z in [.625,.88,2.9,3.21]:rod((0,0,z),(0,0,z+.073),.166,'Iron')
  rod((0,0,3.18),(-2.3,0,4.52),.097,'Cedar')
  for k in [-1,1]:rod((0,0,2.66),(-.34,k*.58,3.24),.073,'Oak')
  origin(10.5+1.99*cos(a+pi/6),10.5+1.99*sin(a+pi/6),0,a+pi/6)
  box(0,0,3.25,.2,2.42,.22,'Chestnut')
  if i!=4:
   for j in range(4):box(-.063-j*.099,0,1.024,.094,2.19,.052,'Oak')
   for j in range(3):box(.02,0,1.19+j*.115,.06,2.26,.103,'Cedar')
   for k in [-1,1]:box(-.19,k*.84,.824,.35,.112,.357,'Chestnut')
 origin(10.5,10.5)
 for j in range(10):
  z=3.32+j*.117;r=2.96-j*.288
  rod((0,0,z),(0,0,z+.16),r,'Roof',6,r-.323)
  for i in range(6):
   a=i*pi/3;b0=a+pi/3
   u=V((cos(a),sin(a),0));v=V((cos(b0),sin(b0),0))
   for k in range(max(1,16-j)):
    h=u.lerp(v,k/(16-j));rod(h*r+V((0,0,z+.045)),h*(r-.31)+V((0,0,z+.19)),.043,'Steel',8)
 for i in range(6):
  a=i*pi/3;rod((3*cos(a),3*sin(a),3.39),(0,0,4.62),.084,'Roof')
 rod((0,0,4.47),(0,0,4.69),.39,"Roof",6,.065)
 ball((0,0,4.68),(.154,.154,.19),'Iron')
 rod((0,0,3.41),(0,0,3.22),.24,'Lamp')
if name=='Services':
 origin(6.9,-21.5)
 for i,m in enumerate(['Blue','Leaf','Gold','Teal','Iron']):
  x=-2.17+1.08*i
  box(x,-.19,.596,.908,1.06,.97,m,.049)
  box(x,-.21,1.109,.97,1.096,.096,'Iron',.031)
  box(x,-.21,1.182,.936,1.065,.071,m,.02)
  box(x,-.21,1.22,.625,.37,.019,'Black')
  box(x,.349,.849,.854,.026,.309,'Iron')
  for k in [-1,1]:
   rod((x+.3*k,-.65,.135),(x+.408*k,-.65,.135),.135,'Rubber')
   for l in range(4):box(x+k*(.27+l*.049),.343,.384,.014,.033,.44,'Steel')
  for j in range(5):
   if i==0:box(x+U(-.12,.12),-.21,1.237+j*.024,.4,.215,.02,'Box',az=U(-.4,.4))
   else:
    u=x+(j-2)*.103;v=U(-.32,-.1);z=U(1.235,1.345)
    rod((u,v,1.2),(u,v,z),.048,['Aqua','Grass','Steel','Ivory','Blue'][i])
    rod((u,v,z),(u,v,z+.035),.028,'Ivory')
 for i in range(3):
  x=1.43+i*.426
  ball((x,.84,.341),(.257,.25,.348),'Paper')
  rod((x,.84,.617),(x,.84,.752),.035,'Paper',8,.102)
  ring((x,.84,.646),(.068,0,0),(0,.068,0),.011,'Red')
 origin(19,-21.5)
 for j in range(5):box(-.45,-1.014+.094*j,.454,2.46,.088,.051,'Oak')
 for x in [-1.42,.52]:box(x,-.82,.222,.089,.411,.434,'Steel')
 for z in [.05,.76,.94]:rod((1,.44,z),(1,.44,z+.05),.18,'Bolt',24)
 rod((1,.44,.992),(1,.44,1),.139,'Black',24)
 for x,y,wid in [(6.9,-21.5,5.8),(19,-21.5,4),(-8.5,15.65,9)]:
  origin(x,y)
  box(0,-(1.49 if wid<9 else 1.14),2.25,wid,.039,.342,'Iron')
  for k in [-1,1]:
   box(0,k*(1.5 if wid<9 else 1.17),2.416,wid+.154,.128,.139,'Steel')
   for l in [-1,1]:
    u=k*(wid/2-.06);v=l*(1.44 if wid<9 else 1.09)
    box(u,v,.135,.18,.18,.27,'Iron')
    rod((u,v,1.846),(u-k*.42,v,2.358),.033,'Steel')
if name=='Office':
 origin(-6.5,-20)
 for x in [-.88,-.28]:
  box(x,-2.46,1.12,.493,.021,.278,'Screen')
  for k in [-1,1]:
   box(x+.118*k,-2.44,1.12,.006,.01,.27,'Iron')
   box(x,-2.44,1.12+.068*k,.474,.012,.007,'Iron')
  box(x,-2.26,.825,.45,.166,.03,'Iron')
  for i in range(13):
   for j in range(4):box(x-.187+i*.031,-2.318+j*.034,.845,.026,.028,.011,'Steel',.002)
 for i in range(7):box(.42,-2.48,.884+.007*i,.442,.307,.006,'Paper',az=U(-.081,.081))
 for x in [-1.04,1.04]:
  for j in range(3):
   box(x,-2.086,.18+j*.232,.532,.027,.21,'Oak')
   box(x,-2.057,.218+j*.232,.138,.037,.021,'Steel')
 rod((.862,-2.26,.805),(.862,-2.26,.976),.055,'Ivory',24)
 ring((.92,-2.26,.89),(.043,0,0),(0,0,.055),.011,'Ivory')
 for x in [-1.44,1.44]:
  box(x,-.16,1.99,.56,.098,.744,'Chestnut')
  for i in range(4):
   box(x,-.104,1.79+i*.142,.43,.025,.114,'Paper',az=U(-.05,.05))
 for i in range(4):
  x=-1.2+i*.83
  box(x,.029,2.284,.817,.058,.058,'Steel')
  box(x,-.619,2.947,.817,1.37,.083,'Teal',ax=.129)
 for k in [-1,1]:
  for i in range(7):box(2.018*k,-1.5,.11+i*.128,.044,2.99,.115,'Teal')
  for i in range(4):box(2.025*k,-.36-i*.75,1.742,.063,.044,1.475,'Steel')
 for x,y,z,w,d,h,a in [(-1.24,.34,0,.62,.43,.316,.05),(-1.3,.34,.317,.43,.34,.19,-.13),(-1.82,.36,0,.412,.33,.22,-.14),(-1.72,.724,0,.55,.296,.119,.08)]:
  origin(-6.5+x,-20+y,z,a)
  box(0,0,h/2,w,d,h,'Box',.009)
  box(0,0,h+.002,w,.055,.003,'Sand')
  box(-w*.21,d*.21,h+.004,.111,.066,.004,'Paper',az=.07)
  for k in [-1,1]:box(k*w*.5,0,h-.039,.004,.055,.079,'Sand')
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
