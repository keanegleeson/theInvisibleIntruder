"""Original score, ambience and effects for the Red Barn, plus the sound of a telephone call home.

python tools/music/barn.py
"""
import numpy as np

from compose import RATE, Score, loop, noise, reverb, rng, save
from tent import low, rain, rumble, seamless, stereo

BANJO, FIDDLE, STEEL, BASS, BLOCK, CELLO, HARMONIUM, CELESTA, PIZZICATO, STRINGS = 105, 110, 25, 32, 115, 42, 20, 8, 45, 48

CHORDS = {"Em": (40, [59, 64, 67]), "D": (38, [57, 62, 66]), "G": (43, [59, 62, 67]), "Bm": (35, [59, 62, 66]), "C": (36, [60, 64, 67]),
          "B": (35, [59, 63, 66]), "F": (41, [60, 65, 69]), "Am": (33, [57, 60, 64])}
FORM = ["Em", "Em", "D", "Bm", "Em", "G", "B", "Em", "Em", "G", "D", "Em", "C", "F", "B", "Em",
        "G", "D", "Am", "Em", "C", "F", "Em", "B", "Em", "Em", "D", "Bm", "C", "F", "B", "Em"]
REEL = [(0, 1.5, 71), (1.5, .5, 69), (2, 1, 67), (3, 1, 69), (4, 3, 71), (7, 1, 74), (8, 1.5, 76), (9.5, .5, 74), (10, 1, 71), (11, 1, 69), (12, 4, 66),
        (16, 1.5, 74), (17.5, .5, 72), (18, 1, 69), (19, 1, 66), (20, 3, 69), (23, 1, 66), (24, 2, 62), (26, 2, 66), (28, 4, 71),
        (32, 1.5, 71), (33.5, .5, 72), (34, 1, 71), (35, 1, 67), (36, 3, 74), (39, 1, 71), (40, 1.5, 71), (41.5, .5, 69), (42, 1, 66), (43, 1, 63), (44, 4, 64)]


def barn_dance():
    """E minor: a barn dance with nobody left to dance it. In the middle the hoofbeats stop sounding like a horse."""
    step = .29
    bar = 8 * step
    score = Score()
    for index, name in enumerate(FORM):
        root, tones = CHORDS[name]
        now, strange = index * bar, 16 <= index < 24
        score.note(BASS, now, step * 3, root, 74)
        score.note(BASS, now + 4 * step, step * 3, root + 7 - (12 if root > 40 else 0), 60)
        roll = [tones[0], tones[2], tones[1], tones[2] + (12 if index % 4 == 3 else 0), tones[0], tones[2], tones[1], tones[2]]
        for beat, pitch in enumerate(roll):
            if strange and beat % 2:
                continue
            score.note(BANJO, now + beat * step, step * 1.6, pitch, 50 if beat % 4 == 0 else 38)
        for beat in (2, 6):
            for k, tone in enumerate(tones):
                score.note(STEEL, now + beat * step + k * .014, step * 1.4, tone, 40)
        if strange:
            for beat in (0, 2, 4, 6):
                score.note(BLOCK, now + beat * step, .1, 46, 44)
            for tone in tones:
                score.note(STRINGS, now, bar * 1.02, tone, 40)
        elif index % 2:
            for beat in (0, .55, 1.1, 4, 4.55, 5.1):
                score.note(BLOCK, now + beat * step, .1, 43 if beat in (1.1, 5.1) else 50, 36 if beat in (1.1, 5.1) else 26)
    for offset in (0, 192):
        for start, length, pitch in REEL:
            score.note(FIDDLE, (offset + start * 1.0) * step, length * step * .96, pitch, 60)
    for start, length, pitch in ((64, 6, 71), (70, 2, 74), (72, 6, 71), (78, 2, 67), (80, 6, 69), (86, 2, 66), (88, 8, 67), (96, 6, 67), (102, 2, 72), (104, 8, 69), (112, 4, 66), (116, 4, 63), (120, 8, 64)):
        score.note(CELLO, start * step, length * step * .98, pitch - 12, 58)
    for start, pitch in ((128, 83), (132, 81), (136, 78), (144, 81), (148, 76), (160, 79), (164, 84), (168, 81), (172, 77), (180, 76), (184, 75)):
        score.note(CELESTA, start * step, step * 4, pitch, 48)
    seconds = len(FORM) * bar
    wet = reverb(score.render(seconds + 3, {BANJO: (-.3, .34), FIDDLE: (.25, .40), STEEL: (.4, .22), BASS: (0, .46), BLOCK: (-.1, .16), CELLO: (-.2, .36), CELESTA: (.5, .20), STRINGS: (0, .22)}), 2.0, .22)
    save("music_barn", loop(wet, seconds), .55)


def loft():
    """The same tune with the dance taken out: plucked strings, a held cello, and a semitone that will not settle."""
    step = .34
    score = Score()
    form = ["Em", "Em", "F", "Em", "C", "Am", "F", "B", "Em", "Em", "F", "Em", "G", "F", "B", "Em"]
    for index, name in enumerate(form):
        root, tones = CHORDS[name]
        now = index * 8 * step
        score.note(CELLO, now, 8 * step, root + (12 if root < 38 else 0), 58)
        for beat, pitch in ((0, tones[0]), (1.5, tones[2]), (3, tones[1]), (5, tones[2]), (6.5, tones[0] + 12)):
            score.note(PIZZICATO, now + beat * step, step, pitch, 44)
        for tone in tones:
            score.note(STRINGS, now, 8 * step * 1.02, tone, 34)
        if index % 2:
            for beat in (4, 4.5, 5):
                score.note(BLOCK, now + beat * step, .1, 40, 22)
    for start, length, pitch in REEL:
        if start < 32:
            score.note(CELESTA, (32 + start * 1.0) * step * 1.0, length * step, pitch + 12, 40)
    seconds = len(form) * 8 * step
    wet = reverb(score.render(seconds + 3, {CELLO: (-.2, .46), PIZZICATO: (.2, .30), STRINGS: (0, .26), CELESTA: (.4, .20), BLOCK: (-.3, .10)}), 2.6, .3)
    save("music_loft", loop(wet, seconds), .5)


def cellar():
    """Low, patient and rather polite: a harmonium two floors down."""
    step = .42
    score = Score()
    form = ["Em", "F", "Em", "B", "C", "F", "Am", "B"]
    for index, name in enumerate(form):
        root, tones = CHORDS[name]
        now = index * 8 * step
        for tone in tones:
            score.note(HARMONIUM, now, 7.8 * step, tone - 12, 40)
        score.note(CELLO, now, 7.8 * step, root, 56)
        score.note(PIZZICATO, now + 3 * step, step, tones[2], 38)
        score.note(PIZZICATO, now + 6 * step, step, tones[1], 34)
    for start, length, pitch in ((16, 3, 71), (19, 1, 69), (20, 4, 67), (24, 3, 66), (27, 1, 63), (28, 4, 64), (48, 3, 72), (51, 1, 71), (52, 4, 69), (56, 4, 66), (60, 4, 63)):
        score.note(CELLO, start * step, length * step, pitch - 12, 54)
    seconds = len(form) * 8 * step
    wet = reverb(low(score.render(seconds + 4, {HARMONIUM: (.1, .26), CELLO: (-.15, .5), PIZZICATO: (.35, .22)}), 2600), 3.2, .4)
    save("music_cellar", loop(wet, seconds), .5)


def crickets(clock, count):
    left, right = np.zeros(len(clock)), np.zeros(len(clock))
    for index in range(count):
        pitch, rate, pan, phase = rng.uniform(3700, 4800), rng.uniform(1.4, 2.5), rng.uniform(0, 1), rng.uniform(0, 1)
        beat = (clock * rate + phase) % 1
        chirp = np.sin(2 * np.pi * pitch * clock) * (beat < .3) * np.sin(np.pi * np.clip(beat / .3, 0, 1)) * (.5 + .5 * np.sign(np.sin(2 * np.pi * 33 * clock))) * .012 * (.6 + .4 * np.sin(clock * .2 + index))
        left += chirp * (1 - pan)
        right += chirp * pan
    return left, right


def scatter(left, right, make, count, gain):
    """Drops small sounds around the stereo field."""
    for _ in range(count):
        sound = make() * gain * rng.uniform(.4, 1)
        at, side = rng.integers(0, len(left) - len(sound)), rng.uniform(.15, .85)
        left[at: at + len(sound)] += sound * (1 - side)
        right[at: at + len(sound)] += sound * side


def creak():
    t = np.arange(int(.7 * RATE)) / RATE
    pitch = rng.uniform(130, 260)
    tone = np.sin(2 * np.pi * np.cumsum(pitch + 45 * np.sin(t * 8 + rng.uniform(0, 6))) / RATE) * np.sin(np.pi * t / t[-1]) ** 2 * (.5 + .5 * np.sign(np.sin(2 * np.pi * rng.uniform(26, 44) * t)))
    return low(tone, 1100)


def drip():
    t = np.arange(int(.35 * RATE)) / RATE
    return np.sin(2 * np.pi * np.cumsum(rng.uniform(700, 1500) * (1 + .5 * np.exp(-t * 60))) / RATE) * np.exp(-t * 26)


def ambience():
    seconds, total = 40, 43
    clock = np.arange(int(total * RATE)) / RATE
    wind = noise(total, 180, 850) * (.5 + .5 * np.sin(2 * np.pi * clock / 13.4)) ** 2 * .06
    left, right = crickets(clock, 9)
    left, right = left + wind, right + np.roll(wind, 4100)
    for start in rng.uniform(3, total - 4, 5):
        # A horned owl, a long way off
        for k, (at, length) in enumerate(((0, .3), (.45, .12), (.62, .12), (.95, .4), (1.5, .4))):
            a = int((start + at) * RATE)
            t = np.arange(int(length * RATE)) / RATE
            left[a: a + len(t)] += np.sin(2 * np.pi * (318 + 9 * np.sin(np.pi * t / length)) * t) * np.sin(np.pi * t / length) * .018
    save("amb_yard", seamless(np.stack([left, right], 1), seconds), .42)
    room = noise(total, 70, 420) * (.6 + .4 * np.sin(2 * np.pi * clock / 9.1)) * .10
    fire = low(noise(total, 60, 700), 500) * .05
    left, right = room + fire * .4, np.roll(room, 5000) + fire
    scatter(left, right, creak, 13, .06)
    scatter(left, right, lambda: rng.normal(size=300) * np.exp(-np.linspace(0, 9, 300)), 80, .045)
    save("amb_barn", seamless(np.stack([left, right], 1), seconds), .42)
    draught = noise(total, 60, 300) * (.5 + .5 * np.sin(2 * np.pi * clock / 11.3)) * .16
    left, right = draught.copy(), np.roll(draught, 7000)
    scatter(left, right, drip, 30, .10)
    scatter(left, right, creak, 4, .03)
    save("amb_cellar", seamless(reverb(np.stack([left, right], 1), 2.2, .35), seconds), .42)


def hoof(weight, pitch):
    """One coconut half on packed gravel."""
    t = np.arange(int(.16 * RATE)) / RATE
    shell = np.sin(2 * np.pi * pitch * t) * np.exp(-t * 52) + .5 * np.sin(2 * np.pi * pitch * 1.62 * t) * np.exp(-t * 70)
    thump = np.sin(2 * np.pi * 78 * t) * np.exp(-t * 34) * .8
    return (shell + thump + noise(.16, 900, 5200)[: len(t)] * np.exp(-t * 48) * .35) * weight


def place(track, sound, at, gain=1.0):
    start = max(0, int(at * RATE))
    size = min(len(sound), len(track) - start)
    if size > 0:
        track[start: start + size] += sound[:size] * gain


def effects():
    run = np.zeros(int(9.5 * RATE))
    for k in range(18):
        near = np.sin(np.pi * (k + .5) / 18) * .85 + .15
        for at, weight, pitch in ((0, .7, 520), (.10, .8, 470), (.20, 1, 430), (.30, .65, 500)):
            place(run, hoof(weight, pitch * rng.uniform(.97, 1.03)), k * .5 + at + rng.normal(0, .006), near)
    save("sfx_hooves", reverb(stereo(run, 260), 1.1, .18), .75)
    shells = np.zeros(int(1.5 * RATE))
    for at, pitch in ((0, 520), (.2, 430), (.62, 520), (.82, 430)):
        place(shells, hoof(1, pitch), at)
    save("sfx_coconut", reverb(stereo(shells, 90), .5, .14), .6)
    climb = np.zeros(int(2.2 * RATE))
    for k in range(5):
        t = np.arange(int(.18 * RATE)) / RATE
        place(climb, np.sin(2 * np.pi * (170 + 14 * (k % 2)) * t) * np.exp(-t * 34) + noise(.18, 300, 2600)[: len(t)] * np.exp(-t * 60) * .5, .1 + k * .38)
        if k % 2:
            place(climb, creak()[: int(.4 * RATE)], .16 + k * .38, .35)
    save("sfx_ladder", reverb(stereo(climb, 80), .6, .16), .5)
    t = np.arange(int(.45 * RATE)) / RATE
    slide = noise(.45, 900, 4200) * np.exp(-((t - .12) / .07) ** 2) * .4
    place(slide, np.sin(2 * np.pi * 880 * t[: int(.1 * RATE)]) * np.exp(-t[: int(.1 * RATE)] * 60) + np.sin(2 * np.pi * 210 * t[: int(.1 * RATE)]) * np.exp(-t[: int(.1 * RATE)] * 50), .24)
    save("sfx_slide", reverb(stereo(slide, 50), .3, .1), .45)
    pour = np.zeros(int(1.5 * RATE))
    for _ in range(190):
        size = int(rng.uniform(.02, .07) * RATE)
        s = np.arange(size) / RATE
        at = rng.uniform(.03, 1.35)
        place(pour, np.sin(2 * np.pi * np.cumsum(rng.uniform(320, 900) * (1 + at * .5) * (1 + s * 9)) / RATE) * np.sin(np.pi * s / s[-1]) ** 2, at, rng.uniform(.1, .5) * np.sin(np.pi * min(1, at / 1.4)) ** .5)
    pour += noise(1.5, 700, 3500) * np.sin(np.pi * np.arange(len(pour)) / len(pour)) * .10
    save("sfx_water", reverb(stereo(pour, 120), .5, .16), .45)
    groan = np.zeros(int(1.3 * RATE))
    place(groan, creak(), 0, 1)
    place(groan, creak(), .3, .8)
    place(groan, hoof(1, 120), .85, 1.2)
    save("sfx_groan", reverb(stereo(groan, 160), .9, .25), .55)
    lift = rumble(5.5, .7, 1.4) * .09
    for k in range(22):
        s = np.arange(int(.12 * RATE)) / RATE
        place(lift, np.sin(2 * np.pi * rng.uniform(900, 1300) * s) * np.exp(-s * 60) + np.sin(2 * np.pi * 240 * s) * np.exp(-s * 40), .25 + k * .22, .14)
    for at in (.2, 1.5, 2.9, 4.1):
        place(lift, creak(), at, .3)
    save("sfx_lift", reverb(stereo(lift, 300), 1.4, .25), .75)
    keys = Score()
    for at, pitch in ((0, 64), (.32, 67), (.64, 71), (.96, 69), (1.28, 66), (1.7, 64)):
        keys.note(3, at, .6, pitch, 62)
    save("sfx_piano", reverb(keys.render(3.4, {3: (.1, .6)}), 1.8, .25), .5)
    # A radio telephone: two clicks, a rotary dial, then two rings at the far end
    call = np.zeros(int(4.1 * RATE))
    click = noise(.03, 1200, 6000) * np.exp(-np.linspace(0, 8, int(.03 * RATE)))
    place(call, click, .02, .8)
    for start, pulses in ((.25, 3), (.75, 5)):
        for k in range(pulses):
            place(call, click, start + k * .075, .35)
        place(call, noise(.3, 500, 1800) * np.sin(np.linspace(0, np.pi, int(.3 * RATE))), start + pulses * .075, .05)
    t = np.arange(int(.9 * RATE)) / RATE
    ring = (np.sin(2 * np.pi * 440 * t) + np.sin(2 * np.pi * 480 * t)) * np.clip(np.minimum(t, .9 - t) / .02, 0, 1) * .16
    place(call, ring, 1.65)
    place(call, ring, 2.85)
    place(call, click, 3.95, .7)
    call += noise(4.1, 400, 3000)[: len(call)] * .006
    save("sfx_dial", stereo(call, 1), .5)


if __name__ == "__main__":
    barn_dance()
    loft()
    cellar()
    ambience()
    effects()
    print("BARN_SOUND_OK")
