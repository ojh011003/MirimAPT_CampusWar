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
   buf.append((x,y,z,*n,(x/1.13+.5 if mat in ("Daylight","Tungsten") else u*1.5+.5),v*1.5+.5))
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
group='Tray'
# mounting feet, bent sheet and stained reflector
for x in [-.47,.47]:
 box('Soot',x,-.009,0,.092,.018,.21,.002)
box('Case',0,-.038,0,1.30,.054,.218,.009)
box('Rust',0,-.062,0,1.318,.008,.258,.003)
box('Enamel',0,-.072,0,1.332,.014,.274,.004)
box('Case',0,-.088,0,1.211,.035,.055,.005)
for s in [-1,1]:
 box('Case',0,-.084,s*.134,1.324,.034,.008,.003)
 box('Rust',0,-.10,s*.134,1.32,.003,.009,.001)
 for x in [-.52,-.292,.292,.52]:
  rod('Steel',(x,-.106,0),(x,-.11,0),.006,8)
  box('Soot',x,-.1103,0,.009,.0007,.0015)
 for i in range(9):
  box('Soot',s*(.11+i*.016),-.106,0,.007,.001,.033,.0004)
 for z in [-.077,.077]:
  x=s*.608
  box('Ceramic',x,-.105,z,.038,.071,.047,.007)
  box('Soot',s*.588,-.116,z,.004,.033,.023,.002)
  rod('Steel',(s*.586,-.116,z),(s*.565,-.116,z),.020,24)
  rod('Soot',(s*.568,-.116,z),(s*.562,-.116,z),.0206,24)
  rod('Steel',(s*.493,-.08,z+.023),(s*.493,-.129,z+.023),.002)
  rod('Steel',(s*.493,-.08,z-.023),(s*.493,-.129,z-.023),.002)
  rod('Steel',(s*.493,-.129,z-.023),(s*.493,-.129,z+.023),.002)
 x=s*.641
 box('Case',x,-.083,0,.018,.045,.255,.004)
 for z in [-.11,.11]:rod('Steel',(x,-.103,z),(x,-.109,z),.006,8)
# twist starter and ceramic cap
rod('Soot',(.411,-.102,0),(.411,-.111,0),.016,20)
rod('Ceramic',(.411,-.111,0),(.411,-.129,0),.012,20)
rod('Steel',(-1.91,-.017,0),(-.65,-.017,0),.009)
for x in [-.78,-1.49]:box('Case',x,-.013,0,.023,.028,.053,.006)
box('Rust',-.85,-.022,0,.106,.046,.101,.006)
box('Case',-.85,-.047,0,.104,.005,.098,.002)
for x in [-.889,-.811]:rod('Soot',(x,-.048,0),(x,-.051,0),.004)
for k,z in enumerate([-.077,.077]):
 group=['Steady','Weak'][k]
 rod(['Daylight','Tungsten'][k],(-.565,-.116,z),(.565,-.116,z),.0185,36)
group='Porch'
box('Soot',0,0,.014,.336,.155,.032,.013)
box('Case',0,0,.033,.326,.146,.029,.012)
box('Rust',0,0,.049,.305,.13,.008,.004)
box('Amber',0,0,.073,.292,.114,.052,.024)
for y0 in [-.047,0,.047]:
 rod('Cage',(-.149,y0,.103),(.149,y0,.103),.0035,8)
for i in range(-4,5):
 xx=i*.036
 rod('Cage',(xx,-.061,.103),(xx,.061,.103),.0035,8)
 for s in [-1,1]:
  rod('Cage',(xx,s*.061,.103),(xx,s*.07,.044),.0035,8)
for s in [-1,1]:
 box('Cage',s*.148,0,.076,.011,.144,.066,.005)
 bolt(s*.148,0,.109)
# Phosphor darkening and cathode staining
# blender -b --factory-startup -t 2 -P build.py
import bpy, numpy as np, pathlib, zlib, struct
assert bpy.app.background
folder=pathlib.Path(__file__).parent
def png(name,a):
 def chunk(k,d):
  return struct.pack('>I',len(d))+k+d+struct.pack('>I',zlib.crc32(k+d))
 a=np.clip(a,0,255).astype('uint8')
 data=b''.join(b'\0'+row.tobytes() for row in a[::-1])
 (folder/(name+'.png')).write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>2I5B',W,H,8,6 if a.shape[2]==4 else 2,0,0,0))+chunk(b'IDAT',zlib.compress(data,4))+chunk(b'IEND',b''))

W,H=512,32
u=np.linspace(0,1,W)[None,:]
rng=np.random.default_rng(5)
for idx,n in enumerate(['Daylight','Tungsten']):
 edge=np.minimum(u,1-u)
 a=np.exp(-edge*(46 if not idx else 21))
 stain=np.exp(-((u-(.027 if not idx else .938))/.024)**2)
 y=(1-.86*a-stain*(.18 if not idx else .52))*(1-.05*np.cos(13*u))
 rgb=np.clip(y[:,:,None]*np.array([246,252,244] if not idx else [255,230,165])+rng.normal(0,1.2,(H,W,1)),0,255)
 png(n,rgb)
with (base/'lamp.bin').open('wb') as f:
 for (g,m),buf in parts.items():
  f.write((g+' '+m+'\n').encode());f.write(struct.pack('<I',len(buf)))
  for a in buf:f.write(struct.pack('<8f',*a))
print(sum(len(v) for v in parts.values())//3,'triangles')
