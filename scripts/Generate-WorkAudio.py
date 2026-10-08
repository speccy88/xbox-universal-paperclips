"""Original deterministic synthesis; no recordings, external samples or paid assets."""
from pathlib import Path
import math, random, struct, wave

root = Path(__file__).resolve().parents[1] / 'UniversalPaperclipsXbox' / 'Assets'
rate = 22050
for name, seconds in [('workshop', 8), ('haul', 8), ('people', 8), ('milestone', 1.1), ('delivery', .4), ('build', .7)]:
    rng = random.Random(140 + len(name)); data = bytearray()
    for i in range(round(seconds * rate)):
        t = i / rate; edge = min(1, t / .025, (seconds - t) / .025)
        noise = rng.uniform(-1, 1)
        if name == 'workshop':
            strike = math.exp(-35 * (t % .5))
            v = .11 * math.sin(2 * math.pi * 96 * t) + strike * (.14 * noise + .09 * math.sin(2 * math.pi * 360 * t))
        elif name == 'haul':
            v = (.08 * math.sin(2 * math.pi * 42 * t) + .025 * noise) * (.5 + .5 * math.sin(2 * math.pi * .25 * t))
        elif name == 'people':
            # Nonverbal, filtered tonal texture: evokes presence without pretending to be speech.
            v = .05 * math.sin(2 * math.pi * 220 * t) * (.5 + .5 * math.sin(2 * math.pi * .5 * t)) + .035 * math.sin(2 * math.pi * 330 * t) * (.5 + .5 * math.sin(2 * math.pi * .375 * t))
        elif name == 'milestone':
            v = sum(.09 * math.sin(2 * math.pi * f * t) * math.exp(-4 * max(0, t - start)) for f, start in [(261.63, 0), (329.63, .15), (392, .3)] if t >= start)
        elif name == 'delivery':
            v = .13 * math.sin(2 * math.pi * (440 if t < .15 else 660) * t) * math.exp(-9 * t)
        else:
            v = (.19 * noise + .1 * math.sin(2 * math.pi * 120 * t)) * math.exp(-22 * (t % .25)) * math.exp(-3 * t)
        data.extend(struct.pack('<h', int(max(-.9, min(.9, v * edge)) * 32767)))
    with wave.open(str(root / (name + '.wav')), 'wb') as out:
        out.setparams((1, 2, rate, 0, 'NONE', 'not compressed')); out.writeframes(data)
print('Generated three bounded ambient layers and three event effects.')
