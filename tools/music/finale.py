"""Original score, ambience and effects for the shell collection.

python tools/music/finale.py
"""
import numpy as np

from barn import creak, crickets, place, scatter
from compose import RATE, Score, loop, noise, reverb, rng, save
from tent import seamless, stereo

BASS, STRINGS, CELESTA, CELLO, HARP, PIZZICATO, CLARINET, TIMPANI, MUSIC_BOX, TREMOLO, VIBES = 32, 48, 8, 42, 46, 45, 71, 47, 10, 44, 11

CHORDS = {"C": (36, [60, 64, 67]), "Am": (33, [57, 60, 64]), "F": (41, [57, 60, 65]), "G7": (43, [59, 62, 65]), "Dm": (38, [57, 62, 65]), "E7": (40, [56, 59, 62]), "Db": (37, [61, 65, 68]), "Fm": (41, [56, 60, 65])}

# The waltz he plays for her. Its fourth bar leans on D flat, the semitone that has followed the tour from the start.
WALTZ = ["C", "Am", "Dm", "Db", "C", "F", "G7", "C", "Am", "E7", "F", "Db", "C", "G7", "C", "C"]
TUNE = [(0, 2, 76), (2, 1, 79), (3, 2, 76), (5, 1, 72), (6, 2, 74), (8, 1, 77), (9, 3, 73), (12, 2, 76), (14, 1, 79), (15, 2, 81), (17, 1, 77), (18, 2, 74), (20, 1, 71), (21, 3, 72),
        (24, 2, 84), (26, 1, 81), (27, 2, 80), (29, 1, 76), (30, 2, 77), (32, 1, 81), (33, 3, 80), (36, 2, 79), (38, 1, 76), (39, 2, 74), (41, 1, 71), (42, 5, 72)]


def shells():
    """The museum: his waltz dressed for company, with a pizzicato walk and a clarinet that is a little too polite."""
    beat = .46
    score = Score()
    for index, name in enumerate(WALTZ * 2):
        root, tones = CHORDS[name]
        now = index * 3 * beat
        score.note(BASS, now, beat * 1.3, root, 54)
        for b in (1, 2):
            for k, tone in enumerate(tones):
                score.note(PIZZICATO, now + b * beat + k * .010, beat * .5, tone, 32)
        if index >= 16:
            for tone in tones:
                score.note(STRINGS, now, beat * 3.05, tone, 28)
    for start, length, pitch in TUNE:
        score.note(CLARINET, start * beat, length * beat * .92, pitch - 5 + 5 - 12, 50)
        score.note(VIBES, (48 + start) * beat, length * beat, pitch, 44)
        score.note(CLARINET, (48 + start) * beat, length * beat * .92, pitch - 12, 38)
    for start, pitch in ((9.5, 85), (33.5, 80), (57.5, 85), (81.5, 80)):
        score.note(CELESTA, start * beat, beat * 2, pitch, 34)
        score.note(CELESTA, (start + 1) * beat, beat * 2, pitch - 1, 30)
    seconds = 96 * beat
    wet = reverb(score.render(seconds + 4, {BASS: (0, .40), PIZZICATO: (.25, .28), STRINGS: (0, .20), CLARINET: (-.25, .38), VIBES: (.35, .30), CELESTA: (.5, .24)}), 1.8, .22)
    save("music_shells", loop(wet, seconds), .5)


def waltz():
    """The same tune on a music box, on a tape that has been played every day for twenty years."""
    beat = .62
    score = Score()
    for index, name in enumerate(WALTZ):
        root, tones = CHORDS[name]
        now = index * 3 * beat
        score.note(MUSIC_BOX, now, beat * 2, root + 24, 46)
        for b in (1, 2):
            for tone in tones[1:]:
                score.note(MUSIC_BOX, now + b * beat, beat, tone + 12, 30)
    for start, length, pitch in TUNE:
        score.note(MUSIC_BOX, start * beat, length * beat, pitch + 12, 66)
    seconds = 48 * beat
    dry = score.render(seconds + 4, {MUSIC_BOX: (0, .8)})
    wet = loop(reverb(dry, 1.2, .16), seconds)
    # A tired capstan: the pitch sags and recovers, and it has to close up where it began
    count = len(wet)
    clock = np.arange(count)
    turns = 2 * np.pi * clock / count
    bent = clock + RATE * (.012 * np.sin(turns * 9) + .0016 * np.sin(turns * 61))
    wet = np.stack([np.interp(bent % count, clock, wet[:, c]) for c in range(2)], 1)
    hiss = noise(seconds + .1, 900, 6000)[:count]
    hiss = hiss / (np.abs(hiss).max() or 1) * .012 * np.abs(wet).max()
    save("music_waltz", wet + hiss[:, None], .5)


def skulls():
    """The round room: a held semitone, a heartbeat, and the waltz taken apart one note at a time."""
    beat = .86
    score = Score()
    for bar in range(16):
        now = bar * 4 * beat
        low = 36 if bar % 4 < 2 else 37
        score.note(CELLO, now, 4.1 * beat, low, 54)
        score.note(CELLO, now, 4.1 * beat, low + 7, 38)
        score.note(TREMOLO, now, 4.1 * beat, (60, 61, 60, 59)[bar % 4], 26)
        score.note(TREMOLO, now, 4.1 * beat, (67, 67, 68, 67)[bar % 4], 24)
        score.note(TIMPANI, now, beat, low, 46)
        score.note(TIMPANI, now + .34 * beat, beat, low, 30)
        if bar >= 8:
            score.note(TIMPANI, now + 2 * beat, beat, low, 40)
            score.note(TIMPANI, now + 2.34 * beat, beat, low, 26)
            for b in range(8):
                score.note(PIZZICATO, now + b * beat / 2, beat * .4, (48, 51, 55, 54)[b % 4] + (1 if bar % 4 >= 2 else 0), 32)
    for i, (start, length, pitch) in enumerate(TUNE):
        score.note(CELESTA, (start * 1.25 + 2) * beat, length * beat * 1.4, pitch + (12 if i % 3 else 0) - (1 if i % 5 == 4 else 0), 34)
    seconds = 64 * beat
    wet = reverb(score.render(seconds + 6, {CELLO: (-.2, .5), TREMOLO: (.2, .24), TIMPANI: (0, .42), CELESTA: (.45, .22), PIZZICATO: (-.4, .20)}), 3.6, .42, 3200)
    save("music_skulls", loop(wet, seconds), .5)


def dread():
    """A stab of low strings with a semitone in it, for a voice you know."""
    score = Score()
    for pitch, level in ((36, 88), (37, 70), (43, 76), (55, 60), (56, 58)):
        score.note(TREMOLO, 0, 2.3, pitch + 12, level)
        score.note(CELLO, 0, 2.6, pitch, level)
    score.note(TIMPANI, 0, 1.5, 36, 92)
    for k, pitch in enumerate((80, 79)):
        score.note(CELESTA, .7 + k * .5, 1.6, pitch, 52)
    save("sting_dread", reverb(score.render(4.4, {TREMOLO: (.1, .40), CELLO: (-.1, .5), TIMPANI: (0, .5), CELESTA: (.3, .30)}), 3.0, .36), .7)


# ------------------------------------------------------------------ EFFECTS


def thump(pitch, seconds, decay, grit=.6, band=(90, 900)):
    t = np.arange(int(seconds * RATE)) / RATE
    return np.sin(2 * np.pi * pitch * t * (1 - .1 * t)) * np.exp(-t * decay) + noise(seconds + .02, *band)[: len(t)] * np.exp(-t * decay * 1.8) * grit


def ring(pitch, seconds, decay, parts=((1, 1.0), (2.76, .5), (5.4, .25))):
    t = np.arange(int(seconds * RATE)) / RATE
    return sum(level * np.sin(2 * np.pi * pitch * n * t) * np.exp(-t * decay * n ** .7) for n, level in parts)


def effects():
    # Knuckles on planks, once
    knock = np.zeros(int(1.1 * RATE))
    place(knock, thump(150, .35, 26, .9, (200, 2200)), .05, 1.0)
    save("sfx_knock", reverb(stereo(knock, 160), 1.9, .34), .85)
    # Eight bolts, one after another, all the way round the room
    left, right = np.zeros(int(5.0 * RATE)), np.zeros(int(5.0 * RATE))
    for k in range(8):
        at, pan = .1 + k * .40, .5 + .5 * np.sin(k * np.pi / 4)
        bolt = np.zeros(int(.5 * RATE))
        place(bolt, noise(.12, 1200, 5000) * np.linspace(.2, .5, len(noise(.12, 1200, 5000))), 0, .30)
        place(bolt, thump(92, .36, 20, 1.0, (120, 1500)), .11, 1.0)
        place(bolt, ring(1240, .25, 22), .11, .16)
        place(left, bolt, at, (1 - pan) * .9 + .1)
        place(right, bolt, at + .001, pan * .9 + .1)
    save("sfx_bolts", reverb(np.stack([left, right], 1), 2.8, .36), .85)
    # A recorder switched off: a clunk, and the reels running down
    stop = np.zeros(int(2.4 * RATE))
    place(stop, thump(180, .2, 40, 1.0, (400, 3000)), .02, .9)
    t = np.arange(int(1.6 * RATE)) / RATE
    fall = 1180 * np.exp(-t * 2.4)
    place(stop, np.sin(2 * np.pi * np.cumsum(fall) / RATE) * np.exp(-t * 1.9) * (.8 + .2 * np.sin(2 * np.pi * 9 * t * np.exp(-t))), .05, .40)
    for k in range(9):
        place(stop, noise(.012, 1500, 6000) * .5, .25 + .16 * k ** 1.12, .30)
    save("sfx_tape_stop", reverb(stereo(stop, 90), 1.0, .14), .7)
    # One board, under one careful foot
    board = np.zeros(int(1.9 * RATE))
    place(board, creak(), .1, 1.0)
    place(board, thump(70, .3, 18, .3), .85, .5)
    save("sfx_floorboard", reverb(stereo(board, 120), 1.3, .22), .6)
    save("sfx_deskbell", reverb(stereo(ring(2090, 2.2, 2.6), 60), 1.4, .18), .55)
    # Slow footsteps on the far side of a wall, going away
    steps = np.zeros(int(5.0 * RATE))
    for k in range(7):
        place(steps, thump(82 + 6 * (k % 2), .3, 24, .35, (90, 500)), .1 + k * .66, .95 * .74 ** k)
    save("sfx_steps_away", reverb(stereo(steps, 220), 2.2, .42), .6)


def bird(pitch, notes, seconds=.11):
    t = np.arange(int(seconds * RATE)) / RATE
    song = np.zeros(int((seconds + .05) * notes * RATE))
    for k in range(notes):
        sweep = pitch * (1 + .22 * np.sin(np.pi * t / seconds + k * 1.3))
        place(song, np.sin(2 * np.pi * np.cumsum(sweep) / RATE) * np.sin(np.pi * t / seconds) ** 1.5, k * (seconds + .05), .5 + .5 * rng.random())
    return song


def morning():
    seconds, total = 40, 43
    clock = np.arange(int(total * RATE)) / RATE
    breeze = noise(total, 200, 1100) * (.5 + .5 * np.sin(2 * np.pi * clock / 11.3) ** 2) * .05
    lap = noise(total, 120, 600) * np.clip(np.sin(2 * np.pi * clock / 3.7), 0, 1) ** 3 * .09
    left, right = breeze + lap, np.roll(breeze, 5200) + np.roll(lap, 9000)
    for _ in range(34):
        call = bird(rng.choice((2300, 2900, 3500, 4200)), int(rng.integers(2, 7)), rng.uniform(.07, .15))
        at, pan, level = rng.uniform(.2, total - 2.5), rng.random(), rng.uniform(.015, .05)
        place(left, call, at, level * (1 - pan))
        place(right, call, at, level * pan)
    save("amb_morning", seamless(reverb(np.stack([left, right], 1), 1.6, .2)[: int(total * RATE)], seconds), .38)


if __name__ == "__main__":
    shells()
    waltz()
    skulls()
    dread()
    effects()
    morning()
    print("FINALE_SOUND_OK")
