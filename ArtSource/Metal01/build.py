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
def maps(name,base,seed):
 global rng
 rng=np.random.default_rng(seed)
 grain=rng.standard_normal(x.shape).astype('f')
 cloud=.53*noise(5)+.27*noise(14)+.19*noise(44)+.13*noise(125)
 pit=.42*noise(30)+.36*noise(92)+.2*noise(185)+.24*grain
 drip=.55*noise(80,5)+.28*noise(142,13)+.21*noise(260,16)
 edge=box(0,0,1,1)
 streak=sat(.24+drip+.32*cloud)
 dust=sat(1-y*7+.29*cloud+.12*pit)
 rgb=np.array(base)[None,None,:]+(cloud*8+grain*2)[:,:,None]
 height=grain*.035+pit*.1
 polish=.48+.065*cloud+.031*grain
 metal=0*x+.095
 scratches=x*0
 for i in range(147):
  u=rng.uniform(.02,.98);v=rng.uniform(.02,.98) if i<50 else rng.uniform(.023,.225)
  a=rng.uniform(-.38,.38);l=rng.uniform(3,48)
  X=int(u*W);Y=int(v*H)
  sl=np.s_[max(0,Y-30):Y+31,max(0,X-65):X+66]
  dx=x[sl]*W-X
  dy=y[sl]*H-Y-dx*a-.002*dx*dx
  scratches[sl]+=band(dy,.69)*sat(1-abs(dx)/l)*rng.uniform(.29,1.)
 scratches=sat(scratches*(.9+pit*.56))
 if name.startswith('Door'):
  # Recessed perimeter pressings and a rolled, weathered lower edge.
  groove=box(.066,.055,.934,.945)
  ridge=box(.082,.063,.918,.937)
  press=band(groove,.006)+band(ridge,.0035)*.55
  patina=band(edge,.023)+.4*band(groove,.016)
  touch=band(x-.847,.121)*band(y-.472,.052)
  rub=band(x-.748,.135)*band(y-.467,.024)
  ox=sat((pit+.36*cloud+patina*1.32+dust*.7+touch*.74-1.43)*2.7)
  fade=(cloud*5-press*28+band(groove-.008,.004)*17-21*dust-18*patina-20*touch+rub*18-8*streak)
  rgb+=fade[:,:,None]
  height+=-2.4*press+sat(groove*120)*.6
  rgb=tint(rgb,[106,64,42],ox)
  bare=sat(ox*.64+touch*sat(.4+pit)*.34+scratches*.92)
  rgb=tint(rgb,[165,159,140],bare)
  polish+=rub*.29-touch*.1-.19*dust-.22*ox+.23*scratches
  metal+=bare*.59
  height-=ox*.49+scratches*.62
  # Paper tape adhesive and scraped patches
  for i in range(3):
   u=rng.uniform(.18,.77);v=rng.uniform(.565,.81)
   d=box(u,v,u+rng.uniform(.039,.105),v+rng.uniform(.01,.023))
   residue=sat(1+d*620+pit*.84)*sat(.26+pit*.4+cloud*.3)
   rgb=tint(rgb,[185,173,132],residue*.59);polish-=residue*.15
 elif name=='Lift':
  brush=noise(5,840)*.58+noise(22,622)*.46+grain*.44
  seam=np.minimum(abs(x-.5),edge)
  brushed=brush*8+noise(4,10)*4+13*band(x-.23,.115)-15*band(x-.62,.1)+16*band(x-.87,.052)
  muck=band(seam,.029)*(.75+streak*.5)+dust*.87
  prints=sat(noise(21)*.4+cloud*.2+.43)*band(y-.49,.184)*(band(x-.49,.12)+band(x-.92,.11))
  rgb+=(brushed-34*muck-21*prints-10*streak+scratches*54+19*band(seam-.008,.003))[:,:,None]
  metal=.55+.08*cloud-.19*muck
  polish=.685+.064*brush-.18*prints-.15*muck-.088*streak
  height+=.085*brush-.55*scratches-.9*band(seam,.004)
 else:
  # UV height is four metres for pole parts, one metre for smaller fittings.
  zinc=noise(44,227)*.39+noise(98,388)*.39+grain*.17
  skirt=band(y,.097) if name=='Pole' else .18
  rust=sat((pit+cloud*.65+drip*.4+skirt*.92-1.18)*2.55)
  rgb+=(zinc*19-16*streak-35*skirt+scratches*30)[:,:,None]
  rgb=tint(rgb,[117,63,32],rust*.87)
  metal+=.24 if name!='Enamel' else .012
  polish+=zinc*.09-.19*rust-.12*streak
  height+=.14*zinc-.44*rust
 dy,dx=np.gradient(height)
 n=np.stack([-dx,-dy,np.ones_like(x)],2)
 n/=np.linalg.norm(n,axis=2,keepdims=True)
 png(name,rgb)
 png(name+'Normal',127.5+127.5*n)
 png(name+'Metal',255*np.stack([sat(metal),0*x,0*x,sat(polish)],2))
 print(name,'OK')
for i,(name,c) in enumerate(dict(DoorJade=[83,124,119],DoorSage=[119,140,128],DoorBlue=[77,106,126],Lift=[175,173,163],Pole=[135,145,148],Enamel=[210,211,194],Iron=[68,78,80],Fitting=[161,165,161]).items()):maps(name,c,1314+i)
