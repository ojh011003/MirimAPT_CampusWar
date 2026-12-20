"""Steady stereo rain, 48 s. Run python -B ArtSource/Audio01/rain_v2.py."""
from pathlib import Path
import numpy as np
from scipy.signal import butter, sosfilt
import build

S = build.SR
N = 48*S


def rain():
    rng = np.random.default_rng(101071)
    def band(x, lo, hi):
        sos = butter(2, [lo, hi], fs=S, btype='bandpass', output='sos')
        # Warm the filter with the preceding quarter-second of the same loop.
        y = sosfilt(sos, np.r_[x[-S//4:], x])[S//4:]
        return y/y.std()

    def bed(lo, hi):
        return band(rng.standard_normal(N), lo, hi)

    shared = .64*bed(85, 660) + .23*bed(700, 2900)
    field = np.column_stack([shared + .58*bed(410, 2800) + .27*bed(2600, 7900)
                             for _ in range(2)])
    # Diffuse pavement texture. Only noise bursts, no pitched or swept drops.
    d = np.arange(1800)/S
    spray = np.zeros_like(field)
    for _ in range(16000):
        start = rng.integers(N)
        pan = rng.uniform(.12, 1.45)
        env = -np.expm1(-d/.00048)*np.exp(-d/rng.uniform(.0018,.005))
        burst = env*rng.standard_normal(len(d))*rng.uniform(.2,1)
        spray[(start+np.arange(len(d)))%N] += burst[:,None]*[np.cos(pan), np.sin(pan)]
    for ch in range(2):
        field[:,ch] += .24*band(spray[:,ch], 950, 6800)
    # Small circular variations in rainfall density, without a fade at the join.
    u = np.arange(N)*(2*np.pi/N)
    field *= (1+.042*np.sin(3*u)+.024*np.sin(7*u+.6)+.013*np.sin(13*u))[:,None]
    return field


if __name__ == '__main__':
    build.OUT = Path(__file__).parent/'RainV2'
    build.OUT.mkdir(exist_ok=True)
    x = rain()
    build.PEAK['courtyard_rain'] = round(-33.18+20*np.log10(abs(x).max()/x.std()),2)
    build.master('courtyard_rain',x)
