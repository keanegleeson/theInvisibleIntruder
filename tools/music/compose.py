"""Original score cues, ambience and effects for the Pine Grove office.

python tools/music/compose.py
"""
import pathlib

import numpy as np
import soundfile as sf
import tinysoundfont
from scipy.signal import butter, fftconvolve, sosfilt

ROOT = pathlib.Path(__file__).resolve().parents[2]
OUT = ROOT / "game/TheInvisibleIntruder/Assets/_Project/Resources/Sound"
FONT = ROOT / "tools/_work/GeneralUser-GS.sf2"
RATE = 44100
rng = np.random.default_rng(1969)

GUITAR, TREMOLO, BASS, VIBES, FLUTE, STRINGS, CELESTA = 25, 27, 32, 11, 73, 48, 8


class Score:
    def __init__(self):
        self.events = []

    def note(self, program, start, length, pitch, velocity):
        start += rng.normal(0, .007)
        self.events.append((max(0, start), program, pitch, int(np.clip(velocity + rng.normal(0, 4), 1, 127)), length))

    def render(self, seconds, pans):
        """Renders each instrument separately so it can be panned and mixed."""
        mix = np.zeros((int(seconds * RATE), 2))
        for program, (pan, gain) in pans.items():
            synth = tinysoundfont.Synth(samplerate=RATE, gain=0)
            font = synth.sfload(str(FONT))
            synth.program_select(0, font, 0, program)
            queue = []
            for start, prog, pitch, velocity, length in self.events:
                if prog == program:
                    queue += [(start, 1, pitch, velocity), (start + length, 0, pitch, 0)]
            queue.sort()
            clock, chunks = 0, []
            for when, on, pitch, velocity in queue + [(seconds, 0, 0, 0)]:
                frames = int(when * RATE) - clock
                if frames > 0:
                    chunks.append(np.frombuffer(bytes(synth.generate(frames)), dtype=np.float32).reshape(-1, 2).copy())
                    clock += frames
                if on:
                    synth.noteon(0, pitch, velocity)
                else:
                    synth.noteoff(0, pitch)
            stem = np.concatenate(chunks)[: len(mix)]
            peak = np.abs(stem).max() or 1
            left, right = np.cos((pan + 1) * np.pi / 4), np.sin((pan + 1) * np.pi / 4)
            mono = stem.mean(axis=1) / peak * gain
            mix[: len(mono), 0] += mono * left
            mix[: len(mono), 1] += mono * right
        return mix


def reverb(audio, seconds=2.4, wet=.24, tone=3800):
    length = int(seconds * RATE)
    tail = rng.normal(size=(length, 2)) * np.exp(-np.linspace(0, 6.5, length))[:, None]
    tail = sosfilt(butter(2, tone, "low", fs=RATE, output="sos"), tail, axis=0)
    tail /= np.sqrt((tail ** 2).sum(axis=0))
    space = np.stack([fftconvolve(audio[:, c], tail[:, c]) for c in (0, 1)], axis=1)
    out = np.zeros_like(space)
    out[: len(audio)] = audio * (1 - wet * .4)
    return out + space * wet


def loop(audio, seconds):
    """Folds the ringing tail back onto the start so the cue repeats without a seam."""
    length = int(seconds * RATE)
    out = audio[:length].copy()
    tail = audio[length: 2 * length]
    out[: len(tail)] += tail
    return out


def save(name, audio, peak=.7):
    OUT.mkdir(parents=True, exist_ok=True)
    audio = audio / (np.abs(audio).max() or 1) * peak
    sf.write(OUT / f"{name}.wav", audio, RATE, subtype="PCM_16")
    print(f"{name}: {len(audio) / RATE:.1f}s, rms {np.sqrt((audio ** 2).mean()):.3f}")


def pine_grove():
    """D dorian, 6/8. A warm guitar figure with the Intruder's falling semitone hidden in the bridge."""
    beat = 60 / 63 / 1.5
    bar = beat * 6 / 2
    score = Score()
    chords = {"Dm": (38, [50, 57, 62, 65, 69]), "G": (43, [50, 55, 59, 62, 67]), "F": (41, [53, 57, 60, 65, 69]),
              "C": (36, [52, 55, 60, 64, 67]), "Bb": (46, [50, 58, 62, 65, 70]), "A": (45, [52, 57, 61, 64, 69]),
              "Am": (45, [52, 57, 60, 64, 69]), "Gm": (43, [50, 55, 58, 62, 67])}
    form = ["Dm", "G", "Dm", "C", "Dm", "G", "F", "Am", "F", "C", "Gm", "Dm", "Bb", "F", "A", "A",
            "Dm", "G", "Dm", "C", "Bb", "C", "A", "Dm", "Gm", "Gm", "Dm", "Dm", "Bb", "Gm", "A", "A"]
    pattern = [0, 2, 3, 4, 3, 2]
    step = bar / 6
    for index, name in enumerate(form):
        root, tones = chords[name]
        now = index * bar
        eerie = 24 <= index < 30
        for position, tone in enumerate(pattern):
            if eerie and position % 2:
                continue
            score.note(GUITAR, now + position * step, step * 3.2, tones[tone], 66 if position == 0 else 48)
        score.note(BASS, now, step * 2.7, root, 74)
        if index % 2:
            score.note(BASS, now + step * 3, step * 2.4, root + 7, 56)
        if index >= 8:
            for tone in tones[1:4]:
                score.note(STRINGS, now, bar * 1.02, tone, 38 if not eerie else 46)
        if index % 4 == 3:
            score.note(TREMOLO, now + step * 3, bar * 1.4, tones[4], 44)
    theme = [(0, 3, 69), (3, 1, 67), (4, 2, 65), (6, 4, 67), (10, 2, 62), (12, 3, 65), (15, 1, 64), (16, 2, 62), (18, 5, 60),
             (24, 3, 62), (27, 1, 64), (28, 2, 65), (30, 3, 71), (33, 3, 67), (36, 4, 69), (40, 2, 72), (42, 6, 69)]
    for offset, player, shift, velocity in ((0, VIBES, 0, 62), (16 * 6, FLUTE, 0, 58)):
        for start, length, pitch in theme:
            score.note(player, (offset + start) * step, length * step * 1.05, pitch + shift, velocity)
    answer = [(0, 4, 72), (4, 2, 69), (6, 4, 67), (10, 2, 64), (12, 3, 65), (15, 3, 67), (18, 5, 62), (24, 4, 65), (28, 2, 69), (30, 6, 72), (36, 4, 73), (42, 5, 69)]
    for start, length, pitch in answer:
        score.note(FLUTE, (48 + start) * step, length * step, pitch, 60)
        score.note(VIBES, (48 + start) * step + .02, length * step, pitch - 12, 36)
    for start, pitch in ((144, 81), (147, 80), (150, 77), (156, 81), (159, 80), (162, 74), (168, 81), (171, 80), (174, 77)):
        score.note(CELESTA, start * step, step * 4, pitch, 54)
    seconds = len(form) * bar
    dry = score.render(seconds + 3, {GUITAR: (-.3, .5), BASS: (0, .46), VIBES: (.35, .34), FLUTE: (.15, .34),
                                    STRINGS: (0, .22), TREMOLO: (.45, .22), CELESTA: (-.5, .22)})
    save("music_pinegrove", loop(reverb(dry), seconds), .62)


def discovery():
    score = Score()
    for index, pitch in enumerate((69, 68, 65, 62)):
        score.note(CELESTA, index * .19, 1.4, pitch + 12, 70)
        score.note(VIBES, index * .19 + .01, 1.6, pitch, 58)
    for pitch in (50, 57, 62, 64):
        score.note(STRINGS, .7, 2.1, pitch, 58)
    save("sting_discovery", reverb(score.render(4, {CELESTA: (-.2, .4), VIBES: (.2, .4), STRINGS: (0, .35)}), 2.4, .4), .6)


def noise(seconds, low, high):
    return sosfilt(butter(2, [low, high], "band", fs=RATE, output="sos"), rng.normal(size=int(seconds * RATE)))


def ambience():
    seconds, fade = 40, 3
    total = seconds + fade
    clock = np.arange(int(total * RATE)) / RATE
    room = noise(total, 60, 380) * .10
    lap = noise(total, 250, 1100) * (.5 + .5 * np.sin(2 * np.pi * clock / 4.7 + np.sin(clock / 3))) ** 3 * .16
    wind = noise(total, 180, 620) * (.5 + .5 * np.sin(2 * np.pi * clock / 13.3)) ** 2 * .12
    left, right = room + lap + wind, room + np.roll(lap, 2300) + np.roll(wind, 5100)
    for _ in range(190):
        at = rng.integers(0, len(clock) - 3000)
        size = rng.integers(60, 900)
        crack = rng.normal(size=size) * np.exp(-np.linspace(0, 9, size)) * rng.uniform(.05, .32)
        left[at: at + size] += crack * .35
        right[at: at + size] += crack
    for tick in range(int(total)):
        at = int(tick * RATE)
        t = np.arange(900) / RATE
        click = np.sin(2 * np.pi * (2300 if tick % 2 else 1850) * t) * np.exp(-t * 380) * .06
        left[at: at + 900] += click
        right[at: at + 900] += click * .5
    audio = np.stack([left, right], axis=1)
    ramp = np.linspace(0, 1, fade * RATE)[:, None]
    body = audio[: seconds * RATE].copy()
    body[: len(ramp)] = body[: len(ramp)] * np.sqrt(ramp) + audio[seconds * RATE:] * np.sqrt(1 - ramp)
    save("amb_office", body, .5)


def effects():
    steps = np.zeros(int(1.25 * RATE))
    for index, at in enumerate((.02, .5)):
        size = int(.24 * RATE)
        t = np.arange(size) / RATE
        thud = np.sin(2 * np.pi * (84 - index * 6) * t) * np.exp(-t * 26) + noise(.24, 300, 1500)[:size] * np.exp(-t * 60) * .5
        start = int(at * RATE)
        steps[start: start + size] += thud
    creak_t = np.arange(int(.36 * RATE)) / RATE
    creak = np.sin(2 * np.pi * np.cumsum(310 + 70 * np.sin(creak_t * 17)) / RATE) * np.sin(np.pi * creak_t / .36) ** 2 * .10
    steps[int(.56 * RATE): int(.56 * RATE) + len(creak)] += creak
    save("sfx_steps", reverb(np.stack([steps, steps], 1), .5, .15), .5)
    t = np.arange(int(.09 * RATE)) / RATE
    click = np.sin(2 * np.pi * 620 * t) * np.exp(-t * 90) + noise(.09, 900, 4000)[: len(t)] * np.exp(-t * 160) * .4
    save("sfx_click", np.stack([click, click], 1), .3)
    size = int(.42 * RATE)
    paper = noise(.42, 1500, 8500)[:size] * np.abs(np.sin(np.linspace(0, 9, size))) * np.sin(np.linspace(0, np.pi, size))
    save("sfx_paper", np.stack([paper, np.roll(paper, 90)], 1), .3)
    t = np.arange(int(.55 * RATE)) / RATE
    rattle = sum(np.where(t > d, np.exp(-(t - d) * 55), 0) * np.sin(2 * np.pi * f * t) for d, f in ((0, 190), (.11, 240), (.2, 175), (.31, 220)))
    save("sfx_locked", reverb(np.stack([rattle, rattle], 1), .5, .15), .5)
    t = np.arange(int(2.2 * RATE)) / RATE
    bell = sum(a * np.sin(2 * np.pi * f * t) * np.exp(-t * d) for f, a, d in ((2093, 1, 2.6), (4190, .5, 4), (5630, .3, 6), (8010, .15, 9)))
    save("sfx_bell", np.stack([bell, bell], 1), .4)

    t = np.arange(int(4 * RATE)) / RATE
    ringing = np.where(t < 1.9, 1, np.exp(-(t - 1.9) * 7))
    strike = .55 + .45 * np.sign(np.sin(2 * np.pi * 21 * t))
    ring = sum(a * np.sin(2 * np.pi * f * t) for f, a in ((1180, 1), (1490, .8), (2790, .4), (3710, .25))) * ringing * strike
    save("sfx_ring", reverb(np.stack([ring, ring], 1), .7, .2)[: 4 * RATE], .4)


if __name__ == "__main__":
    pine_grove()
    discovery()
    ambience()
    effects()
    print("SOUND_OK")
