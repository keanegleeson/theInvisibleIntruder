"""Renders a dialogue script to speech with mouth-shape timing for Unity.

python tools/voice/speak.py tools/voice/office.json
"""
import difflib
import json
import pathlib
import sys

import numpy as np
import soundfile as sf
from kokoro import KPipeline
from scipy.signal import butter, resample_poly, sosfilt

ROOT = pathlib.Path(__file__).resolve().parents[2]
TAKES = ROOT / "tools/_work/acting"
OUT = ROOT / "game/TheInvisibleIntruder/Assets/_Project/Resources/Voice"
RATE = 24000
VISEMES = {
    "PP": "pbm", "FF": "fv", "TH": "θð", "DD": "tdɾTʔ", "kk": "kɡ", "CH": "ʧʤʃʒ", "SS": "sz", "nn": "nlŋ",
    "RR": "ɹɜɚɝ", "aa": "aɑæʌIWɐ", "E": "eɛAə", "I": "iɪj", "O": "oɔOY", "U": "uʊw",
}
LOOKUP = {symbol: name for name, symbols in VISEMES.items() for symbol in symbols}
VOWELS = {"aa", "E", "I", "O", "U"}


def mouth_cues(results):
    """Spreads each word's phonemes across its measured start and end time."""
    cues, offset = [], 0.0
    for result in results:
        end = 0.0
        for token in result.tokens or []:
            if token.start_ts is None or token.end_ts is None or not token.phonemes:
                continue
            shapes = [LOOKUP[s] for s in token.phonemes if s in LOOKUP]
            if not shapes:
                continue
            weights = [1.7 if s in VOWELS else 1.0 for s in shapes]
            unit = (token.end_ts - token.start_ts) / sum(weights)
            clock = token.start_ts
            if cues and offset + clock - end > .12 and end:
                cues.append({"t": round(end, 3), "v": "sil"})
            for shape, weight in zip(shapes, weights):
                cues.append({"t": round(offset + clock, 3), "v": shape})
                clock += unit * weight
            end = offset + token.end_ts
        offset += len(result.audio) / RATE
        cues.append({"t": round(end or offset, 3), "v": "sil"})
    return cues


def plain(word):
    return "".join(c for c in word.lower() if c.isalnum())


def acted_line(line, pipeline):
    """Loads the kept take from act.py and spreads the script's phonemes over the measured word times."""
    audio, rate = sf.read(TAKES / f"{line['id']}.wav", dtype="float32")
    take = json.loads((TAKES / f"{line['id']}.json").read_text("utf8"))
    if take["text"] != line["text"]:
        raise SystemExit(f"{line['id']} was rewritten; run act.py again")
    audio = resample_poly(audio, RATE, rate) if rate != RATE else audio
    tokens = [t for t in pipeline.g2p(line["text"])[1] if t.phonemes and plain(t.text)]
    heard = [w for w in take["words"] if plain(w["w"])]
    times = [None] * len(tokens)
    matcher = difflib.SequenceMatcher(None, [plain(t.text) for t in tokens], [plain(w["w"]) for w in heard], autojunk=False)
    for block in matcher.get_matching_blocks():
        for i in range(block.size):
            times[block.a + i] = (heard[block.b + i]["a"], heard[block.b + i]["b"])
    i = 0
    while i < len(times):
        if times[i] is None:
            j = i
            while j < len(times) and times[j] is None:
                j += 1
            start = times[i - 1][1] if i else 0.0
            stop = times[j][0] if j < len(times) else len(audio) / RATE
            if i and stop - start < .06 * (j - i):
                start = times[i - 1][0] + (times[i - 1][1] - times[i - 1][0]) * .6
                times[i - 1] = (times[i - 1][0], start)
            step = max(0.0, stop - start) / (j - i)
            for k in range(i, j):
                times[k] = (start + step * (k - i), start + step * (k - i + 1))
            i = j
        i += 1
    cues, end = [], 0.0
    for token, (start, stop) in zip(tokens, times):
        shapes = [LOOKUP[s] for s in token.phonemes if s in LOOKUP]
        if not shapes:
            continue
        start = max(start, end)
        stop = max(stop, start + .02)
        if start - end > .12 and cues:
            cues.append({"t": round(end, 3), "v": "sil"})
        weights = [1.7 if s in VOWELS else 1.0 for s in shapes]
        clock = start
        for shape, weight in zip(shapes, weights):
            cues.append({"t": round(clock, 3), "v": shape})
            clock += (stop - start) * weight / sum(weights)
        end = stop
    cues.append({"t": round(end, 3), "v": "sil"})
    return audio, cues


def tape(audio):
    """A worn home recording: no deep notes, no sparkle, a slow waver, and a little hiss."""
    clock = np.arange(len(audio))
    waver = clock + 9 * np.sin(2 * np.pi * .8 * clock / RATE) + 1.6 * np.sin(2 * np.pi * 6.3 * clock / RATE)
    audio = np.interp(waver, clock, audio) / max(1e-4, np.abs(audio).max())
    audio = sosfilt(butter(2, [210, 3300], "band", fs=RATE, output="sos"), audio)
    return np.tanh(audio * 1.6) * .6 + np.random.default_rng(7).normal(0, .0035, len(audio))


def hall(audio):
    """A voice that comes from every side of a round stone room."""
    wet = np.concatenate([audio, np.zeros(int(.9 * RATE))])
    dry = wet.copy()
    for delay, level in ((.031, .42), (.047, .38), (.071, .32), (.113, .26), (.167, .20), (.241, .15), (.353, .10), (.487, .06)):
        step = int(delay * RATE)
        wet[step:] += dry[:-step] * level
    return sosfilt(butter(2, 5200, "low", fs=RATE, output="sos"), wet)


def main():
    script_path = pathlib.Path(sys.argv[1])
    script = json.loads(script_path.read_text("utf8"))
    OUT.mkdir(parents=True, exist_ok=True)
    pipelines, lines = {}, []
    for line in script["lines"]:
        cast = script["voices"][line["speaker"]]
        code = cast.get("voice", "a")[0]
        pipeline = pipelines.setdefault(code, None) or KPipeline(lang_code=code, repo_id="hexgrad/Kokoro-82M")
        pipelines[code] = pipeline
        if "persona" in cast:
            audio, cues = acted_line(line, pipeline)
        else:
            results = list(pipeline(line["text"], voice=cast["voice"], speed=cast["speed"]))
            audio, cues = np.concatenate([r.audio.numpy() for r in results]), mouth_cues(results)
        if cast.get("telephone") == "soft":
            band = butter(2, [260, 3700], "band", fs=RATE, output="sos")
            audio = np.tanh(sosfilt(band, audio / max(1e-4, np.abs(audio).max())) * 1.8) * .6 + np.random.default_rng(7).normal(0, .0015, len(audio))
        elif cast.get("telephone") or line.get("radio"):
            band = butter(4, [380, 3100], "band", fs=RATE, output="sos")
            audio = np.tanh(sosfilt(band, audio) * 5) * .5 + np.random.default_rng(7).normal(0, .004, len(audio))
        if line.get("tape"):
            audio = tape(audio)
        elif line.get("hall"):
            audio = hall(audio)
        audio = audio / max(1e-4, np.abs(audio).max()) * .82
        sf.write(OUT / f"{line['id']}.wav", audio, RATE, subtype="PCM_16")
        lines.append({**{k: v for k, v in line.items() if k != "direction"}, "duration": round(len(audio) / RATE, 3), "cues": cues})
    (OUT / f"{script_path.stem}_lines.json").write_text(json.dumps({"lines": lines}, ensure_ascii=False, indent=1), "utf8")
    print(f"VOICE_OK {len(lines)} lines, {sum(l['duration'] for l in lines):.0f}s, {sum(len(l['cues']) for l in lines)} mouth cues")


main()
