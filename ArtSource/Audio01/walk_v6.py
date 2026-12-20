"""Resynthesize from pooled band energy only. No network or audio input."""
import json
from pathlib import Path
import numpy as np
from scipy.signal import butter, sosfilt
import build

S = build.SR
ROOT = Path(__file__).parent
stats = json.loads((ROOT/'shoe_stats.json').read_text())
bands = np.array(stats['edges'])
profiles = np.array(stats['profiles'])
time = np.arange(round(.51*S))/S


def step(i, softness=1.26):
    rng = np.random.default_rng(64401+i)
    brightness = [.22,1.12,.62,1.82,.84,1.25,.38,1.56][i]
    k = int(brightness)
    mix = brightness-k
    levels = (1-mix)*profiles[k]+mix*profiles[k+1]
    t = (time-.063)*1000
    rate = rng.uniform(.88,1.15)
    # Round the pressure onset; vary the short roll after contact separately.
    clock = np.interp(t,[-80,-16,0,18,59,180,490],
                      [-90,-16/softness,0,18/softness,rng.uniform(47,68),180,490])*rate
    y = np.zeros_like(time)
    # Remove stationary air noise estimated ahead of contact.
    floor = np.median(levels[:,:4],axis=1)
    clean = np.maximum(10**(levels/10)-10**(floor[:,None]/10),1e-8)
    # A shared varying grip gives high bands short correlated texture.
    grit = np.interp(time,np.arange(0,.53,.006),rng.normal(0,3.2,len(np.arange(0,.53,.006))))
    for j,(lo,hi) in enumerate(zip(bands,bands[1:])):
        sos = butter(2,[lo,hi],fs=S,btype='bandpass',output='sos')
        wave = sosfilt(sos,rng.standard_normal(len(y)+4800))[4800:]
        wave /= wave.std()
        db = np.interp(clock,stats['ms'],10*np.log10(clean[j]))
        db -= np.clip((clock-85)/155,0,1)*7
        db -= 6*np.exp(-.5*(clock/8)**2)
        db += grit*np.clip((lo-650)/1400,0,1)
        # Vary edge drag and toe release independently of heel brightness.
        edge = [4,0,7,2,0,6,1,3][i]
        toe = [1,-3,3,-4,2,-2,3,-4][i]
        db += np.clip(lo/800,0,1)*(edge*np.exp(-.5*((t+23)/15)**2)
                                   +toe*np.exp(-.5*((t-72)/31)**2))
        db += 2.0*np.clip((200-lo)/120,0,1)
        db += rng.normal(0,1.35)
        y += wave * 10**(db/20)
    y *= np.clip(time/.032,0,1)*np.clip((.5-time)/.16,0,1)
    return y/y.std()


def preview(softness=1.26):
    out = np.zeros((round(5.55*S),2))
    for i,(start,gain) in enumerate(zip([.13,.83,1.456,2.13,2.754,3.405,4.023,4.746],
                                       [.88,.76,1.,.84,.93,.71,.99,.72])):
        y = step(i,softness)*gain
        for ear in [0,1]:
            far = i%2!=ear
            a = round(start*S)+4*far
            out[a:a+len(y),ear] += y*(.90 if far else 1)
    return out/out.std()


def export(name,y):
    build.PEAK[name] = min(-3,round(-27+20*np.log10(abs(y).max()),2))
    build.master(name,y,stereo=y.ndim==2)


if __name__ == '__main__':
    build.OUT = ROOT/'StepsV6'
    build.OUT.mkdir(exist_ok=True)
    for i in range(8):
        export(f'sneaker_{i+1:02}',step(i))
    export('walk_preview',preview())
