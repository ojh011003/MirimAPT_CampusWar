"""Dry steel entrance door, full uninterrupted travel at ApartmentDoor speed."""
import numpy as np
from scipy.signal import butter, sosfilt

SR = 48000
TRAVEL = .46


def _door(opening):
    rng = np.random.default_rng(10101 if opening else 10102)
    t = np.arange(round(SR * 1.26)) / SR
    out = np.zeros_like(t)

    def grain(lo, hi):
        sos = butter(2, (lo, hi), btype="bandpass", fs=SR, output="sos")
        n = sosfilt(sos, rng.normal(size=t.size))
        return n / np.std(n)

    # Inharmonic modes of the sheet, perimeter frame and spring latch.
    def knock(start, body, lock):
        u = np.maximum(t - start, 0)
        soft = -np.expm1(-u / .002)
        hard = -np.expm1(-u / .00028)
        for i, hz in enumerate((72, 106, 151, 217, 284, 392, 545, 803, 1229)):
            env = soft * np.exp(-u / (.097 - .007 * i))
            out[:] += body * env * np.sin(2*np.pi*hz*u) / (1 + .33*i)
        for i, hz in enumerate((634, 971, 1487, 2096, 3571, 4830)):
            phase = rng.uniform(-np.pi, np.pi)
            env = hard * np.exp(-u / (.029 - .003*i))
            out[:] += lock * env * np.sin(2*np.pi*hz*u + phase) / (2 + .35*i)
        out[:] += body * soft * grain(85, 650) * np.exp(-u/.034) * .64
        out[:] += lock * hard * grain(730, 7100) * np.exp(-u/.008) * .86

    # Hinge friction follows angular speed, with a short stick-slip squeak.
    p = np.clip(t / TRAVEL, 0, 1)
    speed = 4*p*(1-p)
    position = p if opening else 1-p
    freq = 413 + 71*position + 12*np.sin(34*t) + 4*grain(4, 42)
    phi = np.cumsum(freq) * (2*np.pi / SR)
    rub = .052 * grain(175, 995) + .013 * grain(1240, 3160)
    squeak = np.sin(phi) + .43*np.sin(2*phi) + .19*np.sin(3*phi)
    out += speed * (rub + .071*squeak*np.exp(-((position-.66)/.144)**2))

    if opening:
        knock(.005, .15, .40)     # lever takes up slack
        knock(.039, .09, .24)
        knock(.075, .32, .72)     # tongue clears strike
        knock(.092, .42, .16)     # seal releases
        knock(.185, .10, .25)     # lever springs back
        knock(.201, .05, .11)
        knock(TRAVEL, .15, .035)
    else:
        knock(.427, .07, .26)     # tongue rides over strike
        knock(TRAVEL, 1., .54)    # frame contact
        knock(.477, .23, .15)
        knock(.498, .12, .69)     # spring latch seats
        knock(.521, .035, .22)
    out[-2400:] *= np.linspace(1, 0, 2400)
    return out


def render():
    yield "door_open", _door(True)
    yield "door_close", _door(False)
