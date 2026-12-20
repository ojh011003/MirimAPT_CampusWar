"""From repo root: python Tools/Trailer/night.py. See Docs/STATE.md for capture."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageChops
import numpy as np
from edit import encode, source, text, font, paper, amber, black, fade, clamp, rows, game_sound
from score import Mix, R, tau

unit=Path('Logs/AfterHours/frames')
logo=Image.open('Assets/World/Resources/MirimNightTitle.png').convert('RGBA')
logo.thumbnail((856,286),Image.Resampling.LANCZOS)
name='Mirim_After_Hours'
fps=24
# Each interval is [in, out). Never reuse an image, even under a title.
cuts=[('yard',1696,1816),('dream',0,1512),('shift',0,552),
      ('shift',720,828),('shift',924,2742),('hall',1816,1936)]
timeline=[(tag,i) for tag,a,b in cuts for i in range(a,b)]
assert len(set(('new' if tag=='shift' else 'old',i) for tag,i in timeline))==len(timeline)
def when(tag,t=0):
    return timeline.index((tag,round(t*fps)))/fps

# Modest falloff at the edges. Keep wet pavement and the key visible.
y,x=np.ogrid[-1:1:720j,-1:1:1280j]
falloff=Image.fromarray(np.uint8(255-42*(x*x+y*y)**1.65)).convert('RGB')
shade=Image.fromarray(np.uint8(196*np.exp(-((x+0.86)/.39)**2-((y-.61)/.23)**2)))
grade=[max(0,min(255,round(251*(v/255)**.86-1))) for v in range(256)]
def sub(im,msg,y=618):
    d=ImageDraw.Draw(im,'RGBA')
    half=d.textlength(msg,font=font(30,2))/2
    d.rectangle((621-half,y-26,659+half,y+28),fill=(3,5,6,153))
    text(d,640,y-1,msg,30,(248,244,231),2,shade=1)

def location(im,time,place,a):
    layer=Image.composite(black,im,shade)
    d=ImageDraw.Draw(layer,'RGBA')
    d.line((69,544,69,614),fill=(188,54,37),width=4)
    text(d,89,556,time,23,amber,3,'lm',1)
    text(d,88,596,place,30,paper,0,'lm',1)
    return Image.blend(im,layer,clamp(a))

def interact(im,key,verb,progress=0):
    d=ImageDraw.Draw(im,'RGBA')
    half=d.textlength(verb,font=font(22,2))/2+44
    d.rectangle((640-half,573,640+half,633),fill=(6,8,8,196))
    d.rectangle((656-half,588,686-half,618),outline=amber,width=2)
    text(d,671-half,602,key,23,amber,3)
    text(d,663,601,verb,22,paper,2)
    if progress>0:d.rectangle((640-half,630,640-half+2*half*progress,633),fill=amber)

def dream(im,i):
    t=i/fps
    _,b,e,c,pos,work,key=rows[i]
    if b=='Blackout':return black
    for a,z,msg in [
        (2.65,4.9,'경비 아저씨, 잠시만요.'),
        (5,7.9,'지하주차장에 불이 하나도 안 들어와요.'),
        (8,10.9,'기계실 옆 배전함 좀 봐 주세요.'),
        (35.3,38.9,'저기요… 불이 나가서 출구를 못 찾겠어요.'),
        (41,44,'불 좀 켜 주세요. 여기서 기다릴게요.'),
        (50.65,52.6,'저 여기 있어요.')]:
        if a<=t<z:sub(im,msg)
    if 11<t<56:ImageDraw.Draw(im).ellipse((638,358,642,362),fill=paper,outline='black')
    if 12.94<t<14.25:interact(im,'E','손전등 집기')
    if (45.2<t<48.1 or 53.72<t<56.2):interact(im,'E','길게 누르기',float(work))
    if 23.7<t<27.2:im=location(im,'00 : 17','지하주차장 입구',min(t-23.7,27.2-t)*3)
    return fade(im,t*3)

def shift(im,t):
    for a,z,msg in [(41.2,45.9,'할머니를 따라갈 땐 발소리가 둘이었다.'),
                    (97.55,101.1,'지금은 내 발소리만 들린다.')]:
        if a<=t<z:
            layer=im.copy()
            text(ImageDraw.Draw(layer),640,613,msg,31,paper,0,shade=2)
            im=Image.blend(im,layer,clamp(min(t-a,z-t)*2.5))
    if t<3:im=location(im,'02 : 13','경비실',min(t,3-t)*3)
    if 79<=t<82.5:im=location(im,'03 : 46','지하 1층',min(t-79,82.5-t)*3)
    if 3.08<t<4.1:interact(im,'E','인터폰 받기')
    if 14.5<t<15.95:interact(im,'E','택배 수령')
    if 46.5<t<47.7:interact(im,'E','택배 전달')
    if 53.3<t<55.7:interact(im,'E','부적 구매  ·  100코인')
    if 69.5<t<70.95:interact(im,'E','분리수거장 확인')
    if 103.7<t<105.94:interact(im,'1','기계실로 들어간다')
    if 112.75<t<113.74:interact(im,'R','부적 사용')
    for a,z,msg in [
        (4.2,6.5,'경비 양반, 나야.'),
        (7.45,11.7,'거기. 그 택배 좀 내 집까지 들고 와 줘.'),
        (47.65,50.55,'고마워, 경비 양반.'),
        (57.7,60.32,'문이요? 글쎄요, 어디였더라…'),
        (60.5,63.89,'아, 분리수거장 문이요. 닫혔는지 같이 봐 주세요.'),
        (71.44,74.48,'지하 2층에 차를 댔는데 키가 없네요.'),
        (75.12,78.89,'아뇨, 지하 1층이요. 처음부터 1층이라고 했잖아요.'),
        (88.88,90.85,'차 키가 있다.'),
        (91.26,93.8,'차 밑에 뭐가 있다고요?'),
        (93.94,96.86,'제 키는 저 안쪽에 있어요. 기계실로 가시죠.')]:
        if a<=t<z:sub(im,msg)
    if 16<t<45 or 64<t<70 or 83<t<88 or 97<t<103:
        ImageDraw.Draw(im).ellipse((638,358,642,362),fill=paper,outline='black')
    return fade(im,min(t*1.4,abs(t-51)*3.5,abs(t-79)*4))

def picture(n):
    tag,i=timeline[n]
    if tag=='shift':
        with Image.open(unit/f'{i:04}.jpg') as f:im=f.convert('RGB').point(grade*3)
    else:im=source(i)
    im=ImageChops.multiply(im,falloff)
    if tag=='yard':
        t=(i-1696)/fps
        im=location(im,'00 : 08','미림아파트',min(t-.5,4.6-t)*2.4)
        return fade(im,min(t*1.25,(5-t)*3))
    if tag=='dream':return dream(im,i)
    if tag=='shift':return shift(im,i/fps)
    t=(i-1816)/fps
    im=fade(im,.39)
    im.paste(logo,((1280-logo.width)//2,(720-logo.height)//2),logo)
    return fade(im,min((t-.48)*8,(5-t)*1.4))

def sound(duration):
    m=Mix(duration)
    def bell(s,hz,g,p):
        for k,v in [(1,1),(2.012,.39),(3.85,.15),(5.31,.08)]:
            m.tone(s,3.8/k**.35,hz*k,v*g,9*k,p,.005,5,.87)
    def strings(s,d,hz,g,rise):
        t=m.time(d)
        for pan in (-.72,.72):
            phase=tau*((hz+pan*.83)*t+rise*t**3/(3*d*d))+.55*np.sin(14*t+pan)
            wave=np.sin(phase)+.33*np.sin(phase*2.014)+.19*np.sin(phase*3.05)
            env=np.sin(np.pi*t/d)**.75*(.8+.19*np.sin(t*5.1+pan))
            m.place(s,g*env*wave,pan,.56)
    def pulse(s,g):
        m.tone(s,.47,55,g,60,0,.009,6,.26)
        m.tone(s+.163,.38,77,.64*g,42,.12,.014,6,.2)
    def walk(s,d,wet,other=False):
        for j in range(int(d/.49)):
            m.step(s+j*.49,(-1)**j,wet,.92)
        if other:
            for j in range(int(d/.417)):
                p=.23*(-1)**j
                m.hiss(s+.17+j*.417,.16,330,2180,.027,p,.006,6,.68)
                m.tone(s+.17+j*.417,.24,113,.052,81,p,.01,6,.49)
    m.rain(0,5.5,.023)
    m.drone(0,6,.055)
    bell(.37,329.63,.055,-.39)
    bell(1.13,311.13,.043,.49)
    strings(1.8,4.3,147,.022,-22)
    start=when('dream')
    original=game_sound(74).a[:63*R].copy()
    original[-R:]*=np.linspace(1,0,R)[:,None]
    m.a[round(start*R):round(start*R)+len(original)] += original
    for dt in (0,.27,.48):m.knock(start+dt,.67,.5)
    strings(start+13,13,73.4,.022,1.3)
    strings(start+30,11,156,.018,-14)
    for j in range(9):pulse(start+47.7+j*.99,.058+.008*j)
    strings(start+51.7,5,294,.021,17)
    strings(start+57,3.7,196,.047,131)
    m.hiss(start+60.69,1.4,480,6600,.095,-.24,.002,8,.84)
    S=lambda t:when('shift',t)
    m.rain(S(0),16.4,.012)
    m.drone(S(0),16,.035)
    for t in [-.52,1.35,3.08]:
        bell(S(0)+t,660,.043,-.28)
        bell(S(0)+t+.27,493.88,.055,-.28)
    m.click(S(4.08),.98)
    m.hiss(S(4.17),2.46,720,3200,.012,-.18,.07,1.2)
    walk(S(6.19),3.3,False)
    m.hiss(S(15.57),.67,460,3500,.041,.4,.12,3)
    m.knock(S(15.87),.53,.33)
    m.rain(S(15.8),13.2,.026)
    m.rain(S(39.7),11.6,.012)
    walk(S(16.11),11.4,True,True)
    walk(S(38.6),8.54,False,True)
    m.drone(S(16),25,.037)
    bell(S(20.6),329.63,.027,.66)
    m.hiss(S(39.1),1.34,127,870,.034,-.36,.24,1.5,.9)
    m.knock(S(39.64),.54,-.41)
    strings(S(40),7.2,123.47,.024,-8)
    m.knock(S(47.68),.44,-.24)
    for j,hz in enumerate([493.88,659.25,987.77]):bell(S(50)+j*.12,hz,.026,0)
    m.rain(S(51),5.2,.014)
    m.rain(S(55.8),23.3,.025)
    m.hiss(S(55.27),.59,700,3500,.031,.17,.09,3)
    m.click(S(55.63),.76)
    bell(S(55.7),293.66,.037,.26)
    for j in range(6):m.step(S(56)+j*.46,1,True,.36+j*.097)
    m.drone(S(55.65),19,.055)
    walk(S(64),6.74,True,True)
    m.knock(S(70.87),.79,.18)
    strings(S(71),4,185,.025,18)
    m.thud(S(75.12),.7)
    m.swell(S(76),2.97,.072)
    # Only the guard can be heard after the visitor changes his story.
    m.click(S(79),1.38)
    m.drone(S(79),24,.062)
    walk(S(79.12),4.45,False)
    walk(S(85.1),2.6,False)
    strings(S(82),6.6,195,.014,-16)
    bell(S(88.82),880,.046,.25)
    bell(S(88.91),1244,.022,-.22)
    m.hiss(S(90),4.1,219,720,.021,.54,.31,1,.88)
    strings(S(91.3),5.75,153,.026,-9)
    walk(S(97),4,False)
    for j in range(9):pulse(S(96.94)+j*.9,.078+.006*j)
    for dt in [0,.27,.48]:m.knock(S(102.1)+dt,.74,-.55)
    m.click(S(105.96),1.27)
    m.knock(S(106),1.05,-.23)
    strings(S(106),1.6,481,.024,-187)
    m.hiss(S(106.04),1.5,160,780,.038,-.25,.12,3,.91)
    walk(S(106.4),4.15,False)
    m.drone(S(106),5.08,.068)
    m.swell(S(109.2),1.93,.059)
    m.hiss(S(112.03),.73,690,3700,.037,.4,.12,1.6)
    m.thud(S(112.75),.94)
    m.swell(S(112.75),1.39,.139)
    tail=when('hall',1816/24)
    m.thud(tail,1.08)
    m.tone(tail,3.1,1683,.027,-112,.18,.02,4,.56)
    m.rain(tail+.47,4.51,.013)
    bell(tail+.52,329.63,.056,-.55)
    bell(tail+.64,311.13,.053,.56)
    m.knock(tail+4.12,.74,.67)
    return m

if __name__=='__main__':
    encode(name,len(timeline),picture,sound)
