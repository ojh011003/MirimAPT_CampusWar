"""Standalone auditions only. Run python -B ArtSource/Audio01/OriginalPreview/panel_v2.py."""
from pathlib import Path
import sys
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve

here = Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
import build

S = build.SR


class Box:
    def __init__(self, length, seed):
        self.rng = np.random.default_rng(seed)
        self.x = np.zeros(round(length*S))

    def texture(self,t,band):
        sos = butter(2,band,fs=S,btype='bandpass',output='sos')
        y = sosfilt(sos,self.rng.normal(size=len(t)+512))[512:]
        return y/y.std()

    def burst(self,at,amp,ms,band,drag=False):
        a = round(at*S)
        x = self.x[a:a+round(.001*ms*S*(1 if drag else 7))]
        u = np.arange(len(x))/(.001*ms*S)
        if drag:
            mod = np.interp(u,np.linspace(0,1,19),self.rng.uniform(.05,1,19))
            env = np.sin(np.pi*np.minimum(u,1))**1.2*mod
        else:
            env = -np.expm1(-u*18)*np.exp(-u)
        x += amp*env*self.texture(u,band)

    def snap(self,at,amp,heavy=False):
        # Handle travel, stop, tiny return of the spring-loaded mechanism.
        self.burst(at-.009,.15*amp,2.6,(680,3400))
        self.burst(at,.68*amp,1.9,(1550,8200))
        self.burst(at+.0007,.55*amp,5.1,(470,2300))
        self.burst(at+.002,amp*(.5 if heavy else .19),16 if heavy else 8,(130,585))
        self.burst(at+self.rng.uniform(.006,.014),.23*amp,2.2,(1200,5400))
        if heavy:
            self.burst(at+.026,.14*amp,6,(270,1450))

    def write(self,name,peak):
        # Short, diffuse reflections from inside the sheet metal cabinet.
        t = np.arange(round(.29*S))/S
        ir = self.texture(t,(350,3400))*np.exp(-t/.037)
        ir *= .34/np.linalg.norm(ir)
        ir[0] = 1
        for ms,g in [(1.8,.19),(4.7,-.15),(12,.085),(29,.056)]:
            ir[round(S*.001*ms)] += g
        y = fftconvolve(self.x,ir)[:len(self.x)]
        build.PEAK[name] = peak
        build.master(name,np.tanh(1.6*y))


def render():
    build.OUT = here/'PanelV2'
    build.OUT.mkdir(exist_ok=True)
    lid = Box(1.08, 440)
    lid.burst(.002,.064,78,(430,2400),True)
    lid.snap(.071,.58)
    lid.snap(.109,.87,True)
    lid.burst(.16,.052,335,(250,1340),True)
    for at in [.183,.211,.219,.237,.311,.368,.383,.391,.498]:
        lid.burst(at,.052,6,(890,2250))
    lid.snap(.667,.48,True)
    lid.burst(.704,.083,17,(320,1260))
    lid.write('PanelOpen',-8)

    check = Box(4/3, 441)
    for i,(at,g) in enumerate(zip([.014,.28,.552,.821,1.094],[.32,.69,.51,.82,.58])):
        check.snap(at,g)
        if i in (1,3):
            check.burst(at+.029,.17,4,(950,3150))
    check.burst(.084,.071,173,(380,2400),True)
    check.burst(.435,.047,107,(630,1930),True)
    check.burst(.879,.052,196,(450,1650),True)
    check.burst(1.136,.06,125,(210,880),True)
    check.write('Inspect',-9)

    reset = Box(1.65,442)
    for at,ms in [(.01,239),(.441,148),(.72,281),(1.2,345)]:
        reset.burst(at,.087,ms,(240,1280),True)
    for at,g in [(.167,.44),(.207,.21),(.592,.55),(.973,.26),(1.148,.48),(1.51,.27)]:
        reset.snap(at,g)
    for at in [.25,.28,.303,.325,.342,.359,.377,.634,.657,.685,1.21,1.24,1.267]:
        reset.burst(at,.115,3.8,(1130,4800))
    reset.write('Repair',-10)

    power = Box(.92,443)
    power.snap(.013,1.12,True)
    power.snap(.063,.48)
    power.snap(.156,.87,True)
    power.burst(.164,.24,34,(85,435))
    power.burst(.159,.058,97,(1460,5100),True)
    power.burst(.169,.058,160,(98,169))
    power.write('Breaker',-6)


if __name__ == '__main__':
    render()
