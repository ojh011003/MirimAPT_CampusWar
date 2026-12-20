"""Six accelerating footfalls on bare concrete during the 740 ms rush."""
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve

SR = 48000


def render():
    rng = np.random.default_rng(194306)
    out = np.zeros(round(.740 * SR))
    t = np.arange(round(.170 * SR)) / SR

    def texture(lo, hi):
        filt = butter(2, [lo, hi], fs=SR, btype='bandpass', output='sos')
        y = sosfilt(filt, rng.standard_normal(t.size + 2048))[2048:]
        return y / y.std()

    def contact(start, rise, decay):
        u = np.maximum(0, t - start)
        env = -np.expm1(-u / rise) * np.exp(-u / decay)
        return env / env.max()

    # Short diffuse concrete reflections. Their direct-to-reflected ratio
    # changes with approach, without a new spatial delay on the attack.
    ir = texture(245, 3400) * contact(.012, .006, .034)
    ir /= np.linalg.norm(ir)
    for delay, gain in [(.008, .36), (.019, -.24), (.032, .18)]:
        ir[round(delay * SR)] += gain

    for i, (at, gain) in enumerate(zip(
            (.009, .162, .298, .417, .523, .617),
            (.33, .39, .52, .61, .81, 1.0))):
        near = i / 5
        side = i % 2
        pitch = (.94 if side else 1.06) * rng.uniform(.97, 1.03)
        roll = rng.uniform(.022, .033) - near * .007
        # Tight forefoot slap, full weight, then the toes rake away.
        y = .55 * texture(260, 825 * pitch) * contact(.004, .0015, .014)
        y += .40 * texture(940, 2500 * pitch) * contact(.004, .0007, .008)
        y += .74 * texture(67, 190 * pitch) * contact(.006, .004, .023)
        y += .25 * texture(190, 620) * contact(roll, .003, .016)
        y += .13 * texture(880, 4050) * contact(roll + .009, .009, .018)
        for n in range(3):
            offset = rng.uniform(0, .008) + n * .0024
            y += .18 * texture(1750, 6100) * contact(offset, .0004, .0025)
        # Bound individual clicks while retaining the rapid intensity ramp.
        y = np.tanh(.79 * y)
        y = sosfilt(butter(2, 3100 + 4400 * near, fs=SR, output='sos'), y)
        y += (.41 - .26 * near) * fftconvolve(y, ir)[:len(t)]
        y *= np.clip((t[-1] - t) / .022, 0, 1)
        start = round(at * SR)
        count = min(len(t), len(out) - start)
        out[start:start+count] += gain * y[:count] / np.linalg.norm(y)

    # Leave the separate blackout impact free of a hard cut.
    out[-2400:] *= np.cos(np.linspace(0, np.pi/2, 2400))**2
    yield "Charge", out / np.max(np.abs(out))
