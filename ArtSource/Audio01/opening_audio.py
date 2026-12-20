"""Rebuild the historical V1 audition only. Use opening_v2.py for the game."""
from pathlib import Path
import numpy as np
import build, opening_charge, opening_creature, opening_panel

root = Path(__file__).resolve().parent
dest = root/'OriginalPreview'/'OpeningV1'
peak = dict(Presence=-7, RushVoice=-9, Charge=-5, PanelOpen=-7, Repair=-8, Breaker=-6)


def render():
    dest.mkdir(exist_ok=True)
    build.OUT = dest
    build.PEAK.update(peak)
    clips = {}
    for module in (opening_creature, opening_charge, opening_panel):
        for name, y in module.render():
            assert name in peak and name not in clips and y.ndim == 1
            build.master(name, y)
            clips[name] = y*10**(peak[name]/20)/np.max(abs(y))
    assert clips.keys() == peak.keys()

    # Listening reel only. Pauses between interactive phases are shortened.
    mix = np.zeros(round(7.9*build.SR))
    def add(name, time, level, length=None):
        start = round(time*build.SR)
        x = clips[name]*level
        if length:
            x = x[:round(length*build.SR)]
            x[-480:] *= np.linspace(1,0,480)
        mix[start:start+len(x)] += x
    add('PanelOpen',.08,.44)
    add('Repair',.08+2/3,.39,4/3)
    add('Presence',2.08,.50)
    add('Repair',3.91,.39)
    add('Breaker',5.56,.50)
    add('Charge',6.88,.72)
    add('RushVoice',6.88,.32)
    build.OUT = root
    build.PEAK['OpeningPreview'] = -3
    build.master('OpeningPreview',mix)


if __name__ == '__main__':
    render()
