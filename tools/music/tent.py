"""Original score, ambience and stage effects for Madame Tarantella's tent.

python tools/music/tent.py
"""
import numpy as np
from scipy.signal import butter, sosfilt

from compose import RATE, Score, loop, noise, reverb, rng, save

ACCORDION, CLARINET, PIZZICATO, CONTRABASS, TAIKO, STRINGS, CELESTA = 21, 71, 45, 43, 116, 48, 8


def low(audio, cutoff, order=2):
    return sosfilt(butter(order, cutoff, "low", fs=RATE, output="sos"), audio, axis=0)


def stereo(audio, shift=700):
    return np.stack([audio, np.roll(audio, shift)], 1)


def seamless(audio, seconds, fade=3):
    """Crossfades the extra tail into the start so an ambience repeats without a seam."""
    ramp = np.linspace(0, 1, fade * RATE)[:, None]
    body = audio[: seconds * RATE].copy()
    body[: len(ramp)] = body[: len(ramp)] * np.sqrt(ramp) + audio[seconds * RATE: (seconds + fade) * RATE] * np.sqrt(1 - ramp)
    return body


def tarantella():
    """D minor, 6/8: a tarantella slowed until it stops being a dance. The Intruder's semitone creeps into the middle."""
    step = .27
    bar = step * 6
    score = Score()
    chords = {"Dm": (38, [62, 65, 69]), "Gm": (43, [62, 67, 70]), "A": (45, [61, 64, 69]), "Bb": (46, [62, 65, 70]),
              "Eb": (39, [63, 67, 70]), "F": (41, [60, 65, 69]), "C": (36, [60, 64, 67])}
    form = ["Dm", "Dm", "Gm", "A", "Dm", "Bb", "Eb", "A", "Dm", "Gm", "C", "F", "Bb", "Eb", "A", "A",
            "Gm", "Dm", "Eb", "Dm", "Gm", "Dm", "Eb", "A", "Dm", "Dm", "Gm", "A", "Bb", "Eb", "A", "Dm"]
    for index, name in enumerate(form):
        root, tones = chords[name]
        now, strange = index * bar, 16 <= index < 24
        score.note(CONTRABASS, now, step * 2.2, root, 78)
        score.note(CONTRABASS, now + step * 3, step * 2, root + (7 if name != "Eb" else 6), 58)
        for beat in (1, 2, 4, 5):
            if strange and beat in (2, 5):
                continue
            for tone in tones:
                score.note(PIZZICATO, now + beat * step, step * .7, tone, 46 if beat in (1, 4) else 36)
        score.note(TAIKO, now, step * 2, 50, 52)
        if index % 2:
            score.note(TAIKO, now + step * 4, step, 55, 34)
            score.note(TAIKO, now + step * 5, step, 55, 40)
        if strange or index >= 28:
            for tone in tones:
                score.note(STRINGS, now, bar * 1.03, tone, 44)
    theme = [(0, 1, 69), (1, 1, 70), (2, 1, 69), (3, 1, 68), (4, 1, 69), (5, 1, 74), (6, 3, 77), (9, 1, 76), (10, 1, 74), (11, 1, 72),
             (12, 1, 70), (13, 1, 72), (14, 1, 70), (15, 1, 69), (16, 1, 70), (17, 1, 74), (18, 4, 73), (22, 2, 69),
             (24, 1, 69), (25, 1, 70), (26, 1, 69), (27, 1, 68), (28, 1, 69), (29, 1, 74), (30, 3, 77), (33, 3, 74),
             (36, 2, 75), (38, 1, 74), (39, 2, 70), (41, 1, 67), (42, 5, 69)]
    for offset, player, velocity in ((0, ACCORDION, 58), (24 * 6, ACCORDION, 58), (24 * 6, CLARINET, 48)):
        for start, length, pitch in theme:
            score.note(player, (offset + start) * step, length * step * .95, pitch - (12 if player == CLARINET else 0), velocity)
    answer = [(0, 3, 74), (3, 3, 69), (6, 2, 70), (8, 1, 69), (9, 3, 67), (12, 3, 72), (15, 3, 67), (18, 5, 69), (24, 3, 74), (27, 3, 70),
              (30, 2, 67), (32, 1, 70), (33, 3, 75), (36, 5, 73), (42, 5, 69)]
    for start, length, pitch in answer:
        score.note(CLARINET, (48 + start) * step, length * step, pitch, 62)
    for start, pitch in ((96, 81), (99, 80), (102, 77), (108, 79), (111, 80), (114, 77), (120, 81), (123, 80), (126, 74), (132, 79), (135, 80), (138, 76)):
        score.note(CELESTA, start * step, step * 4, pitch, 56)
        score.note(ACCORDION, start * step, step * 2.8, pitch - 24, 34)
    seconds = len(form) * bar
    wet = reverb(score.render(seconds + 3, {ACCORDION: (-.25, .40), CLARINET: (.3, .38), PIZZICATO: (.15, .30), CONTRABASS: (0, .50),
                                             TAIKO: (-.1, .34), STRINGS: (0, .24), CELESTA: (.5, .24)}), 2.0, .26)
    save("music_tent", loop(wet, seconds), .6)
    save("music_tent_far", loop(low(wet.mean(axis=1, keepdims=True).repeat(2, 1), 520), seconds), .5)


def ambience():
    seconds, total = 40, 43
    clock = np.arange(int(total * RATE)) / RATE
    # Outside: crickets, a breath of wind and a generator working too hard
    motor = sum(a * np.sin(2 * np.pi * 29.5 * k * clock + .5 * np.sin(clock * 1.7 + k)) for k, a in ((1, .5), (2, 1), (3, .5), (4, .35), (6, .2), (9, .1)))
    motor = low(motor * (1 + .25 * np.sign(np.sin(2 * np.pi * 29.5 * clock))) + noise(total, 120, 900) * .5, 700) * .055
    wind = noise(total, 200, 900) * (.5 + .5 * np.sin(2 * np.pi * clock / 13.4)) ** 2 * .05
    left, right = motor * .5 + wind, motor + np.roll(wind, 4100)
    for index in range(7):
        pitch, rate, pan, phase = rng.uniform(3900, 4900), rng.uniform(1.5, 2.6), rng.uniform(0, 1), rng.uniform(0, 1)
        beat = (clock * rate + phase) % 1
        chirp = np.sin(2 * np.pi * pitch * clock) * (beat < .30) * np.sin(np.pi * np.clip(beat / .30, 0, 1)) * (.5 + .5 * np.sign(np.sin(2 * np.pi * 34 * clock)))
        chirp *= .012 * (.6 + .4 * np.sin(clock * .2 + index))
        left += chirp * (1 - pan)
        right += chirp * pan
    save("amb_field", seamless(np.stack([left, right], 1), seconds), .5)
    # Inside: breathing canvas, creaking rope, candles, and the machine asleep under the floor
    cloth = noise(total, 90, 500) * (.5 + .5 * np.sin(2 * np.pi * clock / 6.7 + np.sin(clock / 2.6))) ** 3 * .14
    hum = low(np.sin(2 * np.pi * 59 * clock) + .4 * np.sin(2 * np.pi * 88.5 * clock), 300) * .022
    left, right = cloth + hum, np.roll(cloth, 5200) + hum
    for _ in range(9):
        at, size = rng.integers(0, len(clock) - 40000), 26000
        t = np.arange(size) / RATE
        creak = np.sin(2 * np.pi * np.cumsum(170 + 50 * np.sin(t * 9 + rng.uniform(0, 6))) / RATE) * np.sin(np.pi * t / t[-1]) ** 2 * (.5 + .5 * np.sign(np.sin(2 * np.pi * 38 * t)))
        side = rng.uniform(.2, .8)
        left[at: at + size] += low(creak, 900) * .05 * side
        right[at: at + size] += low(creak, 900) * .05 * (1 - side)
    for _ in range(70):
        at, size = rng.integers(0, len(clock) - 3000), rng.integers(60, 500)
        crack = rng.normal(size=size) * np.exp(-np.linspace(0, 9, size)) * rng.uniform(.01, .06)
        left[at: at + size] += crack
        right[at: at + size] += crack * .6
    save("amb_tent", seamless(np.stack([left, right], 1), seconds), .5)


def sheet(seconds, strikes):
    """A hanging sheet of iron: dense, bending modes that bloom after each shake."""
    t = np.arange(int(seconds * RATE)) / RATE
    out = np.zeros(len(t))
    for at, force in strikes:
        s = np.clip(t - at, 0, None)
        env = (1 - np.exp(-s * 22)) * np.exp(-s * 1.7) * (t >= at) * force
        wobble = 1 + .035 * np.sin(2 * np.pi * 3.1 * s) * np.exp(-s)
        phase = 2 * np.pi * np.cumsum(wobble) / RATE
        for _ in range(46):
            f = 46 * rng.uniform(1, 11) ** 1.35
            out += np.sin(phase * f + rng.uniform(0, 6.3)) * env * np.exp(-s * f / 900) / (1 + f / 260) * rng.uniform(.4, 1)
        out += low(rng.normal(size=len(t)), 700) * env * 2.2
    return out


def rumble(seconds, attack, release):
    t = np.arange(int(seconds * RATE)) / RATE
    shape = np.clip(t / attack, 0, 1) * np.clip((seconds - t) / release, 0, 1)
    pipe = np.sin(2 * np.pi * 34 * t) + .6 * np.sin(2 * np.pi * 51 * t + .6) + .5 * np.sin(2 * np.pi * 68.5 * t) + .22 * np.sin(2 * np.pi * 103 * t)
    return (pipe * (1 + .3 * np.sin(2 * np.pi * 5.3 * t)) + low(rng.normal(size=len(t)), 120) * 6) * shape


def rain(seconds):
    t = np.arange(int(seconds * RATE)) / RATE
    out = np.zeros(len(t))
    for at in rng.integers(0, len(t) - 700, int(seconds * 620)):
        size = rng.integers(90, 420)
        out[at: at + size] += np.sin(2 * np.pi * rng.uniform(1400, 5200) * t[:size]) * np.exp(-np.linspace(0, 8, size)) * rng.uniform(.1, .7)
    return (out + noise(seconds, 1200, 6000) * .10) * np.clip(t / .35, 0, 1) * np.clip((seconds - t) / .6, 0, 1)


def stage():
    t = np.arange(int(1.7 * RATE)) / RATE
    breath = noise(1.7, 160, 900) * np.sin(np.pi * np.clip(t / 1.5, 0, 1)) ** 2 + .5 * np.sin(2 * np.pi * np.cumsum(120 + 40 * t) / RATE) * np.exp(-((t - .25) / .16) ** 2) * .4
    save("sfx_bellows", reverb(stereo(breath), .5, .15), .5)
    t = np.arange(int(1.4 * RATE)) / RATE
    save("sfx_valve", reverb(stereo(noise(1.4, 2600, 9500) * np.exp(-t * 2.4) * np.clip(t / .05, 0, 1)), .4, .1), .35)
    save("sfx_rain", stereo(rain(2.4), 300), .35)
    save("sfx_pipe", stereo(rumble(3.0, .5, 1.4), 200), .8)
    save("sfx_sheet", reverb(stereo(sheet(3.6, ((0, 1), (.45, .7)))), 1.4, .2), .8)
    storm = np.zeros((int(9 * RATE), 2))

    def add(audio, at, gain):
        start = int(at * RATE)
        size = min(len(audio), len(storm) - start)
        storm[start: start + size] += audio[:size] / np.abs(audio).max() * gain
    add(stereo(rain(8.6), 300), 0, .16)
    add(stereo(rumble(7.6, 1.6, 2.6), 200), .5, .62)
    add(stereo(sheet(6.4, ((0, 1), (.7, .6), (1.1, .9), (2.6, .5))), 900), 2.0, .85)
    save("sfx_storm", reverb(storm, 2.2, .25)[: 9 * RATE], .92)
    far = np.zeros((int(6 * RATE), 2))
    far += low(stereo(rumble(6, 1.8, 3.2) / 6 + sheet(6, ((1.5, .5),)) / 14), 240)
    save("sfx_thunder_low", reverb(far, 2.0, .3)[: 6 * RATE], .6)
    t = np.arange(int(1.5 * RATE)) / RATE
    slide = 210 * np.exp(-t * 1.4) + 40
    sigh = np.sin(2 * np.pi * np.cumsum(slide) / RATE) * .4 * np.exp(-t * 2) + noise(1.5, 200, 1600) * np.exp(-t * 2.6)
    save("sfx_wheeze", reverb(stereo(sigh), .5, .15), .5)
    t = np.arange(int(.9 * RATE)) / RATE
    canvas = noise(.9, 180, 2600) * (np.sin(np.pi * t / .9) ** 2) * (.6 + .4 * np.sin(2 * np.pi * 7 * t))
    save("sfx_canvas", stereo(canvas), .42)
    grass = np.zeros(int(1.2 * RATE))
    for at in (.02, .55):
        size = int(.32 * RATE)
        s = np.arange(size) / RATE
        grass[int(at * RATE): int(at * RATE) + size] += noise(.32, 700, 5200)[:size] * np.sin(np.pi * s / .32) ** 2 + np.sin(2 * np.pi * 66 * s) * np.exp(-s * 30)
    save("sfx_grass", stereo(grass, 200), .4)
    lever = np.zeros(int(.4 * RATE))
    s = np.arange(int(.2 * RATE)) / RATE
    for at, pitch in ((0, 240), (.13, 150)):
        lever[int(at * RATE): int(at * RATE) + len(s)] += np.sin(2 * np.pi * pitch * s) * np.exp(-s * 45) + noise(.2, 900, 5000)[: len(s)] * np.exp(-s * 80) * .5
    save("sfx_lever", reverb(stereo(lever, 60), .4, .12), .5)


if __name__ == "__main__":
    tarantella()
    ambience()
    stage()
    print("SOUND_OK")
