"""Bake skin projection and fibre fields to the existing UV sets. Input data from studio.py before."""
from pathlib import Path
import sys, math
import numpy as np
from PIL import Image, ImageFilter
home=Path(__file__).resolve().parent
tmp=home.parents[2]/'Temp/ManFace'
dst=tmp/'Maps'
dst.mkdir(exist_ok=True,parents=True)
def tex(name):return Image.open(tmp/(name+'_Base.png'))
def saturate(a):return np.clip(a,0.,1.)
def smooth(a,b,t):
 r=saturate((t-a)/(b-a))
 return r*r*(3-2*r)
def gauss(x):return np.exp(-x*x)
def save(name,a):
 Image.fromarray(np.clip(np.rint(a),0,255).astype(np.uint8)).save(dst/(name+'.png'),compress_level=2)
def normal(dx,dy):
 norm=127.5/np.sqrt(1+dx*dx+dy*dy)
 return np.stack([127.5-dx*norm,127.5+dy*norm,127.5+norm],-1)
def noise(size,n,rng):
 return np.array(Image.fromarray(rng.standard_normal((n,n),dtype='f')).resize((size,size),Image.Resampling.BICUBIC))
def sample(a,x,y):
 x=x.clip(0,a.shape[1]-1.001);y=y.clip(0,a.shape[0]-1.001)
 i=x.astype('i');j=y.astype('i')
 k=(x-i).astype('f');l=(y-j).astype('f')
 if len(a.shape)>2:k=k[:,None];l=l[:,None]
 return (1-l)*((1-k)*a[j,i]+k*a[j,i+1])+l*((1-k)*a[j+1,i]+k*a[j+1,i+1])
def projection():
 # Rectify the front skin plate to scan-space landmarks. Coordinates measured
 # in the orthographic Face view, mirrored only on the destination mesh.
 controls=[]
 def pair(x,y,right,h,left=None,lh=None):
  controls.append((448+x,y,right,h))
  if x:controls.append((448-x,y,1175-right if left==None else left,h if lh==None else lh))
 pair(0,214,584,53);pair(120,220,791,82);pair(215,240,916,133)
 pair(0,329,586,230);pair(150,333,847,250);pair(226,365,963,302)
 pair(0,455,587,396);pair(31,463,678,401,492,399);pair(113,451,790,380,385,377)
 pair(172,456,886,385,291,383);pair(206,473,963,424,209,418)
 pair(0,503,588,504)
 pair(73,517,696,551,493,551);pair(86,500,724,512,461,512)
 pair(110,493,790,498,396,500);pair(133,494,847,502,340,506)
 pair(164,501,912,536,268,539)
 pair(110,517,792,551,394,553);pair(140,513,862,545,323,547)
 pair(95,541,751,597,431,597);pair(175,528,917,582,256,583)
 pair(230,510,987,535);pair(255,592,1005,681)
 pair(0,625,592,705);pair(88,648,743,771);pair(186,645,891,758)
 pair(0,683,592,832);pair(39,684,659,814,527,814);pair(63,686,715,820,472,820)
 pair(0,706,592,856);pair(56,719,692,875)
 pair(0,763,592,969);pair(45,766,680,980)
 pair(0,788,592,1011);pair(49,786,685,1009);pair(78,789,753,1015,430,1012)
 pair(0,815,592,1065);pair(70,801,729,1032);pair(113,777,811,994)
 pair(0,855,592,1131);pair(110,840,799,1100)
 pair(218,740,984,915);pair(191,798,926,1024)
 pair(0,916,592,1240);pair(75,912,728,1244);pair(140,860,848,1159)
 pair(0,931,592,1284);pair(0,975,589,1330)
 controls=np.array(controls,dtype='f')
 src=controls[:,:2].astype('d')/500
 def phi(a,b):
  r=((a[:,None]-b[None,:])**2).sum(2)
  return r*np.log(1.e-10+r)
 P=np.column_stack([np.ones(len(src)),src])
 A=np.block([[phi(src,src)+np.eye(len(src))*.000015,P],[P.T,np.zeros((3,3))]])
 coeff=np.linalg.solve(A,np.vstack([controls[:,2:],np.zeros((3,2))]))
 # Precompute a fine warp grid to avoid large dense arrays.
 y,x=np.mgrid[0:1025:4,0:897:4]
 grid=np.stack([x,y],-1).reshape(-1,2)/500
 uv=np.empty_like(grid)
 for start in range(0,len(grid),1024):
  q=grid[start:start+1024]
  uv[start:start+1024]=np.column_stack([phi(q,src),np.ones(len(q)),q])@coeff
 return uv.reshape(*x.shape,2).astype('f')
def raster(k,n,x0,y0,size):
 data=np.load(tmp/(k+'.npz'))
 coords=np.zeros((size,size,3),'f')
 for uv,verts in zip(data['uv'],data['v']):
  uv=uv*[n,-n]+[-x0,n-y0]-.5
  (i,j),(r,s)=np.maximum(0,uv.min(0).astype(int)),np.minimum(size,uv.max(0).astype(int)+1)
  if i>=r or j>=s:continue
  a,b,c=uv;p,q=b-a,c-a;det=p[0]*q[1]-q[0]*p[1]
  if abs(det)<1.e-7:continue
  y,x=np.ogrid[j:s,i:r];x=x-a[0];y=y-a[1]
  l=(x*q[1]-y*q[0])/det;t=(p[0]*y-p[1]*x)/det
  ok=(l>=0)&(t>=0)&(l+t<=1)
  coords[j:s,i:r][ok]=verts[0]+l[ok,None]*(verts[1]-verts[0])+t[ok,None]*(verts[2]-verts[0])
 return coords
def skin():
 rng=np.random.default_rng(47)
 # Entire outer face lies in a single island. Exclude scalp, ears, inner mouth,
 # neck and hands by evaluating coverage in object coordinates.
 N=4096;W=1280;X0=2816;Y0=1472
 rect=np.s_[Y0:Y0+W,X0:X0+W]
 pos=raster('Skin',N,X0,Y0,W)
 j,i=np.where((pos[:,:,1]<-.008)&(pos[:,:,2]>1.484)&(abs(pos[:,:,0])<.077))
 X,Y,Z=pos[j,i].T
 x=X*1024/.28+448;y=(1.606-Z)*1024/.28+512
 u,v=sample(projection(),x/4,y/4).T
 ref=Image.open(home/'DiffuseReference.png').convert('RGB')
 def plate(r=0):
  data=np.asarray(ref if not r else ref.filter(ImageFilter.GaussianBlur(r)),dtype='f')
  return sample(data,u,v)
 raw=plate();small=plate(2.3);broad=plate(22)
 orig=np.asarray(tex('Skin').convert('RGB').resize((N,N),Image.Resampling.BICUBIC)).copy()
 old=orig[rect][j,i].astype('f')
 ax=abs(x-448)
 brow=gauss((ax-121)/87)*gauss((y-457)/15)
 # Across the eyelid, preserve the aperture. No pupils, nostrils, hair,
 # or hard mouth split are projected onto the surrounding skin.
 eyeU=abs(u-592)
 eyeD=np.sqrt(((eyeU-197)/108)**2+((v-525)/30)**2)
 eye=smooth(.98,1.28,eyeD)
 eye*=1-smooth(70,84,ax)*smooth(177,156,ax)*smooth(489,499,y)*smooth(523,516,y)
 nose=smooth(.96,1.7,np.sqrt(((abs(u-593)-65)/24)**2+((v-814)/13)**2))
 lip=1-.91*gauss((y-787)/5)*smooth(90,73,ax)
 hwidth=np.interp(v,[0,100,220,330,480,620,900,1050,1150,1240,1320],[212,312,375,423,444,451,456,402,356,238,100])
 fade=smooth(0,89,hwidth-abs(u-583))*smooth(43,127,v)*smooth(1320,1220,v)
 fade*=smooth(-.012,-.049,Y)*smooth(946,906,y)
 valid=fade*eye*nose*lip
 # Decouple large scale illumination and chromatic variation from fine,
 # locally sampled albedo. Preserve directional detail without baked glare.
 detail=raw-small;mid=small-broad
 stubble=smooth(819,868,v)*smooth(1330,1255,v)*smooth(420,340,eyeU)*(1-.8*gauss((v-1010)/47)*gauss(eyeU/158))
 crease=gauss((v-583)/65)*gauss((eyeU-235)/140)
 cheek=gauss((v-710)/130)*gauss((eyeU-267)/116)
 tzone=gauss((v-700)/150)*gauss(eyeU/104)+.65*gauss((v-256)/149)*gauss(eyeU/280)
 lips=gauss((v-1017)/45)*gauss(eyeU/140)
 target=(broad-[183,136,110])*.72+[178,131,106]
 target+=mid*.94+detail*1.22
 target-=stubble[:,None]*[10,6,2]
 target+=cheek[:,None]*[3,-1,-.5]
 target-=crease[:,None]*[2,4,5]
 mix=valid*(.73+.11*stubble+.12*crease+.07*lips)
 # The brows are separate cards; a soft underlying shadow avoids a doubled edge.
 mix*=1-.42*brow
 rgb=old+(target-old)*mix[:,None]
 # Scanned eyelid landmarks in frontal camera space. Add a thin warm
 # waterline, under-lid occlusion and a shallow crease at the outer corner.
 edge=[70,76,83,92,102,112,123,132,141,151,164]
 upper=np.interp(ax,edge,[516,505,498,494,492,492,493,495,497,499,502])
 lower=np.interp(ax,edge,[517,518,518,518,518,518,517,513,508,506,502])
 corners=smooth(64,77,ax)*smooth(171,155,ax)*valid.clip(.0,1)
 contour=smooth(64,76,ax)*smooth(174,158,ax)*smooth(-.04,-.071,Y)
 rim=contour*gauss((y-lower-1.5)/2.9)
 lash=contour*gauss((y-upper+.8)/2.1)
 tear=gauss((ax-76)/6)*gauss((y-514)/6)
 rgb-=lash[:,None]*[42,44,40]+rim[:,None]*[11,28,24]+tear[:,None]*[10,30,26]
 rgb-=corners[:,None]*gauss((y-upper+8)/2.5)[:,None]*[8,9,9]
 rough=.56+.048*stubble-.07*tzone-.06*lips+.018*crease
 rough+=(.008*(183-raw.mean(1))).clip(-.04,.05)
 # Micropores use a fine, anisotropic grain, modulated by local sebaceous areas.
 grain=noise(W,1080,rng);n=noise(W,411,rng);blotch=noise(W,77,rng)
 pore=(np.maximum(-grain[j,i]-.83,0)+.21*np.maximum(n[j,i]-.55,0))*(.73+.37*cheek+.24*tzone)
 rgb+=((1.7*blotch[j,i]+1.24*grain[j,i]-3.3*pore)*valid)[:,None]
 orig[rect][j,i]=rgb.clip(0,255).astype('uint8')
 save('Skin_Base',orig)
 h=np.zeros((W,W),'f')
 h[j,i]=valid*((detail.mean(1)*.0056+mid.mean(1)*.0026).clip(-.13,.1)-pore*.047+.011*n[j,i])*(1-.76*brow)
 dy,dx=np.gradient(h)
 norm=np.empty((N,N,3),'uint8');norm[:]=[128,128,255]
 norm[rect]=normal(dx,dy).round().astype('uint8')
 save('Skin_Normal',norm)
 mask=np.empty((N,N,4),'uint8');mask[:]=[0,255,0,108]
 mask[rect][j,i,1]=(255-(np.clip(-mid.mean(1),0,50)*.39+8*crease+2*pore)*valid).astype('uint8')
 mask[rect][j,i,2]=(valid*211).astype('uint8')
 mask[rect][j,i,3]=np.rint(108+valid*((1-rough.clip(.41,.69))*255-108)).astype('uint8')
 save('Skin_Mask',mask)
 print('face texels',len(i),'coverage',int((mix>.1).sum()))

if 'skin' in sys.argv:skin()
def hair():
 # Along-strand coordinate field. The scalp and its overlay cards occupy
 # separate regions on the Short04 UV template.
 from PIL import ImageDraw
 rng=np.random.default_rng(772)
 N=2048
 raw=np.array(tex('Hair').resize((N,N),Image.Resampling.BICUBIC),dtype='f')
 y,x=np.indices((N,N),dtype='f')
 shell=Image.new('L',(N,N));cards=Image.new('L',(N,N));ink=ImageDraw.Draw(shell);over=ImageDraw.Draw(cards)
 data=np.load(tmp/'Hair.npz')
 ids=set(data['ids'][data['uv'][:,:,1]>.93].tolist())
 for loop in range(35):
  for face in data['ids']:
   if ids.intersection(face):ids.update(face)
 for face,uv in zip(data['ids'],data['uv']):
  path=[tuple(p) for p in (uv*[N,-N]+[0,N])]
  (ink if face[0] in ids else over).polygon(path,fill=255)
 print('cap vertices',len(ids))
 cap=np.asarray(shell.filter(ImageFilter.MaxFilter(7)))>20
 outer=np.asarray(cards.filter(ImageFilter.GaussianBlur(2.2)),dtype='f')/255.
 t=(x-N*.497)/1024;v=y/1024
 n=noise(N,44,rng);fine=noise(N,124,rng);wisps=noise(N,303,rng)
 bend=(92*np.sin(t*4.2)*v**1.78+74*t*v**1.24+17*np.sin(2.5*t+2.5*v)+13*np.sin(7*t+v*4))
 flow=x-bend+1.37*np.sin(x*.019+y*.023)+1.72*n+.38*fine+3.1*np.sin(y*.008+x*.03)
 flow=np.where(cap,flow,x+3.9*np.sin(x*.021+y*.027)+1.3*n)
 def filaments(coord,num=4500):
  ix=np.floor(coord).astype(int)
  p=(coord-ix).astype('f')
  rand=rng.standard_normal(num,dtype='f')
  return rand[ix%num]*(1-p)+rand[(ix+1)%num]*p
 bundle=filaments(flow*.063)
 strand=filaments(flow*.79+.34*wisps)
 frizz=filaments(flow*1.29+fine*.58+wisps*.48)
 grey=filaments(flow*.865+.145*fine+.125*wisps)
 temples=smooth(.38,.84,abs(t))*smooth(.86,.3,v)
 silvers=smooth(1.17-.53*temples,2.61-.68*temples,grey)*smooth(-1.15,.34,n+.48*fine)
 old=raw[:,:,0]
 color=15+old*.42+3.1*bundle+6.8*strand+3.3*frizz+1.2*fine+.9*wisps+silvers*69
 color+=3*temples+.8*n
 alpha=raw[:,:,3]/255
 hairline=smooth(.41,.04,v)
 alpha=saturate(alpha+(strand*.11+bundle*.054)*hairline*smooth(0,.12,alpha))
 alpha=np.where(cap,alpha,alpha*saturate(.24+.25*strand+.105*bundle+.08*frizz)*smooth(.35,1,outer))
 # Soft root colour beneath the antialiased cutout, only on the scalp shell.
 root=cap*smooth(.76,.18,alpha)*smooth(.29,.05,v)*.20
 alpha=np.where(cap,alpha+(1-alpha)*alpha*.95*smooth(.028,.15,v),alpha)
 rgba=np.stack([color+2+root*120,color*.96+.8+root*84,color*.96+.56+root*63,255*alpha],-1)
 save('Hair_Base',rgba)
 h=.067*strand+.036*frizz+.063*bundle+.045*silvers+.018*wisps
 dy,dx=np.gradient(h)
 save('Hair_Normal',normal(dx,dy))
 smoothness=(.31+.032*strand+.025*bundle+.018*n-.025*temples).clip(.20,.56)
 save('Hair_Mask',np.stack([x*0,x*0+255,x*0,smoothness*255],-1))
def eyes():
 rgba=np.asarray(tex('Eyes'),dtype='f').copy()
 y,x=np.indices((512,512),dtype='f')
 du=np.where(y>x,x-149,x-361);dv=np.where(y>x,y-362,y-151)
 r=np.sqrt(du**2+dv**2)
 freq=np.arctan2(dv,du)
 iris=1-smooth(53,62,r)
 f=np.minimum(1,rgba[:,:,0]/80)
 brown=14+28*f+rgba[:,:,1]*.52+2*np.sin(freq*124+np.sin(.15*r))
 brown*=1-.34*gauss((r-54)/6)
 brown*=.58+.42*smooth(16,25,r)
 rgb=rgba[:,:,:3]
 iriscol=np.stack([brown,brown*.74,brown*.545],-1)
 rgb[:]=rgb*(1-iris[:,:,None])+iriscol*iris[:,:,None]
 lid=1-.31*smooth(0,-33,dv)-.26*smooth(58,102,r)
 rgb*=lid[:,:,None]
 corner=smooth(67,103,r)*(1-iris)
 rgb[:,:,1]-=13*corner;rgb[:,:,2]-=11*corner
 save('Eyes_Base',rgba)
 brow=np.asarray(tex('Brows'),dtype='f').copy()
 brow[:,:,:3]=brow[:,:,:3]*.65+[14,11,10]
 brow[:,:,3]*=.69
 save('Brows_Base',brow)
if 'hair' in sys.argv:hair()
if 'eyes' in sys.argv:eyes()



