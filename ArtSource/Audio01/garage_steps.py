"""Install V7 steps plus a stereo concrete-garage return, no dry sound in the return."""
from pathlib import Path
from shutil import copyfile
import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, fftconvolve, sosfilt
import build

S = build.SR
root = Path(__file__).resolve().parent
dest = root.parents[1]/'Assets/World/Audio01/Resources/PatrolSteps'


def response():
    rng = np.random.default_rng(101803)
    t = np.arange(round(1.45*S))/S
    ir = np.zeros((len(t),2))
    for ch in range(2):
        # Ceiling, side walls, pillars, then a softer reflection across the aisle.
        for path, amp, delay in [(4.1,.26,.1),(8.6,-.19,-.4),(13,.17,.6),
                                 (20.2,.13,-.45),(31.6,-.11,.51),(46.5,.085,.26)]:
            ir[round((path/343 + ch*delay*.001)*S),ch] += amp
        for low, high, rt, amount in [(95,500,1.85,.4),(480,2000,1.43,.33),(1900,5400,.91,.14)]:
            noise = sosfilt(butter(2,[low,high],fs=S,btype='bandpass',output='sos'),
                            rng.standard_normal(len(t)))
            noise *= np.clip((t-.026)/.034,0,1)*10**(-3*t/rt)
            ir[:,ch] += noise*amount/np.linalg.norm(noise)
    return ir


if __name__ == '__main__':
    dest.mkdir(exist_ok=True)
    ir = response()
    for i in range(1,9):
        src = root/'StepsV7'/f'sneaker_{i:02}.wav'
        copyfile(src,dest/f'Step{i}.wav')
        rate,pcm = wavfile.read(src)
        assert rate == S and pcm.ndim == 1
        dry = pcm.astype(float)/2**31
        tail = fftconvolve(dry[:,None],ir,axes=0)[:round(S*1.53)]
        tail *= .64*np.linalg.norm(dry)/np.linalg.norm(tail[:,0])
        tail[-2400:] *= np.linspace(1,0,2400)[:,None]
        build.OUT = dest
        name = f'Garage{i}'
        build.PEAK[name] = 20*np.log10(np.max(abs(tail)))
        assert build.PEAK[name] < -1
        build.master(name,tail,stereo=True)
        if i == 1:
            sample = tail.copy()
            sample[:len(dry)] += dry[:,None]
            build.OUT = root
            build.PEAK['GarageStep'] = 20*np.log10(abs(sample).max())
            build.master('GarageStep',sample,stereo=True)
