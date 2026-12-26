# Stop Five: The Room of Skulls

Built as `FinaleChapter.cs`, `FinaleContent.cs` and `FinalePuzzles.cs`, with sets in `tools/blender/room_finale.py`. **This page gives away the ending.**

## In one paragraph

A private shell museum in a tidy white house by the lake. The kind old man who runs the front desk is pleased to see everyone. His wife is resting upstairs. She is always resting upstairs. Behind the walls is a second house, just wide enough for one careful person, and in the middle of it is a round room lined with skulls where every door locks from the outside. By sunrise the team has turned his own house against him.

## The twist

1. **Elias Prizer is Mr. Shore, the polite voice, and the Invisible Intruder.** He designed every haunting and lives inside the walls of all five places.
2. **Mrs. Prizer does not exist.** Guests at every stop have mentioned a sweet old couple. Players will hear her through a door, answering him. She is a dress form in a chair by the window and a tape recorder in a sewing basket. His real wife left in 1948. He has been having the same conversation ever since.

The second part is our nod to *Psycho*: the chair, the window, the slow turn. It stays sad and frightening, never gory. The skulls are carved, cast or animal museum pieces.

**This is a default, and the biggest story choice left. It was built when the finale got the go-ahead, and still needs a verdict from Keane.** Changing it means new lines for the parlor scene only: `adelaide_*`, `nancy_chair_*` and `look_fletter`.

### Clues that must exist before this stop

| Clue | Where | Status |
|---|---|---|
| Peppermint | Tent, barn, cellar | In the game |
| Neat blue capitals | Tent orders, barn timetable, map scrap | In the game |
| Shell pin, Mr. Shore, at Mrs. Halloran's left | Tent | In the game |
| Slow footsteps, "like somebody's grandfather" | Barn loft | In the game |
| Tidy to a fault: re-locked box, folded blanket, crusts cut off | Barn | In the game |
| Tray for two, one cup always clean | Upstairs parlor | In the game |
| Meeting Elias in person, liking him | Pine Grove, before the tent | **Missing. Add with the opening and the rest of Pine Grove** |
| Someone mentions "that nice old couple" | Pine Grove, tent and inn | **Missing. One line each** |

## Sets

| Key | Place | Must show |
|---|---|---|
| `drive` | White house at dawn, lake behind | A woman's shape in the upstairs window |
| `museum` | Shell cabinets, desk, brass bell | Two copies of the same "one of a kind" shell |
| `parlor` | Upstairs sitting room | The chair, its back to us |
| `workshop` | Plaster molds, paint, microscope | How a fake shell is made |
| `walls` | The passage between the rooms, peepholes | Each peephole looks into a room we have already searched |
| `skulls` | Round room, eight doors, mirrors | No handles on the inside |
| `dock` | Epilogue. Evening, lake, porch lamp | Two chairs, one bowl of apple crisp |

## Beats

1. **A warm welcome.** Elias gives a tour. He is funny and he knows his subject. The player learns real shell facts that matter later.
2. **She's resting.** Voices upstairs. Bess wants to say hello. He would rather she didn't.
3. **The workshop.** A real shell has growth lines that never repeat. A cast has a seam. Sorting puzzle.
4. **Five Haunts.** The whole team, one table, the last logic grid. It proves who ran each haunting, and that one man was at every one.
5. **The chair.** Nancy goes up. The conversation goes on without him in the room. She walks round the chair.
6. **The door clicks.** The Room of Skulls. The polite voice, from everywhere: "I did ask you to wait downstairs."
7. **The knock.** Ned is in the walls, on purpose this time, because they planned it. The trap needs both of them. See below.
8. **Caught.** Mirrors, light, every door open at once. Carson has the sheriff on the line. Elias asks if somebody would sit with his wife.
9. **Epilogue.** The dock. Together, no ambiguity. Carson and Hannah on the speakerphone.

## Puzzles

1. **Real or Cast?** Six shells, a lens and a lamp. Seams, repeated growth lines, wrong weight.
2. **Five Haunts.** Five stops, five methods, five people. Framed as the wage book. Data and a one-answer proof are in `StopFive.cs` and its test.
3. **Eight Doors.** The player hears Ned's knocks and turns the mirrors so light falls on the door he is behind. Then the view switches to Ned, who can see only light under a door and must answer. Each half is easy. Trusting the other half is the puzzle. The doors are numbered as the guest sees them, so Ned, standing behind them, has to count from the other end.

## Wilbur, Beatrice and Jeffers

They are caught by the rest of the team while Nancy is in the round room, using what each friend learned: Dave's coconut shells, George's rope, Bess keeping somebody talking, Burt in a doorway.

## Voices

- **Elias in person** keeps the Polite Voice exactly, without the telephone filter. That is the moment players should go cold.
- **Mrs. Prizer** is his recording of an actress, faintly worn, with the same three sentences in a different order.

## Hint steps

`f_meet`, `f_shells`, `f_grid`, `f_stairs`. Once the door clicks there is no telephone. The silence is the point.

## Music

The Intruder's semitone has been in every stop's music. Here it is a real tune: a music-box waltz on the tape behind Mrs. Prizer. When the machine is switched off, the score stops too.
