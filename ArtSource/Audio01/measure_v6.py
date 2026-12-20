# Analysis only. Stream the CC0 preview into memory; retain only group statistics.
import requests,subprocess,numpy as np
from scipy import signal
url='https://cdn.freesound.org/previews/272/272259_4181170-hq.mp3'
r=requests.get(url,timeout=45)
r.raise_for_status()
x=np.frombuffer(subprocess.check_output(['ffmpeg','-loglevel','error','-i','pipe:0','-ar','48000','-ac','1','-f','f32le','pipe:1'],input=r.content),'<f4').astype(float)
s=48000
e=np.sqrt(np.mean(x[:len(x)//480*480].reshape(-1,480)**2,axis=1))
p=signal.find_peaks(e,distance=32,prominence=e.max()*.05)[0]
from pathlib import Path
import json
out=Path(__file__).parent
edges=np.r_[25, 40*2**(np.arange(25)/3)]
times=np.r_[np.arange(-120,-30,15), np.arange(-30,65,5),np.arange(70,170,10),np.arange(170,411,30)]
p=p[(e[p]<.075)&(p<len(e)-45)]
# Align heel loading by strongest 5ms broadband energy
centers=[]
for j in p:
    a=j*480-960
    centers.append(a+120+120*np.argmax([np.sum(x[k:k+240]**2) for k in range(a,a+2160,120)]))
indices=np.array(centers)[:,None]+times*48
db=[]
for lo,hi in zip(edges,edges[1:]):
    y=signal.sosfiltfilt(signal.butter(2,[lo,hi],fs=s,btype='bandpass',output='sos'),x)
    integral=np.r_[0,np.cumsum(y*y)]
    half=int(24000*np.clip(1.8/lo,.006,.04))
    db.append(10*np.log10(1.e-13+(integral[indices+half]-integral[indices-half])/(2*half)))
db=np.stack(db,axis=1)
db-=10*np.log10(np.sum(10**(db/10),axis=(1,2)))[:,None,None]
# Average groups with different treble proportions. No individual profiles exported.
order=np.argsort(np.mean(db[:,13:,:23],axis=(1,2)))
profiles=[np.round(np.median(db[group],axis=0),1).tolist() for group in np.array_split(order,3)]
print(len(p),np.median(np.diff(p)),np.round(edges),np.round(np.median(db,axis=0).max(axis=1)))
print(np.round(np.median(db,axis=0).max(axis=0)))
(out/'shoe_stats.json').write_text(json.dumps(dict(edges=list(edges),ms=times.tolist(),profiles=profiles,counts=[len(g) for g in np.array_split(order,3)]),indent=1))
