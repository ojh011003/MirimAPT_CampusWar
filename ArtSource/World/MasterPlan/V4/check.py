import bpy as b, math, csv, pathlib
from mathutils import Vector as V
s=b.context.scene
root=pathlib.Path(__file__).resolve().parent
dg=b.context.evaluated_depsgraph_get()
errors=[]; n=0
def test(label,got,wanted,eps=.004):
 global n
 n+=1
 if abs(got-wanted)>eps:errors.append((label,round(got,4),round(wanted,4)))
def extent(group,axis,mode):
 return mode((obj.matrix_world@V(pt))[axis] for obj in b.data.collections[group].objects if obj.type=='MESH' and '_Solid_' in obj.name for pt in obj.bound_box)
def floor(x,y,z,up=1.84,note=''):
 # upward ray through 1.8m walking volume then down to floor
 hit=s.ray_cast(dg,V((x,y,z+.055)),V((0,0,1)),distance=up-.055)
 if hit[0]:errors.append((note,'clearance',round(x,3),round(y,3),round(z,3),hit[4].name,round(hit[1].z-z,3)))
 hit=s.ray_cast(dg,V((x,y,z+.055)),V((0,0,-1)),distance=.13)
 test(note+' ground '+str((round(x,2),round(y,2))),hit[1].z if hit[0] else -99,z,.021)
for i,(x,y,w,d) in enumerate([(-27,-18,10.08,34),(-17,19,34,8),(19,-18,8,34)]):
 num=101+i
 for j in range(6):
  tag=str(num)+'/'+str(j+1)+'F'
  for a,lo,hi in ((0,x,x+w),(1,y,y+d)):
   test(tag+' minimum',extent(tag,a,min),lo);test(tag+' maximum',extent(tag,a,max),hi)
  z=.8+3*j
  c=[2.08,1.656,1.656][i]
  def check(u,v,h):
   px,py=[(-16.92-v,-1+u),(u,19+v),(19+v,-1-u)][i]
   floor(px,py,h,1.84,tag)
  for a in range(-65,66):
   for offset in [-.31,0,.31]:check(a/4,c*.5+offset,z)
  for v in range(9):
   check(.72,c+1.55+.3*v,z+(v+1)/6)
   check(-.72,c+1.55+.3*v,z+3-v/6)
  for v in range(9):check(.72-.18*v,c+4.76,z+1.5)
  for k in range(6):
   start=-17+15.5*k/3 if k<3 else (4 if i==0 else 1.5)+(k-3)*(13 if i==0 else 15.5)/3
   check(start+1.03,c+.49,z)
   check(start+1.35,c+2.46,z)
 for t in range(5):
  for u in (-.32,0,.32):check(u,-[1.97,2.73,2.73][i]+.16+.32*t,.16*(t+1))
 for u in (-.32,0,.32):check(u,.1,.8)
 check(0,.84,18.8)
 test(str(num)+' rooftop',extent(str(num)+'/Roof',2,max),21.8)
for i in range(21):
 for j in range(5):floor(-13.15+.99*j,-2.27+i*.126,0)
for i in range(84):
 for x in [-12.64,-11.15,-9.66]:
  y=-17.875+i*.25
  floor(x,y,-3.8*(y+18)/21,2.1,'Ramp')
for x in (-28.5,28.5):
 for j in range(85):floor(x,-16+j*.5,0)
for j in range(124):
 for y in (-2.26,-1,.26):
  if -14.95+j*.084 < -4.51:floor(-14.95+j*.084,y,0)
for j in range(110):floor(-27.25+.5*j,28,0)
for j in range(54):
 for dy in (-.32,.32):floor(-8.88+j*.277,-16+dy,-3.8,1.84,'Utility')
for u in (11.96,13.64):
 for dx in (-.31,0,.31):
  for j in range(11):
   h=-1.9*(j+1)/11 if u<13 else -3.8+1.9*j/11
   floor(u+dx,-17.35-.3*j,h,1.84,'S1')
  for j in range(10):floor(u+dx,-15.68-.15*j,0 if u<13 else -3.8,1.84,'Door')
for j in range(19):floor(11.9+.1*j,-21.14,-1.9,1.84,'S1 turn')
with open(root/'Parking.csv') as fp:parking=list(csv.reader(fp))[1:]
test('parking',len(parking),52)
test('units',sum('_Leaf' in o.name and o.name[0]=='1' and 'Roof' not in o.name for o in s.objects),108)
for x,y in parking:
 x=float(x);y=float(y)
 for dx,dy in [(0,.03),(2.6,4.97)]:
  test('stripe',s.ray_cast(dg,V((x+dx,y+dy,-3.68)),V((0,0,-1)))[1].z,-3.786)
for i in range(101,104):
 for floor_num in range(1,7):
  g=b.data.collections[str(i)+'/'+str(floor_num)+'F']
  for suffix in range(1,7):
   unit=str(floor_num*100+suffix)
   for key,vertices in [('Leaf',8),('SlideBath',8),('Slide',8),('RearPane',64),('InteriorPane',16)]:
    match=[o for o in g.objects if '_'+key+unit in o.name and o.type=='MESH']
    test(str(i)+'_'+key+unit,len(match),2 if key=='Slide' else 1)
    for o in match:test(o.name,len(o.data.vertices),vertices)
for a,b,dx,dy in [((-13.45,-17.85),(-13.45,-2.9),0,1),((-8.85,-17.85),(-8.85,-2.9),0,1),((-13.45,-2.9),(-8.85,-2.9),1,0)]:
 for j in range(101):
  x=a[0]+(b[0]-a[0])*j/100
  y=a[1]+(b[1]-a[1])*j/100
  hit=s.ray_cast(dg,V((x,y,1.6)),V((0,0,-1)),distance=.44)
  test('top rail',int(hit[0] and 'RampFence' in hit[4].name),1)
print('RESULT',n,'failures',len(errors))
for err in errors[:24]:print(err)
(root/'Checks.txt').write_text(str(n)+' measurements, '+str(len(errors))+' issues\n'+str(errors),encoding='utf8')

