"""Performs the directed lines of a script with Qwen3-TTS and keeps the best take of each.

tools/.venv-acting/Scripts/python.exe tools/voice/act.py tools/voice/office.json [line ids...]

Each line is spoken several times from its written direction. A take is kept when every word is
right and the voice matches the character's reference clip. speak.py then adds mouth shapes.
"""
import difflib
import json
import pathlib
import re
import sys

import librosa
import numpy as np
import soundfile as sf
import torch
import whisper
from huggingface_hub import snapshot_download
from qwen_tts import Qwen3TTSModel
from scipy.signal import resample_poly

ROOT = pathlib.Path(__file__).resolve().parents[2]
TAKES = ROOT / "tools/_work/acting"
REFERENCE = ("Well, I grew up right here on the lake. My father built the dock, and I painted it, every single summer. "
             "It isn't much, I know. But it's mine.")
COUNT = 6


def words(text):
    text = text.lower().replace("mister", "mr").replace("twelve", "12").replace("\u2019", "'")
    return re.findall(r"[a-z0-9']+", text)


def accuracy(wanted, heard):
    return difflib.SequenceMatcher(None, words(wanted), words(heard), autojunk=False).ratio()


def trim(audio, rate):
    loud = np.flatnonzero(np.abs(audio) > .012 * max(1e-4, np.abs(audio).max()) + .002)
    if not len(loud):
        return audio
    return audio[max(0, loud[0] - int(.05 * rate)):loud[-1] + int(.16 * rate)]


def voiceprint(model, audio, rate):
    audio = resample_poly(audio, 24000, rate) if rate != 24000 else audio
    vector = model.model.extract_speaker_embedding(audio=audio.astype(np.float32), sr=24000).float().flatten()
    return vector / vector.norm()


def melody(audio, rate):
    """Median pitch in semitones and how far the voice moves around it."""
    pitch, voiced, _ = librosa.pyin(audio, fmin=110, fmax=520, sr=rate, frame_length=2048)
    notes = 12 * np.log2(pitch[voiced & np.isfinite(pitch)] / 100)
    return float(np.median(notes)), float(np.percentile(notes, 90) - np.percentile(notes, 10))


def misread(wanted, heard):
    """Counts questions performed as statements, or statements as questions."""
    return abs(wanted.count("?") - heard.count("?"))


def load(name):
    return Qwen3TTSModel.from_pretrained(snapshot_download(f"Qwen/{name}"), device_map="cuda:0", dtype=torch.bfloat16, attn_implementation="sdpa")


def main():
    script = json.loads(pathlib.Path(sys.argv[1]).read_text("utf8"))
    only = set(sys.argv[2:])
    TAKES.mkdir(parents=True, exist_ok=True)
    cast = {name: v["acted"] for name, v in script["voices"].items() if "acted" in v}
    lines = [l for l in script["lines"] if l["speaker"] in cast and (not only or l["id"] in only)]

    actor = load("Qwen3-TTS-12Hz-1.7B-VoiceDesign")

    def perform(text, instruct, count):
        takes = []
        while len(takes) < count:
            batch = min(3, count - len(takes))
            with torch.inference_mode():
                audio, rate = actor.generate_voice_design(text=[text] * batch, language=["English"] * batch, instruct=[instruct] * batch, max_new_tokens=300)
            takes += [trim(np.asarray(a, dtype=np.float32), rate) for a in audio]
            torch.cuda.empty_cache()
        return takes, rate
    for name, persona in cast.items():
        path = TAKES / f"reference_{name.split()[0].lower()}.wav"
        if not path.exists():
            audio, rate = perform(REFERENCE, persona + " Fond, a little tired, quietly proud.", 1)
            sf.write(path, audio[0], rate)
    for line in lines:
        note = TAKES / f"{line['id']}_takes.txt"
        brief = line["text"] + line["direction"] + cast[line["speaker"]]
        if note.exists() and note.read_text("utf8") == brief:
            continue
        torch.manual_seed(sum(map(ord, line["id"])))
        audio, rate = perform(line["text"], cast[line["speaker"]] + " " + line["direction"], COUNT)
        for index, take in enumerate(audio):
            sf.write(TAKES / f"{line['id']}_take{index}.wav", take, rate)
        note.write_text(brief, "utf8")
        print("PERFORMED", line["id"], [round(len(a) / rate, 1) for a in audio], flush=True)
    del actor
    torch.cuda.empty_cache()

    torch.cuda.empty_cache()
    judge = load("Qwen3-TTS-12Hz-0.6B-Base")
    ears = whisper.load_model("small.en", device="cpu")
    takes = {}
    for line in lines:
        target = voiceprint(judge, *sf.read(TAKES / f"reference_{line['speaker'].split()[0].lower()}.wav", dtype="float32"))
        for index in range(COUNT):
            audio, rate = sf.read(TAKES / f"{line['id']}_take{index}.wav", dtype="float32")
            heard = ears.transcribe(resample_poly(audio, 16000, rate).astype(np.float32), word_timestamps=True, fp16=False, language="en")
            timing = [{"w": w["word"].strip(), "a": round(float(w["start"]), 3), "b": round(float(w["end"]), 3)} for s in heard["segments"] for w in s["words"]]
            height, spread = melody(audio, rate)
            takes.setdefault(line["id"], []).append({"index": index, "exact": accuracy(line["text"], heard["text"]), "alike": float(voiceprint(judge, audio, rate) @ target),
                                                     "height": height, "spread": spread, "length": len(audio) / rate, "timing": timing, "heard": heard["text"].strip()})
    for speaker in cast:
        home = np.median([t["height"] for l in lines if l["speaker"] == speaker for t in takes[l["id"]]] or [0])
        for line in (l for l in lines if l["speaker"] == speaker):
            usual = np.median([t["length"] for t in takes[line["id"]]])
            for take in takes[line["id"]]:
                take["score"] = (take["exact"] * 4 + take["alike"] - .10 * max(0, abs(take["height"] - home) - 1) + .05 * min(take["spread"], 11)
                                 - .15 * misread(line["text"], take["heard"]) - .6 * abs(take["length"] / usual - 1))
            best = max(takes[line["id"]], key=lambda t: t["score"])
            audio, rate = sf.read(TAKES / f"{line['id']}_take{best['index']}.wav", dtype="float32")
            sf.write(TAKES / f"{line['id']}.wav", audio, rate)
            (TAKES / f"{line['id']}.json").write_text(json.dumps({"text": line["text"], "words": best["timing"]}), "utf8")
            others = " ".join("%+.1f/%.0f" % (t["height"] - home, t["spread"]) for t in takes[line["id"]])
            print(f"KEPT {line['id']} take {best['index']} words {best['exact']:.2f} pitch {best['height'] - home:+.1f} range {best['spread']:.1f} "
                  f"(all {others}) {best['heard']}", flush=True)
    print("ACTING_OK", len(lines))


main()
