"""Synthesize original short footsteps for Nácar's regional surfaces."""
from pathlib import Path
import wave
import numpy as np

OUT = Path(__file__).resolve().parents[1] / 'Assets/Resources/Audio'
SR = 44100

for name, seed, pitch, grit in [('pearlstone', 31, 105, .38), ('slate', 47, 78, .65), ('storm', 63, 92, .48)]:
    rng = np.random.default_rng(seed)
    t = np.arange(int(.24 * SR)) / SR
    noise = rng.normal(0, 1, len(t))
    grain = np.convolve(noise, np.ones(5) / 5, mode='same')
    impact = np.sin(2 * np.pi * (pitch*t + 45*(1-np.exp(-t*45))/45)) * np.exp(-t*32)
    scrape = grain * np.exp(-t*22) * np.minimum(t*200, 1)
    y = impact + grit*scrape
    y *= np.minimum(t*400, 1) * np.minimum((.24-t)*35, 1)
    y *= .48 / max(abs(y))
    OUT.mkdir(parents=True, exist_ok=True)
    with wave.open(str(OUT / f'travel-step-{name}-v01.wav'), 'wb') as f:
        f.setnchannels(1); f.setsampwidth(2); f.setframerate(SR)
        f.writeframes((y*32767).astype('<i2').tobytes())
