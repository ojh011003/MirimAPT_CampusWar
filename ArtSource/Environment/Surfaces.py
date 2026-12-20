from PIL import Image,ImageDraw,ImageFont
import numpy as np, pathlib,sys
out=pathlib.Path(sys.argv[1])
rng=np.random.default_rng(125)
N=1024
y,x=np.indices((N,N))
def noise(a,b=None):
 t=rng.normal(size=(b or a,a)).astype('f')
 return np.asarray(Image.fromarray(np.tile(t,(3,3))).resize((N*3,N*3),Image.Resampling.BICUBIC).crop((N,N,N*2,N*2)))
def write(n,c,h,s,m):
 def save(k,a):Image.fromarray(np.clip(a,0,255).astype('uint8')).save(out/(n+k+'.png'),compress_level=2)
 save('',c)
 a,b=[np.roll(h,1,i)-np.roll(h,-1,i) for i in (1,0)]
 save('N',127.5+127.5*np.stack((a,-b,np.ones_like(a)),2)/(1+a*a+b*b)[:,:,None]**.5)
 save('M',np.stack((m+0*x,0*x,0*x,s+0*x),2))
fine=rng.normal(size=x.shape)
base=6*noise(6)+4*noise(25)+4*noise(96)+4*noise(330)
def rgb(a,c):return a[:,:,None]+np.array(c)
def seam(period,w=2):return np.minimum(x%period,y%period)<w
dirt=np.maximum(noise(148,6)+noise(14,4)-1,0)
holes=(fine+noise(300)>3)
pour=base+6*fine-10*dirt-24*seam(512)-32*holes
write('Pour',rgb(pour,[186,183,174]),pour*.009,60+base,0)
a=base+18*fine+13*noise(486)
write('Road',rgb(a,[85,84,82]),a*.008,100-base*2,0)
joint=seam(128,4)
t=base*.5+fine*3-85*joint+np.repeat(np.repeat(rng.normal(size=(8,8)),128,0),128,1)*7
write('Glaze',rgb(t,[204,202,186]),t*.007,151-base-110*joint,0)
wear=(noise(9)+noise(89)*.65+fine*.3+dirt*.35>2.98)
write('Enamel',np.where(wear[:,:,None],rgb(base+fine*9,[111,74,44]),rgb(base*.55+fine*3,[82,126,120])),base*.003+fine*.012-wear*.42,116+base-70*wear,45+wear*90)
def panel(n,w,h,b,lines):
 im=Image.new('RGB',(w,h),b);d=ImageDraw.Draw(im)
 for y,size,s,color in lines:d.text((w/2,y),s,font=ImageFont.truetype('C:/Windows/Fonts/malgunbd.ttf',size),fill=color,anchor='mm')
 im.save(out/(n+'.png'))
panel('Notice',512,720,'#eee8d6',[(72,58,'공 고 문','#952e24'),(137,24,'━━━━━━━━━━━━━━━━','#233941'),(205,36,'급수 설비 점검 안내','#233941'),(299,25,'점검 중 일시적으로 단수되오니','#323635'),(344,25,'생활용수를 미리 준비해 주세요.','#323635'),(451,29,'금요일  23시 ~ 익일  04시','#952e24'),(510,27,'대상  |  101동 · 102동 · 103동','#233941'),(634,32,'미림아파트 관리사무소','#233941')])
panel('Warning',768,256,'#ad3626',[(86,84,'관계자 외 출입금지','white'),(194,39,'위 험    |    고 압 전 기    |    위 험','#ffdf9c')])
panel('Guide',256,360,'#edead8',[(55,36,'사용 안내','#175c5f'),(135,23,'양손으로 잡고','#333333'),(174,23,'천천히 돌리세요','#333333'),(283,30,'무리 금지','#aa3923')])
panel('Plate',512,144,'#eae8da',[(69,107,'32가  7058','#132329')])
panel('Memo',512,380,'#ece6d2',[(45,37,'야 간 순 찰 일 지','#172332')]+[(110+i*45,22,f'{20+i%4}시    │    '+s+'    │    확인  □','#434954') for i,s in enumerate(['경비실','놀이터','계단실','주차장','기계실'])])

