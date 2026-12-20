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
W,H=512,1024
y,x=np.mgrid[0:H,0:W].astype('f')
x=(x+.5)/W;y=(y+.5)/H
def noise(w,h=None):
 h=h or w*2
 u=x*w;v=y*h
 i=u.astype(int);j=v.astype(int)
 u-=i;v-=j
 u*=u*(3-2*u);v*=v*(3-2*v)
 a=rng.standard_normal((h+1,w+1)).astype('f')
 return (1-v)*(a[j,i]*(1-u)+a[j,i+1]*u)+v*(a[j+1,i]*(1-u)+a[j+1,i+1]*u)
def sat(a):return np.clip(a,0,1)
def tint(rgb,c,t):return rgb+(np.array(c,dtype='f')-rgb)*sat(t)[:,:,None]
def box(l,b,r,t):return np.minimum(np.minimum(x-l,r-x),np.minimum(y-b,t-y)*2)
def band(a,w):return np.exp(-((a/w)**2))
def init(w,h):
 global W,H,x,y,rng,g
 W,H=w,h
 y,x=np.mgrid[0:H,0:W].astype('f');x=(x+.5)/W;y=(y+.5)/H
 rng=np.random.default_rng(4563)
 g=rng.standard_normal(x.shape).astype('f')
def save(name,base,d,height,smooth,metal=0):
 rgb=np.array(base,dtype='f')+d[:,:,None]
 dy,dx=np.gradient(height)
 v=np.stack((-dx,-dy,np.ones_like(dx)),2)
 v/=np.linalg.norm(v,axis=2,keepdims=True)
 png(name,rgb);png(name+'N',127.5+127.5*v)
 z=np.zeros_like(x)
 png(name+'M',np.stack((z+metal,z,z,z+smooth),2))
init(2048,512)
u=y+.016*noise(5,3)+.003*noise(13,7)
for a,b in [(.17,.37),(.61,.74),(.88,.07)]:
 radius=((x-a)*3.9)**2+(y-b)**2
 u+=.34*(y-b)*np.exp(-radius/.011)
grain=np.sin(u*275+3*np.sin(u*33)+noise(5,6))
fibre=noise(9,300)*.6+noise(38,471)*.4
wood=grain*6-13*sat((grain-.73)*4)+noise(4,39)*8+fibre*10+g*2.3+noise(8,6)*4
save('Walnut',[119,75,48],wood,fibre*.084+grain*.033,102+wood*.6)
wear=sat(1-np.minimum(np.minimum(x,1-x)*4,np.minimum(y,1-y))*82+g*.19)
rings=0
for a,b in [(.812,.73),(.829,.70),(.215,.79)]:
 radius=np.sqrt(((x-a)*2.744)**2+((y-b)*.721)**2)
 rings+=band(radius-.043,.0028)*sat(.6+.35*noise(34,12))
scratches=0
for i in range(55):
 a,b=rng.random(2)
 scratches+=band(y-b+(x-a)*rng.uniform(-3,3),.0017)*band(x-a,.009)
save('Desk',[155,102,62],wood+wear*31-rings*44+scratches*36,fibre*.067+grain*.035-.24*scratches,127+wood*.59-61*rings-45*wear-57*scratches)
init(1024,1024)
s=noise(5,6)*4+noise(18,19)*3+noise(51,54)*3
stone=noise(236,246)
dots=sat((-stone-.95)*2)-sat((stone-1.32)*3)
u,v=x*8,y*6
join=np.minimum(abs(u-np.round(u)),abs(v-np.round(v)))
seam=sat(1-join*83)
dirt=sat(1-join*12)
tile=rng.normal(0,5,(6,8))[v.astype(int),u.astype(int)]
traffic=band(x-.5,.128)*sat((y-.33)*2)
scuff=0
for i in range(140):
 a,b=rng.uniform(.27,.73),rng.uniform(.36,1)
 scuff+=band(x-a+(y-b)*rng.uniform(-2,2),.0009)*band(y-b,.008)
save('Tile',[121,119,103],s+tile+26*dots+g*4-46*seam-13*dirt-23*scuff+traffic*8,.024*g+.05*dots-.51*seam,85+traffic*35+tile-36*seam-23*scuff)
stain=noise(8,6)*5+noise(43,24)*3+noise(155,8)*4
crust=sat(.4*g+.4*stone-.46)
foot=sat(1-y*6+.09*noise(25,14))
save('Plaster',[183,174,148],stain-35*foot-20*crust+g*4,.09*g+.17*crust+.064*stone,46+stain)
init(512,512)
grain=noise(189,192)+.45*g
pore=sat(-grain-.55)
save('Vinyl',[57,62,58],grain*6+noise(10,9)*3-pore*8,.14*grain-.11*pore,98-24*pore+grain*8)
save('Kraft',[158,122,83],noise(15,4)*4+g*5+np.sin(2*np.pi*x*96)*3,g*.045+.052*np.sin(2*np.pi*x*96),38+g*6)
