# Tooling and Environment

> Snapshot of this laptop as of 24 December 2026. Update when tools are added or versions change.

## Machine

| Item | Value |
|---|---|
| OS | Windows 11 Home |
| CPU | Intel Core i7-12700H (14 cores / 20 threads) |
| RAM | 15.7 GB |
| GPU | NVIDIA RTX 3060 Laptop GPU (4 GB VRAM reported) |
| Free disk | ~157 GB at planning time |
| PowerShell | Windows PowerShell 5.1 for agent shell commands |

This comfortably meets Unity 6.7 LTS for a 2D/2.5D project. If we ever move to full 3D or heavy baked lighting, 32 GB RAM is advisable.

## Installed for this project

| Tool | Version | Notes |
|---|---|---|
| Git + Git LFS | system | Repo initialized at workspace root; LFS enabled locally |
| Unity Hub | 4.0.4 | Installed per-user via winget (`Unity.UnityHub`) |
| Unity CLI | 1.4.0 | Installed per-user via winget (`Unity.CLI`); command is `unity` |
| Unity ID / license | Keane Gleeson | Signed in; free **Unity Personal** license activated via CLI |
| Visual Studio Community 2026 | 18.13.2 | Installed with **Game development with Unity** + **Desktop development with C++** workloads; MSVC 14.52.37025 and Windows SDK 10.0.26100.0 present |
| Unity Editor | 6000.7.1f1 (d6f3d73be958) | Installed at `C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe` with **Windows Build Support (IL2CPP)**; `unity editors -i` lists it |
| .NET SDK | 11.0.101 | At `C:\Program Files\dotnet\dotnet.exe` (not on the default PowerShell PATH in this session) |

## Useful commands

```powershell
# Refresh PATH in the current shell after a winget install
$env:Path = [Environment]::GetEnvironmentVariable('Path','Machine') + ';' + [Environment]::GetEnvironmentVariable('Path','User')

# Account, license, editor status
unity auth status
unity license status
unity editors -i

# Releases and modules
unity releases --lts --limit 5
unity modules 6000.7.1f1

# Install / repair the editor (needs UAC approval)
unity install 6000.7.1f1 -m windows-il2cpp --accept-eula --yes

# Project already created in game/TheInvisibleIntruder with the 2D (URP) template.

# Configure project, create Boot scene, and build the Windows IL2CPP smoke player
& "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -nographics -quit `
  -projectPath "C:\Users\keane\Documents\theInvisibleIntruder\game\TheInvisibleIntruder" `
  -executeMethod TheInvisibleIntruder.EditorTools.ProjectSetup.SetupAndSmokeBuild `
  -logFile "$env:TEMP\unity-smoke-build.log"

# Run EditMode tests
& "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -nographics -runTests `
  -testPlatform EditMode -testResults "$env:TEMP\ti-editmode-results.xml" `
  -projectPath "C:\Users\keane\Documents\theInvisibleIntruder\game\TheInvisibleIntruder" `
  -logFile "$env:TEMP\ti-editmode-tests.log"
```

> `unity projects create` requires the parent output directory to exist, and the Unity Editor install needs UAC approval even though Unity Hub and CLI can be installed per-user.

## Planned but not installed yet

| Tool | Why | Plan |
|---|---|---|
| FMOD Studio + FMOD for Unity | Adaptive music, ambience, mix | Download Studio 2.04 manually; free for indie teams under $200k revenue |
| Yarn Spinner | Branching dialogue | Add via Unity Package Manager / OpenUPM if it fits cleanly; otherwise structured data first |
| Krita | Painted backgrounds/portraits, layered source art | winget `KDE.Krita` when art production starts |
| Inkscape | UI vector assets, shell motifs, icons | winget `Inkscape.Inkscape` when UI production starts |
| REAPER | Music production if composing in-house | winget `Cockos.REAPER` (paid; trial available) |
| ffmpeg | Audio conversion, loudness checks, video capture | winget `Gyan.FFmpeg` or `ffmpeg` when needed |
| Blender | Only if a 3D prop or reference is ever needed | Not needed for 2.5D slice |

## Repository setup

- Git repo at workspace root, default branch `main`.
- `.gitignore` excludes Unity `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, IDE project files, and local work folders.
- `.gitattributes` forces LF for Unity YAML and text, and routes PNG/PSD/WAV/MP3/OGG/FBX/FMOD banks etc. through Git LFS.
- Unity project lives at `game/TheInvisibleIntruder/`; docs live at `docs/`.

## Sign-in and licensing notes

- Unity Hub/Editor require a Unity ID. `unity auth login` opens a browser flow; completing sign-in and 2FA is the user's step.
- `unity license activate --personal --accept-eula` activates the free Personal license without opening Hub.
- Editor install requires UAC elevation even when Unity Hub/CLI were installed per-user.
- Visual Studio Community is free for this use; signing in to Visual Studio is optional for building.

## Verification checklist (completed 24 December 2026)

```powershell
unity editors -i
unity license status
Test-Path "${env:ProgramFiles}\Microsoft Visual Studio\18\Community\VC\Tools\MSVC"
Test-Path "C:\Program Files (x86)\Windows Kits\10\Include"
```

Results:

- Unity **6000.7.1f1** installed with `windows-il2cpp`; editor lists the Windows module.
- License status: Unity Personal **Assigned**.
- Visual Studio 18.13.2 registered; MSVC 14.52.37025 present; Windows SDK 10.0.26100.0 present.
- `unity projects create TheInvisibleIntruder --output-dir ...\game --editor-version 6000.7.1f1 --template 2d` succeeded and registered the project with Unity Hub.

## First smoke test (passed)

1. Created the project from the **2D (URP)** template; removed template tutorial assets.
2. Added `ProjectSetup.cs` (editor) and `SmokeBootstrap.cs` (temporary boot screen).
3. `ProjectSetup.SetupAndSmokeBuild` configured Windows x64 / IL2CPP, created `Assets/_Project/Scenes/Boot.unity`, and built `Builds/Smoke/TheInvisibleIntruder.exe`.
4. Build report: **Succeeded**, 0 errors, 0 warnings; output size about 1.04 GB (includes symbols/backup folder in the smoke build).
5. Launched the `.exe` directly (not through Unity) with `-screen-width 1280 -screen-height 720 -screen-fullscreen 0 -logFile ...`:
   - process alive and responding after 8 seconds;
   - window title `The Invisible Intruder`;
   - Direct3D 12 on NVIDIA GeForce RTX 3060 Laptop GPU;
   - no exceptions or errors in the player log.
6. Build output is ignored by Git (only source/project settings are committed).

## Runtime slice build and playthrough (verified 24 December 2026)

The runtime game (`GameRoot`, screens, phone overlay, save service, content definitions) replaced the temporary `SmokeBootstrap` screen and is now built into `Builds/Smoke/TheInvisibleIntruder.exe`.

- **EditMode tests:** **19 passed, 0 failed** — the original 11 puzzle tests plus `ContentIntegrityTests` (story graph validity and reachability from every entry node, evidence catalog and unique ids, objective walk, note unlocking, watch prerequisites including the crate flag, phone-friend reachability, `SaveService` normalize/repair).
- **Build:** `TheInvisibleIntruder.EditorTools.ProjectSetup.SetupAndSmokeBuild` → `Succeeded`, 0 errors, 1 warning, ~1,047 MB in `Builds/Smoke/` (includes symbols/backup folder; release packaging will strip them).
- **Launch check:** `TheInvisibleIntruder.exe -screen-width 1600 -screen-height 900 -screen-fullscreen 0 -logFile ...` starts windowed, stays responsive, window title `The Invisible Intruder`, zero exceptions/errors in the player log.
- **Scripted playthrough (UI automation):** a helper (`%TEMP%\ti-ui.ps1`, not in the repo) drives real mouse clicks/keystrokes at scaled design coordinates and captures screenshots. Verified visually through the whole slice: title screen, prologue (Carson and Hannah phone calls with topics and hints), arrival at Pine Grove, the lake tip overlay, office hub (Lena, Elias, crate unlock), dock clues (cleat, fresh mud, tow rig / rag), kitchen (pantry search, recipe card), soup minigame (wrong-ingredient and wrong-method rejection, completion), Four Seasons Window (wrong placement rejected, hint, correct solve, map fragment), waterline scouting with George, Night Watch roster (incomplete roster rejected, solve, dialogue and stakeout set piece with both choices), Case Board (wrong verdict rejected, correct verdict), resolution story, ending screen, new game plus, journal tabs, hints overlay, phone chooser, and pause menu.
- **State gates verified in play:** waterline scouting requires `cleat_found` plus the crate open; Night Watch is locked until the crate is open, Lena and Elias have been met, and the cleat has been found; the Case Board unlocks only after the Night Watch set piece completes.

### Notes for future builds

- The `Builds/Smoke/TheInvisibleIntruder_BackUpThisFolder_ButDontShipItWithYourGame` folder and debug symbols are development artifacts; release packaging will exclude them.
- Design/puzzle tests live in `Assets/_Project/Tests/EditMode` and run under Unity Test Framework (EditMode).
- Runtime scripts now use `TheInvisibleIntruder.Runtime.asmdef`; editor scripts use `TheInvisibleIntruder.Editor.asmdef`; tests reference the runtime assembly.

### Test run (passed)

- `unity -batchmode -nographics -runTests -testPlatform EditMode` executed **11 tests: 11 passed, 0 failed, 0 skipped**.
- Coverage so far: `FourSeasonsPuzzle` unique-solution, canonical solution, rejected alternative orders, canonical attributes, incomplete board; `NightWatchRosterPuzzle` unique-solution, canonical roster, near-miss clue C6, clue C5 violation, duplicate-hour validation.
- The Unity smoke build was rebuilt after adding the assembly definitions and puzzle code: **Succeeded**, 0 errors, 0 warnings; the final `.exe` launched again, stayed responsive, and logged zero exceptions.

## Cost and licensing cautions

- Unity Personal: free under Unity's revenue/funding threshold; check current terms.
- FMOD: free for indie teams under $200k annual revenue; otherwise $2,000/title (confirm current terms).
- REAPER: paid license (discounted personal license available); trial otherwise.
- Rider: free for non-commercial use; Visual Studio Community is the default to avoid a licensing decision now.
- **Nancy Drew IP:** protected franchise. This is planned as a private fan project. Public/commercial release needs permission from rights holders. All assets are original; we do not extract or reuse Her Interactive or book-cover assets.
