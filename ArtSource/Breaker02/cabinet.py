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
 if b:bmesh.ops.bevel(bm,geom=list(bm.edges),offset=b,segments=2,affect='EDGES',clamp_overlap=True)
 bm.normal_update()
 buf=parts.setdefault((group,mat),[])
 for tri in bm.calc_loop_triangles():
  n=tri[0].face.normal
  for loop in tri:
   x,y,z=loop.vert.co
   u,v=(-x,y) if abs(n.z)>.65 else ((z,y) if abs(n.x)>.65 else (-x,z))
   buf.append((x,y,z,*n,u+.51,v+.48))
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
def sign(i,x,y,z,w,h,back=False):
 v=[(x+sx*w/2,y+sy*h/2,z) for sy in [-1,1] for sx in [1,-1]]
 for a in ([0,2,1,1,2,3] if not back else [1,2,0,3,2,1]):
  parts.setdefault((group,'Print'),[]).append((*v[a],0,0,-1 if back else 1, .997 if (a%2)^back else .003,1-(i+(.014 if a>1 else .986))/16))
# folded steel carcass, rebate, weather seal
box('Paint',0,0,-.030,.72,.93,.09,.009)
box('Dark',0,0,.018,.666,.887,.016,.004)
for s in [-1,1]:
 for x,y,w,h in [(s*.348,0,.024,.926),(0,s*.452,.683,.026)]:
  box('Paint',x,y,.085,w,h,.193,.004)
  box('Rubber',x,y,.183,w*.94,h*.97,.009,.002)
 for y in [-.41,.41]:bolt(s*.31,y,.026,.009)
 for y in [s*.32]:
  rod('Chrome',(.354,y-.06,.202),(.354,y+.06,.202),.012)
  for k in [-1,1]:rod('Dark',(.354,y+.032*k-.014,.202),(.354,y+.032*k+.014,.202),.014)
for x in [-.15,0,.15]:
 rod('Pipe',(x,.45,0),(x,1.93,0),.027,20)
 for y in [.48,.51,.91,1.52]:
  rod('Dark',(x,y-.015,0),(x,y+.015,0),.034,8)
  rod('Chrome',(x,y+.015,0),(x,y+.02,0),.031)
for y in [.308,-.22]:
 box('Dark',0,y,.061,.565,.077,.054,.004)
 for i in range(26):box('Ink',-.26+i*.0208,y,.089,.009,.049,.003)
 box('Pipe',0,y+.032,.091,.563,.009,.008)
box('Chrome',0,.072,.056,.623,.06,.027,.003)
for x in [-.302,.302]:bolt(x,.072,.07)
for i in range(6):
 x=-.2225+i*.089
 for s in [-1,1]:
  a=.068+.104*s
  for h in [-1,1]:
   m=['Red','Amber','Blue','Ink','Red','Blue'][i] if h==1 else 'Ink'
   p=(x+h*.017,a,.095)
   for k in range(1,9):
    t=k/8;q=(x+h*(.017+.016*t),a+((.303 if s>0 else -.214)-a)*t,.095+.026*sin(t*pi))
    rod(m,p,q,.0055,8);p=q
  box('Ivory',x,a,.098,.074,.041,.064,.003)
  for h in [-1,1]:bolt(x+h*.017,a,.13,.008)
 box('Ivory',x,.068,.107,.081,.181,.089,.005)
 box('Rubber',x,.068,.152,.056,.08,.004,.002)
 sign(2+i,x,.132,.1525,.076,.024)
 sign(8,x,.003,.1525,.068,.022)
 group='Switch'+str(i)
 box('Amber' if i==5 else 'Ink',0,0,.014,.046,.028,.038,.003)
 for k in [-1,0,1]:box('Chrome' if k==0 else 'Dark',0,k*.006,.033,.039,.002,.001)
 group='Case'
box('Ivory',0,-.31,.05,.548,.083,.02,.003)
sign(9,0,-.31,.061,.54,.076)
for s in [-1,1]:bolt(.29*s,-.31,.029)
group='Hinge'
box('Paint',0,0,.001,.697,.902,.027,.009)
box('Dark',0,0,-.014,.63,.832,.012,.005)
box('Paper',0,.1,-.022,.418,.438,.005,.002)
for k in range(5):sign(10+k,0,.272-k*.084,-.025,.398,.078,True)
for y in [-.36,.36]:
 for x in [-.285,.285]:bolt(x,y,.014)
box('Ink',0,.326,.016,.355,.079,.006,.004)
sign(0,0,.326,.0195,.347,.072)
box('Amber',0,.076,.016,.256,.221,.005,.004)
sign(1,0,.076,.019,.25,.215)
for i in range(6):
 y=-.345+i*.022
 box('Ink',0,y,.015,.349,.009,.004,.001)
 box('Paint',0,y+.005,.019,.362,.012,.014,.004)
box('Dark',-.268,-.015,.022,.066,.208,.022,.006)
box('Ink',-.268,-.015,.035,.049,.182,.009,.004)
box('Chrome',-.268,.006,.052,.026,.115,.032,.006)
bolt(-.268,-.08,.04,.014)
sign(15,.201,-.156,.015,.165,.047)
with (base/'cabinet.bin').open('wb') as f:
 for (g,m),buf in parts.items():
  f.write((g+' '+m+'\n').encode());f.write(struct.pack('<I',len(buf)))
  for a in buf:f.write(struct.pack('<8f',*a))
print(sum(len(v) for v in parts.values())//3,'triangles')
