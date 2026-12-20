"""Sneakers on concrete. Run python -B ArtSource/Audio01/walk_v4.py."""
from pathlib import Path
import numpy as np
from scipy.signal import fftconvolve
from scipy.ndimage import gaussian_filter1d
from walk_v2 import band
import build

S = build.SR


def resonance(seed, modes):
    rng = np.random.default_rng(seed)
    t = np.arange(int(.28*S))/S
    y = np.zeros_like(t)
    for freq, decay, gain in modes:
        for f in freq*rng.uniform(.88,1.12,5):
            y += gain*np.sin(2*np.pi*f*t+rng.uniform(-1,1))*np.exp(-t/decay)
    return y * (1-np.exp(-t/.0006))


floor = resonance(882, [(76,.021,.28),(127,.014,.29),(183,.012,.27),
                         (264,.009,.35),(418,.008,.22),(651,.006,.12)])


def step(i):
    rng = np.random.default_rng(1765+i)
    side = i%2
    y = np.zeros(int(.52*S))
    heel = .04
    toe = heel + rng.uniform(.038,.066) + .006*side
    shoe = resonance(701+i, [(330,.006,.29),(520,.005,.38),(870,.004,.26),
                              (1350,.003,.16),(2200,.002,.085)])

    def pressure(at, spread, n):
        # Staggered loading of individual tread blocks across the contact patch.
        p = np.zeros_like(y)
        starts = at + spread*rng.beta(1.6,3.5,n)
        np.add.at(p, (S*starts).astype(int), rng.normal(.15,1,n))
        return p

    def excite(p, response):
        return fftconvolve(p,response)[:len(y)]

    def add(x, gain):
        y[:] += x*gain/np.linalg.norm(x)

    def scuff(at, duration, gain):
        # Short, decelerating rub on a rough surface.
        length = round(duration*S)
        u = np.linspace(0,1,length)
        surface = rng.normal(size=length)
        trace = np.interp((1-(1-u)**1.65)*(length-1),np.arange(length),surface)
        z = band(trace, 450, rng.uniform(2450,4400))
        z *= np.sin(np.pi*u)**1.4 * (1+.46*np.sin(2*np.pi*(4*u-u*u)))
        a = round(at*S)
        y[a:a+length] += gain*z/np.linalg.norm(z)

    for at, spread, force in [(heel,.045,1), (toe,.058,rng.uniform(.53,.76))]:
        p = pressure(at,spread,78)
        add(band(excite(p,floor),62,480),force*.72)
        add(excite(p,shoe),force*rng.uniform(.19,.28))
    scuff(heel-rng.uniform(.015,.036),rng.uniform(.035,.061),rng.uniform(.135,.22))
    scuff(toe+.009,rng.uniform(.038,.064),rng.uniform(.16,.21))
    for at in rng.uniform(toe+.022,toe+.094,4):
        scuff(at,rng.uniform(.008,.019),rng.uniform(.017,.039))
    if i not in (2,7):
        scuff(rng.uniform(.24,.32),rng.uniform(.046,.095),rng.uniform(.009,.025))
    # Ease the first few milliseconds of loading and soften isolated peaks.
    t = np.arange(len(y))/S
    y *= .53+.47*np.clip((t-heel)/.061,0,1)
    rms = np.sqrt(gaussian_filter1d(y*y, .004*S))
    y /= (1+(rms/(1.8*y.std()))**2)**.37
    return y/y.std()


def corridor(x):
    rng = np.random.default_rng(101)
    t = np.arange(int(.65*S))/S
    ir = band(rng.normal(size=len(t)), 190, 3600)*np.exp(-t/.087)
    ir[:int(.024*S)] = 0
    ir *= .18/np.linalg.norm(ir)
    for ms, gain in [(0,1),(4.3,.23),(7.8,-.13),(13,.16),(22,.087),(38,-.062)]:
        ir[round(ms*S/1000)] += gain
    return fftconvolve(x,ir)[:len(x)]


if __name__ == '__main__':
    build.OUT = Path(__file__).parent / 'StepsV4'
    build.OUT.mkdir(exist_ok=True)
    x = np.zeros(5*S)
    for i,(at,level) in enumerate(zip([.11,.685,1.215,1.765,2.284,2.84,3.38,3.99],
                                      [.88,1,.91,.95,.89,1,.94,.76])):
        y = step(i)
        a = round(at*S)
        x[a:a+len(y)] += y*level
        name = f'sneaker_{i+1:02}'
        build.PEAK[name] = round(-27+20*np.log10(abs(y).max()),2)
        build.master(name,y)
    mix = corridor(x)
    build.PEAK['walk_preview'] = round(-26.47+20*np.log10(abs(mix).max()/mix.std()),2)
    build.master('walk_preview',mix)
