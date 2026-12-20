"""Quiet rain on paving. Run python -B ArtSource/Audio01/rain_v3.py."""
from pathlib import Path
import numpy as np
from scipy.signal import butter, sosfilt
import build

S = build.SR
SECONDS = 60
N = SECONDS*S


def rain():
    rng = np.random.default_rng(101073)
    out = np.zeros((N,2))
    # Uneven showers with long lulls. The first and last knots meet.
    knots = np.array([0,4,9,15,21,26,32,36,41,49,55,60])
    density = np.array([.48,.65,.32,.25,.72,.51,.28,.44,.84,.33,.23,.48])
    def band(x, lo, hi):
        sos = butter(3,[lo,hi],fs=S,btype='bandpass',output='sos')
        y = sosfilt(sos,np.r_[x[-12000:],x])[12000:]
        return y/y.std()

    # A very distant courtyard underneath the small, irregular contacts.
    far = band(rng.normal(size=N),135,670)
    for ch in (0,1):
        out[:,ch] = .20*far + .17*band(rng.normal(size=N),310,1680)
        out[:,ch] += .058*band(rng.normal(size=N),1500,4400)
    out *= (.45 + np.interp(np.arange(N)/S,knots,density))[:,None]

    def patter(rate, duration, lo, hi, gain):
        n = int(S*duration)
        d = np.arange(n)/S
        layer = np.zeros_like(out)
        for at in rng.uniform(0,SECONDS,int(rate*SECONDS)):
            if rng.random() > np.interp(at,knots,density):
                continue
            tau = rng.uniform(.003,.008)
            env = -np.expm1(-d/rng.uniform(.001,.003))*np.exp(-d/tau)
            env *= np.clip((duration-d)/.012,0,1)
            drop = env*rng.normal(size=n)*rng.uniform(.35,1)
            pan = rng.uniform(.22,1.35)
            layer[(int(at*S)+np.arange(n))%N] += drop[:,None]*[np.cos(pan),np.sin(pan)]
        for ch in (0,1):
            out[:,ch] += gain*band(layer[:,ch],lo,hi)

    patter(38,.06,840,3700,.058)
    patter(8,.05,1250,4650,.024)
    # Round coincident splashes without raising the sound between them.
    return 2.4*np.tanh(out/2.4)


if __name__ == '__main__':
    build.OUT = Path(__file__).parent/'RainV3'
    build.OUT.mkdir(exist_ok=True)
    x = rain()
    build.PEAK['courtyard_rain'] = round(-43.5+20*np.log10(abs(x).max()/x.std()),2)
    build.master('courtyard_rain', x)
