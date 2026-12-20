"""Mirim, Night Patrol 01. python -B ArtSource/Audio01/night_patrol.py"""
from pathlib import Path
import numpy as np
from scipy import signal
from scipy.fft import rfft, irfft
import build

S = 12000  # all voices below 5 kHz; wrap when interpolating to 48 kHz
N = 96*S
TAU = 2*np.pi


def compose():
    rng = np.random.default_rng(101210)
    mix = np.zeros((N,2))

    def put(at, x, pan):
        angle = np.pi/4*(1+pan)
        idx = (round(at*S)+np.arange(x.size)) % N
        mix[idx] += x[:,None]*[np.cos(angle),np.sin(angle)]

    def bow(start, length, hz, volume, pan):
        t = np.arange(round(length*S))/S
        swell = np.sin(np.pi*t/length)**1.65
        phase = TAU*hz*t + rng.uniform(0,TAU)
        phase += hz*(.0022*np.sin(TAU*t*.19)+.004*np.sin(TAU*t*.073))
        y = np.zeros_like(t)
        for k,g in enumerate([1,.49,.28,.097,.066,.039,.022,.012],1):
            breath = 1+.19*np.sin(TAU*t*rng.uniform(.06,.28)+rng.uniform(0,TAU))
            y += g*breath*np.sin(k*phase+.11*k*np.sin(1.6*t+k))
        put(start,volume*y*swell*(.82+.13*np.sin(.8*t+pan*5)),pan)

    # Overlap two bowed D pedal voices across the loop boundary.
    for i,start in enumerate([-14,10,34,58]):
        bow(start,48,73.416+[0,.15,-.09,.05][i],.32,(-1)**i*.08)
    for chord in [
        (-8,31,110,.18,-.33),(3,26,146.42,.135,.44),
        (14,22,116.54,.167,.28),(19,28,55,.28,-.08),
        (27,22,155.56,.137,-.51),(32,20,220.35,.074,.51),
        (41,24,98,.18,.31),(48,33,49,.235,0),
        (52,29,146.83,.164,-.32),(54,25,103.83,.157,.37),
        (60,20,207.16,.077,-.45),(67,21,110.24,.175,.26),
        (72,26,55,.20,-.09),(78,19,155.21,.099,-.41)]:
        bow(*chord)

    # Muted strings. Let the little descending semitone return unfinished.
    def felt(at,hz,level,pan):
        t = np.arange(14*S)/S
        y = np.zeros_like(t)
        for k,g in enumerate([1,.52,.24,.10,.046,.028,.012],1):
            f = k*hz*np.sqrt(1+.00019*k*k)
            phase = TAU*f*t+rng.uniform(0,TAU)
            env = np.exp(-t*(.46+.33*k))*(1+.64*k*np.exp(-t/.092))
            y += g*env*(np.sin(phase)+.55*np.sin(phase+TAU*f*.00093*t))
        y *= -np.expm1(-t/.006)*np.clip(14-t,0,1)
        put(at,y*level*.66,pan)

    for note in [(4.3,311.13,.156,-.32),(7.1,293.66,.195,-.21),
                 (12.7,220,.104,.31),(28.4,146.83,.201,.07),
                 (32.6,233.08,.142,.24),(35.8,220,.115,.19),
                 (50.2,311.13,.113,-.30),(53.1,293.66,.137,-.2),
                 (61.3,207.65,.193,.29),(62.8,220,.093,-.32),
                 (72.3,146.83,.141,-.21),(84.5,311.13,.091,.31),
                 (93.4,110,.163,-.1)]:
        felt(*note)

    # Synthesized room response. Circular convolution preserves late tails.
    t = np.arange(S*6)/S
    mono = mix.mean(axis=1)
    for ch in range(2):
        ir = signal.sosfilt(signal.butter(2,[104,2300],fs=S,btype='bandpass',
                            output='sos'),rng.normal(size=len(t)))
        ir *= np.exp(-t/1.03)*np.clip((t-.035)/.07,0,1)*np.clip(6-t,0,1)
        ir *= .78/np.linalg.norm(ir)
        mix[:,ch] += irfft(rfft(mono)*rfft(ir,N),N)
    return signal.resample_poly(mix,4,1,axis=0,padtype='wrap')


if __name__ == '__main__':
    x = compose()
    build.PEAK['night_patrol'] = round(-34+20*np.log10(abs(x).max()/x.std()),2)
    build.master('night_patrol',x,stereo=True,loop=True)
