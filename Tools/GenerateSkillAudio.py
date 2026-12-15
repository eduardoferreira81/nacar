"""Original synthesized cues for Nácar skills. Requires numpy."""
from pathlib import Path
import wave
import numpy as np

OUT = Path(__file__).resolve().parents[1] / "Assets/Resources/Audio"
SR = 44100

# Base pitch, pitch movement, harmonic spacing, noise, number of attacks.
PROFILES = {
    "strike": (210, -130, 1.51, .18, 1),
    "barrier": (155, 25, 2.00, .02, 2),
    "heal-single": (523, 75, 2.01, .01, 3),
    "heal-team": (392, 90, 1.50, .02, 4),
    "relay-heal": (440, 120, 2.50, .02, 3),
    "sweep": (180, -100, 1.75, .28, 2),
    "double-strike": (270, -160, 1.52, .16, 2),
    "drag-strike": (240, -190, 1.33, .10, 2),
    "recoil-strike": (115, 150, 1.70, .24, 2),
    "fracture-strike": (103, 75, 2.71, .38, 3),
    "mark-strike": (610, -65, 1.41, .04, 2),
    "heavy-strike": (72, 95, 1.93, .32, 1),
    "resonance-strike": (220, 55, 1.50, .03, 4),
    "tempo-strike": (294, -60, 2.00, .08, 3),
    "ward-strike": (175, 35, 2.02, .12, 2),
}


def synth(profile, index):
    pitch, sweep, ratio, noise, attacks = PROFILES[profile]
    rng = np.random.default_rng(9100 + index)
    duration = .78 + .045 * attacks
    t = np.arange(int(duration * SR)) / SR
    stereo = np.zeros((len(t), 2))
    for k in range(attacks):
        local = t - k * .075
        active = local >= 0
        u = np.maximum(local, 0)
        frequency = pitch * (1 + .045 * k)
        phase = 2 * np.pi * (frequency * u + sweep * (1 - np.exp(-u * 12)) / 12)
        tone = np.sin(phase) + .46 * np.sin(phase * ratio) * np.exp(-u * 3)
        tone += .20 * np.sin(phase * ratio * 2.03) * np.exp(-u * 7)
        grit = rng.standard_normal(len(t))
        grit = np.diff(grit, prepend=0) * noise * np.exp(-u * 24)
        envelope = active * np.minimum(u * 230, 1) * np.exp(-u * 6)
        signal = (tone + grit) * envelope
        pan = 0 if attacks == 1 else (k / (attacks - 1) - .5) * .9
        stereo[:, 0] += signal * np.sqrt((1 - pan) / 2)
        stereo[:, 1] += signal * np.sqrt((1 + pan) / 2)
    stereo *= np.minimum((duration - t) * 18, 1)[:, None]
    stereo *= .62 / max(np.max(np.abs(stereo)), 1e-8)
    return stereo


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    for index, profile in enumerate(PROFILES):
        samples = synth(profile, index)
        with wave.open(str(OUT / ("skill-" + profile + "-v03.wav")), "wb") as f:
            f.setnchannels(2)
            f.setsampwidth(2)
            f.setframerate(SR)
            f.writeframes((samples * 32767).astype("<i2").tobytes())


if __name__ == "__main__":
    main()
