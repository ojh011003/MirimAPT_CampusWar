"""Run python -B ArtSource/Audio01/walk_v2.py. Dry contacts and a corridor audition."""
from pathlib import Path
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve
import build

S = build.SR


def band(x, lo, hi):
    f = butter(2, [lo, hi], 'bandpass', fs=S, output='sos')
    return sosfilt(f, x)


def step(boot, index):
    rng = np.random.default_rng(2940 + index + 100*boot)
    t = np.arange(round(.46*S))/S
    y = np.zeros_like(t)
    heel = .067 + rng.uniform(-.012, .012)
    roll = heel + rng.uniform(.040, .063)
    scale = rng.uniform(.92, 1.08)

    def layer(at, rise, fall, lo, hi, level, sparse=False):
        u = np.maximum(0, t-at)
        env = (1-np.exp(-u/rise))*np.exp(-u/fall)
        src = rng.normal(size=len(t))
        if sparse:
            src *= rng.random(len(t)) < .044
        z = band(src, lo*scale, hi*scale)
        y[:] += level * env/env.max() * z/z.std()

    # Edge skids, then the weight spreads across the full sole.
    layer(.001, .048, .051, 850, 4300, .032 if boot else .043, True)
    layer(heel-.023, .028, .027, 450, 1900, .058)
    layer(heel, .001, .009, 440, 2150, .25 if boot else .10)
    layer(heel, .0007, .006, 2250, 6300, .053 if boot else .035, True)
    layer(heel, .002, .016, 145, 590, .38 if boot else .19)
    layer(heel+.002, .005, .024, 54, 146 if boot else 185, .58 if boot else .37)
    layer(heel+.012, .022, .036, 300, 1220, .075)
    layer(roll, .002, .014, 175, 810, .23 if boot else .15)
    layer(roll-.008, .014, .027, 1100, 3900, .051 if boot else .071, True)
    # Tread catches and releases at uneven intervals.
    for at in rng.uniform(heel, roll+.067, 17):
        layer(at, .0006, rng.uniform(.001, .005), 670, 3700, rng.uniform(.02, .095))
    layer(roll+.039, .032, .042, 580, 2900, .034 if boot else .055)
    y = np.tanh(y*.48)
    return y/np.max(abs(y))


def audition(steps):
    # Same corridor response for both shoes, only in this preview.
    rng = np.random.default_rng(171)
    t = np.arange(int(.55*S))/S
    ir = band(rng.normal(size=len(t)), 170, 4200)*np.exp(-t/.073)
    ir[:1000] = 0
    ir *= .14/np.linalg.norm(ir)
    ir[0] = 1
    for ms, gain in [(6,.18), (13,-.12), (31,.11), (48,.068)]:
        ir[int(ms*S/1000)] += gain
    y = np.zeros(6*S)
    for i, x in enumerate(steps):
        start = int(S*[.16, .71, 1.24, 1.82, 2.34, 3.31, 3.82, 4.30, 4.82, 5.32][i])
        y[start:start+len(x)] += x * (.71 if i >= 5 else 1)*rng.uniform(.86, 1)
    return fftconvolve(y, ir)[:len(y)]


if __name__ == '__main__':
    build.OUT = Path(__file__).parent / 'StepsV2'
    build.OUT.mkdir(exist_ok=True)
    build.PEAK['walk_preview'] = -5
    takes = []
    for boot, name in [(True,'guard_step'), (False,'resident_step')]:
        group = [step(boot, i) for i in range(5)]
        build.master(name, group[0])
        takes.extend(group)
    build.master('walk_preview', audition(takes))
