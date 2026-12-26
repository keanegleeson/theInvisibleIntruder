"""Original score, ambience and effects for the Mountaintop Inn and its fort.

python tools/music/inn.py
"""
import numpy as np

from barn import creak, crickets, place, scatter
from compose import RATE, Score, loop, noise, reverb, rng, save
from tent import low, seamless, stereo

GUITAR, BASS, FLUTE, OBOE, STRINGS, CELESTA, CELLO, HARP, PIZZICATO, HARMONIUM, CLARINET, TIMPANI = 24, 32, 73, 68, 48, 8, 42, 46, 45, 20, 71, 47

CHORDS = {"Em": (40, [59, 64, 67]), "D": (38, [57, 62, 66]), "G": (43, [59, 62, 67]), "Bm": (35, [59, 62, 66]), "C": (36, [60, 64, 67]), "B": (35, [59, 63, 66]),
          "F": (41, [60, 65, 69]), "Am": (33, [57, 60, 64]), "Cm": (36, [60, 63, 67]), "D7": (38, [60, 62, 66]), "E7": (40, [59, 62, 68]), "A7": (33, [61, 64, 67])}


def lobby():
    """A waltz for an empty hotel. The tune is the barn dance's first phrase, half asleep under a dust sheet."""
    beat = .56
    form = ["Em", "Em", "C", "B", "Em", "G", "F", "B", "Am", "Em", "F", "Em", "C", "F", "B", "Em"]
    score = Score()
    for index, name in enumerate(form * 2):
        root, tones = CHORDS[name]
        now, second = index * 3 * beat, index >= 16
        score.note(BASS, now, beat * 1.4, root, 58)
        for b in (1, 2):
            for k, tone in enumerate(tones):
                score.note(PIZZICATO, now + b * beat + k * .012, beat * .6, tone, 30)
        if second:
            for tone in tones:
                score.note(STRINGS, now, beat * 3.05, tone, 32)
        else:
            score.note(HARP, now + beat * 2.5, beat, tones[2] + 12, 30)
    phrase = [(0, 3, 71), (3, 2, 69), (5, 1, 67), (6, 3, 69), (9, 3, 66), (12, 3, 71), (15, 2, 74), (17, 1, 72), (18, 3, 69), (21, 3, 63), (24, 3, 72), (27, 3, 71), (30, 2, 69), (32, 1, 65), (33, 3, 64),
              (36, 2, 67), (38, 1, 64), (39, 2, 69), (41, 1, 65), (42, 3, 63), (45, 3, 64)]
    for start, length, pitch in phrase:
        score.note(CLARINET, start * beat, length * beat * .96, pitch, 50)
        score.note(CELESTA, (48 + start) * beat, length * beat, pitch + 12, 40)
        if start >= 24:
            score.note(CELLO, (48 + start) * beat, length * beat * .97, pitch - 12, 50)
    seconds = 96 * beat
    wet = reverb(score.render(seconds + 4, {BASS: (0, .40), PIZZICATO: (.25, .24), STRINGS: (0, .22), HARP: (.5, .18), CLARINET: (-.25, .40), CELESTA: (.4, .28), CELLO: (-.35, .36)}), 2.6, .30)
    save("music_inn", loop(wet, seconds), .5)


def fort():
    """Low strings turn the barn tune's first four notes over and over. High above, the pipes answer a semitone flat."""
    beat = .80
    score = Score()
    form = ["Em", "Em", "F", "Em", "Cm", "Em", "F", "B"]
    for index, name in enumerate(form):
        root, tones = CHORDS[name]
        now = index * 8 * beat
        for b, pitch in enumerate((71, 69, 67, 69)):
            score.note(CELLO, now + b * 2 * beat, 2.05 * beat, pitch - 24 + (0 if name != "F" else -1 if b == 1 else 0), 60)
        for tone in tones:
            score.note(HARMONIUM, now, 7.9 * beat, tone - 12, 30)
        score.note(TIMPANI, now, beat, root, 44)
        if index % 2:
            score.note(TIMPANI, now + 6 * beat, beat, root, 30)
            score.note(TIMPANI, now + 6.5 * beat, beat, root, 26)
            for b, pitch in enumerate((63, 59, 66, 71, 59)):
                score.note(FLUTE, now + (1 + b) * beat, beat * 1.3, pitch, 34)
        for b in range(8):
            score.note(PIZZICATO, now + b * beat, beat * .5, (root + 12 if b % 2 == 0 else tones[b // 2 % 3]), 28)
    seconds = 64 * beat
    wet = reverb(score.render(seconds + 5, {CELLO: (-.2, .5), HARMONIUM: (.1, .2), TIMPANI: (0, .34), FLUTE: (.5, .22), PIZZICATO: (.3, .16)}), 3.4, .42, 3000)
    save("music_fort", loop(wet, seconds), .5)


def porch():
    """The Ned and Nancy theme, whole for the first time. G major: guitar, then strings, two voices finishing each other's phrases."""
    beat = .60
    score = Score()
    form = ["G", "Em", "C", "D7", "G", "Bm", "C", "D7", "Em", "Bm", "C", "G", "Am", "D7", "G", "G",
            "C", "Bm", "Am", "G", "C", "E7", "A7", "D7", "G", "Em", "C", "D7", "Em", "C", "D7", "G"]
    for index, name in enumerate(form):
        root, tones = CHORDS[name]
        now = index * 4 * beat
        score.note(BASS, now, beat * 3.4, root, 50)
        roll = [root + 12 if root < 41 else root, tones[0], tones[1], tones[2], tones[1] + 12, tones[2], tones[1], tones[0]]
        for k, pitch in enumerate(roll):
            score.note(GUITAR, now + k * beat / 2, beat * 1.6, pitch, 46 if k % 4 == 0 else 36)
        if index >= 8:
            for tone in tones:
                score.note(STRINGS, now, beat * 4.05, tone, 34 if index < 16 else 42)
        if index >= 16 and index % 2 == 0:
            score.note(HARP, now, beat * 2, tones[2] + 12, 34)
    hers = [(1, 1, 67), (2, 1, 69), (3, 1, 71), (4, 3, 74), (7, 1, 71), (8, 2, 72), (10, 1, 71), (11, 1, 67), (12, 4, 69)]
    his = [(17, 1, 67), (18, 1, 69), (19, 1, 71), (20, 2, 74), (22, 2, 78), (24, 2, 76), (26, 1, 74), (27, 1, 72), (28, 4, 69)]
    both = [(33, 1, 71), (34, 1, 74), (35, 1, 76), (36, 3, 78), (39, 1, 74), (40, 2, 76), (42, 1, 74), (43, 1, 72), (44, 4, 71), (48, 2, 72), (50, 1, 71), (51, 1, 69), (52, 2, 66), (54, 1, 67), (55, 1, 69), (56, 8, 67)]
    rise = [(64, 2, 76), (66, 1, 74), (67, 1, 72), (68, 3, 74), (71, 1, 71), (72, 2, 72), (74, 1, 71), (75, 1, 69), (76, 4, 71), (80, 2, 76), (82, 1, 79), (83, 1, 76), (84, 3, 80), (87, 1, 76), (88, 2, 79), (90, 1, 78), (91, 1, 76), (92, 4, 74),
            (97, 1, 67), (98, 1, 69), (99, 1, 71), (100, 3, 74), (103, 1, 71), (104, 2, 72), (106, 1, 71), (107, 1, 67), (108, 4, 69), (112, 2, 71), (114, 2, 67), (116, 2, 72), (118, 2, 69), (120, 3, 66), (123, 1, 69), (124, 4, 67)]
    for start, length, pitch in hers + both:
        score.note(FLUTE, start * beat, length * beat * .97, pitch, 54)
    for start, length, pitch in his:
        score.note(CELLO, start * beat, length * beat * .98, pitch - 12, 62)
    for start, length, pitch in both:
        score.note(CELLO, start * beat, length * beat * .98, pitch - 12 - (3 if pitch in (76, 71, 74) else 4 if pitch in (78, 69) else 0), 48)
    for start, length, pitch in rise:
        score.note(OBOE if start < 96 else FLUTE, start * beat, length * beat * .97, pitch, 54)
        score.note(CELLO, start * beat, length * beat * .98, pitch - 12, 50)
        if start >= 96:
            score.note(CELESTA, start * beat, length * beat, pitch + 12, 32)
    seconds = 128 * beat
    wet = reverb(score.render(seconds + 4, {BASS: (0, .36), GUITAR: (.2, .42), STRINGS: (0, .26), HARP: (.5, .16), FLUTE: (-.25, .36), OBOE: (-.2, .30), CELLO: (.2, .40), CELESTA: (.45, .14)}), 2.4, .26)
    save("music_porch", loop(wet, seconds), .6)


# ------------------------------------------------------------------ PIPES


def breath(pitch, seconds, stopped=False, wobble=0.0):
    """Wind across the end of a pipe. A stopped pipe has only the odd overtones, so it sounds hollow and stuffy."""
    t = np.arange(int(seconds * RATE)) / RATE
    swell = np.clip(t / .16, 0, 1) ** .8 * np.clip((seconds - t) / .30, 0, 1)
    drift = pitch * (1 + .003 * np.sin(2 * np.pi * 4.6 * t) + wobble * np.sin(2 * np.pi * .9 * t + 1) - .02 * np.exp(-t * 18))
    phase = 2 * np.pi * np.cumsum(drift) / RATE
    parts = ((1, 1.0), (3, .34), (5, .12)) if stopped else ((1, 1.0), (2, .50), (3, .26), (4, .12))
    tone = sum(level * np.sin(n * phase) for n, level in parts)
    air = noise(seconds + .02, pitch * (.9 if stopped else 1.5), pitch * (2.2 if stopped else 5))[: len(t)]
    air /= np.abs(air).max() or 1
    return (tone * .8 + air * (.34 if stopped else .22)) * swell


LOW = 261.6  # an octave above what a four-foot pipe really plays, because laptop speakers lose anything lower
NOTES = {"c": LOW, "e": LOW * 1.25, "g": LOW * 1.5, "top": LOW * 2, "stuffy": LOW}


def pipes():
    for name, pitch in NOTES.items():
        save(f"sfx_pipe_{name}", reverb(stereo(breath(pitch, 1.5, name == "stuffy"), 200), 1.8, .22), .95)
    right = np.zeros(int(6.4 * RATE))
    for k, name in enumerate(("e", "c", "g", "top", "stuffy")):
        place(right, breath(NOTES[name], 1.05 if k < 4 else 2.0, name == "stuffy"), .1 + k * .82)
    save("sfx_song_right", reverb(stereo(right, 320), 2.8, .36), .92)
    # The same wind through an empty wall: five notes that nearly agree, sliding about like voices
    wrong = np.zeros(int(6.6 * RATE))
    for at, pitch, length in ((.0, 246, 2.6), (.5, 349, 2.4), (1.3, 278, 2.9), (2.1, 415, 2.2), (2.9, 262, 3.2), (3.4, 330, 2.6)):
        place(wrong, breath(pitch, length, at % 1 > .4, .035), at, .7)
    save("sfx_song_wrong", reverb(stereo(wrong, 420), 3.6, .5), .9)


# ------------------------------------------------------------------ AMBIENCE AND EFFECTS


def ambience():
    seconds, total = 40, 43
    clock = np.arange(int(total * RATE)) / RATE
    gust = (.35 + .65 * np.sin(2 * np.pi * clock / 13.4) ** 2) * (.7 + .3 * np.sin(2 * np.pi * clock / 5.1 + 1))
    wind = noise(total, 160, 900) * gust * .10
    left, right = crickets(clock, 4)
    save("amb_mountain", seamless(np.stack([left * .7 + wind, right * .7 + np.roll(wind, 5200)], 1), seconds), .42)
    room = noise(total, 60, 340) * (.6 + .4 * np.sin(2 * np.pi * clock / 9.7)) * .11
    left, right = room.copy(), np.roll(room, 6000)
    # The clock that ought to have stopped
    for k in range(int(total)):
        t = np.arange(int(.07 * RATE)) / RATE
        tick = (np.sin(2 * np.pi * (1500 if k % 2 else 1180) * t) * np.exp(-t * 130) + noise(.07, 1800, 6000)[: len(t)] * np.exp(-t * 190) * .6 + np.sin(2 * np.pi * 220 * t) * np.exp(-t * 90) * .7) * .075
        place(left, tick, k + .02, 1.0)
        place(right, tick, k + .0205, .5)
    scatter(left, right, creak, 7, .05)
    save("amb_lobby", seamless(np.stack([left, right], 1), seconds), .42)


def effects():
    hiss = noise(.75, 700, 4200)[: int(.75 * RATE)] * .16
    t = np.arange(len(hiss)) / RATE
    hiss *= np.clip(t / .01, 0, 1) * np.where(t < .55, 1, np.exp(-(t - .55) * 40))
    click = noise(.02, 1000, 6000)
    click = click * np.exp(-np.linspace(0, 9, len(click)))
    place(hiss, click, .01, .8)
    place(hiss, click, .56, .9)
    save("sfx_radio", stereo(hiss, 1), .4)
    chain = np.zeros(int(1.4 * RATE))
    for _ in range(26):
        at, pitch = rng.uniform(.02, 1.0), rng.uniform(1700, 4600)
        s = np.arange(int(.12 * RATE)) / RATE
        place(chain, (np.sin(2 * np.pi * pitch * s) + .6 * np.sin(2 * np.pi * pitch * 1.47 * s)) * np.exp(-s * rng.uniform(30, 70)), at, rng.uniform(.2, .8))
    save("sfx_chain", reverb(stereo(chain, 120), 1.6, .3), .5)
    hoist = np.zeros(int(2.8 * RATE))
    for k in range(5):
        place(hoist, creak(), .05 + k * .48, .55)
        s = np.arange(int(.10 * RATE)) / RATE
        for j in range(4):
            place(hoist, np.sin(2 * np.pi * rng.uniform(1100, 1500) * s) * np.exp(-s * 80), .1 + k * .48 + j * .09, .16)
    s = np.arange(int(.5 * RATE)) / RATE
    place(hoist, np.sin(2 * np.pi * 66 * s) * np.exp(-s * 11) + noise(.5, 90, 700)[: len(s)] * np.exp(-s * 20) * .6, 2.35, 1.1)
    save("sfx_hoist", reverb(stereo(hoist, 200), 1.6, .28), .65)
    steps = np.zeros(int(2.6 * RATE))
    for k in range(6):
        s = np.arange(int(.2 * RATE)) / RATE
        place(steps, np.sin(2 * np.pi * (104 + 9 * (k % 2)) * s) * np.exp(-s * 32) + noise(.2, 200, 1900)[: len(s)] * np.exp(-s * 48) * .6, .08 + k * .39, .7 + .3 * (k % 2))
    save("sfx_stairs", reverb(stereo(steps, 140), 1.9, .34), .5)


if __name__ == "__main__":
    lobby()
    fort()
    porch()
    pipes()
    ambience()
    effects()
    print("INN_SOUND_OK")
