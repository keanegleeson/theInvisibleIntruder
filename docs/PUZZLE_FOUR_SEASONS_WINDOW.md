# The Four Seasons Window — Puzzle Spec

> **Type:** Art Nouveau logic-and-placement puzzle, original art in the spirit of Alphonse Mucha.
> **Location:** Pine Grove Camp dining porch, above the pass-through to the kitchen.
> **Slice role:** Required story puzzle in the Pine Grove vertical slice; reward is a hidden map fragment pointing to the old service passages.
> **Reading level / time:** Roughly 5–10 minutes, no timers, no fail state.
> **Solver status:** Verified unique solution by brute-force enumeration (24 × 24 × 24 = 13,824 assignments; exactly 1 solution).

## 1. Fantasy and story function

Pine Grove's dining porch was built as a lakeside pavilion in the 1890s. Above the kitchen pass is a four-pane stained-glass transom in the Art Nouveau manner: four tall panels of women crowned with flowers, each a season. The panels are crated in the camp office, and the empty frame has a brass poem and a locked latch. Lena Hart says her grandmother always claimed the window "kept the camp's oldest secret."

The player examines four panels, reads the brass poem, and deduces which panel belongs in each of the four slots from west to east. When the fourth panel seats correctly, the brass latch clicks, the transom lights up in the evening sun, and the Winter panel's lower rail slides open to reveal a folded 1890s service-passage plan behind the frame.

**Why it matters to the case:** the map shows a passage running under the dining porch toward the boathouse and old service court. That map fragment becomes the "What does it mean?" evidence chip on the Case Board and the first hint of the lake-country hidden-access network.

**Why Mucha:** the 1890s decorative-panel aesthetic — a woman as an allegorical season, botanical halo, flowing drapery, jewel-tone palette, ornamental border — lets the puzzle's four identities be read visually before the logic begins. The panels are original designs in that style, not reproductions of any specific Mucha poster.

## 2. Components

### 2.1 The four panels

Each panel is a tall original illustration. The flower identity is obvious at a glance; the border jewel is visible when examined. Seasons are **not** printed on the panels; they must be deduced.

| Panel | Visual identity | Border jewel (color + shape motif) |
|---|---|---|
| **Violet** | Young woman wreathed in violets; soft green and lavender; a swallow in flight | **Emerald** — green scalloped glass with oval cabochon motif |
| **Poppy** | Woman crowned with red poppies; warm scarlet and gold; sun disc behind her | **Sapphire** — deep blue fan-shaped glass border |
| **Wheat** | Woman with wheat sheaves and grapes; amber and umber; harvest moon | **Pearl** — ivory teardrops and opalescent beads |
| **Snowdrop** | Woman in white and pale blue; snowdrops and bare branches; falling snow | **Ruby** — crimson diamond lozenges |

Each panel also has a subtle, unique "maker's mark" ornament in the bottom corner (a spiral, a leaf, a star, a wave) used later as visual flair and for color-blind-safe identification.

### 2.2 The frame

- Four tall vertical slots, labeled beneath the brass rail: **West (1)**, **Second (2)**, **Third (3)**, **East (4)**. The player thinks left-to-right; "West" and "East" are period-appropriate and match the poem.
- Empty frame art shows a brass rail, four empty leaded cames, and a small latch at the lower right.
- Each slot has a raised Roman numeral (I–IV), so position is not carried by color or left/right alone.

### 2.3 The brass plaque poem

The plaque sits under the window. It can be read in place or enlarged. Lines are numbered so hints can point to a line.

> **THE FOUR SEASONS WINDOW**
> *Set in glass by the lake, Anno 1897*
>
> I. Sapphire keeps the western gate;
> Snowdrop holds the eastern pane.
>
> II. Where Poppy blooms, the Wheat stands near,
> in neighboring panes from year to year.
>
> III. Summer warms the pane before the Pearl;
> the Poppy is that summer girl.
>
> IV. Emerald yields to Ruby's light,
> and Spring wears Violet's colors bright.
>
> V. Winter will not own the Wheat.

**Reading conventions (baked into the plaque's frame text):**

- "Panes" are read left to right, West to East.
- "Immediately before / yields to / stands near in neighboring panes" means directly adjacent in that order.
- Each panel has exactly one season and exactly one border jewel.

### 2.4 Formal constraints (for solver and tests)

Positions 1–4 left-to-right. One-to-one assignments of panels, seasons, and border jewels.

| # | Source | Constraint |
|---|---|---|
| C1 | Poem I | `pos(Sapphire) = 1` |
| C2 | Poem I | `pos(Snowdrop) = 4` |
| C3 | Poem II | `pos(Poppy) + 1 = pos(Wheat)` |
| C4 | Poem III | `pos(Summer) + 1 = pos(Pearl)` |
| C5 | Poem III | `season(Poppy) = Summer` |
| C6 | Poem IV | `pos(Emerald) + 1 = pos(Ruby)` |
| C7 | Poem IV | `season(Violet) = Spring` |
| C8 | Poem V | `season(Wheat) ≠ Winter` |

All constraints refer to slots, not just panels; e.g., C4 means the panel in the slot immediately left of the Pearl-bordered panel is Summer.

## 3. Solution

| Slot | Panel | Season | Border jewel |
|---|---|---|---|
| **1 — West** | Poppy | Summer | Sapphire |
| **2 — Second** | Wheat | Autumn | Pearl |
| **3 — Third** | Violet | Spring | Emerald |
| **4 — East** | Snowdrop | Winter | Ruby |

**Uniqueness check (human-readable):**

1. C1 and C2 fix Sapphire at 1 and Snowdrop at 4.
2. C5 + C3/C4: Summer is the Poppy panel, and Poppy is immediately left of Wheat. Summer is also immediately left of Pearl. Pearl cannot be at 1 (Sapphire is there). If Pearl is at 2, Summer/Poppy at 1 and Wheat at 2 — possible so far. If Pearl is at 3, Summer/Poppy at 2 and Wheat at 3 — possible. If Pearl is at 4, Summer/Poppy at 3 and Wheat at 4 — impossible because Snowdrop is at 4.
3. C6: Emerald is immediately left of Ruby. With Sapphire at 1, Emerald/Ruby can only be (2,3) or (3,4).
4. Try Emerald/Ruby at (2,3). Then the remaining jewel Pearl is at 4 (Snowdrop). But Pearl at 4 forces Poppy at 3 and Wheat at 4, contradicting Snowdrop at 4. So Emerald/Ruby must be at (3,4), leaving Pearl at 2.
5. Pearl at 2 forces Summer/Poppy at 1 (C4, C5) and Wheat at 2 (C3). Snowdrop is at 4, so Violet is at 3. C7 gives Spring at 3. Remaining seasons are Autumn and Winter for slots 2 and 4; C8 ("Winter will not own the Wheat") gives Autumn to Wheat at 2 and Winter to Snowdrop at 4.

Exactly one assignment satisfies all eight constraints; verified by the brute-force check in §7.

## 4. Player flow

1. **Discover:** In the dining porch, the empty frame is a hotspot ("Four Seasons Window — four panels are missing"). The brass plaque can be read immediately. In the camp office, a crate hotspot yields the four panels into the puzzle tray.
2. **Examine:** Clicking a panel opens a detail view: full art, a close-up of the flower identity, and a close-up of the border jewel. A toggle shows text labels for each detail (accessibility and clarity).
3. **Read:** The plaque opens as an overlay with numbered lines; the player can keep it pinned beside the window while solving.
4. **Place:** Drag a panel to a slot, or select a panel and press 1–4 / click a slot. Placement is free-form and can be changed at any time. No placement is "locked" until solved; the puzzle never punishes experimentation.
5. **Check:** A "Check window" button validates. If wrong, it does not mark individual slots right or wrong; it gives a gentle nudge based on the first unmet clue, e.g., *"The glass holds, but the poem isn't satisfied yet. Look again at where Emerald sits."*
6. **Solve:** All constraints satisfied → the four panels seat, a warm sunset light blooms through the assembled window, the latch clicks, and the Winter/Snowdrop panel's lower rail slides open in a short, skippable animation. The map fragment is added to evidence; Nancy's notebook updates; the first map fragment card plays a short stinger.
7. **Return:** The window remains assembled and can be revisited as a beautiful, inspectable object; the plaque, assembled view, and map fragment can be re-read.

**Cancel/exit:** leaving mid-puzzle preserves panel placements in the save. The puzzle is never a dead end, and nothing is missable.

**Optional shortcut:** after three failed checks or 4 minutes, a "Read the first step" button appears under the hint control (equivalent to Hint Tier 3 for one step). The player can always choose "Solve this step" rather than the whole puzzle.

## 5. Hint tiers

All hints are written in the voice of Nancy's own reasoning, never scolding.

| Tier | Example for this puzzle |
|---|---|
| **Tier 1 — Nudge** | "Every line of the poem is a rule. Start with the two lines that name a jewel and a flower at the ends of the window." |
| **Tier 2 — Technique** | "Try pairing 'Summer warms the pane before the Pearl' with 'the Poppy is that summer girl.' Summer/Poppy has to sit directly left of Pearl. Test each slot Pearl could occupy; one of them leaves no room for Wheat." |
| **Tier 3 — Next deduction** | Contextual: "Sapphire is fixed in slot 1 and Snowdrop in slot 4. If Emerald sits in slot 2, Ruby is in slot 3 and Pearl must be in slot 4 — but Pearl in slot 4 would force Poppy into slot 3 and Wheat into slot 4, which clashes with Snowdrop. So Emerald cannot be in slot 2." |

"Solve this step" applies the single next deduction by highlighting and placing the relevant panel and explaining the clue line. It never auto-solves the whole puzzle unless the player chooses so from the hint menu.

## 6. Art direction

**Style:** 1890s Art Nouveau decorative panels in conversation with Alphonse Mucha — not a copy of any single work. Key devices:

- tall vertical panel format with rounded arch top and ornamental border;
- a single woman in three-quarter or profile pose, crowned or framed by a botanical halo;
- hair and drapery as flowing arabesques, with botanical ornament repeated in the border;
- restricted, harmonious palette per panel with one dominant jewel color in the border;
- flat decorative space with a subtle halo/mandorla behind the head, no realistic lighting;
- small original maker's-mark ornament in the bottom corner.

**Palette per panel:**

| Panel | Dominant colors | Border |
|---|---|---|
| Violet | lavender, soft sage, cream, pale gold | emerald green glass |
| Poppy | vermilion, warm gold, ivory, deep brown line | sapphire blue glass |
| Wheat | amber, burnt umber, muted olive, dusty rose | pearl ivory/opalescent |
| Snowdrop | white, pale blue, silver-grey, tiny green stems | ruby crimson glass |

**Layouts/sizes:**

- Full panel art: 540 × 1280 px (or vector-equivalent), 4:9.5 ratio, transparent outside the arch.
- Detail crops: 512 × 512 px for flower and border jewel.
- Assembled window: 2160 × 1280 px; displayed at 1320 × 780 px in the puzzle screen.
- Empty frame: 1320 × 780 px.
- Plaque: 1100 × 720 px overlay.
- Map fragment: 800 × 600 px aged paper, with a tear matching the lower rail of the Snowdrop panel.

**Narrative-consistency notes:**

- The panels are genuinely beautiful; the player should want to solve the window to see it assembled.
- The hidden map is behind the **East / Snowdrop / Winter** panel — the rightmost slot in the unique solution. The latch release animation must make clear that the full correct arrangement (not simply pulling the rightmost panel) is what opens it. Attempting to pry a panel early shows a locked brass latch and Nancy's line: *"Not yet — the frame is still braced. It wants all four."*
- The completed window is a recurring visual motif in the Pine Grove title/journal art.

**Accessibility:**

- Panel names, flower identity, and border jewel are available as text in detail view and in the puzzle tray (toggle "Show labels").
- Position is shown with Roman numerals and the words West/Second/Third/East, never only by left/right or color.
- Border jewels also have distinct shape motifs (fan, teardrop, diamond, scallop) and text names.
- Full keyboard flow: arrow keys move between tray and slots, Enter/Space place or pick up, 1–4 jump to a slot, H hints, Esc backs out.
- No timer. Reduced-motion mode replaces the latch animation with a still before/after crossfade.
- The plaque poem is selectable text; text scaling reflows the plaque overlay.

## 7. Implementation spec

**Data model (provisional C# / JSON):**

```json
{
  "id": "four_seasons_window",
  "slots": ["west", "second", "third", "east"],
  "panels": [
    { "id": "violet",   "jewel": "emerald",  "season": "spring" },
    { "id": "poppy",    "jewel": "sapphire", "season": "summer" },
    { "id": "wheat",    "jewel": "pearl",    "season": "autumn" },
    { "id": "snowdrop", "jewel": "ruby",     "season": "winter" }
  ],
  "solution": ["poppy", "wheat", "violet", "snowdrop"]
}
```

**Solver / validator:**

- `FourSeasonsPuzzle.IsSolved(placement)` checks C1–C8 on the actual board state (panel order and derived season/jewel per position) so the player is never asked to "name" a season they've already placed correctly. The visual panel's jewel is fixed; seasons are derived from the solution's unique pairing, which the check can enforce via the same constraint list over the player's panel order only.
- `FourSeasonsPuzzleSolver.CountSolutions()` enumerates all 24 panel orders using the full 24 × 24 × 24 assignment space and returns exactly 1 for the default data.
- EditMode tests:
  - unique solution count = 1;
  - solution passes all constraints;
  - removing each constraint (except redundant or definitional ones) yields >1 solution or is covered by a dedicated note;
  - a wrong order that violates C8 fails;
  - every hint tier returns non-empty, context-appropriate text in each state;
  - saved partial placement round-trips.
- State persisted in save: `panelsFound` (bool per panel), `placement` (panel id per slot, null if empty), `solved`, `hintsUsed`, `checkCount`.

**Scene objects (prioritized, engine-agnostic naming):**

- `WindowFrame` (background, empty slots, brass rail)
- `PanelTray` (four draggable panel cards; detail button)
- `Slot_West/Second/Third/East` (drop targets, Roman numerals)
- `PlaqueButton` / `PlaqueOverlay`
- `HintButton` / `CheckButton` / `ExitButton`
- `AssembledWindow` (solved art + light overlay)
- `LatchReveal` (skippable animation / crossfade)
- `MapFragmentReward` (evidence unlock)

**Audio cues:** paper/wood panel set-down, soft glass chime on placement, warm resolving chord on solve, small latch click, harp/glass shimmer for the assembled window. Hints use the standard journal/phone chime. No harsh error sound for a failed check.

## 8. Writing the plaque (final copy check)

Final in-game poem text (no changes needed for logic):

> **THE FOUR SEASONS WINDOW**
> *Set in glass by the lake, Anno 1897*
>
> I. Sapphire keeps the western gate;
> Snowdrop holds the eastern pane.
>
> II. Where Poppy blooms, the Wheat stands near,
> in neighboring panes from year to year.
>
> III. Summer warms the pane before the Pearl;
> the Poppy is that summer girl.
>
> IV. Emerald yields to Ruby's light,
> and Spring wears Violet's colors bright.
>
> V. Winter will not own the Wheat.

**Line-level hint mapping:**

| Line | Constraint | Tier-3 nudge |
|---|---|---|
| I | C1, C2 | "Sapphire = slot 1; Snowdrop = slot 4." |
| II | C3 | "Poppy sits directly left of Wheat." |
| III | C4, C5 | "Poppy is Summer, and the pane directly left of Pearl is Summer." |
| IV | C6, C7 | "Emerald sits directly left of Ruby; Violet is Spring." |
| V | C8 | "Wheat cannot be Winter. What season is left for Snowdrop?" |

## 9. Open art/implementation choices (non-blocking)

- Panel illustrations: hand-painted or AI-assisted original illustrations, then refined in Krita for line consistency and clean 1080p readability. Decision deferred to art production; the spec, sizes, palette, and required visual attributes are fixed.
- Optional post-solve collectible: an assembled window postcard in the journal. Nice-to-have; not required for slice sign-off.
- If the full game later includes a standalone "Nancy's Puzzle Book," this puzzle's logic engine can be re-skinned as an additional Art Nouveau seasonal logic puzzle without the map reward.
