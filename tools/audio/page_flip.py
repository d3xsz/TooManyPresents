"""Makes the page turns of the collection book: python tools/audio/page_flip.py (writes PageFlip_1-3.wav)."""
import random, math, struct, wave, os
SR = 44100
OUT = os.path.dirname(os.path.abspath(__file__)) + '/../../Assets/_Project/Audio/Sounds/'


def write(name, seed, length):
    r = random.Random(seed)
    n = int(SR * length)
    out = []
    low = band = 0.0
    for i in range(n):
        t = i / SR
        p = t / length
        x = r.random() * 2 - 1
        # A swish: the page cuts the air faster in the middle, so the noise gets brighter there.
        cut = 0.06 + 0.32 * math.sin(math.pi * min(1.0, p * 1.15))
        low += (x - low) * cut
        high = x - low
        band += (high - band) * 0.5
        swish = band * math.sin(math.pi * min(1.0, p * 1.1)) ** 1.6
        # Small crinkles of the paper while it bends.
        crinkle = (r.random() * 2 - 1) * (r.random() < 0.02) * 0.6 * (1 - p)
        # The page lands: a soft flap near the end.
        land = max(0.0, t - length * 0.78)
        flap = (r.random() * 2 - 1) * math.exp(-land / 0.018) * (land > 0) * 0.9
        thump = math.sin(2 * math.pi * 110 * land) * math.exp(-land / 0.03) * (land > 0) * 0.4
        out.append(swish + crinkle + flap * 0.5 + thump)
    fade = int(SR * 0.01)
    for i in range(fade):
        out[-1 - i] *= i / fade
    peak = max(abs(v) for v in out)
    out = [v / peak * 0.55 for v in out]
    with wave.open(OUT + name, 'wb') as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(b''.join(struct.pack('<h', int(v * 32767)) for v in out))


for k, length in enumerate((0.42, 0.38, 0.46)):
    write(f'PageFlip_{k + 1}.wav', 31 + k, length)
