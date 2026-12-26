"""Every sound and all music of the game, synthesised from nothing but numpy.
   /opt/homebrew/bin/blender -b --python-exit-code 1 --python tools/sound.py -- [name ...]     (Blender's Python has numpy and writes the ogg files)"""
import numpy as np, sys, os, wave, tempfile
SR=44100; OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','Assets','Kutay','Resources','Audio'); rng=np.random.default_rng(2087)
T=lambda s:np.arange(int(s*SR))/SR
def noise(s): return rng.uniform(-1,1,int(s*SR))
def env(n,a,d,p=2.0): t=np.arange(n)/SR; return np.minimum(1,t/max(a,1e-5))*np.exp(-t/d*p)
def lp(x,f,order=1):
    """Brick-free low pass in the frequency domain; f may not change over time."""
    X=np.fft.rfft(x); q=np.fft.rfftfreq(len(x),1/SR); return np.fft.irfft(X/(1+(q/f)**(2*order))**.5,len(x))
def hp(x,f,order=1):
    X=np.fft.rfft(x); q=np.fft.rfftfreq(len(x),1/SR); return np.fft.irfft(X*((q/f)**(2*order)/(1+(q/f)**(2*order)))**.5,len(x))
def bp(x,a,b): return hp(lp(x,b,2),a,2)
def sweep(s,f0,f1,k=1.0,shape='sin'):
    t=T(s); f=f1+(f0-f1)*np.exp(-t*k); p=np.cumsum(f)/SR; return np.sin(2*np.pi*p) if shape=='sin' else np.sign(np.sin(2*np.pi*p)) if shape=='sq' else 2*(p%1)-1
def crush(x,bits=6,hold=3): x=np.repeat(x[::hold],hold)[:len(x)]; q=2**bits; return np.round(x*q)/q
def mix(*a):
    n=max(len(x) for x in a); o=np.zeros(n)
    for x in a: o[:len(x)]+=x
    return o
def at(x,s): return np.concatenate([np.zeros(int(s*SR)),x])
def sat(x,g=1.5): return np.tanh(x*g)
def verb(x,s=1.2,wet=.25): n=int(s*SR); ir=noise(s)*np.exp(-np.arange(n)/SR*5/s); ir=lp(ir,4500); m=len(x)+n; y=np.fft.irfft(np.fft.rfft(x,m)*np.fft.rfft(ir,m),m); y/=max(1e-9,np.abs(y).max()); return mix(x,y*wet*np.abs(x).max())
FX={}
def fx(f): FX[f.__name__.rstrip('_')]=f; return f
def shot(l,body,snap,low,f0=170): n=int(l*SR); return sat(mix(bp(noise(l),low,body)*env(n,.0005,l*.35)*2.2,sweep(l,f0*2.2,f0*.35,32)*env(n,.0005,l*.4)*1.1,hp(noise(l),3500)*env(n,.0003,.012)*snap),1.8)
@fx
def pistol(): return verb(shot(.26,3800,1.2,300,150),.5,.14)
@fx
def smg(): return verb(shot(.15,4600,1.1,420,190),.35,.1)
@fx
def shotgun(): a=shot(.5,2600,1.5,110,95); c=at(bp(noise(.05),1500,5000)*env(int(.05*SR),.001,.03),.28)*.35; d=at(bp(noise(.06),1100,4000)*env(int(.06*SR),.001,.03),.38)*.4; return verb(mix(a,c,d),.8,.22)
@fx
def rocket(): n=int(.8*SR); return sat(mix(bp(noise(.8),200,2600)*env(n,.02,.6)*1.6,sweep(.8,90,260,3)*env(n,.01,.4)*.6),1.4)
@fx
def bolt(): n=int(.22*SR); return crush(mix(sweep(.22,1500,220,18,'sq')*env(n,.001,.12)*.4,sweep(.22,900,130,16)*env(n,.001,.15)*.6),5,4)
@fx
def boom(): n=int(1.7*SR); return verb(sat(mix(lp(noise(1.7),420)*env(n,.002,1.1)*5,sweep(1.7,120,26,7)*env(n,.001,.9)*1.6,bp(noise(1.7),700,5000)*env(n,.001,.22)*1.2),1.7),1.6,.25)
def ring(fs,s,d,g=None): t=T(s); return sum(np.sin(2*np.pi*f*t+i)*np.exp(-t/d*(1+i*.35))/(1+i*.5) for i,f in enumerate(fs))
@fx
def clank(): return mix(ring([740,1187,1930,2810,3870],.3,.05)*.5,hp(noise(.03),2500)*env(int(.03*SR),.0003,.01)*.6)
@fx
def snap(): return sat(mix(ring([310,523,911,1480,2333],.6,.11)*.7,bp(noise(.35),900,6000)*env(int(.35*SR),.0005,.1),sweep(.35,700,90,14,'sq')*env(int(.35*SR),.001,.12)*.25),1.5)
@fx
def tick(): return bp(noise(.05),1800,7000)*env(int(.05*SR),.0003,.015)
@fx
def hurt(): n=int(.2*SR); return sat(mix(lp(noise(.2),900)*env(n,.001,.07)*2,sweep(.2,210,90,14)*env(n,.001,.1)),1.4)
@fx
def die(): n=int(.9*SR); return sat(mix(sweep(.9,330,48,4.5,'saw')*env(n,.005,.6)*.4,lp(noise(.9),500)*env(n,.002,.25)*2),1.3)
@fx
def step(): return bp(noise(.09),180,1900)*env(int(.09*SR),.001,.028)+mix(at(hp(noise(.06),3000)*env(int(.06*SR),.004,.02)*.25,.015),np.zeros(int(.09*SR)))[:int(.09*SR)]
@fx
def jump(): n=int(.2*SR); return mix(bp(noise(.2),300,2200)*env(n,.012,.09),sweep(.2,140,330,9)*env(n,.004,.1)*.3)
@fx
def land(): n=int(.28*SR); return mix(lp(noise(.28),320)*env(n,.001,.09)*3.4,sweep(.28,110,42,16)*env(n,.001,.13),bp(noise(.28),900,3400)*env(n,.004,.06)*.4)
@fx
def slide(): n=int(.55*SR); return bp(noise(.55),700,4200)*np.sin(np.pi*np.arange(n)/n)**.6*np.exp(-np.arange(n)/SR*3)
@fx
def thud(): n=int(.35*SR); return sat(mix(lp(noise(.35),220)*env(n,.001,.12)*5,sweep(.35,95,38,12)*env(n,.001,.16)),1.3)
@fx
def wood(): return mix(ring([190,331,540,812],.2,.03)*.8,bp(noise(.08),400,2400)*env(int(.08*SR),.0005,.02))
@fx
def crate():
    o=bp(noise(.5),250,3800)*env(int(.5*SR),.0006,.13)*1.4
    for i in range(9): o=mix(o,at(ring([rng.uniform(200,700),rng.uniform(700,1500)],.12,.02)*.5,rng.uniform(0,.3)))
    return sat(o,1.4)
@fx
def servo(): t=T(.16); return crush(np.sin(2*np.pi*(230*t+300*t*t)+2*np.sin(2*np.pi*97*t))*np.sin(np.pi*t/.16),5,3)*.7
@fx
def stomp(): n=int(.7*SR); return verb(sat(mix(sweep(.7,75,24,9)*env(n,.001,.35)*1.5,lp(noise(.7),260)*env(n,.001,.16)*4,ring([143,227,391],.7,.12)*.35),1.6),.9,.2)
@fx
def alert(): return crush(np.concatenate([np.sign(np.sin(2*np.pi*f*T(.07)))*env(int(.07*SR),.002,.1) for f in (620,930,1240)]),4,4)*.5
@fx
def beep(): return np.sign(np.sin(2*np.pi*1180*T(.06)))*env(int(.06*SR),.002,.06)*.5
@fx
def down(): n=int(.9*SR); w=1+.35*np.sign(np.sin(2*np.pi*17*T(.9))); return crush(mix(sweep(.9,720,40,4,'saw')*w*env(n,.002,.6)*.5,bp(noise(.9),600,5000)*env(n,.002,.12)),5,4)
@fx
def empty(): return bp(noise(.04),2200,7000)*env(int(.04*SR),.0004,.012)
@fx
def swap(): return mix(bp(noise(.05),1400,5200)*env(int(.05*SR),.001,.02),at(bp(noise(.06),900,4200)*env(int(.06*SR),.001,.025),.07))
def pluck(f,s,d,br=5): t=T(s); return sum(np.sin(2*np.pi*f*k*t)*np.exp(-t/d*(1+k*.5))/k**1.3 for k in range(1,br+1))
def arp(ns,dt,s,d): return mix(*[at(pluck(440*2**((m-69)/12),s,d),i*dt) for i,m in enumerate(ns)])
@fx
def tea(): return verb(mix(ring([2093,3140,4186],.5,.12)*.3,at(ring([2349,3520],.5,.12)*.3,.09),at(arp([72,76,79],.07,.5,.18)*.4,.12)),.7,.2)
@fx
def ammo(): return mix(*[at(bp(noise(.05),1200,6000)*env(int(.05*SR),.001,.018),i*.055) for i in range(4)],at(arp([67,74],.06,.3,.1)*.4,.1))
@fx
def weapon(): return verb(mix(swap(),at(arp([62,69,74,81],.07,.7,.22),.08)*.6),.9,.25)
@fx
def check(): return verb(arp([69,76,81,88],.08,.9,.3)*.6,1.2,.3)
@fx
def start(): return verb(mix(arp([57,64,69,76,81],.06,1,.35)*.6,sweep(1,40,160,2)*env(SR,.2,.6)*.4),1.4,.3)
@fx
def win(): return verb(mix(arp([62,66,69,74,78,81,86],.12,1.8,.6)*.6,at(arp([50,57,62],.0,2,.9)*.5,.84)),2,.35)
@fx
def slowin(): n=int(.6*SR); return mix(sweep(.6,520,60,6)*env(n,.02,.5)*.8,lp(noise(.6),700)*np.linspace(1,0,n)**2*.7)
@fx
def slowout(): n=int(.4*SR); return sweep(.4,60,520,-0+3)[::-1][:n]*np.linspace(0,1,n)**1.5*np.linspace(1,0,n)**.3*.7
@fx
def bosswarn(): return crush(np.concatenate([sweep(.26,420,420,1,'saw')*env(int(.26*SR),.005,.4),np.zeros(int(.05*SR))]*3)*.5,5,3)
@fx
def bossroar():
    n=int(1.8*SR); t=T(1.8); f=58+26*np.sin(2*np.pi*.6*t)+7*np.sin(2*np.pi*23*t); p=np.cumsum(f)/SR; x=(2*(p%1)-1)+.7*(2*((p*1.503)%1)-1); return verb(sat(mix(lp(x,1500)*np.sin(np.pi*np.minimum(1,t/1.8))**.5,bp(noise(1.8),200,1800)*env(n,.1,1)*.8),2),1.6,.3)
@fx
def meow():
    s=.62; t=T(s); f=np.interp(t,[0,.12,.32,s],[520,790,730,430])*(1+.012*np.sin(2*np.pi*27*t)); p=np.cumsum(f)/SR; o=np.interp(t,[0,.14,.34,s],[700,1900,1500,650]); x=sum(np.sin(2*np.pi*k*p)*np.exp(-((k*f-o)/650)**2+0) for k in range(1,9))+.25*np.sin(2*np.pi*p); return x*np.minimum(1,t/.05)*np.minimum(1,(s-t)/.16)
@fx
def thunder(): n=int(4*SR); e=np.interp(T(4),[0,.05,.5,.8,1.4,4],[0,1,.5,.8,.35,0]); return verb(lp(noise(4),130)*e*7,2,.3)
def loopable(x,f=.5): n=int(f*SR); y=x[n:].copy(); w=np.linspace(0,1,n)**.5; y[-n:]=y[-n:]*w[::-1]+x[:n]*w; return y
@fx
def drone(): t=T(2); return np.sin(2*np.pi*176*t+1.4*np.sin(2*np.pi*88*t))*(.7+.3*np.sin(2*np.pi*22*t))*.5+np.sin(2*np.pi*352*t)*.15
@fx
def fan(): return loopable(bp(noise(4.5),90,900)*(.75+.25*np.sin(2*np.pi*6*T(4.5)))*2,.5)
def rain_():
    n=int(6.5*SR); a=bp(noise(6.5),900,7500)*.5+lp(noise(6.5),500)*.6
    for _ in range(420): i=rng.integers(0,n-2000); a[i:i+900]+=bp(noise(.03),1500,6500)[:900]*env(900,.0003,.004)*rng.uniform(.2,1.1)
    return loopable(a,.5)
FX['rain']=rain_
# ---------------------------------------------------------------- music: D Phrygian dominant over a synthwave engine
hz=lambda m:440*2**((m-69)/12)
def saw(f,s,det=.0,n=1):
    t=T(s); return sum(2*((f*(1+det*(i-(n-1)/2))*t+rng.random())%1)-1 for i in range(n))/n
class Song:
    def __init__(s,bpm,bars): s.b=60/bpm; s.n=int(bars*4*s.b*SR); s.L=np.zeros(s.n); s.R=np.zeros(s.n); s.duck=np.ones(s.n)
    def put(s,x,beat,g=1,pan=0):
        i=int(beat*s.b*SR)%s.n; k=len(x); idx=(np.arange(k)+i)%s.n; np.add.at(s.L,idx,x*g*(1-max(0,pan))); np.add.at(s.R,idx,x*g*(1+min(0,pan)))
    def pump(s,beats,amt=.6):
        for b in beats: i=int(b*s.b*SR); k=int(.28*SR); idx=(np.arange(k)+i)%s.n; s.duck[idx]=np.minimum(s.duck[idx],1-amt*(1-np.arange(k)/k)**1.5)
    def out(s): x=np.stack([s.L,s.R]); return x
kick=lambda:sat(sweep(.34,190,44,26)*env(int(.34*SR),.0008,.24)*1.6+0,1.4)
snare=lambda:mix(bp(noise(.26),700,7500)*env(int(.26*SR),.0008,.11)*1.2,sweep(.18,260,165,20)*env(int(.18*SR),.001,.07)*.8)
hat=lambda o=0:hp(noise(.22 if o else .05),7000,2)*env(int((.22 if o else .05)*SR),.0005,.12 if o else .02)
dar=lambda k:mix(sweep(.3,115 if k else 420,78 if k else 360,18)*env(int(.3*SR),.001,.18 if k else .05),bp(noise(.05),900,5000)*env(int(.05*SR),.0004,.014)*(.3 if k else .9))
def bass(m,s): x=lp(saw(hz(m),s,.004,2)+.6*np.sin(2*np.pi*hz(m-12)*T(s)),850,2); return sat(x*env(len(x),.003,s*1.1,1.2),1.5)
def lead(m,s,vib=5.2): t=T(s); f=hz(m)*(1+.006*np.sin(2*np.pi*vib*t)*np.minimum(1,t/.25)); p=np.cumsum(f)/SR; x=.6*np.sign(np.sin(2*np.pi*p))*.5+.5*(2*((p*1.005)%1)-1); x=lp(x,3200,1); return x*np.minimum(1,t/.012)*np.minimum(1,(s-t)/.05)
def pad(ms,s): t=T(s); x=sum(saw(hz(m),s,.006,4) for m in ms)/len(ms); return lp(x,1100,1)*np.minimum(1,t/.5)*np.minimum(1,(s-t)/.4)
CH=[[50,57,62,66],[51,58,63,67],[48,55,60,63],[50,57,62,66]]; BA=[38,39,36,38]
RIFF=[(0,74,.75),(.75,75,.25),(1,78,.5),(1.5,79,.5),(2,78,.5),(2.5,75,.5),(3,74,1),(4,75,.75),(4.75,78,.25),(5,79,.5),(5.5,82,.5),(6,81,.5),(6.5,79,.5),(7,78,1),(8,79,.5),(8.5,78,.5),(9,75,.5),(9.5,74,.5),(10,72,1),(11,70,.5),(11.5,72,.5),(12,74,2.5),(14.5,69,.5),(15,72,.5),(15.5,75,.5)]
def song(bpm,bars,style):
    s=Song(bpm,bars); drums,leads,pads=Song(bpm,bars),Song(bpm,bars),Song(bpm,bars)
    for b in range(bars):
        k=b%4; sec=b//8; full=style!='title' and (sec%4!=2 or b%8>=4); c=CH[k]; o=b*4
        pads.put(pad(c,4.3*s.b),o,.34)
        for i in range(8):
            if style=='title':
                if i%2==0: pads.put(pluck(hz(c[(i//2)%4]+12),.9,.35),o+i*.5,.2,.4*(-1)**i)
            else:
                m=BA[k]+(12 if i%4==3 else 0); s.put(bass(m,.46*s.b),o+i*.5,.42 if full or i%2==0 else .2)
                if style=='boss': s.put(bass(m+(1 if i==6 else 0),.22*s.b),o+i*.5+.25,.3)
        if style=='title': s.put(bass(BA[k],3.6*s.b),o,.26)
        if style!='title':
            for i in range(16): pads.put(pluck(hz(c[[0,2,1,3,2,1,3,2][i%8]]+(24 if i%8>5 else 12)),.35,.1,4),o+i*.25,.12 if full else .2,.6*(-1)**(i//2))
        if full:
            for i in range(4): drums.put(kick(),o+i,.95)
            s.pump([o+i for i in range(4)]); pads.pump([o+i for i in range(4)],.7)
            for i in (1,3): drums.put(snare(),o+i,.55)
            for i in range(8): drums.put(hat(i%2),o+i*.5,.2 if i%2 else .16,.2)
            for i,q in ((0,1),(.75,0),(1.25,0),(1.5,1),(2.5,1),(2.75,0),(3.25,0),(3.5,0)): drums.put(dar(q),o+i,.34,-.3) # darbuka: dum and tek
            if style=='boss':
                for i in range(2): drums.put(kick(),o+[1.5,3.75][i],.6)
        elif style!='title':
            for i,q in ((0,1),(.75,0),(1.5,1),(2,0),(2.75,0),(3.25,0),(3.5,0)): drums.put(dar(q),o+i,.5,-.2)
        if k==0 and (style=='play' and sec%4 in (1,3) or style=='boss' and sec%2==1 or style=='title' and sec%2==1):
            for t0,m,l in RIFF: x=lead(m-(12 if style=='title' else 0),l*s.b*.95); leads.put(x,o+t0,.24 if style!='title' else .13); leads.put(x,o+t0+.75,.08,.6); leads.put(x,o+t0+1.5,.045,-.6)
    x=(s.out()*s.duck+drums.out()+leads.out()+pads.out()*pads.duck); m=x.mean(0); n=x.shape[1]; ir=noise(1.6)*np.exp(-np.arange(int(1.6*SR))/SR*3.4); ir=hp(lp(ir,5000),250); w=np.fft.irfft(np.fft.rfft((leads.out()+pads.out()*.5).mean(0),n)*np.fft.rfft(ir,n),n); w/=np.abs(w).max(); x=x+w*.16*np.array([[1],[.9]]); return np.tanh(x*.95)
MUSIC={'title':lambda:song(92,16,'title'),'play':lambda:song(118,32,'play'),'boss':lambda:song(138,16,'boss')}
def save(n,x,stereo=False):
    x=np.atleast_2d(x); x=x-x.mean(1,keepdims=True) if not stereo else x; x=x/max(1e-9,np.abs(x).max())*(.86 if stereo else .92)
    if not stereo and n not in('rain','drone','fan'): k=min(200,x.shape[1]); x[:,-k:]*=np.linspace(1,0,k)
    os.makedirs(OUT,exist_ok=True); w=tempfile.mktemp('.wav'); f=wave.open(w,'wb'); f.setnchannels(x.shape[0]); f.setsampwidth(2); f.setframerate(SR); f.writeframes((x.T*32767).astype('<i2').tobytes()); f.close(); import aud; aud.Sound.file(w).write(os.path.join(OUT,n+'.ogg'),SR,x.shape[0],aud.FORMAT_FLOAT32,aud.CONTAINER_OGG,aud.CODEC_VORBIS,144000 if stereo else 80000); os.remove(w); print(n,round(x.shape[1]/SR,2),'s')
want=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
for n,f in FX.items():
    if not want or n in want or 'fx' in want: save(n,f())
for n,f in MUSIC.items():
    if not want or n in want: save(n,f(),True)
