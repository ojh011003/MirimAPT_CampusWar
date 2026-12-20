"""OpeningScene cabinet, dry mono. render() feeds the 48 kHz opening WAV writer."""
import numpy as np
from scipy.signal import butter, sosfilt

SR = 48000
# Frequency, amplitude decay in seconds, relative level.
STEEL = [(116,.092,.43), (198,.085,.35), (317,.073,.31), (484,.055,.19),
         (684,.063,.22), (1093,.034,.13), (1563,.025,.09), (2481,.024,.06)]
PLASTIC = [(267,.018,.48), (705,.011,.42), (1327,.009,.32),
           (2280,.007,.24), (3743,.004,.18)]


class Cabinet:
    def __init__(self, duration, seed):
        self.x = np.zeros(round(duration*SR))
        self.rng = np.random.default_rng(seed)

    def span(self, at, length):
        start = round(at*SR)
        y = self.x[start:start+round(length*SR)]
        return y, np.arange(len(y))/SR

    def noise(self, n, low, high):
        filt = butter(2, [low,high], fs=SR, btype='bandpass', output='sos')
        z = sosfilt(filt, self.rng.standard_normal(n+240))[240:]
        return z/z.std()

    def tap(self, at, strength, metal=True, pitch=1):
        y,t = self.span(at,.52 if metal else .12)
        modes = STEEL if metal else PLASTIC
        hit = np.zeros_like(t)
        for f,decay,level in modes:
            hit += (self.rng.uniform(.7,1.15)*level*np.exp(-t/decay)
                    *np.sin(2*np.pi*f*pitch*t+self.rng.uniform(-.3,.3)))
        hit += .34*self.noise(len(t),470,6900)*np.exp(-t/.005)
        y += strength*hit*(-np.expm1(-t/.00026))

    def rub(self, at, length, gain, band):
        y,t = self.span(at,length)
        edge = np.sin(np.pi*t/length)**.8
        irregular = np.interp(t,np.linspace(0,length,int(length*135)+2),
                              self.rng.uniform(.18,1.2,int(length*135)+2))
        y += self.noise(len(t),*band)*edge*irregular*gain

    def finish(self):
        self.x[-1200:] *= np.linspace(1,0,1200)
        return np.tanh(self.x)


def render():
    # The cover swings 112 degrees in the first third of a two-second inspection.
    lid = Cabinet(1.08,24051)
    lid.tap(.005,.37,False)
    lid.tap(.046,.74,True,1.16)
    lid.tap(.065,.31,False,.8)
    lid.rub(.061,.572,.094,(275,2030))
    # Hinge squeal: intermittent friction follows the angular velocity.
    y,t = lid.span(.08,.552)
    v = np.sin(np.pi*t/.552)
    f = 455+255*v+13*np.sin(97*t)+5*lid.noise(len(t),17,80)
    phase = 2*np.pi*np.cumsum(f)/SR
    drag = (.3+.7*np.sin(16*t+.45)**4)*v
    y += drag*(.124*np.sin(phase)+.07*np.sin(2.01*phase)+.031*np.sin(3.03*phase))
    lid.tap(.667,.61)
    lid.tap(.691,.19,True,1.01)
    lid.tap(.737,.078,False)
    yield 'PanelOpen', lid.finish()

    # Start at 2/3 s of inspection. The switch thresholds are .34 + .135*i.
    # Interrupt at 1.333 s, or use the full 1.65 s for the final hold.
    tools = Cabinet(1.65,24052)
    for i,pitch in enumerate([.94,1.06,.98,1.09,.92]):
        at = 2*(.34+.135*i)-2/3
        tools.tap(at,.57,False,pitch)
        tools.tap(at+.012,.33,False,.76*pitch)
        tools.tap(at+.015,.165,True)
        tools.tap(at+.032,.103,False,1.24*pitch)
        tools.rub(at+.066,.15,.046,(560,3420))
        # Short uneven ratchet strokes, slowing at release.
        for n in range(5):
            tools.tap(at+.083+.014*n+.0018*n*n,.072*tools.rng.uniform(.55,1.2),False,1.44)
    tools.rub(1.364,.24,.069,(300,2140))
    tools.tap(1.437,.19,True,.97)
    tools.tap(1.53,.24,False,1.18)
    yield 'Repair', tools.finish()

    # The sixth handle seats, the enclosure flexes, then the contactor pulls in.
    switch = Cabinet(.92,24053)
    switch.tap(.003,.82,False,.74)
    switch.tap(.022,.71,True,.91)
    switch.tap(.048,.27,False,1.11)
    switch.tap(.123,.48,True,1.04)
    switch.tap(.131,.37,False,.63)
    switch.rub(.12,.069,.103,(1430,6300))
    y,t = switch.span(.123,.78)
    y += -np.expm1(-t/.011)*np.exp(-t/.18)*(
        .186*np.sin(2*np.pi*120*t)+.084*np.sin(2*np.pi*60*t)+.052*np.sin(2*np.pi*240*t))
    yield 'Breaker', switch.finish()
