"""Makes the soft paper rustles of picking up trash: python tools/audio/paper_pick.py (writes PaperPick_1-3.wav)."""
import random, math, struct, wave, os
SR = 44100
OUT = os.path.dirname(os.path.abspath(__file__)) + '/../../Assets/_Project/Audio/Sounds/'

def write(name, seed):
    r = random.Random(seed); n = int(SR * 0.26); out = []
    lp1 = lp2 = prev = 0.0
    for i in range(n):
        t = i / SR
        # Soft crinkle: noise with a few gentle grains, band-limited and quickly faded.
        grain = 1.0 + 1.5 * (r.random() < 0.004)
        x = (r.random() * 2 - 1) * grain
        lp1 += (x - lp1) * 0.35; lp2 += (lp1 - lp2) * 0.35
        hp = lp2 - prev; prev = lp2
        env = min(1, t / 0.012) * math.exp(-t / 0.06)
        # A soft, low thump as it lands in the sack.
        thump = math.sin(2 * math.pi * (150 - 120 * t) * t) * math.exp(-t / 0.035) * min(1, t / 0.004) * 0.35
        out.append(hp * env * 1.6 + thump)
    peak = max(abs(v) for v in out); out = [v / peak * 0.6 for v in out]
    with wave.open(OUT + name, 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes(b''.join(struct.pack('<h', int(v * 32767)) for v in out))

for k in range(3):
    write(f'PaperPick_{k + 1}.wav', 11 + k)
