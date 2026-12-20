"""Open courtyard. Run python -B ArtSource/Audio01/rain_outdoor.py."""
from pathlib import Path
import numpy as np
from scipy.signal import butter, sosfilt
import build
from rain_v3 import rain, S, N, SECONDS


def outdoor():
    # Preserve the distant rainfall and timing of the guard room loop.
    field = rain()
    rng = np.random.default_rng(101074)
    # Follow the same lulls without copying the slow envelope by hand.
    blocks = field.reshape(SECONDS*4,-1)
    energy = blocks.std(axis=1)
    energy = sum(np.roll(energy,k) for k in range(-4,5))/(9*energy.mean())
    intensity = np.interp(np.arange(N),np.arange(len(energy))*S/4,energy,period=N)

    def filtered(x,lo,hi):
        sos = butter(3,[lo,hi],fs=S,btype='bandpass',output='sos')
        y = sosfilt(sos,np.r_[x[-12000:],x])[12000:]
        return y/y.std()

    for ear in range(2):
        field[:,ear] += intensity*(.13*filtered(rng.normal(size=N),540,2600)
                                  +.052*filtered(rng.normal(size=N),2350,5800))

    # Unpitched contacts on open paving, with interaural delay for nearby rain.
    for rate,lo,hi,level in [(145,680,3600,.105),(58,1550,5900,.063)]:
        hits = np.zeros_like(field)
        t = np.arange(int(.046*S))/S
        index = np.arange(len(t))
        for start in rng.integers(N,size=rate*SECONDS):
            if rng.random() > .70*intensity[start]:
                continue
            pos = rng.uniform(-.97,.97)
            tau = rng.uniform(.0019,.0063)
            shape = -np.expm1(-t/rng.uniform(.0005,.0017))*np.exp(-t/tau)
            splash = rng.normal(size=len(t))*shape*rng.uniform(.3,1)
            hits[(index+start)%N,0] += splash*np.sqrt(1-pos)
            hits[(index+start-round(23*pos))%N,1] += splash*np.sqrt(1+pos)
        for ear in range(2):
            field[:,ear] += level*filtered(hits[:,ear],lo,hi)
    return 1.48*np.tanh(field/1.48)


if __name__ == '__main__':
    build.OUT = Path(__file__).parent/'RainOutdoor'
    build.OUT.mkdir(exist_ok=True)
    x = outdoor()
    build.PEAK['courtyard_rain'] = round(-38.5+20*np.log10(abs(x).max()/x.std()),2)
    build.master('courtyard_rain',x)
