import numpy as np
from pathlib import Path
root=Path(__file__).resolve().parent
# millimetres per reference pixel
scale=.000303
def curve(y,values):
    t,v=np.array(values).T
    i=np.clip(np.searchsorted(t,y)-1,0,len(t)-2)
    h=t[i+1]-t[i]
    a=np.clip((y-t[i])/h,0,1)
    m=np.gradient(v,t)
    return v[i]+(v[i+1]-v[i])*a*a*(3-2*a)+h*a*(1-a)*((1-a)*m[i]-a*m[i+1])
def surface(t,y):
    r=curve(y,[(-124,0),(-120,49),(-95,128),(-45,211),(35,261),(137,273),(242,254),(307,244),(360,237),(430,221),(500,202),(564,172),(620,119),(650,79),(668,32),(671,0)])
    k=np.clip((-y-37)/48,0,1)
    r=r*(1-k)+k*np.sqrt(np.maximum(0,(y+124)*(610-.82*(y+124))))
    r=np.where(y>648,np.sqrt(np.maximum(0,(671-y)*308)),r)
    f=curve(y,[(-124,1790),(-100,1910),(-45,1996),(50,2055),(140,2083),(208,2086),(243,2081),(292,2059),(353,2050),(409,2041),(470,2036),(507,2044),(540,2042),(578,2026),(619,2034),(648,2018),(666,1979),(671,1954)])
    b=curve(y,[(-124,1790),(-98,1668),(-30,1552),(100,1484),(222,1468),(335,1499),(426,1564),(504,1664),(562,1740),(610,1812),(660,1900),(671,1954)])
    c=np.cos(t)
    x=r*np.sin(t)
    u=abs(x)
    z=(f+b)/2+(f-b)/2*c*(1+.24*np.sin(t)**2*np.clip(c*4,0,1))
    def g(a,b,w,h): return np.exp(-((u-a)/w)**2-((y-b)/h)**2)
    d=17*g(106,238,83,27)-35*g(102,300,78,52)+24*g(144,367,72,55)-14*g(166,456,48,58)
    eye=np.hypot((u-102)/52,(y-301+.066*(u-102))/41)
    d+=9*np.exp(-((eye-1.03)/.12)**2)-5*np.exp(-((eye-1.24)/.09)**2)
    d+=43*g(0,360,29,87)+59*g(0,427,36,34)+38*g(35,444,18,21)+20*g(0,455,12,20)-19*g(24,455,10,7)-7*g(50,454,7,16)
    d+=4*g(12,489,6,21)-4*g(0,486,8,24)+7*g(0,516,98,57)
    m=542-32*(u/116)**3+.8*np.cos(u/8)
    d+=np.exp(-(u/82)**4)*(11*np.exp(-((y-m+10)/10)**2)+14*np.exp(-((y-m-13)/13)**2)-5*np.exp(-((y-m)/4)**2))
    d-=8*g(111,514,10,13)+6*g(0,576,54,9)+5*np.exp(-((u-56-.75*(y-455))/7)**2-((y-492)/39)**2)
    cap=np.clip((-y-48)/65,0,1)
    z=z*(1-cap)+cap*(1790+r*1.22*c)
    k=np.clip((y-642)/24,0,1)
    z=z*(1-k)+k*(1954+r*.92*c)
    return x,z+d*np.clip(c*3,0,1),y
if __name__=='__main__':
    from PIL import Image
    ref=np.array(Image.open(root/'Reference.png').convert('RGB'),float)
    out=root.parents[2]/'Temp/InkFaceQA/Assets/ActorArt/InkFace'
    N=2048
    base=np.empty((N,N,3),np.uint8)
    def sample(x,y):
        x=np.clip(x,0,2170); y=np.clip(y,0,722)
        i=x.astype(int); j=y.astype(int)
        a=(x-i)[...,None]; b=(y-j)[...,None]
        return (ref[j,i]*(1-a)+ref[j,i+1]*a)*(1-b)+(ref[j+1,i]*(1-a)+ref[j+1,i+1]*a)*b
    def sm(a):
        a=np.clip(a,0,1)[...,None]
        return a*a*(3-2*a)
    for k in range(0,N,64):
        h=np.arange(k,k+64)[:,None]
        y=-124+795*(h+.5)/N
        # allocate more atlas space to the face
        v=((np.arange(N)+.5)/N*2-1)
        t=1.78*v+(np.pi-1.78)*v**5
        x,z,_=surface(t,y)
        a=sm((abs(t)-.76)/.56)
        front=sample(390+x,y)
        side=sample(z,y)
        col=front*(1-a)+side*a
        hair=np.array([14,14,21])+4*np.sin(480*t+np.cos(y/160)*35)[...,None]
        col+=(hair-col)*np.maximum(sm((18-y)/22),sm((abs(t)-1.56)/.34))
        col+=(np.array([126,117,128])-col)*sm((y-618)/49)*sm((abs(t)-.64)/.6)
        strand=abs(t)*315+26*np.sin(y/148+abs(t)) + 4*np.sin(13*t)
        col+=((np.sin(strand)+np.sin(strand*2.37)+np.sin(strand*.54))*3)[...,None]*sm((39-y)/40+np.maximum(0,abs(t)-1.35)*4)
        base[k:k+64]=np.clip(col*1.08,0,255)
    H,W=np.mgrid[0:512,0:512]/511
    E=sample(1722+50*np.sin(W*2*np.pi)*np.sin(H*np.pi)-12*np.cos(H*np.pi),364-86*np.cos(H*np.pi))
    Image.fromarray(E.astype('uint8')).save(out/'Helix.png')
    Image.fromarray(base).save(out/'Epidermis.png')
    rng=np.random.default_rng(713)
    p=base.astype(float).mean(2)/255
    noise=rng.normal(0,.012,p.shape)
    dy,dx=np.gradient(p*.31+noise)
    n=np.stack([-dx,dy,np.ones_like(dx)],2)
    n/=np.linalg.norm(n,axis=2,keepdims=True)
    Image.fromarray(((n+1)*127.5).astype('uint8')).save(out/'MicroNormal.png')
    gloss=np.clip(124-p*95,60,125).astype('uint8')
    mask=np.zeros((N,N,4),np.uint8)
    mask[:,:,3]=gloss
    Image.fromarray(mask).save(out/'Smoothness.png')


