import bpy,bmesh,math,struct,pathlib
from mathutils import Vector
from math import sin,cos,pi

base=pathlib.Path(__file__).parent
group='Case'
parts={}
def mesh(mat,v,f,b=0):
 bm=bmesh.new()
 vs=[bm.verts.new(p) for p in v]
 for face in f:bm.faces.new([vs[i] for i in face])
 bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
 if b:bmesh.ops.bevel(bm,geom=list(bm.edges)+list(bm.verts),offset=b,segments=2,affect='EDGES',clamp_overlap=True)
 bm.normal_update()
 buf=parts.setdefault((group,mat),[])
 for tri in bm.calc_loop_triangles():
  n=tri[0].face.normal
  for loop in tri:
   x,y,z=loop.vert.co
   u,v=(-x,y) if abs(n.z)>.65 else ((z,y) if abs(n.x)>.65 else (-x,z))
   buf.append((x,y,z,*n,u*3+.51,v*3+.48))
 bm.free()
def box(mat,x,y,z,w,h,d,b=0):
 v=[(x+i*w/2,y+j*h/2,z+k*d/2) for k in [-1,1] for j in [-1,1] for i in [-1,1]]
 mesh(mat,v,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)],b)
def rod(mat,a,b,r,N=12):
 p,q=Vector(a),Vector(b);n=(q-p).normalized();u=n.orthogonal().normalized()*r;w=n.cross(u)
 v=[t+u*cos(i*2*pi/N)+w*sin(i*2*pi/N) for t in (p,q) for i in range(N)]
 mesh(mat,v,[tuple(range(N)),tuple(range(N,2*N))]+[(i,(i+1)%N,(i+1)%N+N,i+N) for i in range(N)])
def bolt(x,y,z,r=.006):
 rod('Chrome',(x,y,z),(x,y,z+.004),r)
 box('Ink',x,y,z+.0043,r*1.5,.0014,.0007)
 box('Ink',x,y,z+.0043,.0014,r*1.5,.0007)
def decal(x,y,z,w,h,atlas,top=False):
 a,b,W,H=atlas
 v=[(x+i*w/2,y if top else y-k*h/2,z+k*h/2 if top else z) for k in [-1,1] for i in [1,-1]]
 for i in (0,1,2,1,3,2):
  parts.setdefault((group,'Print'),[]).append((*v[i],0,1 if top else 0,0 if top else 1,(a+(W-3 if i%2 else 3))/2048,1-(b+(H-3 if i>1 else 3))/2048))
def path(m,p,r,N=7):
 for a,b in zip(p,p[1:]):rod(m,a,b,r,N)
def lathe(m,x,z,profile,N=32):
 v=[(x+r*cos(i*2*pi/N),y,z+r*sin(i*2*pi/N)) for r,y in profile for i in range(N)]
 f=[(j*N+i,j*N+(i+1)%N,(j+1)*N+(i+1)%N,(j+1)*N+i) for j in range(len(profile)-1) for i in range(N)]
 mesh(m,v,f+[tuple(range(N)),tuple(range(len(v)-N,len(v)))]) if m!='Blue' else mesh(m,v,f+[(i,(i+1)%N,len(v)-N+(i+1)%N,len(v)-N+i) for i in range(N)])
group='Telephone'
box('Ink',1.13,.819,.104,.258,.022,.25,.009)
box('Cream',1.13,.853,.104,.29,.065,.29,.016)
box('Ink',1.13,.86,.104,.291,.003,.289,.001)
box('Cream',1.13,.877,.104,.29,.033,.29,.011)
box('Ink',1.068,.894,.006,.151,.007,.052,.003)
decal(1.068,.8978,.006,.14,.042,(576,1280,448,125),True)
for i in range(3):
 for h in range(4):
  x,z=1.118-i*.048,.066+.038*h
  box('Ink',x,.894,z,.043,.004,.033,.0018)
  box('Ivory',x,.901,z,.038,.014,.028,.004)
  decal(x,.9084,z,.025,.023,(1536+i*128,768+h*128,128,128),True)
for i in range(3):box('Red' if i==2 else 'Graphite',1.118-i*.048,.898,.22,.04,.011,.018,.004)
decal(1.063,.845,.2496,.123,.023,(576,1420,448,90))
# Curved bakelite handset
v=[];f=[]
profile=[(-.031,.918,.024,.017),(-.024,.922,.039,.028),(-.012,.925,.042,.032),(.012,.927,.042,.032),(.033,.934,.036,.026),(.051,.948,.027,.016),(.11,.954,.025,.015),(.162,.948,.027,.016),(.179,.934,.036,.026),(.201,.927,.042,.032),(.225,.925,.042,.032),(.239,.922,.038,.028),(.244,.918,.026,.02)]
for k,(z,y,w,h) in enumerate(profile):
 for i in range(20):
  a=i*pi/10
  def shape(a):return math.copysign(abs(a)**.65,a)
  v.append((1.218+w*shape(cos(a)),y+h*shape(sin(a)),z))
  if k:f.append(((k-1)*20+i,(k-1)*20+(i+1)%20,k*20+(i+1)%20,k*20+i))
mesh('Graphite',v,f+[tuple(range(20)),tuple(range(len(v)-20,len(v)))])
for z in [0,.21]:
 rod('Ink',(1.218,.893,z),(1.218,.902,z),.039,24)
for i in range(4):box('Ink',1.218,.957,.001+i*.004,.023,.0018,.0016)
path('Ink',[(1.22,.925,.24),(1.254,.921,.28),(1.304,.873,.263),(1.317,.834,.237)]+[(1.317+.012*cos(i*pi/3),.828+.012*sin(i*pi/3),.227-i*.00193) for i in range(133)]+[(1.271,.844,-.025)],.0025,6)
# Mug, enamel rim and dark coffee meniscus
x=.875
lathe('Ceramic',x,.21,[(.033,.808),(.034,.813),(.041,.818),(.045,.917),(.044,.92),(.041,.92),(.04,.917),(.037,.828)])
lathe('Blue',x,.21,[(.045,.911),(.0455,.917),(.044,.92),(.041,.9205),(.04,.917),(.04,.911)])
lathe('Coffee',x,.21,[(.039,.891),(.04,.902),(.039,.9),(.036,.899)])
lathe('Coffee',x,.21,[(.04,.899),(.039,.8995)])
path('Ceramic',[(x+.042+.034*sin(i*pi/16),.864+.031*cos(i*pi/16),.21) for i in range(17)],.006,10)
# Handheld radio
box('Graphite',.778,.908,-.153,.094,.2,.069,.009)
for i in range(9):box('Ink',.778,.89+i*.008,-.118,.074,.004,.003,.001)
for x in [.75,.78,.81]:rod('Ink',(x,1,-.153),(x,1.03,-.153),.011)
rod('Graphite',(.81,1.03,-.153),(.81,1.22,-.153),.006)
decal(.778,.981,-.117,.077,.021,(576,1536,448,100))
for i in range(3):box('Red' if not i else 'Steel',.757+i*.021,.86,-.117,.016,.014,.004,.002)
group='Talismans'
box('Mahogany',.672,.822,.173,.242,.028,.17,.005)
box('Brass',.672,.836,.173,.231,.004,.156,.001)
box('Red',.672,.84,.173,.222,.005,.151,.0015)
for i in range(3):
 x=.744-.072*i
 box('Mahogany',x,.925,.144,.051,.159,.026,.005)
 box('Gold',x,.94,.162,.064,.193,.009,.002)
 decal(x,.94,.167,.063,.192,(1024+168*i,0,168,720))
 box('Brass',x,.853,.169,.063,.019,.022,.003)
 bolt(x,.853,.18,.004)
group='Input'
box('Ink',.045,.82,.18,.478,.024,.173,.008)
box('Graphite',.045,.83,.18,.472,.013,.168,.005)
for h in range(5):
 for i in range(16):
  if h==4 and 4<=i<10:continue
  x=.2595-i*.0286;z=.118+h*.031
  box('Ink',x,.839,z,.026,.013,.028,.003)
  box('Graphite',x,.845,z,.024,.009,.025,.002)
  decal(x,.8498,z,.021,.021,(i*96,h*96+768,96,96),True)
box('Graphite',.0736,.842,.242,.168,.016,.025,.004)
for i in range(3):box('Teal',-.141-i*.01,.837,.101,.005,.002,.002)
box('Ink',-.361,.810,.184,.211,.004,.242,.001)
box('Pad',-.361,.813,.184,.206,.003,.236,.001)
decal(-.423,.8148,.282,.068,.016,(576,1536,448,100),True)
# Rounded mouse body
v=[];f=[]
for k in range(10):
 a=k*pi/20
 for i in range(24):
  b=i*pi/12
  v.append((-.36+.036*cos(a)*cos(b),.815+.04*sin(a),.18+.059*cos(a)*sin(b)+.012*sin(a)))
  if k: f.append(((k-1)*24+i,(k-1)*24+(i+1)%24,k*24+(i+1)%24,k*24+i))
mesh('Graphite',v,f+[tuple(range(24)),tuple(range(216,240))])
rod('Ink',(-.364,.848,.162),(-.356,.848,.162),.011)
path('Ink',[(-.36,.818,.13),(-.388,.812,.062),(-.437,.812,.004),(-.46,.812,-.13)],.002)
group='Journal'
box('Pad',-.748,.815,.11,.519,.014,.364,.005)
for i in range(2):
 x=-.621-i*.254
 box('Ivory',x,.829,.11,.245,.017,.348,.004)
 decal(x,.838,.11,.243,.344,(i*512,0,512,736),True)
 for k in range(4):box('Cream',x,.824+.003*k,.284,.239,.0007,.001)
for i in range(15):
 z=-.046+i*.022
 path('Steel',[(-.747+.016*cos(a*pi/8),.834+.013*sin(a*pi/8),z) for a in range(9)],.00135,5)
rod('Blue',(-.562,.844,.212),(-.597,.844,.066),.005)
rod('Steel',(-.562,.844,.212),(-.56,.844,.224),.002)
rod('Ink',(-.591,.845,.095),(-.599,.845,.06),.006)
box('Ivory',-.788,.923,-.205,.302,.221,.024,.003)
box('Red',-.788,.821,-.209,.313,.025,.131,.005)
decal(-.788,.929,-.192,.299,.203,(0,1280,560,384))
for i in range(10):
 x=-.923+i*.03
 path('Steel',[(x,1.029+.016*sin(a*pi/6),-.205+.019*cos(a*pi/6)) for a in range(13)],.002,6)
for i in range(6):
 for h in range(3):decal(1.015+i*.1,1.682-h*.219,-.2128,.069,.032,(1024+164*i,1280+110*h,164,110))
group='Parcel'
box('Kraft',0,0,0,.345,.339,.299,.004)
for s in [-1,1]:
 box('Kraft',s*.086,.169,0,.171,.002,.298)
 box('Tape',0,.127,s*.15,.052,.085,.001)
box('Tape',0,.1702,0,.052,.001,.3)
box('Tape',.001,.1707,0,.002,.001,.295)
decal(-.052,.1715,-.006,.134,.189,(1536,0,512,720),True)
decal(.055,.009,.1508,.148,.207,(1536,0,512,720))
with (base/'desk.bin').open('wb') as f:
 for (g,m),buf in parts.items():
  f.write((g+' '+m+'\n').encode());f.write(struct.pack('<I',len(buf)))
  for a in buf:f.write(struct.pack('<8f',*a))
print(sum(len(v) for v in parts.values())//3,'triangles')
