# Night Watch Roster — Puzzle Spec

> **Type:** 4×4×4 scheduling logic grid (pairs × posts × times).
> **Location:** Pine Grove Camp, after the interviews and scouting; solved at the camp office radio/roster board.
> **Slice role:** Required before the lake stakeout. Assigns each pair a post and start time; the solution drives which observations unlock during Night Watch.
> **Solver status:** Verified unique by brute-force enumeration (24 time permutations × 24 post permutations = 576 assignments; exactly 1 solution).
> **Target solve time:** 4–6 minutes.

## 1. Story setup

The camp has four watch posts, four pairs, and four one-hour slots. Helen and Jim insist nobody watches alone. The player helps Nancy build the roster from the group's notes and the camp's practical constraints.

## 2. Categories

**Pairs**

| Id | Pair | Flavor |
|---|---|---|
| `nancy_ned` | Nancy & Ned | Nancy wants the boathouse; Ned wants a signal plan first |
| `george_burt` | George & Burt | Steady, athletic, good eyes on open ground |
| `bess_dave` | Bess & Dave | Bess wants the kitchen phone nearby; Dave wants the good flashlight |
| `helen_jim` | Helen & Jim | Know the camp and its routines |

**Posts**

| Id | Post | On the map |
|---|---|---|
| `kitchen_window` | Kitchen Window | Overlooks the pass-through and the dining porch |
| `lake_path` | Lake Path | The wooded path above the reeds |
| `boathouse` | Boathouse | Inside the boat bay, door ajar |
| `dock` | Dock | Open water side, beside the canoe cleat |

**Times:** 9:00 PM, 10:00 PM, 11:00 PM, 12:00 Midnight (each pair takes exactly one slot; each post is manned exactly once).

## 3. Clue cards (in-game wording)

These are shown as "notes" the player can pin beside the grid.

1. **Bess:** "Dave and I will take the earliest watch — nine o'clock. I am not sitting in that spooky boathouse, and I'd rather not be out on the dock in the dark, thank you."
2. **George:** "Burt and I will watch from the Lake Path. Best sightlines in camp."
3. **Nancy:** "Ned and I are taking the Boathouse."
4. **Jim:** "The Boathouse watch starts one hour after George and Burt's watch."
5. **Radio note:** "The Kitchen Window watch is immediately followed by the Lake Path watch."
6. **Ned:** "Let's not put Nancy and me on the last watch. We need to be fresh when the lake settles."

**Formal constraints:**

- C1: `time(bess_dave) = 9`
- C2: `post(george_burt) = lake_path`
- C3: `post(nancy_ned) = boathouse`
- C4: `time(nancy_ned) = time(george_burt) + 1`
- C5: `time(lake_path) = time(kitchen_window) + 1`
- C6: `time(nancy_ned) ≠ 12`

Clue 1's "not the boathouse / not the dock" chatter is flavor; the formal constraint is only the 9:00 start. This is intentional — Bess's asides help players remember the categories without adding hidden rules.

## 4. Solution

| Time | Post | Pair |
|---|---|---|
| **9:00 PM** | Kitchen Window | Bess & Dave |
| **10:00 PM** | Lake Path | George & Burt |
| **11:00 PM** | Boathouse | Nancy & Ned |
| **12:00 Midnight** | Dock | Helen & Jim |

**Deduction:**

1. C1 puts Bess & Dave at 9:00. C2 and C3 place George & Burt on Lake Path and Nancy & Ned in the Boathouse.
2. C5 says Kitchen Window is immediately before Lake Path. If Nancy & Ned took the midnight slot, C4 would put George & Burt at 11:00; then Lake Path is at 11:00 and Kitchen Window at 10:00, leaving Bess & Dave at 9:00 on the Dock and Helen & Jim at 10:00 in the Kitchen Window. C6 rules out Nancy & Ned at midnight.
3. Therefore Nancy & Ned are at 11:00 (C4 then puts George & Burt at 10:00, and C5 puts the Kitchen Window at 9:00 and Lake Path at 10:00).
4. Bess & Dave at 9:00 must therefore be at the Kitchen Window. The only unused post for Helen & Jim at midnight is the Dock.

## 5. UI and interaction

- Three-column grid: four rows each for pairs, posts, and times, or a classic 4×4 grid matching pairs to posts and pairs to times with a third pane for post-by-time. Start with the clearer **pair-logic board**: each pair row has a post cell and a time cell; a right-hand reference table lists post/time neighborhoods.
- Pencil marks: cycle candidate dots (1–4) or toggle marks; cell click picks; keyboard: arrow keys move, Space/Enter cycles, X clears marks, number keys toggle marks.
- **Check roster:** validates constraints, not "correct/incorrect" cells; wrong check gives contextual nudge referencing the first broken clue. No penalty, no timer.
- **Hints:** three tiers using the same global hint button. Tier 3 "next deduction" walks the chain: anchors (C1–C3) → assume N at 12? contradiction with C5/C4/C6 → N at 11 → fill remaining.
- **Solve step:** highlights the relevant pair/time/post and explains the clue line.
- **Accessibility:** color is never the only cue (each pair, post, and time has a letter/number/icon), labels toggle, keyboard-only solvable, no timed reading.

## 6. Result and story handoff

Correct roster triggers a short scene on the porch:

- Bess & Dave at the Kitchen Window: first to see the boathouse light.
- George & Burt on the Lake Path: see the white figure and octopus prop rise in the reeds.
- Nancy & Ned in the Boathouse: see the tow drum/cleat and the empty canoe slide out.
- Helen & Jim on the Dock: see the canoe return and can confirm nobody was aboard.

These four observation sets become unlocked cards in the Night Watch sequence. The roster solution is saved in `GameState.watchRoster` and echoed in the Night Watch UI.

## 7. Implementation and tests

- Pure C# `NightWatchRosterPuzzle` with categories, constraints, `CountSolutions()`, `IsSolved(assignment)`, `GetViolatedClueIds`, and `NextDeductionHint`.
- EditMode tests: unique solution count = 1; solution order; dropping C6 yields >1 solution (2) so C6 is necessary; each of C1–C5 is necessary or has a documented redundancy check; wrong checks name at least one violated clue; saved roster round-trips.
- Brute-force search space: 24 × 24 assignments over time and post permutations for the four fixed pairs.
