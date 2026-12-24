"""Renders a dialogue script to speech with mouth-shape timing for Unity.

python tools/voice/speak.py tools/voice/office.json
"""
import json
import pathlib
import sys

import numpy as np
import soundfile as sf
from kokoro import KPipeline
from scipy.signal import butter, sosfilt

ROOT = pathlib.Path(__file__).resolve().parents[2]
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


def main():
    script_path = pathlib.Path(sys.argv[1])
    script = json.loads(script_path.read_text("utf8"))
    OUT.mkdir(parents=True, exist_ok=True)
    pipelines, lines = {}, []
    for line in script["lines"]:
        cast = script["voices"][line["speaker"]]
        code = cast["voice"][0]
        pipeline = pipelines.setdefault(code, None) or KPipeline(lang_code=code, repo_id="hexgrad/Kokoro-82M")
        pipelines[code] = pipeline
        results = list(pipeline(line["text"], voice=cast["voice"], speed=cast["speed"]))
        audio = np.concatenate([r.audio.numpy() for r in results])
        if cast.get("telephone"):
            band = butter(4, [380, 3100], "band", fs=RATE, output="sos")
            audio = np.tanh(sosfilt(band, audio) * 5) * .5 + np.random.default_rng(7).normal(0, .004, len(audio))
        audio = audio / max(1e-4, np.abs(audio).max()) * .82
        sf.write(OUT / f"{line['id']}.wav", audio, RATE, subtype="PCM_16")
        cues = mouth_cues(results)
        lines.append({**line, "duration": round(len(audio) / RATE, 3), "cues": cues})
    (OUT / f"{script_path.stem}_lines.json").write_text(json.dumps({"lines": lines}, ensure_ascii=False, indent=1), "utf8")
    print(f"VOICE_OK {len(lines)} lines, {sum(l['duration'] for l in lines):.0f}s, {sum(len(l['cues']) for l in lines)} mouth cues")


main()
