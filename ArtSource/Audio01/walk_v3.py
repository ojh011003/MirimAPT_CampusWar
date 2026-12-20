"""Soft rolling contact. Run python -B ArtSource/Audio01/walk_v3.py."""
from pathlib import Path
import numpy as np
from scipy.signal import hilbert
import build
from walk_v2 import S, band, audition


def step(boot, index):
    rng = np.random.default_rng(8400 + index + 100*boot)
    t = np.arange(round(.46*S))/S
    center = rng.uniform(.085, .112)
    roll = center + rng.uniform(.048, .082)
    scale = rng.uniform(.92, 1.08)

    def curve(at, before, after):
        return np.exp(-.5*((t-at)/np.where(t<at, before, after))**2)

    def texture(lo, hi):
        z = band(rng.standard_normal(len(t)), lo*scale, hi*scale)
        z /= z.std()
        # Tame random short pressure spikes without clipping the waveform.
        return z / np.sqrt(1 + .38*abs(hilbert(z))**2)

    # Weight and tread spread continuously. No discrete impact or crackle grains.
    load = curve(center, .022 if boot else .029, .042)
    flex = curve(roll, .029, .049)
    y = texture(68, 137 if boot else 166)*(.54*load + .14*flex)
    y += texture(155, 310)*(.21*load + .14*flex)
    y += texture(350, 740)*(.076*load + .07*flex)
    # Sole slips slightly, grips, then turns. Friction darkens with slowing slip.
    slip = curve(center-.031, .026, .013)*rng.uniform(.55,.95)
    turn = curve(roll+.019, .016, rng.uniform(.026,.043))
    grain = 1 + .46*texture(23, 104)
    y += grain*(slip + turn)*texture(680, 1670)*(.092 if boot else .12)
    y += grain*(slip + .78*turn)*texture(1480, 4600)*(.065 if boot else .088)
    y += texture(280, 1200)*curve(roll+.071, .046, .057)*.027
    y *= np.sin(np.minimum(t/.026,1)*np.pi/2)**2
    return y/y.std()


if __name__ == '__main__':
    build.OUT = Path(__file__).parent / 'StepsV3'
    build.OUT.mkdir(exist_ok=True)
    takes = []
    for boot, name in [(True,'guard_step'), (False,'resident_step')]:
        group = [step(boot, i) for i in range(5)]
        build.PEAK[name] = round((-24.34 if boot else -28.53) + 20*np.log10(abs(group[0]).max()), 2)
        build.master(name, group[0])
        takes.extend(group)
    preview = audition(takes)
    # Match the V2 six-second audition's measured RMS.
    build.PEAK['walk_preview'] = round(-26.47 + 20*np.log10(abs(preview).max()/preview.std()), 2)
    build.master('walk_preview', preview)
