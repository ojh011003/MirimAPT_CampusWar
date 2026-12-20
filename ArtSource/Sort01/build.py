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
palette.update(Chalk='dddeda',Pearl='a9c4ce',Smoke='647884',Milk='ece5d6',Ocean='196982',Stamp='30798c',Dark='1b2529',Alu='c4c9cc',Jade='30857a',Amber='8d5324',Jute='b38750',Seam='c5b492',Pet='75bbcd',Green='6a9649',Lime='a3b649',Coral='da5240',Pear='beccbc')
def lathe(profile,m,n=24,g='Fixed'):
 vs=[];fs=[]
 for j,(z,rad) in enumerate(profile):
  for i in range(n):
   t=tau*i/n;vs.append((rad*cos(t),rad*sin(t),z))
   if j:
    h=j*n+i;l=j*n+(i+1)%n;fs.append((h-n,l-n,l,h))
 fs.extend([tuple(reversed(range(n))),tuple(range(len(vs)-n,len(vs)))])
 geo(vs,fs,m,0,g)
def sack(x,y,w,d,h,slant,col,tag,seed):
 rng=random.Random(seed)
 origin(x,y,0,rng.uniform(-.8,.8))
 N=88;H=48
 profile=[(.0,.64),(.043,.88),(.16,.985),(.33,1),(.52,.95),(.68,.85),(.78,.69),(.89,.394),(.962,.146),(1,.11)]
 bulges=[(rng.random()*tau,rng.uniform(.18,.78),rng.uniform(-.102,.174)) for i in range(21)]
 vs=[];fs=[];marks=[]
 for j in range(H+1):
  z=j/H
  for (lo,r0),(hi,r1) in zip(profile,profile[1:]):
   if lo<=z<=hi:rad=r0+(r1-r0)*(z-lo)/(hi-lo);break
  for i in range(N):
   t=tau*i/N;u=t+z*.39+.053*sin(8*z+3*t+seed)
   a=sum(v*math.exp(-11*(1-cos(t-q))-64*(z-r)**2) for q,r,v in bulges)
   pleat=(.026+.085*z**3)*sin(13*u+seed)+.023*sin(24*u+2*sin(z*9))+.011*cos(37*u-z*15)
   fold=.027*sin(41*z+3*sin(t*4+z*6)+seed)*(.8+.2*cos(7*t))
   S=rad*(1+a+pleat+fold+.027*cos(5*u+seed))
   pt=(slant*z*z+w*S*cos(t),.04*sin(z*pi+seed)*z+d*S*sin(t),h*(z+sin(pi*z)*(.024*sin(3*t+seed)+.01*cos(7*t-12*z))))
   vs.append(pt)
   if j:
    k=j*N+i;l=j*N+(i+1)%N
    face=(k-N,l-N,l,k)
    marked=tag and ((j in [13,30] and 10<i<35) or (j in [16,17,19,22,23,26] and 14<i<31 and (i+j*2)%7!=0) or (j in range(13,31) and i in [10,35]))
    (marks if marked else fs).append(face)
 fs.append(tuple(reversed(range(N))))
 geo(vs,fs,col,0,'Film')
 if marks:
  pts=[];faces=[]
  for face in marks:
   k=len(pts);pts.extend(vs[l] for l in face);faces.append((k,k+1,k+2,k+3))
  geo(pts,faces,'Stamp',0,'Ink')
 cy=.04*sin(pi+seed)
 ball((slant,cy,h),(.058,.048,.041),col)
 for t in [0,.01]:ring((slant,cy,h+t),(.046,0,0),(0,.041,0),.005,'Coral' if tag else 'Seam')
 for k in [-1,1]:
  v=[];f=[]
  for j in range(16):
   z=j/15
   for i in range(22):
    t=tau*i/22;rad=(.017+z*.039)*(1+.21*sin(t*5+z*3))
    v.append((slant+k*(.015+.094*z)+rad*cos(t),cy+.024*sin(z*3+seed)+rad*sin(t),h+.013+(.095+.022*k)*z-.039*z*z+.012*z*cos(3*t)))
    if j:
     l=j*22+i;o=j*22+(i+1)%22;f.append((l-22,o-22,o,l))
  geo(v,f+[q[::-1] for q in f],col,0,'Film')
  pipe([(slant,cy,h+.013),(slant+k*.062,cy+.018,h-.034),(slant+k*.084,cy+.054,h-.083)],.004,'Coral' if tag else 'Seam',6)
if name=='Sacks':
 sack(.0,.0,.267,.242,.599,.059,'Chalk',True,3)
 sack(.48,-.061,.209,.224,.46,-.04,'Pearl',False,8)
 sack(.967,.014,.277,.244,.64,-.092,'Milk',True,4)
 sack(.512,.29,.188,.156,.316,.045,'Smoke',False,5)
if name=='Tub':
 # Four open walls, reinforced lip, recessed base and axle.
 box(0,0,.179,.83,.944,.094,'Dark',.018)
 for k in [-1,1]:
  box(k*.424,0,.617,.049,1.01,.95,'Blue',.011,ay=k*.042)
  box(0,k*.505,.617,.858,.047,.95,'Blue',.011,ax=-k*.041)
  box(k*.449,0,1.088,.073,1.117,.065,'Blue',.012)
  box(0,k*.526,1.088,.85,.065,.065,'Blue',.012)
  box(k*.448,0,1.026,.047,1.076,.028,'Dark')
  box(0,k*.525,1.026,.858,.038,.029,'Dark')
  box(k*.365,.532,.566,.036,.042,.727,'Blue',.008,ax=-.041)
  for u in range(3):box(k*(.18+u*.054),.522,.405,.024,.036,.335,'Blue',.005,ax=-.041)
  rod((k*.31,-.386,.14),(k*.444,-.386,.14),.14,'Rubber',24)
  rod((k*.441,-.386,.14),(k*.452,-.386,.14),.089,'Steel',18)
  rod((k*.452,-.386,.14),(k*.459,-.386,.14),.031,'Alu')
  box(k*.328,.362,.095,.083,.085,.189,'Dark')
  box(k*.331,-.509,1.089,.093,.128,.107,'Blue')
  rod((k*.265,-.522,1.136),(k*.417,-.522,1.136),.038,'Iron',18)
  for z in [.716,.945]:
   rod((k*.373,.576,z),(k*.373,.588,z),.009,'Alu',8)
 box(0,.549,.832,.829,.061,.294,'Dark',.014)
 box(0,.58,.718,.668,.003,.009,'Blue',0)
 box(0,.539,.191,.32,.09,.052,'Rubber')
 for i in range(11):box((i-5)*.025,.557,.219,.011,.055,.008,'Steel',.001)
if name=='Cover':
 box(0,.523,.031,.969,1.141,.06,'Blue',.014)
 box(0,.524,.068,.81,.927,.026,'Blue',.006)
 for k in [-1,1]:
  box(k*.391,.504,.087,.045,.879,.04,'Blue',.009)
  box(k*.364,.52,-.007,.025,.903,.017,'Dark')
  box(0,.52+.44*k,-.007,.741,.024,.018,'Dark')
  rod((k*.129,.979,.068),(k*.129,.979,.144),.021,'Dark')
  rod((k*.173,0,0),(k*.259,0,0),.043,'Blue',18)
 for i in [-1,0,1]:box(.182*i,.501,.084,.031,.697,.021,'Blue')
 rod((-.161,.979,.144),(.161,.979,.144),.024,'Rubber',18)
 rod((-.429,0,0),(.429,0,0),.019,'Alu',14)
if name.startswith('Load'):
 mode=int(name[-1])
 random.seed(107+mode)
 box(0,0,.575,.776,.914,.095,'Dark')
 if mode==0:
  for k in range(2):
   for j in range(2):
    for i in range(9):
     origin((k-.5)*.382,(j-.5)*.429,.633+i*.034,U(-.16,.16))
     box(0,0,0,.33,.394,.031,['Jute','Box','Paper'][i%3],.002)
     box(0,.0,.016,.05,.392,.002,'Seam',0)
     if i==8:
      for l in range(7):box(.082,-.132+.01*l,.018,.064,.004,.002,'Iron',0)
  origin(.054,-.05,.94,.32)
  for i in range(6):box(0,0,i*.008,.319,.388,.008,'Paper',.001,az=i*.021)
  for k in [-1,1]:box(k*.096,0,.051,.009,.399,.007,'Jute')
 elif mode==3:
  for i in range(3):
   for j in range(4):
    for h in range(2):
     origin((i-1)*.241+U(-.03,.03),(j-1.5)*.215+U(-.027,.027),.698+.158*h+U(-.043,.043),U(-1,1))
     vs=[];fs=[]
     for k in range(13):
      z=pi*(k/12-.5)
      for l in range(21):
       t=tau*l/21
       rad=(1+.16*sin(7*t+z*5)+U(-.098,.098))*cos(z)
       vs.append((.132*rad*cos(t),.114*rad*sin(t),.116*sin(z)+U(-.021,.021)))
       if k:
        p=k*21+l;q=k*21+(l+1)%21;fs.append((p-21,q-21,q,p))
     geo(vs,fs,random.choice(['Chalk','Smoke','Pearl','Pear','Milk']),0,'Film')
 else:
  for i in range(5):
   for j in range(6):
    x=(i-2)*.147;y=(j-2.5)*.14
    h=U(.69,.784) if mode!=2 else U(.76,.87)
    if j in (1,4) and i in (1,2,3):
     if i==1:continue
     if i==2:
      for z0 in [.677,.795]:
       origin(0,y,z0)
       R=R@M.Rotation(pi*.5,3,'Y')
       lathe([(-.199,.056),(.191,.056)],'Alu' if mode==2 else 'Ivory',14)
      origin(0 if mode==2 else -.104,y,.91,U(-.04,.04))
      R=R@M.Rotation(pi*.5,3,'Y')
     else:continue
    else:
     origin(x,y,h,U(-pi,pi))
    R=R@M.Rotation(U(-.16,.16),3,'X')
    if mode==2:
     m=random.choice(['Coral','Ocean','Green','Alu','Gold'])
     for z in [0,-.192]:
      lathe([(z,.049),(z+.01,.057),(z+.162,.057),(z+.176,.049),(z+.184,.05)],m,16)
      lathe([(z+.062,.058),(z+.083,.058)],'Chalk',16)
     lathe([(.182,.05),(.19,.051)],'Alu',16)
     ring((0,0,.191),(.047,0,0),(0,.047,0),.003,'Steel',16,5)
     ball((0,.021,.191),(.017,.012,.002),'Black')
     ring((0,-.009,.195),(.009,0,0),(0,.013,0),.003,'Steel',10,5)
    else:
     m=random.choice(['Amber','Jade','Grass']) if mode==1 else random.choice(['Pet','Chalk','Aqua'])
     lathe([(-.068,.047),(-.051,.06),(.098,.06),(.119,.058),(.16,.056),(.189,.046),(.212,.024),(.262,.022)],m,18)
     lathe([(.006,.061),(.086,.061)],random.choice(['Ivory','Jute','Coral','Ocean','Lime']),18)
     lathe([(.04,.062),(.049,.062)],'Chalk',16)
     if mode==4:
      for k in range(3):ring((0,0,.102+k*.018),(.058,0,0),(0,.058,0),.004,m,16,5)
     if U(0,1)>.32:lathe([(.251,.026),(.274,.026)],random.choice(['Ivory','Gold','Blue']),16)
     else:
      lathe([(.263,.017),(.264,.017)],'Black',16)
      ring((0,0,.263),(.021,0,0),(0,.021,0),.004,m,16,5)
for (g,m,e),(v,f) in groups.items():
 mesh=b.data.meshes.new(g+'_'+m);mesh.from_pydata(v,[],f);mesh.update()
 obj=b.data.objects.new(g+'_'+m,mesh);s.collection.objects.link(obj)
 mat=b.data.materials.get(m)
 if not mat:
  mat=b.data.materials.new(m);mat.diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(palette[m]))+(1,)
 mesh.materials.append(mat)
 if g=='Film':
  for poly in mesh.polygons:poly.use_smooth=True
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
