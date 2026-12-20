"""Rebalance the pooled V6 profiles without a moving bass resonance."""
import numpy as np
from scipy.ndimage import gaussian_filter1d
from scipy.signal import butter, sosfilt
from walk_v6 import ROOT, S, profiles, stats, bands, time, export, build


def step(i):
    rng = np.random.default_rng(76200+i)
    mix = [.34,1.16,.55,1.68,.92,1.34,.41,1.52][i]
    n = int(mix)
    levels = profiles[n]+(mix-n)*(profiles[n+1]-profiles[n])
    bg = np.median(levels[:,:4],axis=1)
    clean = np.maximum(10**(levels/10)-10**(bg[:,None]/10),1e-8)
    ms = np.array(stats['ms'])
    # Pool the lower bands before shaping time. Keep their spectral balance
    # fixed through the weight transfer, then damp the floor response.
    power = clean[:11].sum(axis=0)
    ratio = clean[:11, (ms>=-15)&(ms<=25)].sum(axis=1)
    clean[:11] = power*ratio[:,None]/ratio.sum()
    levels = gaussian_filter1d(10*np.log10(clean),1.12,axis=0)
    t = (time-.063)*1000
    clock = np.interp(t,[-80,-21,0,23,79,180,490],
                      [-85,-17,0,18,rng.uniform(63,88),180,490])*rng.uniform(.93,1.08)
    grain = np.interp(time,np.arange(90)*.006,rng.normal(0,2.6,90))
    y = np.zeros_like(time)
    for j,(lo,hi) in enumerate(zip(bands,bands[1:])):
        # Broader overlapping carriers prevent isolated ringing.
        sos = butter(2,[lo*.78,hi*1.22],fs=S,btype='bandpass',output='sos')
        z = sosfilt(sos,rng.standard_normal(len(y)+4800))[4800:]
        db = np.interp(clock,ms,levels[j])
        low = np.clip((640-lo)/360,0,1)
        db -= low*(.65 + np.clip((clock-14)/79,0,1)*12)
        db -= (6.2+1.7*(1-low))*np.exp(-.5*(clock/10)**2)
        db -= np.clip((clock-94)/155,0,1)*10
        db += np.clip(lo/1450,0,1)*(grain+[4,0,6,1,0,5,2,3][i]*np.exp(-.5*((t+19)/16)**2))
        db += rng.normal(0,.65)
        y += z/z.std()*10**(db/20)
    y *= np.clip(time/.032,0,1)*np.clip((.5-time)/.16,0,1)
    rms = np.sqrt(gaussian_filter1d(y*y,.003*S))
    y /= (1+(rms/(2.9*y.std()))**2)**.36
    y = np.tanh(y/(11*y.std()))
    return y/y.std()


def render():
    build.OUT = ROOT/'StepsV7'
    build.OUT.mkdir(exist_ok=True)
    out = np.zeros((round(5.55*S),2))
    for i,(start,gain) in enumerate(zip([.13,.83,1.456,2.13,2.754,3.405,4.023,4.746],
                                       [.88,.76,1.,.84,.93,.71,.99,.72])):
        y = step(i)
        export(f'sneaker_{i+1:02}',y)
        for ear in [0,1]:
            far = i%2!=ear
            a = round(start*S)+4*far
            out[a:a+len(y),ear] += y*gain*(.90 if far else 1)
    export('walk_preview',out/out.std())


if __name__ == '__main__':
    render()
