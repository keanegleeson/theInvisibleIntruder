"""Performs a script's acted characters, each locked to a single voice.

tools/.venv-acting/Scripts/python.exe tools/voice/act.py tools/voice/tent.json [line ids...]

1. Auditions: Qwen3-TTS VoiceDesign invents a voice from the persona, once, and the best clip is kept
   in tools/voice/cast. That clip is the character from then on, in every chapter.
2. Lines: Qwen3-TTS Base speaks every line in that exact voice, several times.
3. Choice: the kept take has every word right, sounds like the character to an independent speaker
   recogniser, sits near their usual pitch and is not flat. speak.py then adds mouth shapes.
"""
import difflib
import gc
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
CAST = ROOT / "tools/voice/cast"
TAKES = ROOT / "tools/_work/acting"
MODELS = ROOT / "tools/_work/models"
AUDITIONS, COUNT = 6, 6
NUMBERS = {"mister": "mr", "missus": "mrs", "two dollars": "$2", "twelve": "12", "seven": "7", "ten": "10", "twenty": "20", "nineteen": "19", "okay": "ok", "alright": "all right"}


def words(text):
    text = text.lower().replace("\u2019", "'").replace("-", " ")
    for word, short in NUMBERS.items():
        text = re.sub(rf"\b{word}\b", short, text)
    return re.findall(r"[a-z0-9']+", text)


def accuracy(wanted, heard):
    return difflib.SequenceMatcher(None, words(wanted), words(heard), autojunk=False).ratio()


def trim(audio, rate):
    loud = np.flatnonzero(np.abs(audio) > .012 * max(1e-4, np.abs(audio).max()) + .002)
    if not len(loud):
        return audio
    return audio[max(0, loud[0] - int(.05 * rate)):loud[-1] + int(.16 * rate)]


def melody(audio, rate):
    """Median pitch in semitones and how far the voice moves around it."""
    pitch, voiced, _ = librosa.pyin(audio, fmin=65, fmax=520, sr=rate, frame_length=2048)
    notes = 12 * np.log2(pitch[voiced & np.isfinite(pitch)] / 100)
    if len(notes) < 4:
        return 0.0, 0.0
    return float(np.median(notes)), float(np.percentile(notes, 90) - np.percentile(notes, 10))


def load(name):
    folder = MODELS / "qwen-base" if name.endswith("Base") else snapshot_download(f"Qwen/{name}")
    return Qwen3TTSModel.from_pretrained(str(folder), device_map="cuda:0", dtype=torch.bfloat16, attn_implementation="sdpa")


def release():
    gc.collect()
    torch.cuda.empty_cache()


class Judge:
    def __init__(self):
        from speechbrain.inference.speaker import EncoderClassifier
        from speechbrain.utils.fetching import LocalStrategy
        folder = str(MODELS / "ecapa")
        self.voices = EncoderClassifier.from_hparams(source=folder, savedir=str(TAKES / "ecapa"), overrides={"pretrained_path": folder}, local_strategy=LocalStrategy.COPY)
        self.ears = whisper.load_model("small.en", device="cpu")

    def print(self, audio, rate):
        audio = resample_poly(audio, 16000, rate).astype(np.float32)
        vector = self.voices.encode_batch(torch.from_numpy(audio)[None]).flatten()
        return vector / vector.norm()

    def hear(self, audio, rate):
        heard = self.ears.transcribe(resample_poly(audio, 16000, rate).astype(np.float32), word_timestamps=True, fp16=False, language="en")
        timing = [{"w": w["word"].strip(), "a": round(float(w["start"]), 3), "b": round(float(w["end"]), 3)} for s in heard["segments"] for w in s["words"]]
        return heard["text"].strip(), timing


def key(name):
    return name.split()[0].lower() if not name.startswith("Madame") else "tarantella"


def audition(cast, judge):
    missing = {n: v for n, v in cast.items() if not (CAST / f"{key(n)}.wav").exists()}
    if not missing:
        return
    CAST.mkdir(parents=True, exist_ok=True)
    actor = load("Qwen3-TTS-12Hz-1.7B-VoiceDesign")
    for name, voice in missing.items():
        torch.manual_seed(sum(map(ord, name)))
        clips = []
        for _ in range(AUDITIONS // 2):
            with torch.inference_mode():
                audio, rate = actor.generate_voice_design(text=[voice["sample"]] * 2, language=["English"] * 2, instruct=[voice["persona"]] * 2, max_new_tokens=300)
            clips += [trim(np.asarray(a, dtype=np.float32), rate) for a in audio]
            release()
        prints = [judge.print(c, rate) for c in clips]
        centre = sum(prints) / len(prints)
        if "like" in voice:
            centre = judge.print(*sf.read(CAST / f"{key(voice['like'])}.wav", dtype="float32"))
        ranked = []
        for index, clip in enumerate(clips):
            exact, (height, spread), alike = accuracy(voice["sample"], judge.hear(clip, rate)[0]), melody(clip, rate), float(prints[index] @ centre)
            hertz = 100 * 2 ** (height / 12)
            miss = abs(12 * np.log2(hertz / voice["hertz"])) if "hertz" in voice else 0
            ranked.append((exact * 4 + alike + .05 * min(spread, 12) - .25 * max(0, miss - .5), index, exact, alike, spread, hertz))
            print(f"AUDITION {name} {index} words {exact:.2f} pitch {hertz:.0f} Hz range {spread:.1f}", flush=True)
            sf.write(TAKES / f"audition_{key(name)}_{index}.wav", clip, rate)
        best = max(ranked)
        sf.write(CAST / f"{key(name)}.wav", clips[best[1]], rate)
        (CAST / f"{key(name)}.txt").write_text(voice["sample"], "utf8")
        print(f"CAST {name} clip {best[1]} words {best[2]:.2f} alike {best[3]:.2f} range {best[4]:.1f} pitch {best[5]:.0f} Hz", flush=True)
    del actor
    release()


def main():
    script = json.loads(pathlib.Path(sys.argv[1]).read_text("utf8"))
    only = set(sys.argv[2:])
    TAKES.mkdir(parents=True, exist_ok=True)
    cast = {name: v for name, v in script["voices"].items() if "persona" in v}
    lines = [l for l in script["lines"] if l["speaker"] in cast and (not only or l["id"] in only)]
    judge = Judge()
    audition(cast, judge)

    stage, batch = None, 2
    for name in cast:
        mine = [l for l in lines if l["speaker"] == name]
        clip, sample = CAST / f"{key(name)}.wav", (CAST / f"{key(name)}.txt").read_text("utf8")
        stamp = f"{clip.stat().st_size}"
        due = []
        for line in mine:
            note = TAKES / f"{line['id']}_takes.txt"
            if not note.exists() or note.read_text("utf8") != stamp + line["text"]:
                due.append(line)
        if not due:
            continue
        stage = stage or load("Qwen3-TTS-12Hz-1.7B-Base")
        with torch.inference_mode():
            prompt = stage.create_voice_clone_prompt(ref_audio=str(clip), ref_text=sample)
        for line in due:
            torch.manual_seed(sum(map(ord, line["id"])))
            takes = []
            while len(takes) < COUNT:
                try:
                    with torch.inference_mode():
                        audio, rate = stage.generate_voice_clone(text=[line["text"]] * batch, language=["English"] * batch, voice_clone_prompt=prompt * batch, max_new_tokens=260)
                    takes += [trim(np.asarray(a, dtype=np.float32), rate) for a in audio]
                except torch.OutOfMemoryError:
                    if batch == 1:
                        raise
                    batch = 1
                release()
            for index, take in enumerate(takes[:COUNT]):
                sf.write(TAKES / f"{line['id']}_take{index}.wav", take, rate)
            (TAKES / f"{line['id']}_takes.txt").write_text(stamp + line["text"], "utf8")
            (TAKES / f"{line['id']}.json").unlink(missing_ok=True)
            print("PERFORMED", line["id"], [round(len(a) / rate, 1) for a in takes], flush=True)
    del stage
    release()

    for name in cast:
        mine = [l for l in lines if l["speaker"] == name]
        if all((TAKES / f"{l['id']}.json").exists() for l in mine):
            continue
        audio, rate = sf.read(CAST / f"{key(name)}.wav", dtype="float32")
        target, home = judge.print(audio, rate), melody(audio, rate)[0]
        likeness = []
        for line in mine:
            takes = []
            for index in range(COUNT):
                audio, rate = sf.read(TAKES / f"{line['id']}_take{index}.wav", dtype="float32")
                heard, timing = judge.hear(audio, rate)
                height, spread = melody(audio, rate)
                takes.append({"index": index, "exact": accuracy(line["text"], heard), "alike": float(judge.print(audio, rate) @ target), "height": height - home,
                              "spread": spread, "length": len(audio) / rate, "timing": timing, "heard": heard, "asks": abs(line["text"].count("?") - heard.count("?"))})
            usual = np.median([t["length"] for t in takes])
            for take in takes:
                take["score"] = (take["exact"] * 4 + take["alike"] * 1.6 - .08 * max(0, abs(take["height"]) - 2) + .03 * min(take["spread"], 11)
                                 - .12 * take["asks"] - .6 * abs(take["length"] / usual - 1))
            best = max(takes, key=lambda t: t["score"])
            audio, rate = sf.read(TAKES / f"{line['id']}_take{best['index']}.wav", dtype="float32")
            sf.write(TAKES / f"{line['id']}.wav", audio, rate)
            (TAKES / f"{line['id']}.json").write_text(json.dumps({"text": line["text"], "words": best["timing"]}), "utf8")
            likeness.append(best["alike"])
            flag = " CHECK" if best["exact"] < .93 or best["alike"] < .5 else ""
            print(f"KEPT {line['id']} words {best['exact']:.2f} alike {best['alike']:.2f} pitch {best['height']:+.1f} range {best['spread']:.1f}{flag} | {best['heard']}", flush=True)
        print(f"VOICE {name}: likeness min {min(likeness):.2f} mean {np.mean(likeness):.2f}", flush=True)
    print("ACTING_OK", len(lines))


main()
