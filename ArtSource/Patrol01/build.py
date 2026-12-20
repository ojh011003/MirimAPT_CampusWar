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
if name!='Station':
 suv=name=='Utility';mini=name=='City'
 L,W,H,T,A,rad={'Sedan':(2.21,.904,1.46,1.36,.94,.318),'Utility':(2.195,.926,1.715,1.34,1.022,.357),'City':(1.85,.806,1.547,1.21,.912,.289)}[name]
 # body stations from nose to tail
 stations=[(-1,.81,-.183),(-.971,.939,-.108),(-.883,.985,-.077),(-.69,1,-.041),(-.51,1,-.024),(-.25,.993,-.018),(.1,.991,0),(.57,1,.051),(.83,.993,.066),(.962,.951,.034),(1,.836,-.043)]
 def section(y):
  for (a,b,c),(d,e,f) in zip(stations,stations[1:]):
   if a*L-.0001<=y<=d*L+.0001:
    t=(y/L-a)/(d-a);return W*(b+t*(e-b)),A+c+t*(f-c)
 def shape(y):
  w,h=section(y)
  dist=min(abs(y-T),abs(y+T))
  z=.176 if dist>rad+.047 else .317+((rad+.048)**2-dist**2)**.5
  return [(x*w,y,k) for x,k in [(0,.19),(.91,.19),(.966,z),(.998,z+(h-z)*.36),(1,h-.078),(.978,h-.016),(.91,h+.012),(.66,h+.028),(0,h+.037)]]
 ys=sorted(set([l*L for l,_,_ in stations]+[t*T+(rad+.048)*cos(i*pi/18) for t in [-1,1] for i in range(19)]+[t*T+k*(rad+.05) for t in [-1,1] for k in [-1,1]]))
 for k in [-1,1]:
  rings=[[ (k*x,y,z) for x,y,z in shape(j)] for j in ys]
  v=sum(rings,[]);f=[]
  for i in range(len(rings)-1):
   for n in range(8):
    j=i*9+n;face=(j,j+9,j+10,j+1);f.append(face if k==1 else face[::-1])
  for i in (0,len(rings)-1):
   face=tuple(range(i*9,i*9+9));f.append(face if (i==0)==(k==1) else face[::-1])
  geo(v,f,'Paint',0,'Coach')
 box(0,0,.264,W*1.76,L*1.78,.212,'Black')
 rear=.91 if suv or mini else .713
 top=.681 if suv or mini else .368
 prof=[(-.542,.956,A+.006),(-.223,.798,H-.068),(-.157,.786,H-.029),(.101,.779,H-.019),(top,.772,H-.045),(top+.055,.782,H-.086),(rear,.951,A+.068)]
 for k in [-1,1]:
  side=[(x*W*k,l*L,h) for l,x,h in prof]
  for i,(p,q) in enumerate(zip(side,side[1:])):
   mid=lambda a:(0,a[1],a[2]+.038)
   quad(p,q,mid(q),mid(p),'Tint' if i in [0,5] else 'Paint')
  pipe(side,.032,'Paint')
  sill=lambda p:(k*W*.956,p[1],A+.035+.056*p[1]/L)
  for p,q in zip(side,side[1:]):quad(p,q,sill(q),sill(p),'Tint')
  pipe([sill(p) for p in side],.014,'Alloy')
  for p in [side[3],side[4]]:
   rod(sill(p),p,.043,'Black')
  for y in [-.51*L,.1*L,.52*L]:
   w,h=section(y)
   pipe([(k*w*f,y,z) for f,z in [(.962,h+.008),(1.002,h-.079),(1,.61),(.984,.349),(.969,.23)]],.004,'Black',6)
  for y in [-.086,.397*L]:
   w,h=section(y)
   box(k*w,y,h-.137,.034,.169,.035,'Alloy')
  box(k*W*.975,0,.208,.055,2*(T-rad-.06),.088,'Rubber' if suv else 'Paint')
  box(k*W*.998,0,.251,.023,2*(T-rad-.06),.012,'Alloy')
  rod((k*W*.94,-.39*L,A+.046),(k*(W+.092),-.4*L,A+.126),.03,'Black')
  ball((k*(W+.09),-.4*L,A+.138),(.112,.08,.063),'Paint')
  ball((k*(W+.09),-.4*L+.049,A+.139),(.093,.038,.047),'Alloy')
  if suv:
   pipe([(k*.611,y*L,H+z) for y,z in [(-.17,-.014),(-.11,.064),(.6,.052),(.68,-.033)]],.024,'Alloy')
  for t in [-1,1]:
   y=T*t
   def hub(x):return (k*(W+x),y,rad)
   rod(hub(-.211),hub(-.009),rad*.96,'Tyre',36)
   ring(hub(-.066),(0,rad-.062,0),(0,0,rad-.062),.062,'Tyre',36)
   rod(hub(-.015),hub(.001),rad*.68,'Alloy',32)
   rod(hub(.001),hub(.004),rad*.606,'Rubber',32)
   for i in range(10):
    a=tau*i/10
    rod(hub(.009),(k*(W+.008),y+rad*.61*cos(a),rad+rad*.61*sin(a)),.035,'Alloy',6,.018)
   rod(hub(.007),hub(.027),.069,'Steel',16)
   for i in range(5):
    a=tau*i/5;box(k*(W+.027),y+.045*cos(a),rad+.045*sin(a),.01,.012,.012,'Bolt',0)
   for i in range(36):
    a=tau*i/36;box(k*(W-.116),y+(rad-.006)*cos(a),rad+(rad-.006)*sin(a),.14,.017,.032,'Rubber',0,ax=a)
   pipe([(k*W,y+(rad+.045)*cos(i*pi/22),.317+(rad+.045)*sin(i*pi/22)) for i in range(23)],.019,'Rubber' if suv else 'Paint',8)
  for t in [-1,1]:
   z=A+(.0 if t>0 else -.197)
   box(k*W*.683,t*(L-.019),z,W*.467,.093,.152,'Black',.025,az=-k*t*.19)
   for i in range(6):
    box(k*W*(.495+.071*i),t*(L+.059-.012*i),z,.064,.036,.106,'Gold' if i==5 else 'Tail' if t>0 else 'Lens',.008)
   box(k*W*.676,t*(L+.014),.367,.26,.044,.075,'Tail' if t>0 else 'Black')
 for t in [-1,1]:
  box(0,t*(L-.008),.289,W*1.64,.103,.112,'Rubber')
  box(0,t*(L+.013),.404,W*.946,.071,.133,'Black')
  box(0,t*(L+.017),.538,.536,.054,.13,'Label')
  for i,n in enumerate([2,6,0,8,3,7,5]):
   for j,seg in enumerate(['abcdef','bc','abdeg','abcdg','bcfg','acdfg','acdefg','abc','abcdefg','abcdfg'][n]):
    xx,zz={'a':(0,1),'b':(1,.5),'c':(1,-.5),'d':(0,-1),'e':(-1,-.5),'f':(-1,.5),'g':(0,0)}[seg]
    box(-t*((i-3)*.062+xx*.017),t*(L+.047),.538+zz*.039,.037 if not xx else .008,.005,.008 if not xx else .039,'Black',0)
  ball((0,t*(L+.049),A+(.0 if t>0 else -.195)),(.052,.019,.033),'Alloy')
 box(0,-L-.013,A-.196,W*.895,.058,.158,'Black')
 for i in range(4):box(0,-L-.045,A-.249+i*.035,W*.867,.014,.009,'Alloy',0)
 for x in [-.39,.39]:
  for y in [-.305,.697]:
   box(x,y,A+.056,.43,.194,.449,'Vinyl',.042)
   box(x,y,A+.321,.24,.163,.156,'Rubber',.032)
  rod((x,-.491*L,A+.105),(x+.27,-.488*L,A+.116),.009,'Black')
 box(0,-.435*L,A+.04,1.38,.46,.096,'Rubber')
 ring((-.37,-.705,A+.113),(.163,0,0),(0,.066,.146),.016,'Black')
else:
 box(0,0,.772,2.76,.731,.058,'Walnut',.012)
 box(0,0,.803,2.744,.721,.009,'Oak')
 box(0,-.323,.436,2.59,.04,.625,'Walnut')
 for k in [-1,1]:
  x=1.09*k
  box(x,0,.372,.513,.661,.74,'Walnut')
  for i in range(3):
   z=.172+i*.226
   box(x,.334,z,.495,.038,.215,'Chestnut')
   box(x,.354,z+.033,.165,.013,.051,'Black')
   box(x,.371,z+.051,.171,.019,.019,'Alloy')
   box(x+.166,.356,z,.094,.009,.033,'Label')
  x=k*.314
  box(x,-.109,.825,.282,.203,.034,'Black')
  box(x,-.171,1,.057,.058,.341,'Steel')
  box(x,-.122,1.106,.602,.058,.371,'Rubber',.012)
  box(x,-.09,1.111,.57,.011,.321,'LCD',0,g='East' if k>0 else 'West')
  box(x-.249,-.09,.936,.011,.007,.005,'LED')
  pipe([(x,-.138,1),(x-.061,-.225,.828),(-.573,-.287,.828)],.007,'Black')
 origin(.389,0)
 box(-.348,.179,.821,.484,.164,.026,'Black')
 for i in range(16):
  for h in range(5):
   if h==4 and 4<=i<=9:continue
   box(-.557+i*.028,.121+h*.029,.841,.024,.025,.014,'Vinyl',.002)
 box(-.376,.237,.841,.159,.025,.014,'Vinyl')
 box(-.754,.177,.81,.223,.245,.005,'Teal')
 ball((-.75,.176,.829),(.037,.062,.028),'Black')
 pipe([(-.75,.13,.829),(-.814,.037,.816),(-.874,-.149,.816)],.003,'Black')
 # swivel chair
 origin(0,.782)
 for i in range(5):
  a=i*tau/5;x=.26*cos(a);y=.26*sin(a)
  rod((0,0,.155),(x,y,.084),.026,'Steel')
  ball((x,y,.051),(.039,.031,.051),'Black')
 rod((0,0,.098),(0,0,.44),.048,'Black')
 box(0,0,.463,.494,.473,.111,'Iron',.026)
 box(0,.232,.668,.068,.04,.426,'Black')
 box(0,.213,.85,.477,.103,.412,'Iron',.023,ax=-.129)
 for i in range(5):box(0,.155+i*.007,.735+i*.054,.404,.019,.049,'Teal',.004,ax=-.129)
 for k in [-1,1]:
  rod((k*.248,0,.419),(k*.248,0,.676),.018,'Steel')
  box(k*.248,0,.671,.062,.299,.038,'Black')
 origin(-.746,.111,.808,-.025)
 box(0,0,.015,.524,.355,.03,'Teal')
 for k in [-1,1]:
  x=k*.124
  box(x,0,.035,.24,.329,.012,'Log')
  for i in range(12):
   y=-.105+i*.021
   box(x,y,.042,.216,.001,.001,'Iron',0)
   if i<8:
    for h in range(7):box(x-.062+h*.016,y+.009,.042,.012,U(.001,.004),.001,'Blue',0,az=U(-.32,.32))
  for i in range(5):box(x-.108+i*.054,.01,.042,.001,.231,.001,'Iron',0)
  box(x,-.134,.042,.105,.011,.001,'Iron',0)
 rod((.167,-.051,.049),(.215,.094,.049),.006,'Blue')
 origin(0,0)
 # desk phone and cord
 box(1.131,.104,.848,.292,.294,.079,'Ivory',.012)
 for i in range(3):
  for h in range(4):box(1.016+.045*i,.07+.041*h,.894,.036,.031,.012,'Iron' if h<3 else 'Red',.002)
 box(1.067,.011,.894,.137,.053,.013,'Teal')
 box(1.221,.104,.94,.064,.271,.049,'Vinyl',.012)
 for y in [0,.209]:box(1.221,y,.922,.081,.084,.074,'Vinyl',.014)
 pipe([(1.266+.032*sin(t*pi/60)+.012*cos(t*1.57),.22-t*.0022,.899-.08*sin(t*pi/120)+.011*sin(t*1.57)) for t in range(121)],.003,'Black',5)
 box(.793,-.161,.913,.095,.078,.209,'Black')
 rod((.813,-.161,.992),(.813,-.161,1.216),.008,'Rubber')
 for i in range(6):box(.793,-.12,.951+i*.009,.072,.005,.004,'Steel',0)
 box(.793,-.12,.916,.054,.008,.027,'LED')
 for x in [.875]:
  rod((x,.204,.809),(x,.204,.929),.038,'Ivory',28,.049)
  rod((x,.204,.928),(x,.204,.93),.043,'Coffee',28)
  ring((x+.05,.204,.866),(.034,0,0),(0,0,.039),.006,'Ivory')
 # Charm display, separate from the chair and phone.
 origin(.672,.173)
 box(0,0,.821,.244,.179,.026,'Walnut',.005)
 box(0,0,.836,.228,.165,.008,'Red',0)
 for k in (-1,0,1):
  x=k*.068
  box(x,0,.937,.065,.025,.2,'Gold',.005)
  for a in (-1,1):
   box(x+a*.027,.013,.938,.002,.002,.182,'Red',0)
  box(x,.013,.941,.005,.003,.119,'Red',0)
  for i in range(5):
   box(x,.014,1.004-i*.024,.041-i%2*.018,.003,.005,'Red',0,ay=(i%3-1)*.36)
  for a in (-1,1):
   box(x+a*.009,.014,.914,.005,.003,.042,'Red',0,ay=-a*.42)
  box(x,.014,.869,.024,.003,.018,'Red',0)
 origin(0,0)
 # window-mounted key cabinet
 box(1.265,-.302,1.386,.703,.125,.772,'Walnut')
 box(1.265,-.234,1.386,.661,.016,.726,'Vinyl')
 for i in range(6):
  x=1.015+i*.1
  for h in range(3):
   z=1.64-h*.219
   box(x,-.218,z+.042,.071,.009,.034,'Label')
   rod((x,-.23,z),(x,-.173,z),.006,'Alloy')
   if (i+h)%5:
    ring((x,-.185,z-.019),(.021,0,0),(0,0,.021),.003,'Alloy',16,5)
    box(x,-.185,z-.061,.034,.009,.056,['Teal','Red','Gold'][h])
    box(x,-.185,z-.111,.012,.006,.053,'Alloy')
    for n in range(3):box(x+.009,-.185,z-.13+n*.009,.014,.006,.005,'Alloy',0)
 # flip calendar
 origin(-1.206,0)
 box(.418,-.212,.925,.31,.026,.23,'Log',ax=.124)
 for i in range(7):
  for h in range(5):
   box(.311+i*.035,-.19+h*.003,.958-h*.025,.016,.004,.009,'Red' if i==6 else 'Iron',0)
 box(.418,-.204,1.007,.303,.016,.041,'Red')
 for i in range(10):ring((.283+.03*i,-.225,1.038),(0,.021,0),(0,0,.016),.002,'Steel',12,4)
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
