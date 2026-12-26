# Production Pipeline

How a room goes from script to playable. The office at Pine Grove is the reference example; Madame Tarantella's tent follows the same steps with `room_tent.py`, `tent_papers.py`, `tent.json`, `tools/music/tent.py` and `TentContent.cs`. The Red Barn uses `room_barn.py`, `barn_papers.py`, `barn.json`, `tools/music/barn.py` and `BarnContent.cs`. The Mountaintop Inn uses `room_inn.py`, `inn_papers.py`, `inn.json`, `tools/music/inn.py` and `InnContent.cs`. The Shell Collection uses `room_finale.py`, `finale_papers.py`, `shells.py` (every shell and skull is grown by formula), `finale.json`, `tools/music/finale.py` and `FinaleContent.cs`. Telephones are in `phones.py`, and clothes the asset packs lack are cut in `tailor.py`. Telephone hints for every stop live in `hints.json`.

| Step | Source | Output in `Assets/_Project/Resources` |
|---|---|---|
| Room | `tools/blender/room_office.py`, using `kit.py` | `Rooms/office_<standpoint>.png` (8192 x 4096), `Rooms/close_<item>.png` |
| Character | `CAST` in `tools/blender/character.py`, exported by `export_character.py` | `Cast/<name>/` |
| Dialogue | `tools/voice/office.json`. Characters with a `persona` are performed by `act.py` in one locked voice; the rest are spoken by `speak.py`, which also adds mouth cues | `Voice/*.wav`, `Voice/office_lines.json` with mouth cues |
| Music and sound | `tools/music/compose.py` | `Sound/*.wav` |
| Interaction | `Scripts/Exploration/OfficeContent.cs` | Hotspots, questions and journal notes. `OfficeChapter.cs` and `TentChapter.cs` hold the story beats, `PuzzlePanel.cs` the puzzles |

## Commands

```powershell
$py  = "tools\.venv\Scripts\python.exe"
$lts = "tools\_work\blender-4.5.18-windows-x64\blender.exe"          # rooms
$new = "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" # characters

& $py tools\fetch_polyhaven.py                                   # CC0 props, surfaces, skies
& $py tools\fetch_characters.py                                  # MPFB and CC0 character packs
& $py tools\blender\pages.py                                     # printed pages of the readable books
& $lts -b --python tools\blender\room_office.py -- books         # book close-ups
& $lts -b --python tools\blender\photo_lake.py                   # then apply the sepia pass to photo_lake.png
& $lts -b --python tools\blender\room_office.py -- draft         # quick 2K views in tools\_work\draft
& $lts -b --python tools\blender\room_office.py -- pano          # final 8K views in tools\_work\final
& $new -b --python tools\blender\export_character.py -- lena
& tools\.venv-acting\Scripts\python.exe tools\voice\act.py tools\voice\office.json   # directed takes, keeps the best
& $py tools\voice\speak.py tools\voice\office.json
& $py tools\music\compose.py
powershell -ExecutionPolicy Bypass -File tools\build_office.ps1  # build, self-running tour, screenshots
```

Copy approved views from `tools\_work\draft` or `final` into `Resources/Rooms`.

## Things to know

- **One voice per character.** `act.py` invents a voice from the persona once and keeps the clip in `tools/voice/cast`. Every later line is cloned from that clip. Delete the clip only to recast the character everywhere.
- **Quick set previews** can run on the processor while voices use the graphics card: set `TI_CPU=1` before running Blender. It slows the voices a lot.
- **Pitch targets.** A persona can carry `"hertz"`. `act.py` measures each audition and prefers voices near that pitch.
- **Hints.** Each chapter's `HintKey` names the current step. Add `hannah_<step>` and `carson_<step>` lines to `hints.json` for every new step.
- **Changing a view during the story.** Override `Chapter.View`. The barn yard switches to `yard2` after Ned is taken.
- **Seated characters** are standing models lowered behind a table. The floor and table occluders hide the rest.
- **Two Blenders.** Blender 5.3 needs NVIDIA driver 580 or newer to use the GPU. This laptop has 526.47, so 5.3 silently renders on the CPU. The portable 4.5 LTS copy uses the GPU with the current driver.
- **PyTorch is pinned to 2.8.0** in `tools/.venv`; newer versions break the voice engine.
- **Acting needs its own environment.** `tools/.venv-acting` holds PyTorch 2.7.1 (cu118) and `qwen-tts`. It needs about 5 GB of graphics memory, so do not render at the same time.
- **Test more than one window shape.** `build_office.ps1` plays the tour at 16:10; pass `-Height 900` for 16:9.
- **Coordinates match.** Hotspots and occluders use the Blender room coordinates. An occluder is a box that shows the painted view but writes depth, so characters can stand behind furniture.
- **Skin under clothing is removed** at export, so bodies cannot show through garments.
- **Self-running tour.** `TheInvisibleIntruder.exe -tour <folder>` plays the scene through its normal code and saves screenshots.

## Asset licences

| Asset | Licence |
|---|---|
| Poly Haven props, surfaces, skies | CC0 |
| MakeHuman system assets and most packs listed in `fetch_characters.py` | CC0 |
| "Adrienne", "50s Updo" and "Wavy Bob" hair by Elvaerwyn | CC-BY, credit required |
| Sleeveless shirt and short jeans by punkduck (shirts03 and pants03 packs); the check pattern is ours | CC-BY, credit required |
| Book engravings in `tools/art` | Generated with Muse Image 2.0, conch retouched; check the service's terms before any public release |
| Qwen3-TTS voice models | Apache 2.0 |
| Kokoro voice model | Apache 2.0 |
| GeneralUser GS SoundFont | Free for music use; its author cannot trace every original sample, so review before any commercial release |
| Segoe Script lettering in the register | Windows font; replace before any public release |

**Keep the display on during the self-running tour.** With the screen asleep the player stalled twice at random points; with it awake the same build finished every time.
