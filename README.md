# Nancy Drew: The Invisible Intruder

A desktop point-and-click mystery adventure based on *The Invisible Intruder* (Nancy Drew Mystery Stories #46, 1969), built in Unity 6.7 LTS.

> **Status:** Playable vertical slice. The full Pine Grove Camp slice (prologue → hub exploration → Four Seasons Window → Harvest Kitchen → Night Watch roster and lake set piece → Case Board → resolution and Intruder cliffhanger) runs in the Windows x64 IL2CPP build, with 19 EditMode tests passing and a complete scripted playthrough verified visually with zero exceptions in the player log. All art is still procedural/prototype UI art and the score is a silent `IAudioService` stub — final art, music, and audio polish are the next production pass.

## Creative direction

- **Setting and tone:** faithful late-1960s cozy-gothic road trip. Warm, wry, sunlit Americana by day; quiet, wrong, *Psycho*-inspired psychological dread after dark.
- **Dark twist:** the mild, harmless-seeming shell collector everyone overlooks is the Invisible Intruder, an unseen tenant moving through the service spaces of each property.
- **Audience:** teen psychological thriller (roughly PG-13). Peril, dread, and implied violence; no gore, sexual violence, or cruelty to animals.
- **Learning:** optional, applied Field Notes and Kitchen Notes. Facts are tools for solving the mystery, not trivia gates.
- **Music:** original late-1960s folk-noir score with adaptive FMOD layers and relationship leitmotifs.
- **Cast:** every main character has gameplay actions, not just cameos. **Carson and Hannah are phone friends only** — reachable by telephone, never in person, with dedicated phone-call art and call topics.
- **Nancy and Ned:** a partnership conflict that is seeded, ruptures at Red Barn, is repaired at Mountaintop Inn, and is proven in the finale. They always reconcile and end up together.
- **Signature puzzle:** *The Four Seasons Window*, an original Art Nouveau puzzle in the spirit of Alphonse Mucha — four seasonal stained-glass panels, a brass-plaque clue poem, and a hidden map reward.

## Vertical slice milestone

Roadside-payphone prologue + the complete Pine Grove Camp stop, 60–75 minutes, with full UI, phone calls to Carson and Hannah, the Four Seasons Window puzzle, one logic grid, one vegetarian cooking minigame, one Night Watch set piece, adaptive music cues, Field Notes, relationship seed, and the first Intruder hook.

See [docs/VERTICAL_SLICE_PINEGROVE.md](docs/VERTICAL_SLICE_PINEGROVE.md).

## Repository layout

```text
docs/                     Design bible, slice plan, decisions, tooling notes
game/TheInvisibleIntruder Unity 6.7 project (Windows IL2CPP; playable build at Builds/Smoke/TheInvisibleIntruder.exe, git-ignored)
audio-src/                Source scores, stems, and DAW projects (not yet created)
art-src/                  Source art and layered files (not yet created)
```

## Design docs

- [Game Design Bible](docs/GAME_DESIGN_BIBLE.md)
- [Pine Grove Vertical Slice](docs/VERTICAL_SLICE_PINEGROVE.md)
- [The Four Seasons Window — Puzzle Spec](docs/PUZZLE_FOUR_SEASONS_WINDOW.md)
- [Night Watch Roster — Puzzle Spec](docs/PUZZLE_NIGHT_WATCH_ROSTER.md)
- [Technical Architecture](docs/ARCHITECTURE.md)
- [Tooling and Environment](docs/TOOLING.md)
- [Decision Log](docs/DECISIONS.md)

## Rights note

Nancy Drew is a protected franchise. This is planned as a private fan project; public or commercial release would require permission from the rights holders. All art, UI, music, and prose are original and do not reuse assets from Her Interactive or the book covers.
