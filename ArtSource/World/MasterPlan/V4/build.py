import bpy as b, pathlib, math, random
from mathutils import Vector as V, Matrix as M
from math import pi,sin,cos,atan
out=pathlib.Path(__file__).resolve().parent
assert b.app.background, 'Use a new background Blender process'
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene
s.unit_settings.system='METRIC'
random.seed(101)
palette=dict(zip('Stone Cream Jade Ink Gold Tube Rust Blue Moss White Wood Tar Leaf Sand Glass Tile Timber Porcelain Saffron Slate Window Zinc RedPaver Concrete'.split(),'898883 d2c9b3 416865 242c30 ffbb53 cbf6ff aa4535 386587 41553b e7e7d6 754537 414348 a88132 b89f77 283e45 959293 b9885d e6e3d6 e9af35 353b41 d4e2d8 86918b 9d6856 716f68'.split()))
mats={}
for n,c in palette.items():
 m=b.data.materials.new(n);m.diffuse_color=tuple((v/255)**2.2 for v in bytes.fromhex(c))+(1,);mats[n]=m
font=b.data.fonts.load('C:/Windows/Fonts/malgunbd.ttf')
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
def sign(t,x,y,z,size,front=False,m='White'):
 f=b.data.curves.new('letters','FONT');f.body=t;f.resolution_u=3;f.font=font;f.size=size;f.align_x='CENTER';f.align_y='CENTER';f.extrude=.008
 o=b.data.objects.new('label',f);s.collection.objects.link(o)
 mesh=b.data.meshes.new_from_object(o.evaluated_get(b.context.evaluated_depsgraph_get()))
 k=-1 if front else 1
 geo([(x+k*v.co.x,y-k*v.co.z,z+v.co.y) for v in mesh.vertices],[p.vertices[:] for p in mesh.polygons],m,'Art')
 b.data.objects.remove(o,do_unlink=True);b.data.meshes.remove(mesh)

pivots={}; lamps=[]; homes=[]; bays=[]; checks=[]
def hinge(name,x,y,z,w,h,m,angle=0):
 # Leaves are modeled about their hinge. +angle opens toward local north.
 key='Leaf'+name
 pivots[(tag,key,m)]=(P+R@V((x,y,z)),angle)
 box(x+w/2,y,z+h/2,w,.045,h,m,key)
def light(x,y,z,watts,col='warm',size=.32):
 lamps.append((tag,P+R@V((x,y,z)),watts,col,size))
def slab(x1,x2,y1,y2,z,m='Stone',h=.16):
 assert x2>x1 and y2>y1
 box((x1+x2)/2,(y1+y2)/2,z-h/2,x2-x1,y2-y1,h,m)
def apartment(left,right,c,depth,z,no):
 w=right-left;mid=(left+right)/2;door=left+1.03;back=c+depth
 homes.append((tag,no,round(w,5),depth))
 def wall(a,d,y,high=2.8):
  box((a+d)*.5,y,z+high/2,d-a,.1,high,'Cream')
 # entry, number plate, transom, barred window
 wall(left,door-.49,c+.05)
 u=right-1.10
 wall(door+.49,u-.69,c+.05);wall(u+.69,right,c+.05)
 box(door,c+.05,z+2.49,.98,.1,.66,'Cream')
 box(u,c+.05,z+.55,1.38,.1,1.1,'Jade')
 box(u,c+.05,z+2.53,1.38,.1,.58,'Cream')
 trim(u,c+.05,z+1.67,1.38,.045,1.14,random.choice(['Glass']*12+['Gold']))
 for k in range(-3,4):trim(u+k*.19,c-.025,z+1.67,.025,.04,1.18,'Ink')
 for m in (door-.51,door+.51):trim(m,c-.012,z+1.09,.065,.06,2.18,'Ink')
 hinge(str(no),door-.48,c+.075,z,.96,2.14,'Jade' if no%3 else 'Blue')
 trim(door,c-.025,z+2.31,.65,.04,.22,'Ink')
 sign(str(no),door,c-.055,z+2.31,.217)
 trim(door+.68,c-.02,z+1.32,.15,.06,.26,'Ink')
 trim(door+.68,c-.055,z+1.36,.04,.02,.04,'Gold')
 trim(left+.22,c-.04,z+1.42,.18,.11,.37,'Zinc')
 trim(left+.22,c-.04,z+2.1,.028,.04,1.15,'Ink')
 if no%2:trim(right-.3,c-.19,z+.14,.44,.33,.28,'Sand')
 # side walls, wet room, recessed vestibule and kitchen
 for xx in (left+.035,right-.035):box(xx,c+depth/2,z+1.4,.07,depth,2.8,'Cream')
 slab(left+.08,left+1.68,c+.1,c+1.45,z+.012,'Tile',.01)
 bx=right-1.64
 for a,d in [(c+.1,c+.4),(c+1.21,c+1.89)]:box(bx,(a+d)/2,z+1.4,.085,d-a,2.8,'Cream')
 wall(bx,right-.04,c+1.91)
 box(bx-.046,c+.805,z+1.035,.045,.805,2.07,'Timber','SlideBath'+str(no))
 trim(bx,c+.805,z+2.43,.088,.81,.7,'Cream')
 trim(right-.41,c+.763,z+1.48,.54,.034,.65,'Zinc')
 trim(right-.41,c+.79,z+1.48,.48,.027,.59,'Glass')
 slab(bx+.04,right-.08,c+.11,c+1.84,z+.014,'Tile',.012)
 box(right-.48,c+.49,z+.38,.63,.47,.76,'Porcelain')
 box(right-.42,c+1.34,z+.21,.61,.42,.42,'Porcelain')
 box(left+.35,c+2.44,z+.43,.52,1.76,.86,'Wood')
 trim(left+.35,c+2.44,z+.89,.56,1.81,.06,'Porcelain')
 trim(left+.36,c+2.01,z+.93,.41,.52,.03,'Zinc')
 for j in range(3):trim(left+.36,c+1.88+.54*j,z+1.89,.46,.51,.62,'Timber')
 # bedroom divider with two overlapping sliding panels, balcony
 divide=c+depth*.524
 wall(left,mid-1.03,divide);wall(mid+1.03,right,divide)
 trim(mid,divide,z+2.49,2.08,.11,.62,'Cream')
 for k in (-1,1):
  box(mid+k*.53,divide+k*.025,z+1.08,1.06,.042,2.16,'Timber','Slide'+str(no)+('L' if k<0 else 'R'))
 box(right-.92,(divide+back-.85)*.5,z+.24,1.41,1.91,.48,'Porcelain')
 trim(right-.92,back-1.2,z+.55,.91,.39,.15,'White')
 wall(left,left+.46,back-.89);wall(right-.46,right,back-.89)
 # Sliding balcony partition with an open 1.02m passage at the left.
 inner=back-.89
 opening=w-.92
 trim(mid,inner,z+2.51,opening,.11,.58,'Cream')
 for h in (.018,2.185):
  trim(mid,inner,z+h,opening,.11,.036,'Zinc')
 innerW=(opening-1.02)/2
 for i in range(2):
  px=left+.46+1.02+innerW*(i+.5)
  for k in (-1,1):
   trim(px+k*(innerW/2-.023),inner,z+1.10,.046,.075,2.16,'Jade')
  trim(px,inner,z+.34,innerW,.061,.60,'Cream')
  box(px,inner,z+1.396,innerW-.08,.012,1.52,'Window','InteriorPane'+str(no))
 trim(left+1.51,inner-.064,z+1,.055,.067,.24,'Zinc')
 # Recessed outer sashes. All dimensions inside the original envelope.
 wall(left,right,back-.055,.85)
 trim(mid,back-.056,z+2.565,w-.08,.112,.47,'Cream')
 for h in (.864,2.306):
  trim(mid,back-.074,z+h,w-.1,.148,.048,'Zinc')
 for k in (-1,1):
  trim(mid+k*(w/2-.145),back-.06,z+1.58,.15,.12,1.5,'Cream')
 span=(w-.44)/4
 for i in range(4):
  xx=left+.22+span*(i+.5)
  yy=back-(.044 if i in (0,3) else .096)
  for side in [-1,1]:
   trim(xx+side*(span*.5-.024),yy,z+1.58,.048,.054,1.4,'Zinc')
  for h in (.915,2.254):
   trim(xx,yy,z+h,span,.057,.047,'Jade')
  trim(xx,yy,z+1.958,span,.055,.04,'Jade')
  box(xx,yy,z+1.446,span-.048,.008,1.028,'Window','RearPane'+str(no))
  box(xx,yy,z+2.103,span-.048,.008,.258,'Window','RearPane'+str(no))
  if i in (1,2):
   trim(xx+(.5 if i==1 else -.5)*(span-.13),yy-.043,z+1.41,.035,.043,.19,'Zinc')
 for k in (-1,1):
  trim(mid+k*(w/2-.11),back-.18,z+1.37,.055,.046,2.74,'Zinc')
 trim(mid,back-.177,z+1.06,w-.17,.046,.046,'Zinc')
 for j in range(16):trim(left+.15+(w-.3)*j/15,back-.177,z+.95,.018,.02,.22,'Ink')
 trim(mid,back-.45,z+.007,w-.18,.731,.014,'Tile')
 if no%10 in (1,4,6):
  trim(right-.32,back-.48,z+.44,.46,.56,.85,'Porcelain')
  rod((right-.554,back-.48,z+.43),(right-.569,back-.48,z+.43),.172,'Ink')
 if no in (102,405,603):
  light(mid,back-.44,z+2.51,13,'warm',.094)
 trim(mid,c+2.4,z+2.76,.74,.24,.045,'White')
 # small drop-leaf table and wall-mounted clock
 box(right-.48,c+2.52,z+.75,.76,.95,.07,'Timber')
 for yy in (2.18,2.84):trim(right-.72,c+yy,z+.36,.064,.067,.72,'Wood')
 trim(right-.096,c+2.53,z+1.57,.05,.62,.52,'Wood')
 trim(right-.133,c+2.53,z+1.57,.024,.54,.44,'Sand')
 if no in (102,405,603):
  light(mid,c+2.42,z+2.53,38,'warm')
  light(mid,divide+.82,z+2.43,14,'warm')
def tower(num,x,y,a):
 west=num==101; depth=10.08 if west else 8; c=2.08 if west else 1.656
 reach=1.97 if west else 2.73
 core=4 if west else 1.5
 def group(n):area(str(num)+'/'+n,x,y,a)
 group('RearFacade')
 for u in (-15.41,-5.24,5.24,15.41):
  rod((u,depth+.14,.15),(u,depth+.14,18.88),.065,'Zinc')
  for level in range(6):
   trim(u,depth+.14,1+3*level,.18,.18,.05,'Ink')
 for u in (-11.25,0,11.25):
  trim(u,depth+.085,3.62,.52,.17,.15,'Ink')
  trim(u,depth+.16,3.56,.4,.14,.064,'Tube')
  light(u,depth+.36,3.45,46,'ice',.16)
 # Broad, low-intensity fill along the perimeter.
 for u in (-12,-3,7,15):
  light(u,depth+5.7,10.5,166,'ice',3.65)
 group('Entry')
 for i in range(5):
  slab(-1.8,1.8,-reach+i*.32,-reach+(i+1)*.32,.16*(i+1),'Tile',.16*(i+1))
  trim(0,-reach+.32*i+.032,.16*(i+1)+.003,3.44,.028,.006,'Ink')
 slab(-1.8,1.8,1.6-reach,0,.8,'Tile',.8)
 for k in (-1,1):
  for j in range(5):box(1.735*k,-reach+.16+.32*j,.16*j+.24,.13,.32,.48,'Concrete')
  rod((1.73*k,-reach,1),(1.73*k,1.6-reach,1.8),.036,'Zinc')
  rod((1.73*k,1.6-reach,1.8),(1.73*k,0,1.8),.036,'Zinc')
  for j in range(5):rod((1.73*k,-reach+.32*j,.16*j+.2),(1.73*k,-reach+.32*j,.16*j+1.0),.027,'Zinc')
  trim(k*1.25,-.02,1.95,1.1,.065,2.3,'Glass')
  for j in (.72,1.75):box(k*j,0,2,.04,.13,2.4,'Ink')
  for j in range(5):
   for l in range(3):trim(k*(.9+.33*l),-.079,1.34+j*.19,.307,.048,.17,'Zinc')
 box(0,-reach*.5,3.34,3.6,reach,.22,'Cream')
 trim(0,-reach-.02,3.29,3.6,.08,.48,'Jade')
 sign('미림아파트 '+str(num)+'동',0,-reach-.07,3.29,.355)
 light(0,-reach-.65,2.81,56);trim(0,-.72,3.19,1.2,.18,.06,'Tube');light(0,-.79,3.03,74)
 for f in range(6):
  z=.8+3*f
  group(str(f+1)+'F')
  # central stair clear cut through all floor plates
  slab(-17,17,0,c+1.4,z,'Tile',.20)
  for l,r in ((-17,-1.5),(1.5,17)):slab(l,r,c+1.4,depth,z,'Timber',.20)
  slab(-1.5,1.5,c+5.5,depth,z,'Stone',.20)
  if f==0:box(0,depth/2,.32,34,depth,.64,'Concrete')
  for j in range(6):
   l=-17+15.5*j/3 if j<3 else core+(17-core)*(j-3)/3
   apartment(l,l+(15.5 if j<3 else 17-core)/3,c,depth-c,z,(f+1)*100+j+1)
  for k in (-1,1):
   box(k*16.94,c/2,z+1.4,.12,c,2.82,'Cream')
   for i in range(4):trim(k*(1.9+4.98*i),.074,z+1.42,.14,.148,2.84,'Cream')
   for u in (4.2,11.8):
    on=(num+f+int(u)+int(k))%5<3
    trim(u*k,c*.48,z+2.77,1.22,.21,.09,'Tube' if on else 'Zinc')
    if on:light(u*k,c*.48,z+2.61,27,'ice')
   trim(8.5*k,c-.2,z+2.66,16.8,.056,.056,'Ink')
   rod((k*14,.05,z),(k*14,.05,z+3),.061,'Zinc')
   box(k*9.4,.077,z+.2,15.2,.154,.4,'Jade')
   for h in (.41,1.11):trim(k*9.4,.075,z+h,15.2,.064,.068,'Ink')
   for i in range(97):trim(k*(1.84+.157*i),.075,z+.76,.024,.035,.7,'Ink')
  if f:
   box(0,.076,z+.6,3.6,.15,1.2,'Cream')
   box(0,.076,z+2.58,3.6,.15,.55,'Cream')
   trim(0,.065,z+1.75,3.6,.07,1.1,'Glass')
   for k in (-1,1):trim(k*1.37,.076,z+1.75,.86,.155,1.12,'Cream')
  if f==4:
   trim(0,-.018,z+1.7,3.55,.07,2.46,'Cream');sign(str(num),0,-.065,z+1.7,1.5,False,'Ink')
  # trim ends, surround roof-side service void
  for k in (-1,1):
   trim(16.986*k,depth*.5,z-.057,.033,depth,.21,'Cream')
  box(0,depth-.06,z+1.42,3,.12,2.84,'Cream')
  # lift only on levels 1..6
  ex=2.75 if west else -.78
  if west:
   for u in (1.57,3.93):box(u,c+1.25,z+1.42,.14,2.5,2.84,'Concrete')
   box(ex,c+2.43,z+1.42,2.5,.14,2.84,'Cream')
   box(ex,c+5.25,z+1.42,2.5,5.5,2.84,'Cream')
  if west:
   box(ex,c+.06,z+1.4,2.5,.12,2.8,'Ink')
   for k in (-1,1):trim(ex+.29*k,c-.03,z+1.08,.57,.042,2.16,'Zinc')
   sign(str(f+1)+' F',ex,c-.06,z+2.49,.28,False,'Gold')
   trim(ex+.65,c-.06,z+1.35,.085,.06,.18,'Gold')
  else:
   # Surface-mounted lift on the left return. Keep both flights clear.
   box(-1.3758,c+.7,z+1.4,.0216,1.36,2.8,'Ink')
   for k in (-1,1):trim(-1.335,c+.7+.273889*k,z+1.08,.042,.538333,2.16,'Zinc')
   trim(-1.305,c+1.31389,z+1.35,.06,.08028,.18,'Gold')
   area(tag,*(P+R@V((-1.305,c+.7,0)))[:2],a+pi/2)
   sign(str(f+1)+' F',0,0,z+2.49,.28,False,'Gold')
   group(str(f+1)+'F')
  trim(0,.68,z+2.74,1.05,.18,.07,'Tube');light(0,.78,z+2.6,28,'ice')
  # switchback stair / 1.40 + 2.70 + 1.40
  for k in (-1,1):box(k*1.445,c+2.75,z+1.5,.11,5.5,3,'Cream')
  box(0,c+2.75,z+1.5,.1,2.7,3,'Jade')
  if not west and f==0:box(-.72,c+1.34,z+1.4,1.34,.12,2.8,'Cream')
  box(0,c+5.45,z+1.5,2.8,.1,3,'Cream')
  slab(-1.39,1.39,c+4.10,c+5.4,z+1.5)
  for j in range(9):
   for k in (-1,1):
    h=z+(j+1)/6 if k==1 else z+3-j/6
    slab(k*.72-.67,k*.72+.67,c+1.4+.3*j,c+1.7+.3*j,h,'Stone',.18)
  for k in (-1,1):
   rod((k*1.3,c+1.4,z+(.9 if k==1 else 3.9)),(k*1.3,c+4.1,z+2.4),.035,'Wood')
  light(0,c+4.82,z+3.8,29,'ice')
  trim(0,c+5.34,z+3.67,.75,.09,.11,'Tube')
  sign(str(f+1)+'F',1.17,c+.04,z+2.49,.29,False,'Ink')
 group('Roof')
 for l,r in ((-17,-1.5),(1.5,17)):slab(l,r,0,depth,18.8,'Concrete')
 slab(-1.5,1.5,0,c+1.4,18.8,'Concrete')
 slab(-1.5,1.5,c+5.5,depth,18.8,'Concrete')
 for k in (-1,1):
  box(k*1.44,c+2.75,20.24,.12,5.5,2.88,'Cream')
  box(k*1.08,c+.06,20.24,.84,.12,2.88,'Jade')
  box(k*16.92,depth/2,19.31,.16,depth,1.02,'Cream')
  for u in (6,11,13):
   rod((k*u,depth*.67,18.8),(k*u,depth*.67,19.8),.18,'Zinc')
   rod((k*u,depth*.67,19.8),(k*u,depth*.67,19.92),.31,'Ink')
 for y0 in (.08,depth-.08):box(0,y0,19.31,34,.16,1.02,'Cream')
 box(0,c+5.44,20.24,2.8,.12,2.88,'Cream')
 box(0,c+2.75,21.74,3.2,5.7,.12,'Concrete')
 box(0,c+2.75,19.3,.12,2.7,1,'Ink')
 # Leave headroom over the switchback landing.
 box(.72,c+1.41,19.3,1.32,.075,1,'Ink')
 box(0,c+.06,21.31,1.32,.12,.7,'Jade')
 hinge('Roof',-.65,c-.015,18.8,1.3,2.13,'Jade',-pi/2)
 if num!=102:
  area(str(num)+'/Gable',-21.96 if west else 23,-18)
  sign(str(num),0,-.025,12.3,3,False,'Ink')
  trim(0,-.015,1.45,depth,.03,2.9,'Jade')
  for k in (-1,1):rod((k*(depth/2-.42),-.081,.03),(k*(depth/2-.42),-.081,18.85),.068,'Zinc')
tower(101,-16.92,-1,pi/2)
tower(102,0,19,0)
tower(103,19,-1,-pi/2)

area('Ground/Paving')
for l,r,a,d in [(-30,-13.35,-24,29),(-13.35,-8.95,-24,-18),(-13.35,-8.95,-3,29),(-8.95,11,-24,29),(11,14.6,-24,-22),(11,14.6,-16,29),(14.6,30,-24,29)]:
 slab(l,r,a,d,0,'Tile',.14)
slab(-30,30,-34,-26,0,'Tar')
slab(-30,30,-26,-24,0,'Concrete')
for x in range(-28,29,4):trim(x,-30,.005,2.48,.11,.01,'White')
for x in (-30,30):box(x,2.5,.91,.16,53,1.82,'Concrete')
for l,r,y in [(-30,30,29),(-30,-14.15,-24),(-8.95,-3,-24),(0,30,-24)]:
 box((l+r)/2,y,.83,r-l,.16,1.66,'Concrete')
 trim((l+r)/2,y,1.68,r-l,.21,.08,'Zinc')
for x in (-14.26,-8.84,-3.11,.11):
 box(x,-24,1,.22,.32,2,'Cream');trim(x,-24,2.08,.2,.25,.16,'Gold')
for l,r,a,d in [(-14.95,16.27,-2.3,.3),(-3,0,-24,-8.5),(-1.3,1.3,12.5,16.27),(-8.5,11,-13,-10.4)]:
 # flush red band, keep playground clear
 if a==-2.3:
  for p,q in [(l,-4.5),(8.5,r)]:trim((p+q)/2,-1,.001,q-p,2.6,.002,'RedPaver')
 else:trim((l+r)/2,(a+d)/2,.001,r-l,d-a,.002,'RedPaver')
area('Ground/Vehicle')
slab(-14.15,-8.95,-24,-18,.003,'Tar',.012)
for x in (-14.1,-9):trim(x,-21,.012,.085,5.8,.014,'White')
# slope face exactly at grade endpoints
def slope(l,r,y0,y1,z0,z1):
 points=[(l,y0,z0),(r,y0,z0),(r,y1,z1),(l,y1,z1)]
 geo(points+[(a,d,h-.16) for a,d,h in points],[(0,1,2,3),(7,6,5,4)]+[(j,j+4,(j+1)%4+4,(j+1)%4) for j in range(4)],'Tar','Solid')
slope(-13.35,-8.95,-18,3,0,-3.8)
for x in (-13.45,-8.85):
 box(x,-7.5,-1.97,.2,21,3.66,'Concrete')
 box(x,-10.5,.123,.20,15,.54,'Concrete')
 trim(x,-10.5,.397,.20,15,.034,'Saffron')
 box(x,-17.88,1.25,.12,.16,2.5,'Ink')
# Guard the full drop on both sides and along the edge of the covered portion.
area('Ground/RampFence')
box(-11.15,-2.90,.18,4.8,.20,.36,'Concrete')
trim(-11.15,-2.9,.373,4.8,.20,.026,'Saffron')
def fence(a,b,count):
 x,y=a;u,v=b
 dx=(u-x)/count;dy=(v-y)/count
 for i in range(count+1):
  if not dx or 0<i<count:
   xx=x+dx*i;yy=y+dy*i
   box(xx,yy,.85,.074,.074,.95,'Jade')
   trim(xx,yy,.443,.138,.138,.09,'Zinc')
   trim(xx,yy,1.261,.079,.079,.044,'Saffron')
 for h in (.508,1.28):
  box((x+u)/2,(y+v)/2,h,abs(u-x)+.067,abs(v-y)+.067,.063,'Jade')
 for i in range(count):
  pieces=math.ceil(math.hypot(dx,dy)/.113)
  for j in range(1,pieces):
   t=i+j/pieces
   box(x+dx*t,y+dy*t,.893,.024,.024,.73,'Ink')
for x in (-13.45,-8.85):fence((x,-17.88),(x,-2.90),10)
fence((-13.45,-2.90),(-8.85,-2.90),4)
trim(-11.15,-2.84,.89,1.38,.044,.46,'Jade')
sign('추락주의',-11.15,-2.805,.91,.28,True,'Saffron')
area('Ground/Vehicle')
for y in (-17.9,2.86):
 for j in range(32):trim(-13.28+j*.136,y,.012-(y+18)*3.8/21,.077,.19,.014,'Ink')
box(-11.15,-17.88,2.59,4.74,.14,.38,'Ink')
sign('지하주차장   2.1 m',-11.15,-17.97,2.59,.31)
for k in (-1,1):
 for i in range(5):trim(-11.15+k*(1.32+.226*i),-17.96,2.59,.117,.02,.33,'Saffron')
box(-9.24,-20,.52,.32,.32,1.04,'Saffron')
for i in range(12):trim(-9.26-.39*i,-20,.92,.39,.09,.12,'White' if i%2 else 'Rust')
light(-11.15,-2.5,-.38,60,'ice')
area('B1/Garage')
slab(-29,29,-23,28,-3.80,'Concrete')
for x in (-28.9,28.9):box(x,2.5,-1.97,.2,51,3.66,'Concrete')
for y in (-22.9,27.9):box(0,y,-1.97,58,.2,3.66,'Concrete')
for j,y in enumerate((-15,-4,10.8,21.8)):
 for i,x in enumerate([-24.6+2.6*i for i in range(4)]+[-7.6+2.6*i for i in range(9)]):
  bays.append((x,y));idx=j*13+i+1
  for xx in (x,x+2.6):trim(xx,y+2.5,-3.793,.072,5,.014,'White')
  side=y if j%2==0 else y+5
  trim(x+1.3,side,-3.793,2.6,.074,.014,'White')
  trim(x+1.3,side+(.78 if j%2==0 else -.78),-3.718,1.58,.16,.16,'Saffron')
  if idx in [2,5,8,10,14,20,24,31,33,35,40,49]:
   cx=x+1.3;cy=y+2.5
   col=random.choice(['Blue','Ink','Zinc','Rust','White'])
   box(cx,cy,-3.11,1.87,4.34,.78,col)
   box(cx,cy,-2.47,1.66,2.68,.56,'Glass')
   for k in (-1,1):
    trim(cx,cy+k*2.19,-3.27,1.84,.10,.14,'Ink')
    trim(cx,cy+k*2.25,-3.08,.46,.025,.14,'White')
    trim(cx,cy+k*2.185,-2.94,.71,.043,.10,'Ink')
    trim(cx+k*.844,cy,-2.46,.048,.09,.55,col)
    trim(cx+k*.958,cy-.99,-2.67,.27,.15,.11,col)
    for side in (-1,1):
     trim(cx+k*.945,cy+.82*side,-2.89,.025,.22,.042,'Zinc')
     rod((cx+k*.984,cy+1.38*side,-3.45),(cx+k*1.003,cy+1.38*side,-3.45),.195,'Zinc')
   trim(cx,cy,-2.15,1.71,2.68,.09,col)
   for k in (-1,1):
    for t in (-1,1):
     rod((cx+.79*k,cy+1.38*t,-3.45),(cx+.985*k,cy+1.38*t,-3.45),.35,'Ink')
     trim(cx+.65*k,cy+t*2.18,-3.04,.45,.08,.17,'Rust' if t==1 else 'White')
for x in (-25.7,-13.93,-8.12,16.35,23):
 for y in (-14.6,.57,11.2,26):
  if -14.4<x<-7 and y<3:continue
  box(x,y,-1.97,.5,.5,3.66,'Concrete')
  trim(x,y,-2.78,.515,.515,.64,'Jade')
  sign('B1',x,y-.27,-2.73,.33)
for x,y in [(-26,-12.5),(-8.1,13.3),(16.3,24.3)]:
 box(x,y,-1.97,.28,4.5,3.66,'Concrete')
for y in (-7,6,18.8):
 for x in (-24,-15,-4,6,15,24):
  trim(x,y,-.31,2,.21,.11,'Tube')
  light(x,y,-.46,80,'ice')
 for yb in (y-1.14,y-.94):
  for low,high in ([(-28,-13.49),(-8.81,28)] if y<0 else [(-28,28)]):
   rod((low,yb,-.43),(high,yb,-.43),.067,'Rust')
for x,w,label in [(-9,4.7,'창고'),(-4,10,'기계실')]:
 box(x+w/2,-21.94,-1.97,w,.12,3.66,'Cream')
 for k in (-1,1):
  box(x+w/2+k*(w/2-.06),-19.5,-1.97,.12,5,3.66,'Cream')
  box(x+w/2+k*(w+1.4)/4,-17.06,-1.97,(w-1.4)/2,.12,3.66,'Jade')
 hinge(label,x+w/2-.69,-17.08,-3.8,1.38,2.29,'Blue')
 box(x+w/2,-17.06,-.82,1.4,.12,1.36,'Cream')
 sign(label,x+w/2,-16.97,-1.2,.33,True,'Ink')
 light(x+w/2,-16,-.51,38,'ice')
area('B1/S1')
for x in (11.1,14.5):box(x,-19,-.28,.2,6,7.04,'Concrete')
box(12.8,-21.9,-.28,3.2,.2,7.04,'Concrete')
box(12.8,-19,3.34,3.6,6,.2,'Concrete')
box(12.8,-18.25,-.28,.16,4.5,7.04,'Jade')
for i,x in enumerate([11.96,13.64]):
 z=-3.8*i
 for k in (-1,1):box(x+k*.63,-16.1,z+1.12,.26,.2,2.24,'Concrete')
 box(x,-16.1,z+2.74,1.52,.2,1,'Concrete')
 if i:box(x,-16.1,1.34,1.52,.2,3.8,'Concrete')
 else:box(x,-16.1,-1.9,1.52,.2,3.8,'Concrete')
 hinge('B'+str(i),x-.5,-15.97,z,.99,2.2,'Jade',pi/2)
 trim(x,-15.98,z+2.59,1.5,.035,.43,'Jade')
 sign('지하주차장' if not i else '출구',x,-15.952,z+2.59,.258,True)
 slab(x-.76,x+.76,-17.2,-16,z)
 for j in range(11):
  height=-1.9*(j+1)/11 if not i else -3.8+1.9*j/11
  slab(x-.76,x+.76,-17.5-j*.3,-17.2-j*.3,height,'Tile',.18)
  trim(x,-17.23-j*.3,height+.002,1.47,.036,.004,'Zinc')
 rod((x-.68,-17.2,z+.88),(x-.68,-20.5,-1.02),.034,'Zinc')
 light(x,-16.95,z+2.44,42,'ice')
slab(11.2,14.4,-21.8,-20.5,-1.9)
slab(12.88,14.4,-17.2,-16,.74)
slab(12.88,14.4,-20.5,-17.2,.74)
slab(11.2,14.4,-21.8,-20.5,1.33)
light(12.8,-21.26,.93,38,'ice')
light(11.96,-15.65,2.8,36,'ice')
trim(12.8,-22.015,2.45,2.4,.048,.47,'Jade')
sign('지하주차장',12.8,-22.05,2.45,.31)
light(12.8,-22.28,2.85,12,'ice')
for j in range(8):trim(13.66,-15.97,1.85+.058*j,.82,.06,.028,'Ink')

area('Ground/Guard',-6.5,-20)
slab(-2,2,-3,0,3.05,'Concrete',.21)
for k in (-1,1):
 box(k*1.94,-1.5,1.42,.12,3,2.84,'Window')
 box(k*1.94,-1.5,.49,.13,3,.98,'Cream')
 box(k*1.32,-.055,1.42,1.34,.11,2.84,'Window')
 box(k*1.32,-.055,.5,1.34,.12,1,'Jade')
 for y in (-2.94,-1.5,-.06):box(k*1.928,y,1.42,.14,.12,2.84,'Ink')
box(0,-2.94,.51,4,.12,1.02,'Cream')
box(0,-2.94,1.74,4,.076,1.43,'Window')
for j in range(7):trim(-1.93+j*.643,-2.94,1.73,.043,.14,1.48,'Ink')
for y in (-2.94,-.06):
 box(0,y,2.63,4,.12,.48,'Cream')
 sign('경비실',0,y+(.082 if y> -1 else -.082),2.63,.45,y> -1,'Ink')
box(0,-2.5,.4,2.76,.72,.8,'Wood')
for x in (-.88,-.28):
 trim(x,-2.55,1.11,.55,.14,.43,'Ink');trim(x,-2.47,1.11,.49,.02,.37,'Blue')
trim(.42,-2.48,.84,.48,.33,.07,'White')
trim(.96,-2.48,.94,.13,.13,.28,'Ink')
box(-1,-1.75,.27,.47,.46,.54,'Wood')
trim(-1,-1.54,.74,.47,.05,.56,'Jade')
light(0,-1.45,2.49,164);light(0,-3.16,2.22,13);light(0,.28,2.3,27)
area('Ground/Play',-6,-22)
box(8,20,.023,13,13,.046,'Sand')
for x in (4,8):
 for y in (17,19):rod((x,y,0),(x,18,2.6),.06,'Rust','Solid')
rod((4,18,2.6),(8,18,2.6),.08,'Blue')
for x in (5,7):
 box(x,18,.56,.72,.38,.08,'Ink')
 for k in (-1,1):rod((x+k*.32,18,.6),(x+k*.32,18,2.6),.019)
box(11,20,.96,.94,4,.12,'Blue','Solid',atan(.46))
for k in (-1,1):
 rod((11+k*.46,18,.19),(11+k*.46,22,2.02),.07,'Rust')
 rod((11+k*.46,22,0),(11+k*.46,22,2.46),.07,'Gold','Solid')
for i in range(7):trim(11,22,.25*i+.23,.89,.07,.075,'Gold')
box(6,22,.56,3.3,.28,.16,'Rust')
box(6,22,.27,.44,.44,.54,'Blue')
for x in (4.6,7.4):trim(x,22,.7,.45,.52,.1,'Gold')
for x in (.88,15.12):
 for y in (17.3,24):
  box(x,y,.45,.65,2,.14,'Wood')
  box(x+(.3 if x>0 else -.3),y,.8,.09,2,.7,'Wood')
  for k in (-1,1):box(x,y+k*.78,.22,.46,.11,.44,'Ink')

for k in (-1,1):
 for j in (-1,1):rod((11+k,24+j,0),(11+k,24+j,2),.047,'Blue','Solid')
 for h in range(1,7):rod((10,24+k,h*.32),(12,24+k,h*.32),.039,'Rust')
 rod((11+k,23,2),(11+k,25,2),.056,'Saffron')
area('Ground/Pavilion',10.5,10.5)
box(0,0,.31,5,5,.62,'Wood')
for i in range(6):
 a=i*pi/3
 rod((2.3*cos(a),2.3*sin(a),.6),(2.3*cos(a),2.3*sin(a),3.4),.15,'Wood','Solid')
for i in range(11):rod((0,0,3.29+i*.13),(0,0,3.43+i*.13),2.5-i*.217,'Ink',end=2.39-i*.217)
def ring(x,y,z,r,m):
 for i in range(16):
  a=pi*i/8;d=a+pi/8
  rod((x+r*cos(a),y,z+r*sin(a)),(x+r*cos(d),y,z+r*sin(d)),.025,m)

light(0,0,3,23)
area('Ground/Gym',2.5,10.5)
slab(-4,4,-1.9,1.9,.026,'Concrete',.026)
for x in (-2.8,-1.2,1.2,2.8):
 rod((x,0,0),(x,0,1.58),.07,'Blue','Solid')
 if x<0:
  ring(x,0,1.58,.51,'Rust')
  for a in range(6):rod((x,0,1.58),(x+.51*cos(a*pi/3),0,1.58+.51*sin(a*pi/3)),.017,'Ink')
 else:
  rod((x,-.5,.02),(x,-.5,.18),.42,'Jade')
  rod((x-.51,0,1.45),(x+.51,0,1.45),.051,'Saffron')
for x,y,w,d,label,n in [(-8.5,15.65,9,2.3,'자전거 보관소','Bikes'),(6.9,-21.5,5.8,3,'분리수거장','Recycling'),(19,-21.5,4,3,'흡연구역','Smoking')]:
 area('Ground/'+n,x,y)
 for k in (-1,1):
  for j in (-1,1):box(k*(w/2-.06),j*(d/2-.06),1.19,.1,.1,2.38,'Ink')
 box(0,0,2.41,w,d,.12,'Jade')
 if n!='Bikes':box(0,-d/2+.05,1.18,w,.09,2.36,'Window')
 light(0,0,2.1,14,'ice')
 trim(0,d/2-.05,2.25,w,.1,.34,'Ink')
 sign(label,0,d/2+.01,2.25,.29,True)
 sign(label,0,-d/2-.03,2.25,.29)
 if n=='Recycling':
  for i in range(5):
   box(-2.17+i*1.08,-.21,.59,.96,1.12,1.18,['Blue','Moss','Saffron','Jade','Ink'][i])
   sign(['종이','유리','캔','비닐','플라스틱'][i],-2.17+i*1.08,.38,.83,.18,True)
 if n=='Smoking':
  rod((1,.44,0),(1,.44,.94),.16,'Zinc','Solid')
  box(-.45,-.82,.24,2.46,.53,.48,'Wood')
 if n=='Bikes':
  for i in (-3,-1,1,3):
   for u in (i-.6,i+.6):ring(u,0,.4,.39,'Ink')
   for u,v in [((-.6,.4),(0,.85)),((0,.85),(.6,.4)),((-.6,.4),(.2,.4)),((.6,.4),(.4,1.18))]:rod((i+u[0],0,u[1]),(i+v[0],0,v[1]),.039,'Blue')
area('Ground/Lamps')
for x,y in [(-7.96,-14),(-7,4),(10,-9),(13,7),(-2.65,12.92),(2,-18),(-15,9),(22.6,-20.5)]:
 rod((x,y,0),(x,y,4),.074,'Ink','Solid')
 rod((x,y,4),(x,y,4.42),.217,'Gold')
 rod((x,y,4.42),(x,y,4.67),.38,'Ink',end=.09)
 light(x,y,4.14,275,'amber',.52)
area('Ground/Planting')
for x,y in [(-15.18,-11),(-14.81,5),(-10,8),(-3.88,6),(7.3,14.2),(15,4),(16,-7),(7.7,-16.89),(25,-20.6),(-18.4,-20.77)]:
 box(x,y,.125,2,2,.25,'Moss')
 rod((x,y,0),(x,y,6),.18,'Wood','Solid',.08)
 for i in range(32):
  radius=.94 if x< -13 or x>14 else 1.76
  a=i*2.4;p=(x+cos(a)*radius,y+sin(a)*radius,random.uniform(3.5,7.7))
  rod((x,y,2.5),p,.053,'Wood',end=.023)
  for j in range(6):
   q=V(p)+V([random.uniform(-.42,.42)*radius for _ in range(3)])
   rod(p,q,.019,'Wood',end=.006)
   for h in range(12):
    t=q+V([random.uniform(-.21,.21)*radius for _ in range(3)])
    length=random.uniform(.085,.25);v=V((cos(h)*length,sin(h)*length,0));u=V((-v.y*.67,v.x*.67,random.uniform(-.12,.12)))
    geo([t-v,t+u,t+v,t-u],[(0,1,2,3)],random.choice(['Moss','Moss','Leaf'] if x>0 else ['Leaf','Leaf','Saffron']),'Art')
 for i in range(70):
  v=V((x+random.uniform(-2.5,2.5),y+random.uniform(-2.5,2.5),.006))
  if not (-13.5<v.x<-8.8 and v.y< -3):geo([v,v+V((.05,.08,.001)),v+V((.12,.03,0))],[(0,1,2)],'Leaf','Art')

# Group by wing, floor and material for inspection.
groups={}
def collection(t):
 if not t:return s.collection
 if t not in groups:
  parent=collection(t.rpartition('/')[0])
  g=b.data.collections.new(t);parent.children.link(g);groups[t]=g
 return groups[t]
for (part,n,m),(v,f) in parts.items():
 name=part+'_'+n+'_'+m
 mesh=b.data.meshes.new(name);mesh.from_pydata(v,[],f);mesh.update()
 obj=b.data.objects.new(name,mesh);collection(part).objects.link(obj);mesh.materials.append(mats[m])
 if n.startswith(('RearPane','InteriorPane')):
  obj.display_type='WIRE'
  obj['pane']='Outside' if n.startswith('Rear') else 'Bedroom'
 if (part,n,m) in pivots:
  pivot,angle=pivots[(part,n,m)]
  mesh.transform(M.Translation(-pivot));obj.location=pivot;obj.rotation_euler.z=angle
  obj['hinge']='local Z'
 elif n.startswith('Slide'):
  pivot=sum(v,V((0,0,0)))/len(v)
  mesh.transform(M.Translation(-pivot));obj.location=pivot
  obj['motion']='along depth' if 'Bath' in n else 'along facade'
 uv=mesh.uv_layers.new()
 for face in mesh.polygons:
  axis=max(range(3),key=lambda i:abs(face.normal[i]))
  for idx in face.loop_indices:
   co=mesh.vertices[mesh.loops[idx].vertex_index].co
   uv.data[idx].uv=(co[(axis+1)%3],co[(axis+2)%3])
for name,m in mats.items():
 m.use_nodes=True
 nodes=m.node_tree.nodes;link=m.node_tree.links.new
 bs=next(n for n in nodes if n.type=='BSDF_PRINCIPLED')
 bs.inputs['Base Color'].default_value=m.diffuse_color
 bs.inputs['Roughness'].default_value=.65
 if name in ('Tube','Gold'):
  bs.inputs['Emission Color'].default_value=m.diffuse_color;bs.inputs['Emission Strength'].default_value=3 if name=='Tube' else 2.1
 elif name=='Window':
  bs.inputs['Transmission Weight'].default_value=1;bs.inputs['IOR'].default_value=1.05;bs.inputs['Roughness'].default_value=.06
 elif name=='Glass':
  bs.inputs['Transmission Weight'].default_value=.75;bs.inputs['Roughness'].default_value=.24
 elif name in ('Zinc','Ink'):bs.inputs['Metallic'].default_value=.55;bs.inputs['Roughness'].default_value=.39
 else:
  def node(kind,x,y):
   a=nodes.new(kind);a.location=x,y;return a
  coord=node('ShaderNodeTexCoord',-1130,0)
  noise=node('ShaderNodeTexNoise',-900,0)
  noise.inputs['Scale'].default_value=1.04;noise.inputs['Detail'].default_value=6
  link(coord.outputs['Object'],noise.inputs['Vector'])
  ramp=node('ShaderNodeValToRGB',-620,0)
  for e,factor,pos in zip(ramp.color_ramp.elements,[.46,1.09],[.18,.74]):
   e.position=pos;e.color=tuple(a*factor for a in m.diffuse_color[:3])+(1,)
  link(noise.outputs['Fac'],ramp.inputs['Fac'])
  color=ramp.outputs['Color'];bump=node('ShaderNodeBump',-265,-335)
  height=noise.outputs['Fac']
  if name in ('Tile','RedPaver','Timber'):
   brick=node('ShaderNodeTexBrick',-414,310)
   link(coord.outputs['UV'],brick.inputs['Vector'])
   link(color,brick.inputs['Color1']);brick.inputs['Color2'].default_value=tuple(a*.62 for a in m.diffuse_color[:3])+(1,)
   brick.inputs['Scale'].default_value=1
   brick.inputs['Brick Width'].default_value=1.24 if name=='Timber' else .34
   brick.inputs['Row Height'].default_value=.15 if name=='Timber' else .19
   brick.inputs['Mortar Size'].default_value=.003
   brick.inputs['Mortar'].default_value=(.065,.065,.065,1)
   color=brick.outputs['Color'];height=brick.outputs['Fac']
  link(color,bs.inputs['Base Color']);link(height,bump.inputs['Height']);bump.inputs['Strength'].default_value=.41;bump.inputs['Distance'].default_value=.025
  link(bump.outputs['Normal'],bs.inputs['Normal'])
for part,loc,power,col,radius in lamps:
 la=b.data.lights.new(part+' '+col,'POINT');la.energy=power
 la.color={'warm':(1,.56,.26),'ice':(.63,.86,1),'amber':(1,.49,.17)}[col]
 la.shadow_soft_size=radius
 obj=b.data.objects.new(la.name,la);collection(part).objects.link(obj);obj.location=loc
s.world=b.data.worlds.new('Late autumn');s.world.use_nodes=True
bg=next(n for n in s.world.node_tree.nodes if n.type=='BACKGROUND')
bg.inputs[0].default_value=(.012,.019,.045,1);bg.inputs[1].default_value=.21
sun=b.data.lights.new('Sky fill','SUN');sun.energy=.185;sun.angle=.23;sun.color=(.6,.73,1)
obj=b.data.objects.new('Sky fill',sun);s.collection.objects.link(obj);obj.rotation_euler=(.74,-.55,-.4)
def camera(name,pos,target,lens,ortho=0):
 cam=b.data.cameras.new(name);o=b.data.objects.new(name,cam);collection('Views').objects.link(o)
 o.location=pos;o.rotation_euler=(V(target)-V(pos)).to_track_quat('-Z','Y').to_euler();cam.lens=lens
 if ortho:cam.type='ORTHO';cam.ortho_scale=ortho
 return o
s.camera=camera('Main',(0,-69,21),(0,2,6.7),31.5)
camera('Plan',(0,1,80),(0,1,0),40,106)
camera('Side',(52,-69,46),(0,1,6),39)
camera('Patrol',(-6.5,-19.5,1.62),(0,12,5),21)
camera('Parking',(12,-15.65,-2.18),(2,-10,-2.5),19)
camera('Home',(-10.75,21.18,2.32),(-9.32,23.85,2.06),17)
camera('West',(-17.92,-14,2.42),(-17.98,8,2.42),19)
camera('Rear',(-1,39,6),(-8.6,27,5.25),27)
camera('Sash',(-10.15,24.54,2.38),(-9.43,27.25,2.25),17)
camera('Fence',(-6.8,.9,2.7),(-11.15,-5.6,.45),25)
camera('Ramp',(-9,-22,4.65),(-11.15,-9,.68),24)
camera('Floor',(0,21.75,48),(0,21.75,0),40,36)
s.render.engine='CYCLES';s.cycles.samples=32;s.cycles.use_denoising=True
s.render.resolution_x=1600;s.render.resolution_y=900;s.render.resolution_percentage=100
s.view_settings.exposure=1.1
for screen in b.data.screens:
 for a in screen.areas:
  if a.type=='VIEW_3D':
   a.spaces.active.region_3d.view_perspective='CAMERA'
   a.spaces.active.overlay.show_overlays=False
   a.spaces.active.shading.color_type='MATERIAL'
   a.spaces.active.shading.show_cavity=True
assert len(homes)==108 and len(bays)==52
import csv
for file,head,rows in [('Units',['wing/floor','unit','width','depth'],homes),('Parking',['X','Y'],bays)]:
 with (out/(file+'.csv')).open('w',newline='') as fp:
  w=csv.writer(fp);w.writerow(head);w.writerows(rows)
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(out/'Mirim_V4.blend'),compress=True)
print('SAVED',len(homes),len(bays),len(s.objects))

