# Pine Grove Vertical Slice — Build Plan

> **Status (24 December 2026):** **Playable end to end in the Windows x64 IL2CPP build.** Prologue, hub exploration, phone calls, Four Seasons Window, Harvest Kitchen, Night Watch roster and lake set piece, Case Board, resolution, cliffhanger, ending, journal, hints, phone chooser, and pause menu are implemented and visually verified in one scripted playthrough. Remaining gaps against the definition of done below: final (non-procedural) art, real music/ambience/SFX, settings/accessibility screens, keyboard-only navigation, and outside playtesting.

> **Milestone:** Prologue + the complete Pine Grove Camp stop. Windows 64-bit `.exe`. 60–75 minutes. All-original assets. No placeholder art or audio in the signed-off build.

## 1. Definition of done

A fresh build on this laptop:

- launches from the `.exe` with no dev tools or editor;
- runs prologue → Pine Grove → cliffhanger without a dead end;
- has save/load, settings, accessibility, journal, hints, and keyboard + mouse input working;
- has original art, music, ambience, and SFX throughout;
- passes automated logic tests and one full manual playthrough;
- has been played start-to-finish by at least five outside playtesters, with notes triaged.

## 2. Player experience target

The slice should feel like a complete short Nancy Drew game: a threatening call, a warm road-trip arrival, a camp full of people with secrets, a night watch that makes the player genuinely uneasy, a fair deduction, a counter-haunt, and a last image that makes them want the next stop.

| Beat | Target minutes |
|---|---|
| Title + roadside prologue (Carson and Hannah by phone) | 5–7 |
| Arrival and camp interviews | 10–12 |
| Scouting, phone calls, and the Four Seasons Window puzzle | 10–12 |
| Night Watch logic grid | 4–6 |
| Hannah's Harvest Kitchen: mushroom barley soup (Hannah by phone) | 7–9 |
| Night Watch stakeout + lake set piece | 11–14 |
| Case Board deduction + counter-haunt | 9–11 |
| Resolution + Intruder cliffhanger | 5–7 |
| **Total** | **60–78** |

## 3. Story beats

### 3.1 Prologue — the payphone on the lake road, late summer 1969

> **Design rule:** Carson and Hannah are **phone friends only**. They never appear in person, never travel with the group, and never have on-location scene portraits. Every appearance is a telephone call with dedicated phone-call art.

- Cold open: the station wagon is parked at a roadside payphone on the lake road. The phone rings as Nancy walks past. A polite, unhurried man knows Nancy's name, the tour route, and says she should not go to Pine Grove. No threat is explicit; that is what makes it frightening.
- Nancy calls **Carson** at his office. He advises her to call the sheriff and keep a written record. He also tells her protection is not the same as control — the first quiet seed of the Nancy/Ned theme. His legal read of the tour's offer letters becomes a recurring phone-friend service.
- Nancy calls **Hannah** at the Drew home. Hannah helped pack the Ghost-Hunting Kit before the group left: chalk, string, flour, sewing kit, flashlights, spare batteries, camera, a tin of cookies, a notebook. She walks Nancy through it over the phone; each item has a future use.
- Helen and Jim brief the group over a paper road map at the payphone pull-off: five properties, nervous owners, a low-ball buyer circling all of them, and Pine Grove first.
- **First friction beat:** Nancy keeps the threatening call to herself and tells Ned she has "a feeling" rather than the truth. Ned notices she is already planning without him. Player dialogue choices alter warmth; the beat always lands as small and unresolved, never a fight yet.
- **Phone Friends introduced:** the phone directory tutorial teaches the player to call Carson (legal/personal) and Hannah (kitchen/personal) from any payphone or the camp phone. Hint tiers can be delivered through either one.

### 3.2 Pine Grove Camp — arrival and interviews

- Warm daytime arrival at Lake Sevanee. Lena Hart, the owner, is trying to keep the camp open for one last summer season while a buyer circles.
- Interviews: Lena (offer letter, empty boathouse, missing pantry tin), Bess (rumors, appetite, social read), George (skeptical questions, second-look observations), Ned (tow-line and boat-mechanic read), Burt and Dave (watch assignments and lake gossip), Helen (guest ledger), Jim (radio check and route notes), and a mild old shell collector, **Elias Prizer**, who happens to know a great deal about octopuses and rare shells.
- `LEARNING NOTE` Elias teaches octopus biology in an offhand way; this is the first time his kindness is also useful. On replay, his knowing exactly which boathouse door sticks should be uncomfortable.

### 3.3 Scouting, phone friends, and the Four Seasons Window

- Scoutable spaces: Camp Office / Dining Porch, Kitchen, Dock, Boathouse, Lake Shore.
- Hotspots yield clues for the first two acts: fresh mud inside a locked boathouse, a missing can of tomatoes and a box of barley, a tow cleat with new rope fibers, a shell pin or shell-shop card in the boathouse rafters, a pantry recipe card with a margin note about "the buyer's man."
- **Phone Friends:** Carson and Hannah are callable from the camp office payphone. Carson explains what the low-ball offer letter is actually asking Lena to sign (an option to buy the land and its old service rights, not just the camp). Hannah talks Nancy through the kitchen and offers gentle reads on Ned. Both calls are optional but enrich the Case Board reasoning and the relationship seed.
- **The Four Seasons Window (Art Nouveau / Alphonse Mucha puzzle):** the dining porch has an empty four-panel stained-glass transom designed in the 1890s. Four crated decorative panels — original Art Nouveau illustrations in the spirit of Mucha's seasonal decorative panels — are stored in the camp office. Each shows a woman embodying a season, with a flower, a jewel, and a border motif. A brass plaque carries a short poem of constraints. The player identifies and places all four panels; the assembled window reveals a hidden map fragment behind the winter panel pointing to old service passages under the dining porch. This puzzle is required to complete the Case Board's "What does it mean?" argument. Full rules and solution in [PUZZLE_FOUR_SEASONS_WINDOW.md](PUZZLE_FOUR_SEASONS_WINDOW.md).

### 3.4 Night Watch roster

- **Logic puzzle:** Night Watch Roster. Assign four companion pairs to four posts and start times using witness statements and constraints. The solution unlocks the lake stakeout and gives each pair a useful vantage point. Full rules and solution in [PUZZLE_NIGHT_WATCH_ROSTER.md](PUZZLE_NIGHT_WATCH_ROSTER.md).

### 3.5 Hannah's Harvest Kitchen — mushroom barley soup

- Supper for Lena and the group; the camp has no cook left on staff. Nancy calls Hannah on the camp phone and Hannah coaches her through the meal from the Drew kitchen — she is never on location.
- Recipe card: Mushroom Barley Soup. Six servings; the player scales for the group, sequences prep steps, sautés aromatics, adds mushrooms and barley, simmers, seasons, and serves.
- No twitch or reflex challenge. Wrong choices show a believable result and allow correction.
- While supper cooks or over supper, Lena opens up about the offer and the offer's "helpful young man" who came by twice. The recipe-card margin note and grocery receipt add two evidence chips.
- **Kitchen Note:** cooking with care; knife and heat safety; balancing legumes, grains, and vegetables in a vegetarian meal.

### 3.6 Night Watch and the lake set piece

- Companion pairs deploy according to the player's roster. Each pair observes a different angle: dock, boathouse, kitchen window, lake path.
- First: the empty canoe slides out from the dock under its own power. Second: a white figure rises in the trees and a rubber octopus prop surges up near the reeds to panic the watchers.
- Player shifts between pairs and collects timed observations. After the scare, the player can wade or dive to recover the underwater tow line and a small remote motor or drum, then trace it to the boathouse.
- **Counter-haunt:** with Ned and Dave, rig the recovered mechanism to make the "ghost canoe" return to the buyer's watcher while the group waits with camera and flashlight.

### 3.7 Case Board and resolution

- **How did the canoe move?** Select: tow line + underwater motor/drum + cleat + release timing.
- **Who benefited?** Select: the low-ball offer + the buyer's man + the missing payment records or shell card.
- **What does it mean?** Select: the haunting is mechanical; someone inside the camp knew the routine; a forged shell label links the buyer to something larger; the Four Seasons Window map shows old service passages under the property.
- Correct reasoning earns a mechanism card, the first map fragment of the old lake service tunnels, and a Field Note.
- Resolution: Lena refuses the offer with witnesses present; Carson's legal read is relayed by phone; the sheriff is called; the camp is safe for the night.

### 3.8 Intruder cliffhanger

- A quiet, tidy image: a chair where none was, an extra bowl on the drying rack, a door that was locked now open.
- On the phone or from the dark porch: the same courteous voice thanks Nancy for finding "the mechanism." He did not want the canoe recovered; he wanted to see how she thinks. A small shell pin or shell label is left where only he could have placed it.
- Cut to title card: **Tarantella / Red Barn — player's choice next.** No full reveal.

## 4. Cast actions in the slice

| Character | On-screen art | Gameplay action |
|---|---|---|
| Nancy Drew | Full portrait set + investigation poses | Interviews, scouting, evidence linking, Case Board, lake dive after stripping to wading shoes/camp jacket, final deduction |
| Ned Nickerson | Full portrait set + mechanic poses | Tow-line analysis, boathouse rigging, Night Watch partner, counter-haunt build, friction dialogue |
| Bess Marvin | Full portrait set | Social read, supper conversation, Night Watch nerve-holding beat, recipe-card reaction |
| George Fayne | Full portrait set | Wading/dive advice, hardware diagnosis, Night Watch partner, "second look" observation |
| Carson Drew | **Phone-call art only** — never shown in person | Threat-call advice, legal read on the offer letter, first "protection is not control" conversation; callable phone friend |
| Hannah Gruen | **Phone-call art only** — never shown in person; recipe-card art | Ghost-Hunting Kit walkthrough by phone, Harvest Kitchen recipe coaching and Kitchen Note, relationship perspective; callable phone friend |
| Lena Hart | Full portrait set | Client interview, offer letter, pantry/recipe-card clue, supper unlock, Night Watch window observation |
| Helen Archer | Ensemble illustration + phone/radio portrait | Guest ledger, owner access, Night Watch pair option |
| Jim Archer | Ensemble illustration + phone/radio portrait | Route/radio briefing, Night Watch pair option, sheriff coordination |
| Burt Eddleton | Ensemble illustration + phone/radio portrait | Night Watch pair option (with George), lake-path observation |
| Dave Evans | Ensemble illustration + phone/radio portrait | Boathouse counter-haunt stagecraft, Night Watch pair option (with Bess), comic relief |
| Elias Prizer | Supporting portrait + shell lecture illustration | Octopus Field Note, shell Field Note seed, polite phone call, cliffhanger clue |
| Wilbur Prizer (voice/letter only) | Offer letter signature | Off-screen buyer pressure; name plants the trail |
| Rita & Rod Rodriguez | Mentioned/radio cameo only in slice | Next-stop hook, not part of Pine Grove cast |

> Full portrait sets for Helen, Jim, Burt, and Dave in the slice are optional polish later. The default scope uses an ensemble illustration plus dedicated radio/dialogue art so every main character still appears and acts in gameplay.

## 5. Systems in scope

| System | Slice requirement |
|---|---|
| Story/flow | Data-driven screen state machine: Title, Prologue, Explore, Dialogue, Journal, Kitchen, LogicGrid, NightWatch, CaseBoard, Ending |
| Dialogue | Branching lines, speaker portraits, player choices, relationship-warmth flag, no dead ends |
| Phone Friends | Phone directory with Carson and Hannah (never in person); call UI, phone-call art, topic menus, hint tiers, relationship and recipe coaching; callable from the payphone/camp phone |
| Exploration | 1920×1080 illustrated plates, hover feedback, hotspot labels toggle, visited-state persistence |
| Inventory | Item detail view, combine where needed, use on hotspot, clear "can't use that here" messages |
| Journal | Case summary, people, evidence chips, Field Notes, Kitchen Notes, current objective |
| Hints | Three tiers: nudge → technique → next concrete step; optional "show me" for story-critical steps |
| Logic grid | Night Watch roster: 4 pairs × 4 posts × 3 times (or equivalent 4×4 grid with one fixed dimension); pencil marks, undo/redo, validation, unique-solution test |
| Four Seasons Window | Original Art Nouveau/Mucha-inspired four-panel logic-and-placement puzzle; brass-plaque clues, panel detail view, placement slots, three hint tiers, unique-solution test; reveals map fragment |
| Cooking | Recipe card, scaling, ordered prep, heat cue, seasoning, serving; retry without penalty; Kitchen Note unlock |
| Night Watch | Pair-to-post deployment from roster solution, observation feed, timed-but-readable evidence collection, no fail state |
| Case Board | Three argument slots chosen from evidence chips; specific nudge on wrong answers; progress unlock |
| Save/load | JSON, schema version, autosave after each major beat + 3 manual slots |
| Settings | Master/music/SFX volume, text size, fullscreen/windowed, reduced motion, high-contrast, subtitle/text speed |
| Accessibility | Keyboard navigation for all screens, no color-only meaning, no timed reading, hints, screen-reader-ready text labels where practical |
| Audio | Music cues, ambience layers, UI/interaction SFX, diegetic radio and record player |
| Testing | EditMode tests for logic solver, cooking rules, save roundtrip, state gates; one PlayMode smoke test through the slice |

## 6. Art asset list (slice)

**Portraits (painted bust, 3 expressions each default):** Nancy, Ned, Bess, George, Lena Hart, Elias Prizer. Helen, Jim, Burt, Dave: radio/dialogue art + ensemble. **Carson and Hannah: phone-call art only** (a warm home-side vignette or portrait inside the telephone UI); they never receive in-person scene portraits and no Drew home environment plate is needed.

**Environment plates (day/dusk/night where used):**

- Roadside payphone / lake-road pull-off (dusk prologue)
- Pine Grove: camp entrance/office porch, kitchen, dock/boathouse exterior, boathouse interior, lake surface, dining porch with the empty window frame
- Lake set piece: night lake wide, reeds/octopus reveal, underwater/waterline mechanic shot
- Interior UI art: title illustration, journal cover, recipe card, logic-grid paper background, Case Board corkboard, ending cliffhanger plate

**Art Nouveau puzzle art (original, Mucha-inspired):** four tall seasonal panels (Spring, Summer, Autumn, Winter) with floral halos, flowing linework, jewel tones, and symbolic attributes; one brass plaque; empty four-panel frame; assembled window; close-up detail crops for the flower, jewel, and border motifs; hidden map fragment revealed behind the Winter panel.

**Props/evidence icons:** offer letter, recipe card, grocery receipt, rope fibers, tow cleat, remote drum/motor, shell pin, shell-shop card, photo of canoe, guest ledger, flour tin, brownie tin, window map fragment.

**UI kit:** shell-spiral logo, buttons, tabs, chips, sliders, checkboxes, focus states, hand/eye/magnifier/inventory cursors.

## 7. Audio asset list (slice)

- Music: Title / Nancy's theme; Pine Grove daytime; Night Watch (three vertical layers: observe / uneasy / reveal); Intruder motif; Ned & Nancy unresolved; resolution + teaser. Six cues, with stems where adaptive.
- Ambience: lake water and gulls, forest day/night, porch wind chimes, kitchen sizzle, boathouse creaks, distant radio.
- SFX: UI click/back/page, phone ring, dial tone, footsteps/water wading, rope creak, canoe knock, branches, radio static, record crackle, shell chime.
- Diegetic: camp radio jingle (cheerful; later warped for Intruder teaser).

## 8. Technical plan

- Unity 6.7.1f1 LTS, URP 2D Renderer, Windows IL2CPP.
- One Unity project at `game/TheInvisibleIntruder/`.
- `Assets/Scenes/Boot.unity` plus additive content scenes or a single persistent app scene with screen prefabs; decision made during tech spike.
- Data in ScriptableObjects and JSON under `Assets/Data/`; no story logic in UI.
- FMOD integration for music/ambience if FMOD Studio is installed; until then, a thin `IAudioService` adapter with a Unity AudioSource fallback so gameplay is not blocked.
- Dialogue authored as structured data (custom ScriptableObject/JSON first; Yarn Spinner if it stays low-friction).
- No external paid packages in the slice unless decided in [DECISIONS.md](DECISIONS.md).

## 9. Build order

1. **Foundation:** repo docs, Unity project, Windows build smoke test, input/UI skeleton, save path.
2. **Narrative shell:** ScreenFlow, dialogue runner, phone-friend call system (Carson and Hannah only), internal temp assets allowed during dev, replaced before sign-off.
3. **Core screens:** title, roadside-payphone prologue, explore hub, journal, settings/accessibility, autosave.
4. **Logic Grid + Night Watch roster:** engine, solver tests, designed puzzle, unique-solution test.
5. **The Four Seasons Window:** Art Nouveau panel puzzle data, solver/uniqueness test, panel detail + placement UI, map-fragment reward.
6. **Harvest Kitchen:** mushroom barley soup flow, Hannah phone coaching, Kitchen Note, tests for rule engine.
7. **Night Watch + lake set piece:** observations, evidence unlock, dive, boathouse recovery, counter-haunt.
8. **Case Board + ending:** deduction (including window map fragment), resolution, cliffhanger, teaser.
9. **Audio pass:** final cues, ambience layers, FMOD integration, mix.
10. **Art pass:** final seasonal panels/window, portraits, plates, icons, UI, lighting variants.
11. **Polish:** hint tiers, accessibility audit, keyboard-only pass, save/load edge cases, performance, playtests.

## 10. Risks and mitigations

| Risk | Mitigation |
|---|---|
| Art volume for 6 portraits, phone-call art, and 10+ plates, plus four seasonal panels | Style guide and template first; keep expressions to 3 per main; Helen/Jim/Burt/Dave ensemble scope; Carson/Hannah phone-call art only; generate only final-size plates |
| Music quality | Decide sourcing early; build abstraction layer; prototype cues are original and replaceable |
| Puzzle too easy/hard | Solver tests uniqueness; playtest hints and time-to-solve; target 4–8 minutes for Night Watch roster and 5–10 minutes for the Four Seasons Window |
| Mucha-inspired art reads as pastiche or too close to a specific work | Use original characters, compositions, and symbols; reference only period style; have the seasonal attribute, jewel, flower, and border clearly readable at 1080p |
| Phone friends feel like missed in-person characters | Make their calls meaty: dedicated art, evolving topics, legal/recipe help, hints, relationship asides, and a memorable sign-off; they are written as the warm voices on the other end of the line, never as absent cameos |
| Tone whiplash | Use dusk/night lighting and sound as the hinge; keep jump scares few and implied |
| Unity/FMOD integration friction | Keep audio behind an interface; do not block gameplay on FMOD |
| Scope creep | Everything not on this page waits; no other stops, no voice acting, no full cookbook/puzzle book in the slice |

## 11. Playtest checklist

- Can a new player finish without help in 60–90 minutes?
- Do they understand the canoe trick before the Case Board asks?
- Does the cooking game feel warm and useful rather than a chore, with Hannah's phone coaching sounding like Hannah?
- Did the Night Watch produce at least one moment of real unease?
- Did the Four Seasons Window feel beautiful and fair — and did the map fragment behind the Winter panel land as a real "aha"?
- Did Carson and Hannah feel like beloved phone friends rather than absent characters? Did any scene accidentally put them on location?
- Can they explain why Nancy and Ned are slightly off after Pine Grove?
- Do they want to know who was on the phone?
- Any keyboard-only blockers, text clipping, save loss, or dead ends?
