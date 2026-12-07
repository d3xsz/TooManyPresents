"""Mixes the sounds of the game out of CC0 recordings (packs/, one/, music/) and synthesised bells.

Usage: python build_sounds.py <folder of the old sounds, for their loudness> <target folder> [names of single sounds]
Needs ffmpeg. All bells are in C major, like the music.
"""
import array, glob, math, os, random, subprocess, sys, wave

RATE = 44100
HERE = os.path.dirname(os.path.abspath(__file__))
OLD, OUT = sys.argv[1], sys.argv[2]
A, R, K, I, L, C = ("100-CC0-SFX_0", "RPGsounds_Kenney", "kenney_casino-audio", "kenney_interfaceSounds", "sfx_loops",
                    "coins_-_starninjas")
rng = random.Random(7)
cache = {}


def rec(pack, name, pitch=1.0, gain=1.0, start=0.0, length=None, fade=0.02, lowpass=None):
    """A recording with peak 1, without the silence at its start."""
    key = (pack, name, round(pitch, 4), lowpass)
    if key not in cache:
        folder = os.path.join(HERE, "packs", pack) if pack else os.path.join(HERE, "one")
        path = glob.glob(os.path.join(glob.escape(folder), "**", glob.escape(name) + ".*"), recursive=True)[0]
        filters = f"aresample={RATE},asetrate={int(RATE * pitch)},aresample={RATE}"
        if lowpass:
            filters += f",lowpass=f={lowpass}"
        raw = subprocess.run(["ffmpeg", "-v", "error", "-i", path, "-af", filters, "-ac", "1", "-ar", str(RATE), "-f", "f32le", "-"],
                             capture_output=True, check=True).stdout
        x = array.array("f", raw)
        peak = max(abs(v) for v in x)
        first = next(i for i, v in enumerate(x) if abs(v) > peak * 0.02)
        cache[key] = [v / peak for v in x[first:]]
    x = cache[key][int(start * RATE):]
    if length:
        x = x[:int(length * RATE)]
    n = min(len(x), int(fade * RATE))
    return [v * gain * min(1.0, (len(x) - i) / n) for i, v in enumerate(x)]


def note(name):
    return 440.0 * 2 ** (({"C": 0, "D": 2, "E": 4, "F": 5, "G": 7, "A": 9, "B": 11}[name[0]] + 12 * (int(name[1]) + 1) - 69) / 12)


def bell(name, gain=1.0, ring=1.0):
    """A glockenspiel: bars have partials at 1, 2.76 and 5.4, and the high ones die first."""
    f = note(name)
    tau = ring * 0.55 * math.sqrt(1000.0 / f)
    x = []
    for i in range(int(min(3.5, tau * 6) * RATE)):
        t = i / RATE
        p = 2 * math.pi * f * t
        v = math.sin(p) + 0.35 * math.sin(p * 1.004) * math.exp(-t / tau)
        v += 0.45 * math.sin(p * 2.756) * math.exp(-t * 3.5 / tau)
        if f * 5.404 < 16000:
            v += 0.2 * math.sin(p * 5.404) * math.exp(-t * 11 / tau)
        x.append(v * 0.6 * gain * math.exp(-t / tau) * min(1.0, t * 900))
    return x


def sleigh(gain=1.0):
    """One shake of sleigh bells."""
    parts = [(rng.uniform(3800, 10500), rng.uniform(0, 6.28), rng.uniform(14, 40), rng.uniform(0, 0.03)) for _ in range(16)]
    x = []
    for i in range(int(0.3 * RATE)):
        t = i / RATE
        x.append(gain * 0.16 * sum(math.sin(6.2832 * f * t + p) * math.exp(-(t - d) * k) for f, p, k, d in parts if t >= d))
    return x


def mix(*parts):
    """Parts are (seconds, samples)."""
    x = [0.0] * max(int(t * RATE) + len(p) for t, p in parts)
    for t, p in parts:
        s = int(t * RATE)
        for i, v in enumerate(p):
            x[s + i] += v
    return x


def room(x, wet=0.16, tail=0.5):
    """A small bright hall."""
    n = len(x) + int(tail * RATE)
    dry = x + [0.0] * (n - len(x))
    out = [0.0] * n
    for delay, back in ((1557, 0.74), (1617, 0.73), (1491, 0.75), (1422, 0.76)):
        buf, low, j = [0.0] * delay, 0.0, 0
        for i in range(n):
            v = buf[j]
            low += (v - low) * 0.6
            buf[j] = dry[i] + low * back
            out[i] += v
            j = (j + 1) % delay
    end = int(0.08 * RATE)
    return [(d + wet * o) * min(1.0, (n - i) / end) for i, (d, o) in enumerate(zip(dry, out))]


def run(names, step, gain=0.5, start=0.0, ring=0.7):
    return [(start + i * step, bell(n, gain, ring)) for i, n in enumerate(names)]


def coins(start, seconds, per_second, gain=0.3):
    """A shower that gets thinner."""
    parts = []
    for _ in range(int(seconds * per_second)):
        t = seconds * rng.random() ** 1.5
        parts.append((start + t, rec(C, f"coin.{rng.randint(1, 12)}", 2 ** rng.choice((0, 0.0833, 0.1667, 0.25)), gain * rng.uniform(0.4, 1) * (1 - 0.6 * t / seconds))))
    return parts


def shakes(start, count, step, gain=0.5):
    return [(start + i * step, sleigh(gain * (1 - 0.5 * i / count))) for i in range(count)]


def grind():
    """A loop of two seconds: a motor and the soft ratchet of slot reels, eight clicks a second."""
    n = 2 * RATE
    source = rec(L, "machine_08", 1.0, 0.5, fade=0.001)
    blend = int(0.25 * RATE)
    x = [source[i] if i >= blend else source[i] * i / blend + source[n + i] * (1 - i / blend) for i in range(n)]
    for k in range(16):
        click = rec(R, "metalClick", 1.15 if k % 4 else 0.95, 0.12 if k % 4 else 0.2, length=0.08, lowpass=3500)
        for i, v in enumerate(click):
            x[(k * n // 16 + i) % n] += v
    return x


def reels():
    """A loop of two seconds for turning reels: soft wooden taps, low enough not to annoy."""
    n = 2 * RATE
    source = rec(L, "machine_08", 1.3, 0.25, fade=0.001)
    blend = int(0.25 * RATE)
    x = [source[i] if i >= blend else source[i] * i / blend + source[n + i] * (1 - i / blend) for i in range(n)]
    for k in range(32):
        tap = rec(A, "wooden_02", 1.5 if k % 4 else 1.25, 0.3 if k % 4 else 0.45, length=0.06, lowpass=2600)
        for i, v in enumerate(tap):
            x[(k * n // 32 + i) % n] += v
    return x


C_RUN = ["C5", "E5", "G5", "C6", "E6", "G6", "C7"]
TRILL = ["C6", "E6"] * 8
SOUNDS = {
    "Grab": lambda: mix((0, rec(R, "cloth2", 1.1, 0.6)), (0.02, rec(R, "bookPlace1", 0.9, 0.8))),
    "Ribbon": lambda: mix((0, rec(R, "knifeSlice", 1.3, 0.5, length=0.3)), (0.01, rec(R, "clothBelt", 1.3, 0.8, length=0.35))),
    "Tear_1": lambda: rec(None, "paper_ripped_-_1"),
    "Tear_2": lambda: mix((0, rec(None, "paper_ripped_-_1", 0.84)), (0.03, rec(None, "paper_crushed_-_2", 1.1, 0.5, length=0.35))),
    "Tear_3": lambda: mix((0, rec(None, "paper_ripped_-_1", 1.18)), (0, rec(None, "paper_crushed_-_1", 1.0, 0.5, length=0.4))),
    "Tear_4": lambda: mix((0, rec(A, "paper_03", 1.0, 0.9)), (0.02, rec(None, "paper_ripped_-_1", 0.95, 0.6))),
    "Pop": lambda: mix((0, rec(A, "plop_01", 0.9, 0.8)), (0, rec(R, "bookOpen", 1.0, 0.7)), (0.03, rec(None, "paper_crushed_-_2", 1.0, 0.35, length=0.4))),
    "Snip": lambda: rec(None, "hair_scissors_01"),
    "Sparkle": lambda: room(mix(*run(["E6", "G6", "C7", "E7"], 0.035, 0.4, ring=0.5))),
    "Thud": lambda: mix((0, rec(R, "bookPlace2", 0.75, 0.9)), (0, rec(A, "wooden_01", 0.6, 0.3, lowpass=900))),
    "Clonk": lambda: mix((0, rec(A, "metal_02", 0.9, 0.8)), (0.01, rec(K, "chip-lay-1", 1.0, 0.5))),
    "Fill": lambda: mix((0, rec(A, "metal_02", 0.9, 0.6, length=0.24, fade=0.1)), (0, rec(C, "coin.5", 1.0, 0.45, length=0.3, fade=0.12)), (0.01, bell("C5", 0.6, 0.14)), (0, rec(R, "bookPlace1", 0.8, 0.4))),
    "Pay": lambda: room(mix((0, rec(A, "metal_11", 0.8, 0.3)), *run(C_RUN, 0.06), *shakes(0.36, 3, 0.12), (0.42, bell("E6", 0.4)), *coins(0.25, 1.4, 16))),
    "BigPay": lambda: room(mix((0, rec(A, "metal_11", 0.7, 0.4)), *run(C_RUN, 0.06), *run(["G5", "C6", "E6", "G6"] * 4, 0.075, 0.35, 0.45), *shakes(0.4, 12, 0.15),
                               *[(1.7, bell(n, 0.4, 1.3)) for n in ("C5", "G5", "C6", "E6", "G6", "C7")], (0.3, rec(None, "gold_sack", 1.0, 0.4)), *coins(0.3, 3.0, 20))),
    "Grind": grind,
    "Reels": reels,
    "ReelStop": lambda: room(mix((0, rec(R, "metalLatch", 0.8, 0.5, length=0.2)), (0, rec(A, "wooden_01", 0.8, 0.6)), (0.01, bell("C5", 0.55, 0.35))), 0.1, 0.25),
    "Lever": lambda: mix((0, rec(R, "metalLatch", 0.75, 0.8)), (0.1, rec(A, "metal_02", 0.8, 0.5, length=0.25, fade=0.1)), (0.1, rec(R, "bookPlace2", 0.8, 0.5)), (0.16, rec(K, "chip-lay-1", 1.0, 0.4))),
    "StarJingle": lambda: room(mix(*run(["G5", "C6", "E6", "G6", "E6", "G6", "C7"], 0.075), *shakes(0.1, 8, 0.11))),
    "Buy": lambda: room(mix((0, rec(R, "metalLatch", 1.0, 0.5)), (0.05, rec(R, "handleCoins2", 1.1, 0.5)), (0.07, bell("E6", 0.5)), (0.14, bell("C7", 0.6)))),
    "ElfArrives": lambda: room(mix(*run(["C6", "G5", "E6", "C6", "G6"], 0.1, 0.45), *shakes(0, 6, 0.1))),
    "GoldenBell": lambda: room(mix((0, bell("C5", 0.7, 2.5)), (0, bell("C6", 0.3, 2.0)), (0, bell("G6", 0.12, 1.5))), 0.22, 0.8),
    "GoldenRibbon": lambda: room(mix((0, rec(R, "knifeSlice", 1.3, 0.3)), *run(["C6", "G6", "C7"], 0.1, 0.5))),
    "GoldenAppear": lambda: room(mix(*run(["C5", "D5", "E5", "G5", "A5", "C6", "D6", "E6", "G6", "C7"], 0.085, 0.45, ring=1.0), *shakes(0.85, 5, 0.12)), 0.22, 0.8),
    "GoldenOpen": lambda: room(mix((0, rec(None, "paper_ripped_-_1", 0.8, 0.5)), *run(C_RUN, 0.07, 0.45, 0.1), *[(0.7, bell(n, 0.45, 2.0)) for n in ("C5", "E5", "G5", "C6", "E6")],
                                   *shakes(0.7, 12, 0.14), *coins(0.7, 2.2, 12, 0.2)), 0.22, 0.8),
    "GoldenToy": lambda: room(mix(*run(TRILL, 0.055, 0.4, ring=0.35), *run(C_RUN, 0.05, 0.4, 0.85), *[(1.25, bell(n, 0.42, 1.6)) for n in ("C5", "G5", "C6", "E6", "G6")],
                                  *shakes(0.9, 12, 0.13), *coins(1.1, 2.0, 18))),
    "DoorOpens": lambda: room(mix((0, rec(A, "key_open_01", 1.0, 0.5)), (0.3, rec(R, "creak1", 0.55, 0.7)), (1.2, rec(R, "creak2", 0.5, 0.6)), (2.4, rec(R, "doorOpen_2", 0.7, 0.7))), 0.2, 0.8),
    "ComboNote": lambda: room(mix((0, bell("C5", 0.8, 0.5)), (0, rec(A, "wooden_02", 1.4, 0.12, length=0.05))), 0.1, 0.25),
    "Boom": lambda: mix((0, rec(A, "explosion", 0.75)), (0, rec(A, "slam_02", 0.5, 0.6, lowpass=500)), (0.1, rec(None, "paper_crushed_-_1", 1.0, 0.25))),
    "Landing": lambda: mix((0, rec(A, "slam_01", 0.6, 0.9, lowpass=1500)), (0.02, rec(R, "bookPlace2", 0.6, 0.5)), (0.05, sleigh(0.2))),
    "Boing": lambda: rec(A, "spring_05"),
    "KeyFound": lambda: room(mix((0, rec(A, "key_open_02", 1.2, 0.4)), *run(["G6", "C7", "E7", "C7", "E7"], 0.07, 0.45, 0.04, 0.5))),
    "Unlock": lambda: mix((0, rec(A, "key_open_01", 1.0, 0.8)), (0.16, rec(R, "metalLatch", 0.9, 0.7)), (0.26, rec(K, "chips-collide-1", 0.8, 0.4))),
    "InnerBox": lambda: room(mix((0, rec(A, "plop_02", 1.1, 0.5)), *run(["E5", "G5", "C6"], 0.08, 0.45, 0.04))),
    "Deny": lambda: mix((0, rec(A, "wooden_03", 0.8, 0.5, lowpass=1200)), (0.0, rec(I, "error_008", 0.8, 0.5)), (0.11, rec(I, "error_008", 0.7, 0.5))),
    "Tick": lambda: mix((0, bell("C5", 0.5, 0.12)), (0, rec(I, "tick_002", 1.0, 0.3))),
    "WinSmall_1": lambda: room(mix(*run(["E6", "G6"], 0.07, 0.45, ring=0.5), (0.05, rec(C, "coin.2", 1.0, 0.2))), 0.12, 0.3),
    "WinSmall_2": lambda: room(mix(*run(["G5", "C6"], 0.07, 0.45, ring=0.5), (0.05, rec(C, "coin.6", 1.0, 0.2))), 0.12, 0.3),
    "WinSmall_3": lambda: room(mix(*run(["C6", "E6"], 0.07, 0.45, ring=0.5), (0.05, rec(C, "coin.7", 1.0, 0.2))), 0.12, 0.3),
    "WinMedium": lambda: room(mix(*run(["C6", "E6", "G6", "C7"], 0.065, 0.45), *shakes(0.2, 2, 0.1, 0.35), *coins(0.12, 0.5, 12, 0.28))),
    "WinBig": lambda: room(mix(*run(C_RUN, 0.055, 0.45), *run(["E6", "G6"] * 4, 0.06, 0.32, 0.42, 0.4), *[(0.92, bell(n, 0.36)) for n in ("C5", "G5", "C6", "E6", "C7")],
                               *shakes(0.4, 6, 0.12, 0.45), *coins(0.3, 1.3, 18))),
}
# New sounds are as loud as an old one that is heard in the same place.
LIKE = {"Reels": ("Grind", 0.6), "ReelStop": ("Clonk", 0.9), "Lever": ("Clonk", 1.0), "Fill": ("Clonk", 1.0), "BigPay": ("Pay", 1.15), "Tick": ("ComboNote", 0.5), "WinSmall_1": ("Buy", 0.5), "WinSmall_2": ("Buy", 0.5), "WinSmall_3": ("Buy", 0.5),
        "WinMedium": ("Buy", 0.75), "WinBig": ("StarJingle", 1.0), "GoldenToy": ("StarJingle", 1.1)}


def loudness(x):
    n = RATE // 20
    return max(math.sqrt(sum(v * v for v in x[i:i + n]) / n) for i in range(0, max(1, len(x) - n), n // 2))


def read(path):
    with wave.open(path) as w:
        return [v / 32768 for v in array.array("h", w.readframes(w.getnframes()))]


def finish(x, target):
    """Brings a sound to its loudness; peaks that are too high are rounded off. Cuts what nobody hears."""
    gain = min(target / loudness(x), 2.2 / max(abs(v) for v in x))
    x = [v * gain if abs(v * gain) < 0.6 else math.copysign(0.6 + 0.35 * math.tanh((abs(v * gain) - 0.6) / 0.35), v) for v in x]
    last = max(i for i, v in enumerate(x) if abs(v) > 0.004)
    n = min(last, int(0.1 * RATE))
    return [v * min(1.0, (last - i) / n) for i, v in enumerate(x[:last])]


ONLY = sys.argv[3:]
for name, make in SOUNDS.items():
    if ONLY and name not in ONLY:
        continue
    x = make()
    old, factor = LIKE.get(name, (name, 1.0))
    target = loudness(read(os.path.join(OLD, old + ".wav"))) * factor
    # A loop must keep its length.
    gain = target / loudness(x)
    x = [v * gain for v in x] if name in ("Grind", "Reels") else finish(x, target)
    with wave.open(os.path.join(OUT, name + ".wav"), "wb") as w:
        w.setparams((1, 2, RATE, 0, "NONE", ""))
        w.writeframes(array.array("h", (int(max(-1.0, min(1.0, v)) * 32767) for v in x)).tobytes())
    print(f"{name:14s} {len(x) / RATE:5.2f} s  peak {max(abs(v) for v in x):4.2f}  loudness {loudness(x):5.3f} of {target:5.3f}")

# The combo tune is a semitone too high for the bells.
for name, source, pitch in (("Music_Calm", "calm.wav", 0), ("Music_Beat", "combo.mp3", -1), ("Music_Storm", "storm.ogg", 0)):
    if ONLY and name not in ONLY:
        continue
    src = os.path.join(HERE, "music", source)
    speed = f"aresample={RATE},asetrate={round(RATE * 2 ** (pitch / 12))},aresample={RATE}"
    info = subprocess.run(["ffmpeg", "-hide_banner", "-i", src, "-af", "ebur128", "-f", "null", "-"], capture_output=True, text=True, errors="replace").stderr
    lufs = float(info.rsplit("I:", 1)[1].split("LUFS")[0])
    target = {"Music_Calm": -21.0, "Music_Beat": -20.0, "Music_Storm": -18.0}[name]
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", src, "-af", f"{speed},volume={target - lufs}dB", "-ac", "2", "-ar", str(RATE),
                    "-c:a", "pcm_s16le", "-bitexact", os.path.join(OUT, name + ".wav")], check=True)
    print(name, lufs, "->", target)
