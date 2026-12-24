"""Renders the same Lena line in several Kokoro voices so the casting can be done by ear."""
import pathlib

import numpy as np
import soundfile as sf
from kokoro import KPipeline

OUT = pathlib.Path(__file__).resolve().parents[1] / "_work" / "auditions"
OUT.mkdir(parents=True, exist_ok=True)

LINES = {
    "lena": (
        "You must be Nancy Drew. Thank heaven. I was beginning to think you'd turned around at the gate. "
        "Most people do, lately.",
        ["af_heart", "af_bella", "af_kore", "af_sarah", "af_aoede", "bf_emma"],
        0.94,
    ),
    "nancy": (
        "Somebody knew I was coming before I'd told a soul. I'd like to find out who.",
        ["af_heart", "af_bella", "af_nicole", "af_sarah", "af_nova"],
        1.0,
    ),
    "elias": (
        "A label is only a claim, Miss Drew. Anyone can write one. It is the shell that tells the truth.",
        ["bm_george", "bm_fable", "bm_lewis", "am_michael", "am_onyx"],
        0.84,
    ),
}

pipelines = {}
for role, (text, voices, speed) in LINES.items():
    for voice in voices:
        code = voice[0]
        if code not in pipelines:
            pipelines[code] = KPipeline(lang_code=code, repo_id="hexgrad/Kokoro-82M")
        results = list(pipelines[code](text, voice=voice, speed=speed))
        audio = np.concatenate([r.audio.numpy() for r in results])
        path = OUT / f"{role}_{voice}.wav"
        sf.write(path, audio, 24000)
        timed = sum(1 for r in results for t in (r.tokens or []) if t.start_ts is not None)
        print(f"{path.name}: {len(audio) / 24000:.2f}s, {timed} timed words")
