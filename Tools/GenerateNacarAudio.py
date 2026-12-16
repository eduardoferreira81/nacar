"""Synthesize original Nácar music and effects. Requires numpy; no external samples."""
from pathlib import Path
import wave
import numpy as np

OUT = Path(__file__).resolve().parents[1] / "Assets/Resources/Audio"
OUT.mkdir(parents=True, exist_ok=True)
SR = 44100
RNG = np.random.default_rng(821)
SCALE = [0, 2, 3, 7, 9, 12, 14]

def note(midi):
    return 440 * 2 ** ((midi-69)/12)

def tone(midi, duration, voice):
    t = np.arange(int(duration*SR))/SR
    f = note(midi)
    if voice == "bell":
        y = (np.sin(2*np.pi*f*t) + .38*np.sin(2*np.pi*f*2.01*t)
             + .19*np.sin(2*np.pi*f*3.97*t)) * np.exp(-t*3.6)
        env = np.minimum(t*180, 1) * np.minimum((duration-t)*12, 1)
    elif voice == "pad":
        y = sum(np.sin(2*np.pi*f*r*t+p) for r,p in [(1,0),(.998,.5),(1.002,1), (2,.2)]) / 4
        env = np.minimum(t*2.8,1) * np.minimum((duration-t)*2.8,1)
    else:
        y = np.sin(2*np.pi*f*t) + .3*np.sin(4*np.pi*f*t) + .12*np.sin(6*np.pi*f*t)
        env = np.minimum(t*60,1) * np.exp(-t*2) * np.minimum((duration-t)*15,1)
    return y*env

def add(buf, signal, at, gain=1, pan=0):
    start = int(at*SR)
    idx = (np.arange(len(signal))+start) % len(buf)
    buf[idx,0] += signal*gain*np.sqrt((1-pan)/2)
    buf[idx,1] += signal*gain*np.sqrt((1+pan)/2)

def save(name, buf, peak=.80):
    buf = buf.copy()
    # Circular delay keeps the loop boundary continuous.
    for delay, gain in [(.083,.13),(.167,.10),(.293,.07)]:
        buf += np.roll(buf[:,::-1], int(delay*SR), axis=0)*gain
    buf *= peak/max(1e-9, np.max(np.abs(buf)))
    with wave.open(str(OUT/(name+".wav")), "wb") as f:
        f.setnchannels(2); f.setsampwidth(2); f.setframerate(SR)
        f.writeframes((np.clip(buf,-1,1)*32767).astype("<i2").tobytes())

def music(name, bpm, root, battle):
    beat = 60/bpm
    buf = np.zeros((int(round(32*beat*SR)),2))
    chords = [0, 5, 3, 4, 0, 2, 5, 4]
    melody = [0,3,4,2,1,4,5,3, 4,2,0,1,3,5,4,1]
    for bar, degree in enumerate(chords):
        base = root + SCALE[degree]
        for n, interval in enumerate([0, 3 if degree in (0,2,5) else 4, 7]):
            add(buf, tone(base+interval,4*beat,"pad"),bar*4*beat,.11, (n-1)*.55)
        for step in range(4 if battle else 2):
            t = bar*4*beat + step*(beat if battle else 2*beat)
            add(buf,tone(base-12, min(beat*.85,1.0),"pluck"),t,.17,-.15)
        for step in range(2):
            degree2 = melody[bar*2+step]
            t = bar*4*beat + (1+step*2)*beat
            add(buf,tone(root+12+SCALE[degree2],1.3*beat,"bell"),t,.20,(-1)**step*.46)
        if battle:
            for step in range(4):
                t = np.arange(int(.18*SR))/SR
                drum = np.sin(2*np.pi*(72*t+42*(1-np.exp(-t*24))/24))*np.exp(-t*24)
                add(buf,drum,(bar*4+step)*beat,.20 if step%2==0 else .10)
    save(name,buf)

music("music-bastion-tides-v02",96,50,False)
music("music-expedition-current-v01",112,45,True)
music("music-summon-aurora-v01",88,53,False)

def scale_pitch(degree, scale):
    octave, step = divmod(degree, len(scale))
    return octave*12 + scale[step]

def regional_music(name, bpm, root, scale, chords, melody, pad_gain, bell_gain, bass_gain, drum_gain):
    """Eight-bar battle loop with a regional mode, pulse and harmonic profile."""
    beat=60/bpm
    buf=np.zeros((int(round(32*beat*SR)),2))
    for bar,degree in enumerate(chords):
        chord=[root+scale_pitch(degree+offset,scale) for offset in (0,2,4)]
        for voice,midi in enumerate(chord):
            add(buf,tone(midi,4*beat,"pad"),bar*4*beat,pad_gain,(voice-1)*.55)
        bass=root+scale_pitch(degree-7,scale)
        for step in range(4):
            at=bar*4*beat+step*beat
            add(buf,tone(bass,min(beat*.8,1.0),"pluck"),at,bass_gain,-.18)
        for step in range(2):
            degree2=melody[bar*2+step]
            if degree2<0: continue
            at=bar*4*beat+(1+step*2)*beat
            add(buf,tone(root+12+scale_pitch(degree2,scale),1.35*beat,"bell"),
                at,bell_gain,(-1)**step*.48)
        if drum_gain>0:
            for step in range(4):
                t=np.arange(int(.18*SR))/SR
                drum=np.sin(2*np.pi*(72*t+42*(1-np.exp(-t*24))/24))*np.exp(-t*24)
                accent=1.0 if step in (0,2) else .48
                add(buf,drum,(bar*4+step)*beat,drum_gain*accent)
    save(name,buf)

# Crystal arpeggios for the suspended needle islands.
regional_music("music-expedition-needles-v01",104,52,
    [0,2,4,7,9,12,14],[0,5,4,3,0,2,5,4],
    [4,5,3,1,2,4,6,5,4,2,1,3,4,6,3,1],.105,.25,.12,.045)
# A clipped, tritone-rich pulse for the ion storm around the crown.
regional_music("music-expedition-storm-v01",120,45,
    [0,1,5,6,7,8,12,13],[0,3,5,0,6,4,3,5],
    [0,3,5,2,6,4,1,5,0,2,6,3,5,1,4,0],.10,.17,.18,.18)
# Slow, open fifths and widely spaced pearls for the spiral observatory.
regional_music("music-expedition-spiral-v01",88,57,
    [0,2,4,7,9,12,14],[0,4,1,5,0,3,4,1],
    [4,-1,5,-1,2,4,-1,6,5,-1,3,-1,1,4,-1,2],.15,.28,.085,.025)

def ambience(name, seed, low, high, tonal, air_gain, tone_gain):
    """Create a soft, seamless regional atmosphere without external samples."""
    sr=22050
    duration=24
    count=sr*duration
    rng=np.random.default_rng(seed)
    freq=np.fft.rfftfreq(count,1/sr)

    def colored_noise(low_cut,high_cut,slope):
        phase=rng.uniform(0,2*np.pi,len(freq))
        magnitude=np.zeros_like(freq)
        band=(freq>=low_cut)&(freq<=high_cut)
        magnitude[band]=1/np.maximum(freq[band],low_cut)**slope
        spectrum=magnitude*np.exp(1j*phase)
        spectrum[0]=0
        noise=np.fft.irfft(spectrum,n=count)
        return noise/max(1e-9,np.sqrt(np.mean(noise*noise)))

    t=np.arange(count)/sr
    slow=1+.24*np.sin(2*np.pi*t/duration)+.09*np.sin(4*np.pi*t/duration+.8)
    left=colored_noise(low,high,.47)*slow*air_gain
    right=colored_noise(low,high,.47)*slow*air_gain
    for i,(hz,gain,pan) in enumerate(tonal):
        phase=rng.uniform(0,2*np.pi)
        signal=np.sin(2*np.pi*hz*t+phase)*(1+.16*np.sin(2*np.pi*(i+1)*t/duration+phase*.3))
        left+=signal*tone_gain*gain*np.sqrt((1-pan)/2)
        right+=signal*tone_gain*gain*np.sqrt((1+pan)/2)

    stereo=np.stack([left,right],axis=1)
    stereo*=.26/max(1e-9,np.max(np.abs(stereo)))
    with wave.open(str(OUT/(name+".wav")),"wb") as f:
        f.setnchannels(2); f.setsampwidth(2); f.setframerate(sr)
        f.writeframes((np.clip(stereo,-1,1)*32767).astype("<i2").tobytes())

# Low, distant sound beds stay behind the score and share its volume control.
ambience("ambience-bastion-v01",1201,55,900,[(72,.8,-.4),(108,.35,.5)],.42,.13)
ambience("ambience-needles-v01",1202,300,2600,[(432,.7,-.5),(648,.4,.6)],.31,.12)
ambience("ambience-storm-v01",1203,35,520,[(54,.9,-.4),(81,.5,.4)],.56,.15)
ambience("ambience-spiral-v01",1204,90,1200,[(162,.7,-.5),(243,.45,.5)],.33,.16)

def cue(name, notes, spacing, duration, voice="bell"):
    buf=np.zeros((int((len(notes)*spacing+duration+1)*SR),2))
    for i, midi in enumerate(notes):
        add(buf,tone(midi,duration,voice),i*spacing,.7,(i%3-1)*.42)
    save(name,buf)

cue("combat-wave-arrival-v01",[50,57,62,69],.13,.85)
cue("combat-defeat-v01",[57,53,50,45],.20,1.1,"pad")
cue("combat-fracture-v01",[62,61,57],.065,.55,"pluck")
cue("combat-initiative-v01",[67,74,79],.08,.55)
