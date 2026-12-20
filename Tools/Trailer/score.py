"""Stereo score from oscillators, impulses and filtered noise only."""
import numpy as np, wave
R=48000
tau=2*np.pi
class Mix:
    def __init__(self,duration):
        self.a=np.zeros((round(duration*R),2),np.float32)
        self.r=np.random.default_rng(801)
    def time(self,d):
        return np.arange(round(R*d),dtype=np.float64)/R
    def place(self,s,x,pan=0,echo=0):
        def add(s,v,p):
            i=round(s*R)
            j=max(0,min(len(x),len(self.a)-i))
            if j>0:
                for k,g in enumerate([1-p,1+p]):
                    self.a[i:i+j,k]+=x[:j]*v*np.sqrt(g)
        add(s,1,pan)
        for t,v in [(.079,.39),(.131,.31),(.253,.21),(.411,.11),(.582,.07)]:
            if echo:add(s+t,v*echo,-pan)
    def noise(self,d,lo,hi):
        n=round(d*R)
        f=np.fft.rfftfreq(n,1/R)
        a=np.fft.rfft(self.r.standard_normal(n))
        a*=np.exp(-(f/hi)**2)*np.minimum(1,f/max(1,lo))**2
        x=np.fft.irfft(a,n)
        return x/(np.std(x)+1e-7)
    def tone(self,s,d,hz,g,fall=0,pan=0,attack=.005,decay=3,echo=0):
        t=self.time(d)
        x=np.sin(tau*(hz*t+fall*(1-np.exp(-t*16))/16))
        self.place(s,g*x*np.minimum(1,t/attack)*np.exp(-decay*t/d)*np.minimum(1,(d-t)*40),pan,echo)
    def hiss(self,s,d,lo,hi,g,pan=0,attack=.003,decay=5,echo=0):
        t=self.time(d)
        self.place(s,g*self.noise(d,lo,hi)*np.minimum(1,t/attack)*np.exp(-decay*t/d)*np.minimum(1,(d-t)*20),pan,echo)
    def rain(self,s,d,g):
        for pan in [-.88,.88]:
            t=self.time(d)
            env=np.minimum(1,np.minimum(t,d-t)*2)*(.89+.09*np.sin(2*t+pan)+.06*np.sin(5*t))
            self.place(s,g*env*(self.noise(d,360,1700)+.48*self.noise(d,3100,8900)),pan)
        for i in range(int(d*12)):
            self.hiss(s+self.r.uniform(0,d-.14),.09,1300,self.r.uniform(2200,8400),g*self.r.uniform(.4,2.1),self.r.uniform(-.96,.96),.001,9)
    def step(self,s,side,wet=False,volume=1):
        p=side*.26
        self.tone(s,.29,71+self.r.uniform(-6,8),.095*volume,86,p,.009,6,.58)
        self.hiss(s,.23,110,370,.057*volume,p,.008,6,.72)
        self.hiss(s+.065,.22,750,4000 if wet else 1700,.023*volume,p,.012,5,.48)
    def knock(self,s,g=1,p=.45):
        self.hiss(s,.24,180,2700,.084*g,p,.001,10,.9)
        for hz,a in [(118,.118),(286,.08),(481,.035),(925,.02)]:
            self.tone(s,.48,hz,a*g,9,p,.002,10,.9)
    def click(self,s,g=1):
        self.hiss(s,.086,1100,7500,.075*g,0,.001,7,.6)
        self.tone(s,.135,626,.088*g,360,0,.002,10,.65)
        self.tone(s+.031,.25,156,.09*g,52,0,.002,9,.6)
    def drone(self,s,d,g):
        for hz,p in [(48.99,0),(73.6,-.4),(97.7,.3),(98.4,-.4),(146.78,.35),(196.8,-.6)]:
            t=self.time(d)
            env=(.65+.3*np.sin(t*1.4+hz))*np.minimum(1,np.minimum(t,d-t)*1.4)
            z=np.sin(tau*hz*t+np.sin(t*1.6+hz)*.46)
            self.place(s,g*(49/hz)*env*z,p)
    def swell(self,s,d,g):
        t=self.time(d)
        for k in [-1,1]:
            x=g*(t/d)**2*(.37*self.noise(d,420,1900)+.57*np.sin(tau*(225*t+48*t*t/d+k*1.6*t))+.38*np.sin(tau*(464*t+48*t*t/d)))
            self.place(s,x*np.minimum(1,(d-t)*80),k*.68)
    def thud(self,s,g):
        self.tone(s,2.8,44,.25*g,105,0,.003,5,.28)
        self.tone(s,1.3,82,.135*g,140,0,.002,6,.4)
        self.hiss(s,1.4,65,410,.1*g,.11,.003,7,.75)
        self.hiss(s,.48,900,5400,.058*g,-.1,.002,8,.76)
    def save(self,path):
        y=self.a
        y[-R//2:]*=np.linspace(1,0,R//2)[:,None]
        y[:2400]*=np.linspace(0,1,2400)[:,None]
        y=.84*np.tanh(y*2.05)
        print(path,'peak',np.max(abs(y)),'rms',np.sqrt(np.mean(y*y)),flush=True)
        with wave.open(str(path),'wb') as w:
            w.setparams((2,2,R,0,'NONE','NONE'))
            w.writeframes((y*32767).astype('<i2').tobytes())
