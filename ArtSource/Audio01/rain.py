"""Courtyard rainfall. Circular filtering and wrapped droplets keep the loop continuous."""
import numpy as np
from scipy import signal

SR = 48000
N = SR * 24


def render():
    rng = np.random.default_rng(10107)
    t = np.arange(N) / SR

    def bed(lo, hi):
        sos = signal.butter(2, [lo, hi], 'bandpass', fs=SR, output='sos')
        noise = rng.standard_normal(N)
        y = signal.sosfilt(sos, np.r_[noise[-12000:], noise])[12000:]
        return y / y.std()

    gust = 1 + .067*np.sin(2*np.pi*t/12) + .043*np.sin(2*np.pi*t*5/24)
    shared = .64*bed(85, 660) + .23*bed(700, 2900)
    field = np.column_stack([shared + .58*bed(410, 2800) + .34*bed(2600, 9400)
                             for _ in range(2)])
    field *= gust[:, None]
    # Soft, scattered spatters on paving and a few resonant drops at the drain.
    d = np.arange(2400) / SR
    for _ in range(5300):
        start = rng.integers(N)
        pan = rng.uniform(.05, 1.52)
        f = rng.uniform(650, 3800)
        env = (1-np.exp(-d/.00024))*np.exp(-d/rng.uniform(.0014, .006))
        burst = np.diff(rng.standard_normal(len(d)+1))*.32
        if rng.random() < .12:
            burst += .9*np.sin(2*np.pi*f*(d+6*d*d))
        y = env * burst * rng.uniform(.5, 5)
        field[(start+np.arange(len(d))) % N] += y[:, None]*[np.cos(pan), np.sin(pan)]
    yield 'courtyard_rain', field
