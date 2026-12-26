# Decision Log

> Status values: **Accepted** (user-confirmed), **Default** (assistant default, user said "stick to defaults for now, revise as we go"), **Open** (needs a decision), **Superseded**.

| # | Date | Decision | Status | Notes |
|---|---|---|---|---|
| 1 | 2026-12-24 | Unity desktop game, not browser | Accepted | User-confirmed |
| 2 | 2026-12-24 | Late-1960s cozy-gothic road trip tone | Accepted | User-confirmed |
| 3 | 2026-12-24 | *Psycho*-inspired dark twist, teen PG-13, no gore | Default | Elder Elias Prizer as hidden Invisible Intruder; normalcy as threat, no stigmatizing mental illness |
| 4 | 2026-12-24 | First milestone: polished Pine Grove Camp vertical slice, 60–75 min | Accepted | Prologue + Pine Grove + cliffhanger |
| 5 | 2026-12-24 | All main characters featured with gameplay actions | Accepted | Helen/Jim/Burt/Dave slice art scope defaults to ensemble + radio/dialogue art for now |
| 6 | 2026-12-24 | Nancy/Ned argument but they end up together | Accepted | Friction seeded at Pine Grove; rupture at Red Barn; repair at Mountaintop; proven in finale; dialogue affects warmth, never outcome |
| 7 | 2026-12-24 | Learning layer: optional applied Field Notes + Kitchen Notes | Default | Discover → apply → explain; no trivia gates; 3 Field Notes + 1 Kitchen Note in slice |
| 8 | 2026-12-24 | Vegetarian cooking minigame "Hannah's Harvest Kitchen" | Default | Recipe sequencing and ingredient logic, no twitch; mushroom barley soup in slice; 8–10 dishes full game |
| 9 | 2026-12-24 | Logic puzzles as first-class mode; reusable logic-grid engine | Default | Night Watch roster in slice; master Five Haunts 5×5 and standalone puzzle book in full game |
| 10 | 2026-12-24 | Presentation: illustrated 2.5D point-and-click in Unity 6.7 LTS + URP 2D Renderer, Windows x64 first | Default | Not first-person 3D; 1920×1080 base |
| 11 | 2026-12-24 | Full game structure: prologue + five stops + finale, 5–6 hours | Default | Pine Grove → player's choice of Tarantella or Red Barn → the other → Mountaintop Inn → private shell collection / Room of Skulls |
| 12 | 2026-12-24 | One villain scheme: property scam + rare-shell forgery/smuggling using hidden service passages | Default | Wilbur, Beatrice, Madame Tarantella, Jeffers visible operators; Elias hidden architect |
| 13 | 2026-12-24 | Trim book's three extra tour couples to one supporting pair (Rita and Rod) | Default | Keeps focus on core cast; others can be background guests |
| 14 | 2026-12-24 | IDE: Visual Studio Community 2026 | Default | Rider would be considered only if project is definitively non-commercial |
| 15 | 2026-12-24 | Unity account and license: installed and activated (Unity Personal) during setup | Accepted | User completed sign-in in browser; assistant activated Personal license |
| 16 | 2026-12-24 | Score source: in-house composition with REAPER/FMOD, commissioned composer, or licensed music | **Open** | Slice builds behind an audio interface with original prototype cues; final quality needs a decision by ear. No decision required before project setup |
| 17 | 2026-12-24 | Public/commercial release vs private fan project | **Open** | Default assumption: private fan project. Public/commercial release requires rights-holder permission and original assets throughout |
| 18 | 2026-12-24 | Voice acting | Default | None in v1; text-led dialogue with portraits, music, and sound |
| 19 | 2026-12-24 | **Carson and Hannah are phone friends only** | Accepted — user design note | They never appear in person or on location. All their gameplay is through phone calls (roadside payphone, camp payphone, etc.), with dedicated phone-call art, topics, hint tiers, legal/recipe coaching, and relationship perspective |
| 20 | 2026-12-24 | Prologue moved off the Drew home set | Accepted — derived from #19 | Opens at a roadside payphone on the lake road; calls to Carson (office) and Hannah (Drew home) establish them as phone friends. No Drew home interior environment plate is in the slice |
| 21 | 2026-12-24 | Include an **Art Nouveau / Alphonse Mucha puzzle**: "The Four Seasons Window" | Accepted — user design note | Built into the Pine Grove slice as a required puzzle. Four original seasonal panels in Mucha's decorative style, plus brass-plaque clue poem, placement UI, solver test, and map-fragment reward. Original compositions, not copies of a specific Mucha work. Spec: `docs/PUZZLE_FOUR_SEASONS_WINDOW.md` |
| 22 | 2026-12-24 | Runtime UI stack: uGUI built in code onto a single persistent Canvas | Default (as built) | One `Boot.unity` scene with a `GameRoot` component; all screens, overlays, and procedural art helpers are C# (`Ui`, `Art`, `Screens/*`). UI Toolkit is not used. Input System only (`activeInputHandler: 1`) with `InputSystemUIInputModule.AssignDefaultActions()`. Revisit only if data-heavy screens need UXML. |
| 23 | 2026-12-24 | Content definitions in C# rather than ScriptableObjects for the slice | Default (as built) | Story nodes, evidence catalog, phone topics, and objectives live in `Core/GameContent.cs`, `StoryContent.cs`, `PhoneContent.cs` with stable snake_case ids and flags. Moving to authored data assets is the natural step when content volume grows; ids and save schema stay the same. |
| 24 | 2026-12-24 | Slice audio runs through a silent `IAudioService` stub | Default — pending decision #16 | `SilentAudioService` records the last requested music cue; screens only ever call the interface, so a real Unity/FMOD implementation can be dropped in without touching screen code. This is the slice's main known gap alongside prototype art. |
| 25 | 2026-12-24 | All slice art is procedural prototype art generated in code | Default (temporary) | Painted backgrounds, character portraits, phone-call art, and the Four Seasons panels are drawn procedurally in `UI/Art.cs` and `Screens/*`. Original and consistent, but placeholder-quality; replacing it with painted PNGs under `Assets/_Project/Art` is the next polish pass. |
| 26 | 2026-12-24 | Phone-friend rule is enforced by tests, not just prose | Accepted — derived from #19 | `ContentIntegrityTests` fails if any Carson or Hannah story node is not a phone call, and `PhoneContent` is the only place they speak. |

| 27 | 2026-12-24 | **Presentation overhaul: first-person exploration of pre-rendered 3D rooms** | Accepted, user request | Replaces #10, #22 and #25. Rooms are modelled in Blender and rendered as 360-degree views per standpoint. No scene tabs or action-button menus |
| 28 | 2026-12-24 | Real-time 3D characters with lip-sync | Default, awaiting user review of Lena | MPFB/MakeHuman CC0 assets, lit in Unity to match each room |
| 29 | 2026-12-24 | Full voice acting with free local AI voices (Kokoro) | Default, awaiting user review | Replaces #18. Scripts are JSON; voices can be recast or replaced by recordings without code changes |
| 30 | 2026-12-24 | Original score composed in code with sampled instruments | Default, awaiting user review | Resolves #16 for now; replaces #24. GeneralUser GS SoundFont |
| 31 | 2026-12-24 | Prove one finished room before rebuilding the rest | Accepted | The office preview gates the rest of Pine Grove, then stops 2 to 5 and the finale |
| 32 | 2026-12-24 | Nancy keeps the Kokoro `af_heart` voice | Accepted by user after playthrough | Do not change |
| 33 | 2026-12-24 | Lena is recast with a directed voice (Qwen3-TTS) and a more conversational script | Awaiting user review | Each line carries a written acting direction |
| 34 | 2026-12-24 | Lena's look follows the user's reference photo | Requested by user | Auburn side-swept waves, silver clip, red, white and blue check sleeveless shirt |
| 35 | 2026-12-24 | The full game gets a proper opening before Pine Grove | Requested by user | Build the prologue in VERTICAL_SLICE_PINEGROVE.md 3.1 as a first-person sequence, with titles |
| 36 | 2026-12-24 | Furniture that looks usable should be usable | Requested by user | Bookshelf has its own standpoint and four readable books |
| 37 | 2026-12-24 | Lena's look and the office style are approved | Accepted by user | The room style is now the standard for every stop |
| 38 | 2026-12-24 | Every acted character is locked to one voice clip | Requested by user after hearing Lena drift | Replaces the per-line voice directions in #33. Clips live in tools/voice/cast. A speaker recogniser checks each line against the clip |
| 39 | 2026-12-24 | Lena asks Nancy to answer the telephone | Requested by user | Also removed the "flat as a plate" simile |
| 40 | 2026-12-24 | Build one stop at a time and review it before the next | Requested by user | Madame Tarantella first, then Red Barn, Mountaintop Inn and the finale |
| 41 | 2026-12-24 | Madame Tarantella is Mabel Grubb of Trenton, a former vaudeville performer | Default | She was paid by notes and never met the man behind them. "Mr. Shore" is Elias Prizer, never said aloud |
| 42 | 2026-12-24 | Main menu with chapter choice and automatic saving | Default | The save is "tour.json" in the game's saves folder |
| 43 | 2026-12-24 | Bess is recast lower: warm and girly, but a normal speaking voice | Requested by user | Her old clip measured about 402 Hz, the new one about 222 Hz. Inspired by the sunny quality the user described, not a copy of any real person's voice |
| 44 | 2026-12-24 | Nancy can telephone home for hints at every step | Requested by user | Hannah gives a nudge, Carson gives the answer. A "Phone" button on the bar stands for the car telephone. The cellar has no phone, so Ned thinks aloud instead |
| 45 | 2026-12-24 | The Red Barn is built as Stop Three | Requested by user | Hoofprints, guest book, magic lantern, Ned's kidnapping, a playable cellar escape and the argument |
| 46 | 2026-12-24 | The choice about telling Ned carries from the tent into the barn | Default | It changes a few lines and never the outcome |
| 47 | 2026-12-24 | Groundwork for the inn and the finale is written, with two puzzles proven solvable | Requested by user | STOP_FOUR_MOUNTAINTOP_INN.md and STOP_FIVE_ROOM_OF_SKULLS.md. Not playable |
| 48 | 2026-12-24 | "Mrs. Shore" is a dress form and a tape recorder | Awaiting user review | The *Psycho*-inspired half of the ending. Needs a yes before any voices are recorded |
| 49 | 2026-12-24 | Rita and Rod Rodriguez are left out of the inn | Default | Leaves room for the scene where Nancy and Ned make up |
| 50 | 2026-12-25 | Barn characters dress like the book illustration | Requested by user | Ned in a waist-length zip jacket, Burt in a rolled turtleneck and pressed trousers. Cut in `tools/blender/tailor.py`. Dave unchanged |
| 51 | 2026-12-25 | Burt and Hannah are recast | Requested by user, awaiting review | Burt should sound like an ordinary young man. Hannah should sound mature and warm |
| 52 | 2026-12-25 | Hints come from a real telephone in each place | Requested by user | Replaces the "Phone" button's car telephone in #44. The button walks Nancy to the nearest phone, and the phone can also be clicked. Nancy says "Dad" |
| 53 | 2026-12-25 | Every puzzle can be left and returned to | Requested by user | A "Leave it for now" button, or Escape |
| 54 | 2026-12-25 | Learning means surprising facts, not basics | Requested by user | The shell page is the model. Lodge and boat pages rewritten |
| 55 | 2026-12-25 | The Mountaintop Inn is built as Stop Four | Requested by user | The player swaps between Nancy in the inn and Ned in the fort by radio. Pipes, hoist, shadow and signal-log puzzles |
| 56 | 2026-12-25 | Helen has short dark curls and a violet dress with a blue bow | Requested by user, awaiting review | Matches the book illustration the user sent |
| 57 | 2026-12-25 | Music and room sound fade while the pipe puzzle is open | Requested by user | The pipes are also louder, and an octave higher |
| 58 | 2026-12-25 | The finale is built with the default twist: Elias Prizer is the Intruder, and his wife is a dress form and a tape | Awaiting user review | User asked for the finale to begin. See #48. Only the parlor scene depends on the wife |
| 59 | 2026-12-25 | Wilbur, Beatrice and Jeffers are caught off-screen, and the friends tell it | Default | Keeps the last scene on Nancy, Ned and Elias |
| 60 | 2026-12-25 | No telephone help once Nancy is locked in | Default | Nancy or Ned gives a quiet hint instead. Neither last puzzle can fail |

## Revision policy

User said: "Ok we can revise as we go, but we can stick to defaults for now." All **Default** items can be revisited during production. Anything that changes the slice's scope, rating, or public-release posture should be logged here before implementation.
