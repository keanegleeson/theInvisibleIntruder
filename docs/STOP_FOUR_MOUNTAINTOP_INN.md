# Stop Four: The Mountaintop Inn

Built as `InnChapter.cs`, `InnContent.cs` and `InnPuzzles.cs`, with sets in `tools/blender/room_inn.py`. Follows bible sections 4.3 and 4.4 and picks up from the last shot of the Red Barn: a light in a closed inn.

## In one paragraph

It is past midnight. The Mountaintop Inn stands beside an old stone fort, and it is supposed to be shut for repairs. Prisoners walk in the fort's cells, and they sing. Nancy and Ned are barely speaking. They have to search in two halves, by walkie-talkie, and the case only opens when each of them needs what the other can see. Before dawn they make up, properly, on the porch. Then somebody signals from the valley: *Come home.*

## What the player learns

| Question | Answer |
|---|---|
| How do the prisoners walk? | A lamp behind cut-out figures on a slow turntable. Close to the lamp, a small shape throws a huge shadow. |
| How do they sing? | Wind through cut pipes. Halve a pipe and its note goes up an octave. |
| How does one old man move heavy crates? | Pulleys. Four ropes holding the load means a quarter of the effort. |
| What is the light for? | A signal lamp. The gang talks across the lake at night, one station at a time. |
| What is new about the big case? | The tunnel map is complete, except for one room with no door. All five stations report to "Mr. Shore." |

## Sets

| Key | Place | Must show |
|---|---|---|
| `porch` | Inn porch, valley below, the barn's string lights far off | Two rocking chairs, a railing to lean on, the first sign of dawn later |
| `lobby` | Dust sheets, grandfather clock, guest register, moose head | A tray set for two, one cup used. The clock is right, so somebody winds it |
| `tower` | Signal room at the top of the fort | The lamp, the log, a chair with a cushion, peppermint tin |
| `court` | Fort courtyard, iron gate, a cannon, organ-pipe slits in the wall | Pulleys and crates stencilled THEATRICAL EQUIPMENT |
| `cells` | Barred passage. Shadows cross the far wall | Turntable and lamp behind the last cell |
| `porch2` | The porch at first light | For the repair scene |

Downloaded and ready: grandfather clock, armchair, sofa, day bed, old bed frame, castle door, iron gate, cannon, shield, castle brick, old stone wall.

## Cast

Ned, George and Burt return with their locked voices. **Helen Archer** and **Jim Archer** appear in person for the first time.

| Character | Voice idea | Look |
|---|---|---|
| Helen | Bright, sensible, mid-twenties, a new wife who runs things. Target about 215 Hz | Soft brown flip, cardigan, headscarf |
| Jim | Dry, patient, a planner who carries three pencils. Target about 120 Hz | Glasses, short sleeves, tie |

The bible also keeps Rita and Rod Rodriguez for this stop. Default: leave them out, so the porch scene has room.

## Beats

1. **Arrival.** Stiff politeness. Ned calls her "Nancy" where he would say nothing at all. George: "I'm not picking a side. I'm picking a door."
2. **Two halves.** Nancy takes the inn, Ned takes the fort. They talk by walkie-talkie. The player switches between them, as in the barn cellar. If Nancy hid the card at the barn, he answers in fewer words.
3. **The song.** The prisoners start up. Pipe puzzle in the courtyard.
4. **The walk.** The cells. Nancy stands where the shadow falls and Ned finds the lamp. Neither can solve it alone.
5. **The log.** The tower. Signal Log puzzle. One line of it is about Ned: *Guest has gone.*
6. **Helen and Jim.** "We stopped saying 'I'll handle it.' It's a terrible sentence. It sounds so helpful."
7. **The repair.** The porch, first light. See below.
8. **The signal.** The valley lamp: *Come home.* It comes from the shell collection. They go together.

### The repair scene, first draft

> **Nancy:** I had a card with your name on it, and I decided you couldn't handle knowing. That wasn't keeping you safe. That was keeping me in charge.
>
> **Ned:** I walked into the dark by myself to prove I could. You'd have told me not to, so I didn't ask. I did the same thing, Nancy. I just did it with a worse flashlight.
>
> **Nancy:** One rule, then. No solo risks.
>
> **Ned:** Every plan, both of us. Even the bad ones.
>
> **Nancy:** Especially the bad ones.

If Nancy shared the card at the barn, her first line changes: *I told you about the card, and then I went up that ladder without you. Telling isn't the same as asking.*

## Puzzles

1. **The Pipes.** Five cut pipes, five notes, one short tune. Put each pipe in its slot so the wind plays the tune the guests heard. Teaches length and pitch.
2. **The Signal Log.** Four times, four stations, four messages. Data and a one-answer proof are already in `StopFour.cs` and its test.
3. **The Hoist.** Thread one rope through the blocks so George can lift a 200-pound crate with a 50-pound pull. Teaches mechanical advantage.
4. **The Long Shadow.** Slide the cut-out between lamp and wall until its shadow fits the doorway. Needs both Nancy's view and Ned's.

## Fair clues to Elias

- The clock is wound in a building nobody uses.
- The tray is laid for two. One cup is clean, and always is.
- His cushion, his peppermints, and the neat capitals in the log.
- The log entry for the tent on Thursday was written by somebody who was at the tent on Thursday. Only one guest is still unexplained.

## Hint steps

`i_meet`, `i_radio`, `i_pipes`, `i_cells`, `i_hoist`, `i_log`, `i_porch`

## Music

The barn tune's first four notes, very slow, on low strings. The pipes play against it a semitone flat until the puzzle is solved, then join in. The porch scene is the first full statement of the Ned and Nancy theme.
