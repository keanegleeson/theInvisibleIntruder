# Nancy Drew: The Invisible Intruder — Game Design Bible

> Working draft, revised as we build. This file is the source of truth for creative direction; implementation specifics for the first milestone are in [VERTICAL_SLICE_PINEGROVE.md](VERTICAL_SLICE_PINEGROVE.md).

## 1. Vision

**Five haunted stops. One invisible hand. A 1969 lake-country road trip where Nancy and her whole circle turn a ghost tour into a trap for the gang behind it.**

*Nancy Drew: The Invisible Intruder* is a desktop point-and-click mystery adventure adapted from Nancy Drew Mystery Stories #46 (1969). It keeps the book's five-stop ghost-hunting tour, its cast, its shells and mechanical haunts, and its Room of Skulls finale — then gives every element more weight.

**What "better than the benchmarks" means**

Compared with *Treasure in the Royal Tower*, *Curse of Blackmoor Manor*, and *The Haunting of Castle Malloy*, we aim to win on:

1. **A mystery that earns its ending.** Each stop produces a mechanism card, a motive clue, and a fragment of the hidden map. The finale is deducible before Nancy explains it.
2. **A cast that actually plays.** The core characters own scenes, puzzles, and stings rather than appearing as phone support or decoration.
3. **Fair, physical puzzles.** Haunts are exposed through observation, mechanics, logic, and staging. Three-tier hints, no pixel hunting, no dead ends.
4. **One cohesive villain scheme.** The property scam and rare-shell theft are one smuggling and forgery operation.
5. **A title that means something.** The Invisible Intruder is an active presence from the opening phone call to the Room of Skulls.
6. **Modern comfort.** Autosave and manual slots, chapter select, text scaling, keyboard navigation, no timed reading, no unwinnable states.

We cannot out-budget a 3D studio. We can out-design it.

## 2. Format, platform, and length

- **Platform:** Windows 64-bit desktop first (Unity 6.7 LTS); Mac/Linux later if wanted.
- **Presentation:** illustrated 2.5D point-and-click adventure. Painted 16:9 environments, character portraits, restrained parallax and lighting; not full first-person 3D.
- **Resolution:** 1920×1080 base, 16:9, scalable.
- **Input:** mouse + keyboard; full keyboard navigation for dialogue and puzzles.
- **Full game target:** 5–6 hours main story, plus optional Puzzle Book and cookbook content.
- **Vertical slice target:** 60–75 minutes, polished and standalone-playable.
- **Audience rating:** teen psychological thriller (roughly PG-13).

## 3. Tone and setting

### 3.1 Late-summer 1969, Lake Sevanee

A fictional lake district of roadside camps, barn guesthouses, a mountaintop inn, and old lake money. The period is faithful and functional, not a costume party:

- payphones and phone booths, station wagons, AM radios, paper road maps, film cameras, flashlights, transistor radios;
- no computers, cell phones, internet, or modern forensics;
- 1969 details matter to the plot: remote-control toys are novel gadgets, and a "self-paddling" canoe is believable as a haunting.

### 3.2 Cozy-gothic by day, *Psycho* after dark

- **Day:** warm, wry, sunlit. Camp coffee, lake glitter, radio tunes, Bess's food commentary, George's deadpan, Dave's pranks, Helen and Jim's married-couple banter. The player should want to spend time here.
- **Dusk and night:** the same spaces feel slightly wrong. An extra bowl on the drying rack, a chair moved, a light in a boathouse that should be empty, a record skipping, a polite voice that knows everyone's names. We use long, quiet observation and sound before overt danger.
- **Tension model:** mostly ordinary with a low hum of unease; Night Watch scenes tighten it; one or two sharp, mostly implied shocks; the finale releases it into sustained suspense and then warmth.
- **What we borrow from *Psycho*:** normalcy as threat, a harmless-seeming man with a hidden life, an isolated property with someone already inside it, sudden tonal shifts, and a score that sounds pleasant until it doesn't.
- **What we do not borrow:** no shower scene recreation, no taxidermied parent, no split-personality or cross-dressing twist, no stigmatizing mental illness. The Intruder's secret is a hidden life and a double identity, not a diagnosis.

### 3.3 Content boundaries

- No graphic gore. Violence is implied, interrupted, or discovered after the fact (a torn jacket, an overturned chair, a struggle heard over radio).
- No sexual violence or sexualized threat.
- No cruelty to animals; the phantom horse trick is revealed without harming a horse; the octopus is a prop.
- The Room of Skulls is a theatrical cabinet-of-curiosities workshop — shells, labels, stage props, and skull motifs — not a charnel house.
- Believers like Bess and Rita are treated warmly. We explain cold reading and why people believe without mocking the people who do.

## 4. Story and dark twist

### 4.1 Book spine (kept)

Nancy, Bess, George, Ned, Burt, and Dave are invited by Helen and Jim Archer on a ghost-hunting tour of five reputed haunts:

1. **Pine Grove Camp, Lake Sevanee** — a self-paddling canoe and a ghostly woman in white.
2. **Madame Tarantella's Prophecy Tent** — thunder indoors, séances, and planted papers.
3. **Red Barn Guesthouse** — a phantom horse and ghost rider; Ned is abducted and escapes.
4. **Mountaintop Inn** — ghostly prisoners in an old fort.
5. **The private shell collection / Room of Skulls** — the invisible intruder.

In the book, the Prizers and their crew stage the hauntings to buy properties cheaply while stealing and forging rare shells. Nancy traps the culprit in the Room of Skulls.

### 4.2 Our adaptation: the invisible tenant

**The visible operation.** Wilbur and Beatrice Prizer are pushing low offers on the five properties. Madame Tarantella is their information broker and public face for the occult racket. A local handyman/inside man, Jeffers, handles the shell collection. The hauntings reduce bookings, scare owners into selling, and give the gang an excuse to move crates of "theatrical equipment" through the properties.

**One scheme, not two.** The five properties sit on an old lake-country service network — smugglers' cellars, staff passages, and disused connecting tunnels. The gang needs ownership to control those spaces and run a rare-shell forgery and smuggling operation: real specimens stolen from collectors, forgeries sold with invented provenance, and shipments moved through "haunted" inns nobody wants to visit.

**The twist.** The mild, soft-spoken elder **Elias Prizer** — a shell collector everyone treats as harmless background — is the Invisible Intruder. He is Wilbur's father and the architect of the haunting technology. He does not stay at an inn; he lives *inside* each property, in unused staff rooms and service passages, moving behind walls and knowing every guest's routine before they arrive. The kind old man who teaches Nancy about shells at Pine Grove is the one who later locks the doors of the Room of Skulls.

**Why it lands:**

- He is visible in plain sight in Act I and treated as a sweet, slightly lonely old man. Replaying his scenes should be uncomfortable.
- The "ghost" tricks are his craft: bellows, projectors, remotes, phosphorescent paint, recordings, tight service routes. He is a maker, not a supernatural force.
- The voice on the Pine Grove phone — polite, unhurried, already inside — is his.
- At Red Barn he stops being a background presence: he is the one who takes Ned, quietly and without theatrics, and leaves no sign of forced entry.
- The finale is *Psycho* by way of a locked-room puzzle: a harmless-looking house with a room at its center that belongs to one man's double life, and Nancy turning his own trap against him.

**Reveal rules:** clues to Elias must be fair and re-readable from Act I: a shell-pin or ring, neat block handwriting, knowledge of service corridors, anachronistic politeness, knowing where things are in rooms he has never been shown. No retcon clues.

### 4.3 The five stops

| Stop | Haunt | Real mechanism | What it adds to the larger case | Lead companions |
|---|---|---|---|---|
| **Pine Grove Camp** | Self-paddling canoe; woman in white; fake octopus | Tow line/remote motor; balloon-and-chiffon figure on a fishing line; rubber octopus prop | Prizer low-ball offer; maker's stamp; first call from the Intruder | Nancy, Ned, George, Bess; Burt, Dave, Helen, Jim on watch |
| **Madame Tarantella's Prophecy Tent** | Thunder indoors; séance messages | Bellows and hidden pipes, concealed speakers, cold reading, planted papers | Property documents, shell-forgery receipt, Tarantella's connection to the Prizers | Bess undercover, George, Nancy |
| **Red Barn Guesthouse** | Phantom horse and ghost rider | Lantern projection, rigged "ghost rider," phosphorescent paint, hidden accomplice | Stolen deed; Ned's abduction; Elias takes a direct hand; the Nancy/Ned rupture | Burt, Dave, Nancy, Ned (escape sequence), Bess, George, Helen, Jim |
| **Mountaintop Inn** | Ghost prisoners in old fort cells | Light-and-shadow projection through bars, wind through pipes, pulley rigging, signal tower | Tunnel map fragment, gang radio code, the Nancy/Ned repair | George, Burt, Nancy, Ned, Helen, Jim |
| **Private shell collection / Room of Skulls** | The invisible intruder | Service passages, blind spots, mirrors, timing; shell forgery workshop | Elias's double life, the full operation, the final trap | Nancy, Ned, Helen, Jim and the field team; Carson and Hannah by phone; full team in the sting |

**Route structure**

- **Prologue:** the payphone on the lake road — threat call, Carson and Hannah by phone, briefing, departure.
- **Act I:** Pine Grove Camp → player chooses Tarantella or Red Barn next → the other.
- **Act II:** Mountaintop Inn, with Ned's escape flashback and the Nancy/Ned repair.
- **Act III:** Private shell collection / Room of Skulls, arrest and aftermath, epilogue.
- **Endgame:** case-board reconstruction of the five mechanisms, the property map, and the intruder's route.

### 4.4 The Nancy/Ned arc

The conflict is about **partnership**, not jealousy. Both are right about something, both apologize specifically, and the player's dialogue choices change warmth and extra scenes — never the ending.

| Stage | Where | Beat |
|---|---|---|
| **Seed** | Prologue / Pine Grove | Nancy downplays the threat call on the roadside payphone and dives after the phantom canoe without a signal. Ned realizes she protects him by leaving him out. She brushes off his tow-line idea, then uses it. |
| **Friction** | Pine Grove debrief | Ned: "You went in without me." Nancy: "I needed you on the shore." He lets it go, but the hurt stays. Warmth at the dock shows they are still a team. |
| **Rupture** | Red Barn | Nancy plans to bait the ghost rider without telling Ned. He follows to watch her back and is taken instead. After his playable escape, the fight lands: *"You didn't want a partner. You wanted someone safe to come home to while you took all the risks."* / *"I couldn't lose you."* / *"That wasn't your call."* Ned also admits he charged in to prove himself instead of trusting her plan. |
| **Distance** | Mountaintop approach | They work separately and speak stiffly by radio. George refuses to take sides; Bess hates it; Helen and Jim share what marriage taught them about saying "we" instead of "I'll handle it"; Carson and Hannah remind them that love is neither control nor a test of courage. |
| **Repair** | Mountaintop porch, before the finale | Both apologize specifically. They agree on one rule: no solo risks, every plan shared. They are a team again *before* the climax, so we see the repair tested. |
| **Proof** | Finale and epilogue | The Room of Skulls trap requires blind trust: Nancy and Ned on opposite sides of the hidden passage, acting on each other's signal. The Ned & Nancy theme resolves. Last scene: explicitly together on the lake porch, sharing apple crisp from Hannah's recipe while Carson and Hannah tease them over the speakerphone. No ambiguity. |

**Writing rules:** no third-act misunderstanding, no jealous tantrum, no "win the boy" dialogue scoring, no breakup ending. Choices can make the repair scene warmer or more awkward and unlock extra reconciliation lines, but the story always lands them together.

## 5. Cast and gameplay roles

Every main character has gameplay actions.

| Character | Story role | Gameplay role |
|---|---|---|
| **Nancy Drew** | Lead detective | Observation, interviews, evidence linking, Case Board logic, Night Watch, stings, final trap |
| **Ned Nickerson** | Nancy's boyfriend; mechanic and photographer | Rigging and boat mechanics, Night Watch with Nancy, playable escape after abduction, co-builds finale trap |
| **Bess Marvin** | Nancy's friend; food-loving, warm, easily spooked | Undercover client at the séance, co-host of Hannah's Harvest Kitchen, wins over frightened owners, her social read flags when a witness is hiding something; nerve-holding beat at Pine Grove |
| **George Fayne** | Bess's cousin; athletic, skeptical, direct | Swimming/diving, climbing, diagnosing rigged hardware; "second look" observations; blunt truth-teller in the Ned/Nancy rift |
| **Burt Eddleton** | George's date; steady athlete | Stakeouts, pursuit, lifting and rigging, Red Barn watch, final trap |
| **Dave Evans** | Bess's date; prankster and horse wrangler | Horse handling, stagecraft and disguise; his prank instinct becomes the counter-haunt at Red Barn; comic relief with real competence |
| **Helen Archer (née Corning)** | Nancy's old friend; co-host of the tour | Access to owners and local records, historical society, guest-ledger analysis, final stakeout with Jim |
| **Jim Archer** | Helen's husband; planner and researcher | Route logistics, driving, radio operation, research, co-leads final trap |
| **Carson Drew** | Nancy's father; attorney; **phone friend only** | Reachable only by telephone — never appears in person or on location. Deed/offer/legal-record verification, police/authorization calls at the climax, and the "protection is not control" perspective |
| **Hannah Gruen** | Drew housekeeper; cook and caregiver; **phone friend only** | Reachable only by telephone — never appears in person or on location. Talks Nancy through the Ghost-Hunting Kit and Hannah's Harvest Kitchen recipes by phone; keeps the group grounded; gives Ned/Nancy perspective |
| **Lena Hart** *(slice)* | Owner of Pine Grove Camp | Client for the first case; garden cook; keeper of the camp's recipe box; source of the low-ball offer and pantry clue |
| **Elias Prizer** | Mild shell collector; the Invisible Intruder | Teaches shell and octopus facts in Act I; polite phone calls; hidden tenant; final antagonist |
| **Wilbur & Beatrice Prizer** | Public faces of the property/shell scheme | Pushy buyers, shell-shop fronts, confrontations |
| **Madame Tarantella** | Fortune-teller and information broker | Cold-reading and séance set piece; plants papers; accomplice |
| **Jeffers** | Inside man at the shell collection | Handles the Room of Skulls; final confrontation secondary |
| **Rita & Rod Rodriguez** *(supporting)* | One tour couple retained from the book's larger group | Comic and thematic counterpoint: Rita's believer intuition vs. Rod's dismissive skepticism; helps at Mountaintop |

**Trimmed from the book:** the other two tour couples (Bab & Don, Ann & Bill) are folded into background guests or omitted to keep focus on the core eight.

## 6. Core gameplay loop

1. **Arrive and interview** — owners, witnesses, suspects. Gather rumors, contradictions, and documents.
2. **Scout the location** — explore illustrated spaces, inspect hotspots, collect physical clues and banter.
3. **Run the Night Watch** — solve a logic-grid roster to deploy companion pairs, then observe the haunt through multiple perspectives.
4. **Debunk and counter-stage** — apply a real scientific or mechanical principle to expose the trick and turn it back on the culprits.
5. **Deduce on the Case Board** — select evidence cards to explain How, Who benefits, and What it reveals about the Intruder. Wrong answers get a nudge, never a fail.
6. **Push forward** — each resolved stop adds a mechanism card and map fragment; relationships, Field Notes, and recipes carry forward.

**Signature systems**

- **Phone Friends:** Carson and Hannah are the player's two home-base phone friends. They are never present in the field; the player calls them from payphones and the camp phone for legal context, recipe coaching, hint tiers, and relationship perspective. Carson and Hannah each have their own phone-call art and dialogue trees, and their advice changes as the case develops. The car radio, sheriff's office, and (in the full game) other allies can join the same phone directory later.
- **Ghost-Hunting Kit:** chalk, string, flour, a sewing kit, flashlights, batteries, a camera, and snacks. Hannah helped pack it before the story opens and walks Nancy through it by phone; items are used physically in scouting and counter-haunts.
- **Night Watch:** a logic grid assigns four pairs to four posts and times. Later, observations unlock based on the solution.
- **Case Board:** evidence chips fill argument slots; the final board reconstructs all five stops and the Intruder's route.
- **Hannah's Harvest Kitchen:** recipe-based cooking minigame. Recipe cards, grocery receipts, and margin notes hide clues and character moments.
- **Nancy's Field Notes:** optional applied learning cards unlocked by doing.
- **Ned & Nancy bond flags:** tone variations and extra scenes; ending always reconciliation.

## 7. Logic puzzles

Logic is a first-class mode, not a lock on a door. Every puzzle is authored, has a unique solution verified by an automated solver, and uses the same visual language.

### 7.1 Story puzzles

- **Night Watch Roster (Pine Grove):** assign four pairs to four posts and start times (4×3 logic grid).
- **The Séance Seating (Tarantella):** deduce who sat where, who wore what, and who could have planted the papers.
- **The Red Barn Roundup:** hoofprint, witness, and schedule logic to predict the ghost rider's route.
- **Mountaintop Signal Log:** match time, tower, channel, and caller to trace the gang's radio code.
- **The Five Haunts (final):** master 5×5 grid across the five stops, mechanisms, operators, times, and property motives.
- **The Four Seasons Window (Pine Grove):** an original Art Nouveau puzzle in the spirit of Alphonse Mucha. Four decorative stained-glass panels — each a woman embodying a season with her own flower, jewel, and border motif — must be identified and placed in a four-panel window frame using a brass-plaque poem and witness clues. Solving it reveals a hidden map fragment behind the winter panel. See [PUZZLE_FOUR_SEASONS_WINDOW.md](PUZZLE_FOUR_SEASONS_WINDOW.md).
- **Case Board reconstructions:** select evidence to support How / Who / Why at every stop.

### 7.2 Optional puzzle book ("Nancy's Puzzle Book")

Standalone logic grids, signal/switch logic, scheduling, classification, and ciphers with difficulty tiers and saved progress. No timers. Pencil marks, undo/redo, "explain one step," check-without-penalty.

### 7.3 Puzzle UX rules

- Keyboard and mouse both work.
- Color is never the only carrier of meaning (shapes, letters, icons).
- Hints escalate: nudge → technique → specific next deduction. No immediate answer unless the player chooses "solve this step."
- Story-critical logic gates allow assisted completion in Amateur mode; optional book puzzles track unaided solves.

## 8. Vegetarian cooking: Hannah's Harvest Kitchen

A story-integrated cooking minigame about recipes, sequencing, ingredient logic, and care — not reflex.

**Structure of each recipe**

1. **Read the recipe card:** ingredients, servings, and a practical note from Hannah.
2. **Scale and gather:** choose the right quantity for the number of people (with a clear, simple hint).
3. **Order the prep:** arrange steps logically (rinse, chop, sweat aromatics, bloom garlic, add liquid, simmer, finish). Wrong orders show a believable consequence and allow retry.
4. **Cook with cues:** choose heat level and timing from visual/audio cues; gentle simmer vs. rolling boil; no twitch fail.
5. **Season and taste:** adjust salt, acid, and herbs using tasting notes.
6. **Serve:** ladle into bowls; optional garnish for a small bonus.

**Dishes (target 8–10):** mushroom barley soup, garden vegetable pot pie, hearth-baked beans, sweet corn and potato chowder, wild-rice stuffed peppers, spiced apple crisp, blackberry buckle, pumpkin bread, harvest slaw, vegetable and nut loaf. All lacto-ovo vegetarian with clearly marked vegan/gluten-free variations. No meat substitutes that break the 1969 setting; the nut loaf is period-appropriate natural-foods cooking.

**Story integration**

- Each stop has a signature dish tied to its owner, garden, or pantry.
- Hannah is the player's phone friend in the kitchen: she talks Nancy through each recipe from the Drew home phone, and the player can call her for hints at any step. She never appears in person.
- Cooking for rattled owners opens conversations and reveals clues hidden in recipe cards, grocery receipts, and margin notes.
- The final **vegetarian harvest supper** is the cover event for the last stakeout.
- After Nancy and Ned reconcile, they cook the pot pie together in a cooperative step sequence and must listen to each other.
- Completed recipes fill an in-game cookbook with original, written-out recipes and Hannah's Kitchen Notes.

## 9. Learning layer: "learn a thing or two"

**Principle:** discover → apply → explain. Facts are tools, not trivia gates. Nothing blocks the story; every note is earned by using the idea in play.

**Three strands**

1. **Marine science and evidence**
   - Octopus anatomy and behavior (beak, gills, suckers, jet propulsion, camouflage) used to identify the fake octopus.
   - Shell biology, rarity, *Conus gloriamaris* ("Glory of the Seas"), provenance, and forgery detection.
   - Remote-control and tow mechanics, buoyancy, and hypothesis testing.
   - Why people see "ghost lights" and how observation conditions shape testimony — respectfully.
2. **Reasoning and media literacy**
   - The logic puzzles: constraint reasoning, scheduling, classification.
   - Triangulating witnesses; testing a hypothesis; spotting cold reading and confirmation bias.
   - Bess's and Rita's beliefs are understood, not mocked.
3. **Kitchen and context**
   - Vegetarian cooking, knife and heat safety, balancing legumes and grains, seasonal produce.
   - Late-1960s roadside America: lake resorts, payphones, paper maps, early consumer remote-control toys.

**In-game containers**

- **Nancy's Field Notes:** 2–4 per stop, unlocked after applying the concept. Short, illustrated, accurate, with a "why it matters" line.
- **Hannah's Kitchen Notes:** one per recipe, covering technique, safety, and nutrition basics.
- **Roadside Almanac:** brief period-history cards, optional.

**Quality rules:** facts are checked against reliable sources; if the game is published, have an educator/marine biologist/dietitian review; recipes are tested for ordinary home kitchens; no medical advice; note where in-game simplifications exist. In the Pine Grove slice: *The Octopus in the Lake*, *The Canoe That Rowed Itself*, *The Most Expensive Shell in the World*, and *Hannah's Kitchen Note: Cooking with Care*.

For our own craft, we will also keep a short reference study of *Psycho*'s pacing and the three benchmark Nancy Drew games.

## 10. Music and sound

**Score concept:** late-1960s folk-noir — tremolo electric guitar, Wurlitzer/Rhodes, upright bass, brushed drums, flute/clarinet, vibraphone, lap steel, chamber strings, hand percussion, and moments of wordless female vocal — against detuned music box, low pulses, ticking, and reversed piano for the Intruder.

**Leitmotifs**

- **Nancy's theme:** curious, bright, determined; 6/8 or 4/4 folk-pop; travels across all five stops in site-specific arrangements.
- **Ned & Nancy's theme:** a warm duet motif with an unresolved turn. It is incomplete in Act I, fractured during the rupture, and resolves fully in the epilogue. The music carries the relationship.
- **The Intruder's theme:** hidden inside the title tune and the camp's cheerful jingle. Slow or warp the "normal" music and it becomes his motif.
- **Five site palettes:** lake folk shimmer; tent waltz and hand drums; barn-band twang with hoof-like percussion; fort strings and harmonium; shell chimes and marimba.

**Adaptive implementation (FMOD Studio + FMOD for Unity)**

- Vertical layers: Explore / Uneasy / Night Watch / Chase / Deduction.
- Horizontal transitions between cues with stingers for clue found, deduction correct, argument beat, reconciliation, and reveal.
- Diegetic music: car radio, camp record player, Tarantella's tent, the harvest supper.
- Deliberate silence before scares.

**Full-game target:** 60–75 minutes of original music, 10–12 core themes, plus ambience and SFX. **Slice target:** about six cues (title/Nancy, Pine Grove day, three-layer Night Watch, Intruder, Ned & Nancy, resolution/teaser) plus core ambience and SFX.

**Sourcing:** the score must be composed/produced by a person or carefully licensed; code and placeholder cues keep the FMOD pipeline moving, but final quality needs a composer decision. See [DECISIONS.md](DECISIONS.md).

## 11. Art direction

- **Style:** hand-painted 2.5D illustration — 1960s travel-poster warmth and storybook ink line giving way to gothic shadow; not pixel art, not photoreal 3D.
- **Palette:** lake teal, harvest amber, barn red, ink blue, shell ivory, warm porch yellow. Night scenes are blue-green with small warm practical lights.
- **Environments:** layered 16:9 plates with a background, midground set dressing, foreground frame, light overlay, and particle touches (mist, dust, fireflies, water shimmer). Day/dusk/night variants through lighting and overlays rather than full repaints.
- **Characters:** expressive painted bust portraits for dialogue, with pose/expression swaps; ensemble illustrations for group scenes; distinct 1969 silhouettes and colors. No reuse of Her Interactive models/UI or book cover art. Carson and Hannah are depicted only in phone-call art (a warm home-side vignette or portrait in the telephone UI), never as in-person scene portraits.
- **The Four Seasons Window:** four original Art Nouveau decorative panels in dialogue with Alphonse Mucha's 1890s decorative-panel style — flowing hair and drapery, botanical halos, muted jewel tones, ornamental borders, and a clear seasonal attribute in each panel. Original compositions, not copies of a specific Mucha work; Mucha's own public-domain posters can serve as period reference.
- **UI:** mid-century roadside signage and paperback typography; cream paper, ink, teal accents, a shell-spiral motif. Readable at 1080p and scaled.
- **Intruder visual grammar:** centered compositions that feel slightly too tidy; doors ajar; long corridors; mirrors and windows; a single object out of place. No gore.

## 12. Technical architecture (provisional)

- **Engine:** Unity 6.7 LTS (6000.7.1f1 planned), Windows IL2CPP build, URP with 2D Renderer.
- **UI and flow:** single persistent app scene with data-driven screens (title, story, explore, dialogue, journal, kitchen, logic grid, Night Watch, Case Board, ending). UI Toolkit is the default for data-heavy screens; world/background presentation in standard Unity 2D objects. Final split confirmed during slice tech spike.
- **Content:** ScriptableObjects for cards/items/notes; authored dialogue data; puzzle definitions validated by a solver; no hard-coded story logic in UI.
- **Save:** JSON with schema version in `Application.persistentDataPath`; autosave plus manual slots; settings separate.
- **Audio:** FMOD for adaptive music and ambience; Unity audio for simple UI SFX if desired.
- **Testing:** Unity Test Framework EditMode tests for logic solvers, cooking rules, save serialization, state gates; PlayMode smoke test for full slice flow; command-line build via Unity CLI.
- **Repository:** monorepo with `docs/`, `game/TheInvisibleIntruder/`, `art-src/`, `audio-src/`; Git LFS for binaries; Unity `.meta` files tracked as text.

## 13. Scope guardrails

- The vertical slice is the only build target until it is polished and playtested.
- No full voice acting in v1; text-led dialogue with strong voice writing, portraits, music, and sound.
- No 3D environments, no multiplayer, no mobile, no console certification.
- No content outside the slice enters the project until the slice is signed off, except data stubs that the slice needs.
- Every system must earn its place in the 60–75 minute slice; if a feature cannot be shown there, it waits.

## 14. Open decisions

1. Final music source: in-house composition, commissioned composer, or licensed tracks. The slice will use original placeholder/prototype cues behind the FMOD-ready interface.
2. Exact identities and mechanics for Acts II–III will be detailed after the slice is playable.
3. Whether all ten main characters receive full portrait sets in the slice or the agreed ensemble/radio art scope (default: ensemble/radio for Helen, Jim, Burt, Dave in the slice).
