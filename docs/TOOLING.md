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
| Visual Studio Community 2026 | 18.13.2 | `vs_Community_2026.exe` launched with ManagedGame + NativeDesktop workloads + recommended components |
| Unity Editor | 6000.7.1f1 (pending) | Installing with `windows-il2cpp` module; verify with `unity editors -i` |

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

# Create the project once the editor is installed
unity projects create TheInvisibleIntruder --output-dir "C:\Users\keane\Documents\theInvisibleIntruder\game" --editor-version 6000.7.1f1 --template 2d
```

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

## Verification checklist once installs finish

```powershell
unity editors -i
unity license status
& "${env:ProgramFiles}\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.exe" --version  # may open GUI; check install instead
Test-Path "${env:ProgramFiles}\Microsoft Visual Studio\18\Community\VC\Tools\MSVC"
Test-Path "C:\Program Files (x86)\Windows Kits\10\Include"
```

Expected: Unity 6000.7.1f1 installed with `windows-il2cpp`, license assigned, MSVC C++ toolchain and Windows 10/11 SDK present for IL2CPP.

## First smoke test

1. Create the 2D (URP) Unity project under `game/TheInvisibleIntruder/`.
2. Open once in batch mode to import packages and confirm no license errors.
3. Add a minimal scene and build script; run a Windows x64 IL2CPP build to `Builds/Smoke/`.
4. Launch the resulting `.exe` and confirm a window opens, logs are clean, and `Application.persistentDataPath` is writable.
5. Commit the project skeleton and first green build log.

## Cost and licensing cautions

- Unity Personal: free under Unity's revenue/funding threshold; check current terms.
- FMOD: free for indie teams under $200k annual revenue; otherwise $2,000/title (confirm current terms).
- REAPER: paid license (discounted personal license available); trial otherwise.
- Rider: free for non-commercial use; Visual Studio Community is the default to avoid a licensing decision now.
- **Nancy Drew IP:** protected franchise. This is planned as a private fan project. Public/commercial release needs permission from rights holders. All assets are original; we do not extract or reuse Her Interactive or book-cover assets.
