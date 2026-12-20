"""Synthetic rubber-soled shoes on a dry concrete gallery. No audio input."""
from pathlib import Path
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve
from scipy.ndimage import uniform_filter1d
import build

S = build.SR
T = np.arange(round(.49*S))/S
OUT = Path(__file__).parent/'StepsV5'
START = [.18,.764,1.282,1.833,2.338,2.875,3.398,4.005]
GAIT = [.82,1,.89,.95,.94,.98,.91,.74]


def filt(x, low, high):
    return sosfilt(butter(2,[low,high],fs=S,btype='bandpass',output='sos'),x)


def unit(x):
    return x/np.sqrt(np.mean(x*x))


def foot(i, mode):
    rng = np.random.default_rng(80500+i)
    rand = rng.uniform
    side = i%2
    h = rand(.043,.058)
    b = h+rand(.065,.114)+side*.007
    softness = rand(.9,1.12)

    def arc(start, rise, fade):
        d = (T-start)/softness
        return np.sin(np.pi/2*np.clip(d/rise,0,1))**2 * np.exp(-np.maximum(d-rise,0)/fade)

    def rough(lo,hi):
        return unit(filt(rng.normal(size=T.size),lo,hi))

    # Smooth weight transfer, with a delayed, lighter forefoot.
    heel = arc(h,.018,.026)
    ball = arc(b,.021,.026)*rand(.065,.155)
    load = heel + ball
    # Floor radiation and the quieter rubber compression are independent.
    floor = load*(.45*rough(36,92)+.11*rough(112,216))
    floor += .081*arc(h+.009,.03,.049)*rough(70,228)
    foam = (.64*heel+ball)*(.117*rough(217,540)+.055*rough(460,1140))
    # Contact patches gripping at a decreasing speed. Each sees its own
    # irregular surface profile sampled along a short, curved slide.
    tread = np.zeros_like(T)
    def drag(at, dur, strength, pitch):
        n = round(dur*S)
        u = np.arange(n)/n
        topography = rng.normal(size=2*n)
        path = (1-(1-u)**1.58)*n*pitch
        z = np.interp(path, np.arange(2*n),topography)
        grain = unit(filt(z,520,3800))
        grip = np.interp(u,np.linspace(0,1,round(dur*235)),rng.beta(1.4,2,round(dur*235)))
        j = round(at*S)
        tread[j:j+n] += strength*grain*grip*np.sin(np.pi*u)**1.3
    drag(h-.041,rand(.051,.085),rand(.063,.13),.55)
    drag(b-.024,rand(.039,.068),rand(.038,.083),.4)
    for j in range(7):
        drag(b+rand(.011,.082),rand(.009,.021),rand(.009,.031),rand(.3,.76))
    if i in (0,3,5,6):
        drag(rand(.245,.32),rand(.062,.1),rand(.007,.018),.61)
    cloth = arc(.005,.06,.083)*(.013*rough(540,1930)+.006*rough(2300,5800))
    # Short slab modes excited by the same load, with no pitched oscillator.
    modal = load*rough(64,350)
    modal = sum(w*filt(modal,f*.84,f*1.16) for w,f in
                [(1,82),(.65,146),(.45,213),(.24,320)])
    modal = unit(modal)*.14
    # Flex of the vamp and shallow shearing of the rubber under load.
    flex = rough(290,690)*.031+rough(1030,2500)*.012
    flex *= arc(h+.013,.029,.055)
    grip = np.zeros_like(T)
    for j in range(3):
        start = h+rand(.038,.113)
        u = np.maximum(T-start,0)
        f0 = rand(590,1240)
        phase = 2*np.pi*f0*(u + .0016*np.sin(115*u))
        grip += arc(start,.006,.008)*np.sin(phase)*rand(.004,.015)
    a,m,f,r,c,v,g = [(1,0,1,.56,1,0,0),(0,1,1,.82,1,0,0),
                     (.58,0,.86,1.3,1,0,0),(.67,0,.48,.68,1.7,1,1),
                     (.26,.04,.19,.65,.84,.4,1.65),
                     (.45,.03,.25,.29,1.1,.54,2.3),
                     (.39,.1,.24,.47,.51,.62,1.45)][mode]
    y = a*floor + m*modal + f*foam + r*tread + c*cloth + v*flex + g*grip
    power = np.maximum(0,uniform_filter1d(y*y,round(.009*S)))
    y /= (1+power/(2.8*y.std())**2)**.32
    return unit(y)


def room(x, ear):
    rng = np.random.default_rng(7201+ear)
    t = np.arange(round(.65*S))/S
    ir = filt(rng.normal(size=len(t)),230,4200)*np.exp(-t/.101)
    ir[:round(.017*S)] = 0
    ir *= .18/np.linalg.norm(ir)
    for delay,amp in [(0,1),(.0037+.00045*ear,.17),(.009,-.09),
                      (.017-.00063*ear,.105),(.032+.00065*ear,.067)]:
        ir[round(delay*S)] += amp
    return fftconvolve(x,ir)[:len(x)]


def walk(mode, count=8):
    x = np.zeros((round((START[count-1]+.86)*S),2))
    for i in range(count):
        a = round(START[i]*S)
        y = foot(i,mode)
        for ear in (0,1):
            far = (i%2 != ear)
            j = a + 4*int(far)
            x[j:j+len(y),ear] += y*GAIT[i]*(.90 if far else 1)
    return unit(np.column_stack([room(x[:,k], k) for k in (0,1)]))


def save(name,x):
    build.PEAK[name] = min(-3,round(-26.47+20*np.log10(np.max(abs(x))),2))
    build.master(name,x,stereo=name=='walk_preview')


if __name__ == '__main__':
    OUT.mkdir(exist_ok=True)
    build.OUT = OUT
    for i in range(8):
        save(f'sneaker_{i+1:02}',foot(i,6))
    save('walk_preview',walk(6))
