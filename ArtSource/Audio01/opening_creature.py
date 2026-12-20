"""Deterministic synthetic larynx for the garage prologue. No audio inputs."""
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve

SR = 48000


def _call(rush):
    rng = np.random.default_rng(19371 + int(rush))
    n = round(SR * (.68 if rush else 1.45))
    t = np.arange(n) / SR
    u = t / t[-1]

    def shape(levels):
        return np.interp(u, np.linspace(0, 1, len(levels)), levels)

    def drift(rate):
        return shape(rng.normal(size=round(rate*t[-1])+2))

    def band(x, lo, hi):
        z = sosfilt(butter(2, [lo, hi], fs=SR, btype='bandpass', output='sos'), x)
        return z / z.std()

    # Two independently vibrating folds, one rough and one thin. The second
    # rises against the dropping first voice during the visitor's breath.
    if rush:
        base = shape([63, 86, 128, 111, 146, 120, 87, 60])
        upper = shape([185, 206, 359, 389, 434, 315, 271])
        jaw = shape([.1, .32, .73, .81, .65, 1, .86, .29])
        gain = shape([0, .39, .48, .83, .65, 1, .91, .84, 0])
    else:
        base = shape([27, 34, 29, 31, 44, 38, 41, 57, 47, 30, 35, 24, 20])
        upper = shape([410, 392, 320, 285, 233, 284, 221, 190, 137])
        jaw = shape([.09, .12, .31, .17, .54, .98, .67, .26, .12, .06])
        gain = shape([0, .17, .26, .19, .37, .76, .95, .82, .42, .58, .29, .11, 0])

    def fold(freq, jitter):
        phase = np.cumsum(freq * np.exp(jitter*drift(189) + .032*drift(21))) / SR
        pressure = np.exp(-9*(phase % 1))
        return pressure * (.87 + .34*np.sin(np.pi*phase) + .22*drift(95))

    air = rng.standard_normal(n)
    source = fold(base, .18) + (.05 + .28*jaw)*fold(upper, .064)
    source += (.048+.043*jaw)*air
    # Blend open and constricted vocal tract resonances under a shared jaw.
    closed = band(source, 165, 305) + .47*band(source, 760, 920)
    opened = band(source, 390, 680) + .65*band(source, 1130, 1510)
    rasp = band(source, 1810, 3050)*(.13 + .21*jaw)
    flutter = .86 + .14*drift(39) + .16*np.sin(2*np.pi*(21*t + .8*drift(5)))
    body = gain*flutter*((1-jaw)*closed + jaw*opened + rasp + .53*band(source, 60, 153))

    # Brief damped membrane snaps in the gaps between calls.
    wet = np.zeros(n)
    for i in rng.integers(0, n, round(47*t[-1])):
        d = t[:min(1450,n-i)]
        env = -np.expm1(-d/.0004)*np.exp(-d/rng.uniform(.001,.005))
        wet[i:i+len(d)] += env*np.sin(2*np.pi*rng.uniform(430,1570)*d*(1+19*d))
    body += .24*wet + .093*band(air, 470, 2170)*np.sqrt(gain)
    if not rush:
        # Drawn-in breath, then an unstable higher cry behind the throat pulses.
        thin = np.cumsum(upper*(1+.029*drift(35)+.008*drift(153)))*2*np.pi/SR
        breath = shape([0,.63,.36,.07,.26,.08,.12,.04,0])
        body += breath*(.54*band(air,990,1590)+.19*band(air,2900,4900))
        body += gain*(.56*np.sin(thin)+.25*np.sin(2.016*thin)+.1*np.sin(4.13*thin))
    body = np.tanh(.86*body)
    # A short reflection field stays inside the authored event length.
    d = t[:SR//4]
    room = band(rng.normal(size=len(d)), 210, 2750)*np.exp(-d/.096)
    room[:816] = 0
    body += fftconvolve(body, room)[:n]*(.40/np.linalg.norm(room))
    return body*np.clip(t/.012,0,1)*np.clip((t[-1]-t)/.056,0,1)


def render():
    yield 'Presence', _call(False)
    yield 'RushVoice', _call(True)
