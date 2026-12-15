"""Synthesize original short combat effects for Nácar, without external samples."""
from pathlib import Path
import wave
import numpy as np

out=Path(__file__).resolve().parents[1]/"Assets/Resources/Audio"
out.mkdir(parents=True,exist_ok=True)
sr=44100
rng=np.random.default_rng(621)
def make(name,duration,partials,sweep,noise,decay):
    t=np.arange(int(sr*duration))/sr
    phase=2*np.pi*(partials[0][0]*t+sweep*(1-np.exp(-t*18))/18)
    signal=np.zeros_like(t)
    for ratio,gain in [(f/partials[0][0],g) for f,g in partials]:
        signal+=gain*np.sin(phase*ratio)
    raw=rng.standard_normal(len(t))
    hiss=np.convolve(raw,[1,-1],mode="same")
    signal+=noise*hiss*np.exp(-t*28)
    signal*=np.minimum(t*450,1)*np.minimum((duration-t)*18,1)*np.exp(-t*decay)
    stereo=np.stack([signal,signal*.88],axis=1)
    stereo[int(.024*sr):,1]+=signal[:-int(.024*sr)]*.15
    stereo*=.68/max(1e-8,np.max(np.abs(stereo)))
    with wave.open(str(out/(name+".wav")),"wb") as f:
        f.setnchannels(2); f.setsampwidth(2); f.setframerate(sr)
        f.writeframes((stereo*32767).astype("<i2").tobytes())

make("combat-blade-air-v02",.38,[(440,1),(671,.32),(1130,.18)],-250,.19,9)
make("combat-heavy-hit-v02",.55,[(88,1),(173,.55),(423,.25),(870,.13)],105,.32,8)
make("combat-glass-hit-v02",.62,[(620,1),(1010,.5),(1723,.3)],-90,.14,8)
make("skill-tide-rise-v02",.75,[(165,1),(330,.5),(495,.3),(825,.2)],-125,.10,4)
make("skill-ward-ring-v02",.85,[(196,1),(392,.7),(588,.3),(784,.25)],-12,.04,4)
make("skill-heal-chime-v02",.90,[(523,1),(1048,.42),(2078,.2)],-25,.02,4)
make("skill-tempo-pulse-v02",.52,[(294,1),(588,.5),(882,.2)],-75,.12,7)
make("skill-fracture-crack-v02",.55,[(128,1),(307,.5),(733,.4)],90,.42,10)
