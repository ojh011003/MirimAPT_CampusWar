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
      ('shift',720,2740),('hall',1816,1936)]
timeline=[(tag,i) for tag,a,b in cuts for i in range(a,b)]
assert len(set(('new' if tag=='shift' else 'old',i) for tag,i in timeline))==len(timeline)
def when(tag,t=0):
    return timeline.index((tag,round(t*fps)))/fps

# Modest falloff at the edges. Keep wet pavement and the key visible.
y,x=np.ogrid[-1:1:720j,-1:1:1280j]
falloff=Image.fromarray(np.uint8(255-42*(x*x+y*y)**1.65)).convert('RGB')
grade=[max(0,min(255,round(251*(v/255)**.86-1))) for v in range(256)]
def sub(im,msg,y=618):
    d=ImageDraw.Draw(im,'RGBA')
    half=d.textlength(msg,font=font(30,2))/2
    d.rectangle((621-half,y-26,659+half,y+28),fill=(3,5,6,153))
    text(d,640,y-1,msg,30,(248,244,231),2,shade=1)

def location(im,time,place,a):
    layer=im.copy()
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
    if t<3:im=location(im,'02 : 13','경비실',min(t,3-t)*3)
    if 79<=t<82.5:im=location(im,'03 : 46','지하 1층',min(t-79,82.5-t)*3)
    if 3.08<t<4.1:interact(im,'E','인터폰 받기')
    if 14.5<t<15.95:interact(im,'E','택배 수령')
    if 45<t<46.44:interact(im,'E','택배 전달')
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
