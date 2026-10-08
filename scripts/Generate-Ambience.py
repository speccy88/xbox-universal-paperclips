"""Synthesize original, seamless game ambience. No external audio assets."""
from pathlib import Path
import math, random, struct, wave
folder=Path(__file__).resolve().parents[1]/'UniversalPaperclipsXbox/Assets'
rate=22050; seconds=8
for name,cold in [('industry',False),('autonomous',True)]:
    rng=random.Random(92 if cold else 41); frames=[]
    for i in range(rate*seconds):
        t=i/rate
        base=.14*math.sin(2*math.pi*(48 if cold else 60)*t)
        harmonic=.035*math.sin(2*math.pi*(96 if cold else 180)*t)
        pulse=(.5+.5*math.sin(2*math.pi*(2 if cold else 3)*t))**14
        texture=(rng.random()*2-1)*pulse*.09
        chime=.035*math.sin(2*math.pi*(192 if cold else 360)*t)*pulse
        # Fade only stochastic texture at loop edges; periodic tones remain phase-continuous.
        envelope=min(1,t/.05,(seconds-t)/.05)
        value=base+harmonic+(texture+chime)*envelope
        frames.append(struct.pack('<h',int(max(-1,min(1,value))*32767)))
    with wave.open(str(folder/(name+'.wav')),'wb') as out:
        out.setnchannels(1);out.setsampwidth(2);out.setframerate(rate);out.writeframes(b''.join(frames))
print('Generated two original 8-second ambient loops.')
