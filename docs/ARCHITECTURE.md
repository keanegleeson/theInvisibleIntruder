# Technical Architecture — Vertical Slice

> Working plan for the Unity implementation. Confirm/adjust during the tech spike; keep this file current when the structure changes.
>
> **As-built note (24 December 2026):** the slice now implements this plan in a leaner form. One `Boot.unity` scene holds a `GameRoot` that builds the whole uGUI canvas in code. Scripts live in `Assets/_Project/Scripts/` under `Core/` (`GameRoot`, `GameState`, `GameContent`, `StoryContent`, `PhoneContent`, `SaveService`, `AudioService`), `Puzzles/` (the two tested logic engines), `Screens/` (`PhoneOverlay`, `FourSeasonsScreen`, `NightWatchScreen`, `SoupScreen`, `CaseBoardScreen`), and `UI/` (`Ui`, `Art`). Content is defined in C# with stable snake_case ids rather than ScriptableObjects for now (decision #23), art is procedural (decision #25), and audio is the silent `IAudioService` stub (decision #24). Autosave is a single JSON slot at `Application.persistentDataPath/saves/autosave.json` with normalize-on-load repair. The sections below remain the target structure for the full game.

## 1. Project layout

```text
game/TheInvisibleIntruder/
  Assets/
    _Project/
      Art/
        Backgrounds/
        Characters/
        PhoneFriends/
        FourSeasonsWindow/
        Props/
        UI/
      Audio/
        Music/
        Ambience/
        SFX/
      Data/
        Story/
        Characters/
        Evidence/
        Recipes/
        Puzzles/
      Prefabs/
        Screens/
        UI/
        Puzzle/
      Scenes/
        Boot.unity
      Scripts/
        Core/
        Flow/
        Story/
        Phone/
        Puzzles/
        Cooking/
        CaseBoard/
        Save/
        Audio/
        Accessibility/
      Settings/
      Tests/
        EditMode/
        PlayMode/
    Plugins/            (FMOD, etc., when added)
  Packages/manifest.json
  ProjectSettings/
  Builds/               (ignored)
  tools/                (local build scripts, ignored or source-only)
```

No story text, clue lists, puzzle solutions, or recipe steps are hard-coded in UI scripts. Content lives in ScriptableObjects and/or JSON under `Assets/_Project/Data` and is addressed by stable ids.

## 2. Runtime shape

**Start simple:** one persistent `Boot.unity` scene. A `GameRoot` singleton owns services and a `ScreenFlow` that swaps screen prefabs. This avoids additive-scene ordering bugs for a narrative game and keeps save/load trivial. World art is composed in prefabs under a Canvas or on a dedicated world camera as needed.

```text
GameRoot (DontDestroyOnLoad)
 ├─ SaveService
 ├─ AudioService (IAudioService → UnityAudioService now, FmodAudioService later)
 ├─ ContentDatabase (ScriptableObjects + JSON)
 ├─ GameState (flags, evidence, notes, recipes, phone topics, relationships, puzzle progress)
 ├─ ScreenFlow (current screen, modals, transitions)
 └─ ScreenCanvas
      ├─ TitleScreen
      ├─ StoryScreen (prologue, explore, dialogue, phone overlay)
      ├─ FourSeasonsWindowScreen
      ├─ NightWatchRosterScreen (logic grid)
      ├─ HarvestKitchenScreen
      ├─ CaseBoardScreen
      ├─ JournalScreen
      ├─ PhoneScreen
      ├─ SettingsScreen
      └─ EndingScreen
```

If UI Toolkit proves smoother for data-heavy screens (logic grid, journal, Case Board) than uGUI, those screens can be UXML/USS documents mounted in the same flow. The decision is made in the first UI spike and recorded in [DECISIONS.md](DECISIONS.md).

## 3. Core data

### GameState (serializable)

```csharp
[Serializable]
public sealed class GameState
{
    public int schemaVersion = 1;
    public string currentScreenId;
    public string currentStoryNodeId;
    public List<string> flags = new();
    public List<string> evidenceIds = new();
    public List<string> fieldNoteIds = new();
    public List<string> kitchenNoteIds = new();
    public List<string> recipeIds = new();
    public List<string> visitedHotspotIds = new();
    public List<string> foundPanelIds = new();
    public int[] windowPlacement = { -1, -1, -1, -1 }; // panel indices per slot
    public bool windowSolved;
    public int windowCheckCount;
    public int windowHintsUsed;
    public string[] watchRoster = new string[4]; // pair id per post index
    public int watchHintsUsed;
    public List<string> knowledgeFlags = new(); // e.g. "knows_offer_is_option", "knows_octopus_beak"
    public int nancyNedWarmth; // 0..N, never gates the ending
    public List<string> calledTopics = new(); // phone friend: "carson:offer", "hannah:kit"
    public string savedAtIso;
}
```

`GameState` owns facts. Screens read it and raise intent; services mutate it. Relationship warmth changes dialogue lines and optional asides only.

### Content definitions (ScriptableObjects)

- `StoryNodeDefinition`: id, speaker, portrait/expression, body, choices (text, next id, conditions, effects).
- `HotspotDefinition`: id, screen id, polygon/bounds, label, requirements, interactions.
- `EvidenceDefinition`: id, title, description, icon, category, case-board tags.
- `PhoneContactDefinition`: id, display name, phone-call art, ring-back text, topics.
- `PhoneTopicDefinition`: id, contact, title, conditions, lines, hint tier references, effects.
- `FieldNoteDefinition`: id, title, unlock condition, sections, illustration.
- `RecipeDefinition` + `CookingStepDefinition`: ingredients, servings, ordered steps, heat cue, seasoning, Kitchen Note.
- `FourSeasonsPanelDefinition`: id, display name, flower, jewel, season, art refs.
- `NightWatchRosterDefinition`: pairs, posts, times, constraints, solution.
- `CaseBoardDefinition`: argument slots, accepted evidence sets, nudge text per missing/incorrect chip.

**Stable IDs** are snake_case English strings. Saves refer to ids, never to array indices except within fixed puzzle boards.

## 4. Phone Friends

- `PhoneService` holds contacts (Carson, Hannah in the slice), call state, and topic selection.
- Phone is available from the payphone hotspot in prologue, the camp-office payphone in exploration, and a "Call Hannah" button inside Harvest Kitchen steps.
- Calling opens `PhoneScreen`, showing phone-call art (Carson in his study, Hannah in the Drew kitchen), a topic list filtered by conditions, and dialogue lines. Hanging up returns to the previous screen.
- Hint service can route to phone-style advice: calling either contact with "I'm stuck" offers the current three-tier hint. The presentation differs by character (Carson: legal/logical; Hannah: practical/kitchen/people) but both are valid.
- **Hard rule:** Carson and Hannah have no in-person dialogue, no exploration sprites, no world hotspots, no portrait entries in scenes, and no prologue environment art. A test/content lint flags any story node with `location != "phone"` for those characters.

## 5. The Four Seasons Window

- `FourSeasonsPuzzle` (pure C#): constraints, validation, unique-solution count, next-deduction hint generator.
- `FourSeasonsWindowScreen`: tray, four slots, detail overlay, plaque overlay, hint/check/exit; data-driven from `FourSeasonsPanelDefinition` + the board.
- State: `foundPanelIds`, `windowPlacement`, `windowSolved` in `GameState`.
- On solve: sets flag `window_solved`, adds evidence `window_map_fragment`, unlocks Case Board argument chip, triggers latch reveal.
- Full spec: [PUZZLE_FOUR_SEASONS_WINDOW.md](PUZZLE_FOUR_SEASONS_WINDOW.md).

## 6. Save/load

- JSON at `Application.persistentDataPath/saves/autosave.json` and `slot1..3.json`; settings separately in `settings.json`.
- `SaveService` wraps atomic writes (temp file → replace) and catches corrupt JSON, keeping a `.bak`.
- Autosave triggers: after prologue, after each evidence/note unlock, puzzle solve, kitchen completion, night-watch beat, Case Board resolution, ending. Manual save from the pause menu in exploration (and optionally any non-modal screen).
- Save schema versioned; migration hook present from day one even if only v1 exists.
- Tests: round-trip serialization, corrupt file recovery, loading a mid-puzzle save restores placements.

## 7. Audio

- `IAudioService`: `PlayMusic(cueId, mode)`, `SetMusicIntensity(layer)`, `StopMusic`, `PlaySfx`, `SetAmbience`, `SetVolume`.
- `UnityAudioService` first for speed; `FmodAudioService` replaces it when FMOD is installed and final cues exist.
- Music cues: `title`, `pinegrove_day`, `nightwatch_observe/uneasy/reveal` (vertical layers), `intruder_motif`, `ned_nancy_unresolved`, `resolution_teaser`.
- No scene script calls FMOD directly.

## 8. Flow and state gates (slice)

```text
Title
  → Prologue_Payphone (call Carson / call Hannah; meet group; friction choice)
  → Explore_PineGrove (office/porch, kitchen, dock, boathouse, lake shore, dining porch)
      ├─ gather panels → FourSeasonsWindow (required before Case Board "what it means")
      ├─ find evidence + call Carson/Hannah
      ├─ NightWatchRoster (required to trigger lake set piece)
      ├─ HarvestKitchen (required before Night Watch? no — required before resolution; recommended before watch)
      ├─ NightWatch_Lake (observations → dive → mechanism → counter-haunt)
      ├─ CaseBoard (How / Who / What) → resolution
      └─ Cliffhanger → Ending (teaser; back to title)
```

All gates are expressed as state predicates (e.g., `HasFlag("canoe_mechanism_recovered")`), not scene-local booleans.

## 9. Testing and build

- EditMode tests: puzzle solvers (unique solutions), constraints, Case Board validation, cooking sequence rules, save round-trip, state gates, phone topic conditions.
- PlayMode smoke test: automated flow through title → prologue → each required screen → ending with debug auto-advance, verifying no exceptions and end state reached.
- Build script (`Assets/Editor/BuildScript.cs`): menu + executeMethod to build Windows x64 IL2CPP to `Builds/Windows/TheInvisibleIntruder.exe`; first iteration uses Mono if IL2CPP toolchain has any setup issue, but the target remains IL2CPP.
- Command-line smoke test once Editor is installed: create project → open batchmode → build → launch `.exe` with `-logFile` → check log for exceptions.

## 10. Art and audio pipeline

- Source art in `art-src/` (Krita/Inkscape/PSD), exported PNGs into `Assets/_Project/Art`.
- Source music and stems in `audio-src/`; exports to `Assets/_Project/Audio`. Git LFS handles both sides.
- Keep generated/placeholder dev assets clearly under `Art/_Dev` and forbid them from the signed-off build by a pre-build checklist/scene scan.

## 11. Open architecture choices

1. uGUI screens only vs uGUI + UI Toolkit for data-heavy screens — decide in first UI spike.
2. Yarn Spinner vs custom ScriptableObject dialogue — start with custom, low-dependency; revisit if dialogue complexity grows.
3. FMOD integration timing — after the slice is playable end-to-end with the fallback audio service.
