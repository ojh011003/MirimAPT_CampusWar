"""Single footfalls on a hard corridor floor. Leave room response to the scene."""
import numpy as np
from scipy.signal import butter, sosfilt

SR = 48000


def footfall(boot, seed):
    rng = np.random.default_rng(seed)
    t = np.arange(int(SR * 0.46)) / SR
    out = np.zeros_like(t)

    def burst(at, attack, decay, band, level):
        # Noise from rubber deforming against the rough floor.
        u = np.maximum(0, t - at)
        env = -np.expm1(-u / attack) * np.exp(-u / decay)
        filt = butter(2, band, btype="bandpass", fs=SR, output="sos")
        noise = sosfilt(filt, rng.standard_normal(t.size))
        out[:] += level * env * noise / noise.std()

    def contact(at, force, scale):
        u = np.maximum(0, t - at)
        # Brief pitch fall from a loaded sole, with inharmonic floor resonances.
        for hz, decay, gain in [(88, .041, .85), (143, .026, .56),
                                (221, .023, .39), (387, .016, .19)]:
            phase = 2 * np.pi * hz * scale * (u - .003 * np.expm1(-u / .011))
            out[:] += force * gain * np.sin(phase) * np.exp(-u / decay)
        burst(at, .001, .026, (93, 460), .45 * force)
        burst(at, .0005, .012, (480, 2100), (.34 if boot else .23) * force)
        burst(at, .0003, .006, (2300, 6700), .12 * force)

    heel = .023
    ball = heel + (.083 if boot else .061)
    burst(.001, .012, .026, (960, 4850), .042 if boot else .073)
    contact(heel, 1, .93 if boot else 1.24)
    contact(ball, .56 if boot else .72, 1.12 if boot else 1.42)
    burst(ball - .021, .013, .047, (340, 1300), .19)
    burst(ball, .011, .032, (1450, 5100), .055 if boot else .115)
    # Irregular sole edges touching down during the weight transfer.
    for at in rng.triangular(heel, ball, ball + .074, 24):
        burst(at, .0004, rng.uniform(.001, .005), (820, 3800), rng.uniform(.02, .08))
    return out * np.clip((t[-1] - t) / .025, 0, 1)


def render():
    yield "guard_step", footfall(True, 10101)
    yield "resident_step", footfall(False, 10102)

