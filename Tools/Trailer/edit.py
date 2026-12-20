"""Run from the project root after FilmRun. No external media."""
from pathlib import Path
import sys,subprocess,math,functools
from PIL import Image,ImageDraw,ImageFont,ImageChops
import numpy as np
from score import Mix
cut=Path('Logs/Cut')
out=Path('output/Mirim')
out.mkdir(exist_ok=True,parents=True)
sys.path.insert(0,str(cut/'deps'))
import imageio_ffmpeg
ff=imageio_ffmpeg.get_ffmpeg_exe()
rows=[line.split('\t') for line in (cut/'take.tsv').read_text().splitlines() if line.count('\t')==6]
def first(test):
    return next((i for i,r in enumerate(rows) if test(r)),len(rows))
def beat(name):return first(lambda r:r[1]==name)
def corner(n):return first(lambda r:int(r[3])==n)
def start(name):return beat(name)/24
def press(name):return first(lambda r:r[1]==name and r[-1]=='E')/24
def findextra():return first(lambda r:r[1]=='Wake' and float(r[2])>7.6)
W,H=1280,720
black=Image.new('RGB',(W,H),(3,5,6))
paper=(242,234,214)
amber=(232,184,113)
red=(189,57,43)
@functools.lru_cache(None)
def font(n,face):
    return ImageFont.truetype('C:/Windows/Fonts/'+['batang.ttc','malgun.ttf','malgunbd.ttf','consola.ttf'][face],n)
def text(d,x,y,msg,n,c=paper,face=0,anchor='mm',shade=0):
    d.text((x,y),msg,c,font=font(n,face),anchor=anchor,stroke_width=shade,stroke_fill=(6,6,6) if shade else None)
def spaced(d,x,y,msg,n,space,c=paper,face=0):
    step=n+space
    for i,ch in enumerate(msg):
        text(d,x+(i-(len(msg)-1)/2)*step,y,ch,n,c,face)
def clamp(x):return max(0,min(1,x))
def fade(im,a):
    return Image.blend(black,im,clamp(a)) if a<1 else im
def title(t):
    im=black.copy()
    d=ImageDraw.Draw(im)
    space=11+t*1.6
    spaced(d,617,307,'미림아파트',82,space)
    d.line((456,424,527,424),fill=(115,92,69))
    d.line((708,424,779,424),fill=(115,92,69))
    spaced(d,617,425,'야간일지',33,10,amber)
    if t>.43:
        x=int(617+2*(82+space)+60)
        d.rectangle((x,267,x+41,349),outline=red,width=3)
        for j,ch in enumerate('夜勤'):text(d,x+21,289+37*j,ch,31,red)
    return fade(im,min(t*4,(4-t)*1.6))
lut=[min(255,int((v/255)**.87*251+2)) for v in range(256)]
def source(i):
    with Image.open(cut/'reel'/('%05d.jpg'%i)) as src:
        return src.convert('RGB').point(lut*3)
def caption(im,msg,y=604):
    d=ImageDraw.Draw(im,'RGBA')
    size=28
    w=d.textlength(msg,font=font(size,1))/2
    d.rectangle((640-w-20,y-25,640+w+20,y+27),fill=(0,0,0,182))
    text(d,640,y-1,msg,size,(255,250,235),1,shade=1)
def gameplay(i):
    end=beat('Wake')+175
    if i>=end:return title((i-end)/24)
    im=source(i)
    _,b,e,c,pos,work,k=rows[i]
    e=float(e);c=int(c)
    if b=='Blackout':return black
    if b=='Wake':
        im=fade(im,min(e*.65,(end-i)/14))
        if 1.55<e<4.5:caption(im,'주민처럼 보인다고 모두 주민인 것은 아니다.')
        elif 4.5<=e<6.95:caption(im,'사람에게 부적을 쓰면 그 대가를 치러야 한다.')
        return im
    if b in ('Rush','Stare'):return im
    d=ImageDraw.Draw(im,'RGBA')
    goal={'Visit':'주민의 이야기를 들으세요','Pickup':'책상에서 손전등을 챙기세요',
        'Walk':'지하주차장으로 가세요' if c<2 else '계단을 내려가세요',
        'Search':'손전등으로 주민을 찾으세요','Repair':'기계실 옆 배전함을 점검하세요',
        'Check':'뒤에서 난 소리를 확인하세요','ResetBreaker':'배전함 전원을 올리세요',
        'Reveal':'뒤돌아 주민을 확인하세요'}[b]
    d.rectangle((0,30,376,107),fill=(4,7,8,167))
    d.rectangle((32,43,34,93),fill=amber)
    text(d,50,52,'지하주차장 정전',16,amber,2,'lm')
    text(d,49,80,goal,22,paper,2,'lm')
    if b!='Visit':d.ellipse((638,358,642,362),fill=paper,outline=(5,5,5))
    if b=='Visit':
        if 3<e<5:caption(im,'경비 아저씨, 잠시만요.')
        elif 5<=e<8:caption(im,'지하주차장에 불이 하나도 안 들어와요.')
        elif 8<=e<11:caption(im,'기계실 옆 배전함 좀 봐 주세요.')
    if b=='Search' and e<4:caption(im,'저기요… 불이 나가서 출구를 못 찾겠어요.')
    if b=='Repair' and e<2.6:caption(im,'불 좀 켜 주세요. 여기서 기다릴게요.')
    if b=='ResetBreaker' and e<1.92:caption(im,'저 여기 있어요.')
    if (b=='Pickup' and e>2.1) or (b=='Repair' and e>4) or (b=='ResetBreaker' and e>3.28):
        d.rectangle((531,566,749,625),fill=(5,6,6,206))
        d.rectangle((551,579,582,610),outline=amber,width=2)
        text(d,567,594,'E',22,amber,3)
        text(d,659,593,'손전등 집기' if b=='Pickup' else '길게 누르기',21,paper,2)
        if float(work)>0:d.rectangle((531,622,531+218*float(work),625),fill=amber)
    return fade(im,i/16)
def game_sound(duration):
    m=Mix(duration)
    stair=corner(2)/24
    wake=start('Wake')
    m.rain(0,stair+.5,.017)
    m.rain(start('Walk'),stair-start('Walk'),.018)
    m.rain(wake,9,.011)
    m.drone(.1,12,.026)
    m.drone(stair-2,start('Reveal')-stair+2,.049)
    for j in range(6):m.step(.3+j*.48,j%2*2-1,True,.36+.1*j)
    for j in range(4):m.step(11.16+j*.42,1,True,.68-.12*j)
    m.click(start('Walk'),1.35)
    last=-1
    step=0
    for i,r in enumerate(rows):
        if r[-1]=='W' and i/24-last>.433:
            last=i/24
            m.step(last,step%2*2-1,last<stair,1 if last<stair else .88)
            step+=1
    for j in range(3):m.knock(start('Search')+.32+j*.29,.5,-.56)
    m.hiss(start('Search'),8,150,505,.008,0,1,1)
    p=press('Repair')
    m.hiss(p,.65,800,2650,.022,0,.11,2,.5)
    for j in range(5):m.click(p+.68+j*.27,.84)
    for j in [0,.26,.45]:m.knock(start('Check')+.08+j,1,-.76)
    m.tone(start('Check')+.14,3.2,781,.024,14,.6,.1,5,1)
    m.swell(press('ResetBreaker'),1.59,.054)
    s=start('Reveal')
    m.click(s,1.6);m.thud(s,.6)
    for j in range(3):m.click(s+.12+j*.095,.32)
    m.tone(s,start('Rush')-s,119.8,.037,0,-.2,.09,.5)
    m.swell(start('Stare'),start('Blackout')-start('Stare'),.135)
    for j in range(4):m.step(start('Rush')+j*.185,j%2*2-1,False,1.3+j*.28)
    m.thud(start('Blackout'),1.1)
    m.tone(start('Blackout'),3,2071,.022,-109,0,.04,5)
    m.drone(wake,10,.042)
    m.thud(duration-3.55,.72)
    return m

def encode(name,count,picture,sound):
    audio=out/(name+'.wav')
    sound(count/24).save(audio)
    dest=out/(name+'.mp4')
    cmd=[ff,'-y','-v','error','-f','rawvideo','-pix_fmt','rgb24','-s','1280x720','-r','24','-i','-','-i',str(audio),
         '-vf','scale=out_color_matrix=bt709,format=yuv420p','-c:v','libx264','-threads','5','-crf','16','-preset','veryfast',
         '-color_primaries','bt709','-color_trc','bt709','-colorspace','bt709','-c:a','aac','-b:a','224k','-movflags','+faststart',str(dest)]
    proc=subprocess.Popen(cmd,stdin=subprocess.PIPE)
    try:
        for i in range(count):
            proc.stdin.write(picture(i).tobytes())
            if i%240==0:print(i,count,flush=True)
    finally:
        proc.stdin.close()
        assert proc.wait()==0
    print(dest,count/24,flush=True)

if __name__=='__main__' and 'play' in sys.argv:
    assert beat('Wake')+175<=len(rows)
    encode('Gameplay',beat('Wake')+175+96,gameplay,game_sound)

def scope(im):
    d=ImageDraw.Draw(im)
    d.rectangle((0,0,1279,83),fill=(2,3,4))
    d.rectangle((0,636,1279,719),fill=(2,3,4))
    return im

def trailer(i):
    t=i/24
    yard=findextra()
    if t<4.5:
        im=source(yard+i)
        return scope(fade(im,min(t*1.12,(4.5-t)*3)))
    if t<8.5:
        im=source(i-108+6)
        if t>5.45:caption(im,'지하주차장에 불이 하나도 안 들어와요.',566)
        return scope(fade(im,min((t-4.5)*5,(8.5-t)*3)))
    if t<13.5:
        u=t-8.5
        im=fade(source(yard+120+i-204),.78-.59*clamp(u/1.35))
        d=ImageDraw.Draw(im)
        if u>.55:
            text(d,640,279,'전 임   경 비 원 의   일 지',18,amber,1)
            text(d,640,349,'주민처럼 보인다고',38)
        if u>1.85:
            text(d,640,413,'모두 주민인 것은 아니다.',38)
        return scope(fade(im,min(u*3,(5-u)*2)))
    if t<16.5:
        return scope(fade(source(493+i-324),(t-13.5)*3))
    if t<18.5:return scope(source(659+i-396))
    if t<20.5:return scope(source(907+i-444))
    if t<23.5:
        im=source(970+i-492)
        if t>=21.25:caption(im,'불 좀 켜 주세요. 여기서 기다릴게요.',566)
        return scope(im)
    if t<25.5:return scope(source(beat('Check')-48+i-564))
    if t<28.5:
        im=black.copy()
        if t>26.22:
            spaced(ImageDraw.Draw(im),640,358,'저 여기 있어요.',38,5)
        return fade(im,min((t-26.22)*7,(28.5-t)*4))
    if t<29.5:return scope(source(beat('Reveal')-12+i-684))
    if t<31.5:return scope(source(beat('Rush')-43+i-708))
    if t<32:return black
    if t<36:return title(t-32)
    return black

def trailer_sound(duration):
    m=Mix(duration)
    m.rain(0,8.5,.022)
    m.drone(0,13.46,.06)
    m.tone(.36,4,659,.046,-14,.66,.005,6,.8)
    m.tone(.6,4,493,.04,15,-.52,.009,6,.86)
    m.swell(3.04,1.36,.039)
    for s in [4.5,4.73,5]:m.knock(s,.83,.3)
    for j in range(6):m.step(4.82+j*.45,j%2*2-1,True,.52+j*.091)
    m.thud(8.5,.85)
    m.hiss(8.51,4.7,310,1250,.022,.1,.2,2)
    m.tone(10.35,2.95,587.2,.045,17,-.58,.003,4,.92)
    m.swell(11.42,1.87,.054)
    m.rain(13.45,3.38,.025)
    m.drone(13.46,12,.085)
    for j in range(15):m.step(13.6+j*.455,(-1)**j,j<7,1.1)
    for s in [13.55,16.5,18.5,20.5,21.65,22.48,23.15]:
        m.tone(s,.72,58,.173,63,0,.011,7,.45)
        m.tone(s+.16,.55,84,.086,42,0,.015,8,.48)
    m.hiss(23.5,.6,850,2000,.032,0,.07,2)
    for j in range(5):m.click(24.16+j*.27,1.15)
    m.swell(22.6,2.88,.084)
    for s in [25.59,25.9,26.13]:m.knock(s,1,-.68)
    m.hiss(26.3,1.5,610,2600,.009,.68,.4,2,.6)
    m.click(28.5,1)
    m.thud(29,.95)
    m.tone(29,2.45,120,.05,15,-.32,.03,.9)
    m.swell(29.38,2.12,.113)
    m.thud(32.43,1.08)
    m.tone(32.44,4,293.7,.043,16,.48,.008,3,.8)
    m.tone(32.46,4,294.6,.04,-17,-.48,.008,3,.8)
    m.knock(35.82,.76,.46)
    return m

if __name__=='__main__' and 'trailer' in sys.argv:
    assert len(rows)>=findextra()+240
    encode('Trailer',24*37,trailer,trailer_sound)
if __name__=='__main__' and 'join' in sys.argv:
    playlist=cut/'join.txt'
    playlist.write_text("file '../../output/Mirim/Trailer.mp4'\nfile '../../output/Mirim/Gameplay.mp4'\n")
    subprocess.run([ff,'-y','-v','error','-f','concat','-safe','0','-i',str(playlist),
        '-i',str(out/'Trailer.wav'),'-i',str(out/'Gameplay.wav'),
        '-filter_complex','[1:a][2:a]concat=n=2:v=0:a=1[a]','-map','0:v','-map','[a]','-c:v','copy',
        '-c:a','aac','-b:a','224k','-movflags','+faststart',str(out/'Mirim_Night_Log.mp4')],check=True)
