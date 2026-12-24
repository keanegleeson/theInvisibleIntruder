# Production Pipeline

How a room goes from script to playable. The office at Pine Grove is the reference example.

| Step | Source | Output in `Assets/_Project/Resources` |
|---|---|---|
| Room | `tools/blender/room_office.py`, using `kit.py` | `Rooms/office_<standpoint>.png` (8192 x 4096), `Rooms/close_<item>.png` |
| Character | `CAST` in `tools/blender/character.py`, exported by `export_character.py` | `Cast/<name>/` |
| Dialogue | `tools/voice/office.json`, spoken by `speak.py` | `Voice/*.wav`, `Voice/office_lines.json` with mouth cues |
| Music and sound | `tools/music/compose.py` | `Sound/*.wav` |
| Interaction | `Scripts/Exploration/OfficeContent.cs` | Hotspots, questions and journal notes |

## Commands

```powershell
$py  = "tools\.venv\Scripts\python.exe"
$lts = "tools\_work\blender-4.5.18-windows-x64\blender.exe"          # rooms
$new = "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" # characters

& $py tools\fetch_polyhaven.py                                   # CC0 props, surfaces, skies
& $py tools\fetch_characters.py                                  # MPFB and CC0 character packs
& $lts -b --python tools\blender\photo_lake.py                   # then apply the sepia pass to photo_lake.png
& $lts -b --python tools\blender\room_office.py -- draft         # quick 2K views in tools\_work\draft
& $lts -b --python tools\blender\room_office.py -- pano          # final 8K views in tools\_work\final
& $new -b --python tools\blender\export_character.py -- lena
& $py tools\voice\speak.py tools\voice\office.json
& $py tools\music\compose.py
powershell -ExecutionPolicy Bypass -File tools\build_office.ps1  # build, self-running tour, screenshots
```

Copy approved views from `tools\_work\draft` or `final` into `Resources/Rooms`.

## Things to know

- **Two Blenders.** Blender 5.3 needs NVIDIA driver 580 or newer to use the GPU. This laptop has 526.47, so 5.3 silently renders on the CPU. The portable 4.5 LTS copy uses the GPU with the current driver.
- **PyTorch is pinned to 2.8.0** in `tools/.venv`; newer versions break the voice engine.
- **Coordinates match.** Hotspots and occluders use the Blender room coordinates. An occluder is a box that shows the painted view but writes depth, so characters can stand behind furniture.
- **Skin under clothing is removed** at export, so bodies cannot show through garments.
- **Self-running tour.** `TheInvisibleIntruder.exe -tour <folder>` plays the scene through its normal code and saves screenshots.

## Asset licences

| Asset | Licence |
|---|---|
| Poly Haven props, surfaces, skies | CC0 |
| MakeHuman system assets and the packs listed in `fetch_characters.py` | CC0 |
| Kokoro voice model | Apache 2.0 |
| GeneralUser GS SoundFont | Free for music use; its author cannot trace every original sample, so review before any commercial release |
| Segoe Script lettering in the register | Windows font; replace before any public release |
