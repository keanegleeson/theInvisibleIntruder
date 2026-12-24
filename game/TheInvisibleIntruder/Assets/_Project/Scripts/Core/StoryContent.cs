using System;
using System.Collections.Generic;

namespace TheInvisibleIntruder.Core
{
    public sealed class StoryChoice
    {
        public string Text;
        public string Next;
        public string SetFlag;
        public string CompleteFlag;
        public string OpenPhone;
        public string RequireFlag;
        public string RequireFlag2;
        public string RequireFlagAbsent;
        public string RequireEvidence;
        public int Warmth;
    }

    public sealed class StoryNode
    {
        public string Id;
        public string Location;
        public string Kicker;
        public string Speaker;
        public string Text;
        public string AutoNext;
        public StoryChoice[] Choices;
        public string EndAction;
        public string[] OnEnterFlags;
        public string[] OnEnterEvidence;
    }

    public static class StoryContent
    {
        private static readonly Dictionary<string, StoryNode> Nodes = BuildNodes();

        public static StoryNode Get(string id)
        {
            StoryNode node;
            return id != null && Nodes.TryGetValue(id, out node) ? node : null;
        }

        public static IEnumerable<StoryNode> AllNodes()
        {
            return Nodes.Values;
        }

        public static bool IsChoiceVisible(StoryChoice choice, GameState state)
        {
            if (!string.IsNullOrEmpty(choice.RequireFlag) && !state.HasFlag(choice.RequireFlag))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(choice.RequireFlag2) && !state.HasFlag(choice.RequireFlag2))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(choice.RequireFlagAbsent) && state.HasFlag(choice.RequireFlagAbsent))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(choice.RequireEvidence) && !state.HasEvidence(choice.RequireEvidence))
            {
                return false;
            }

            return true;
        }

        private static Dictionary<string, StoryNode> BuildNodes()
        {
            List<StoryNode> list = new List<StoryNode>
            {
                // ---------------- PROLOGUE: THE PAYPHONE ON THE LAKE ROAD ----------------
                new StoryNode
                {
                    Id = "pro_start",
                    Location = "U.S. 12 · Lake Sevanee Road",
                    Kicker = "PROLOGUE · LATE AUGUST 1969",
                    Speaker = "",
                    Text = "The station wagon ticks as it cools beside a roadside payphone. Somewhere past the trees, Lake Sevanee flashes between the trunks like a dropped mirror. Helen and Jim are studying a paper road map on the hood. Bess is deciding whether the diner across the road is 'worth a stop.' George is deciding whether Bess's diner question needs an answer.\n\nThen the payphone rings.",
                    AutoNext = "pro_ring"
                },
                new StoryNode
                {
                    Id = "pro_ring",
                    Location = "U.S. 12 · Lake Sevanee Road",
                    Kicker = "PROLOGUE · THE CALL",
                    Speaker = "",
                    Text = "Nobody knows this number. The phone rings a second time, bright and ordinary in the afternoon heat. Ned looks up from the trailer hitch. 'You going to get that?'\n\nNancy lifts the receiver.",
                    Choices = new[]
                    {
                        new StoryChoice { Text = "Answer the call.", Next = "pro_voice" }
                    }
                },
                new StoryNode
                {
                    Id = "pro_voice",
                    Location = "U.S. 12 · Lake Sevanee Road",
                    Kicker = "PROLOGUE · THE CALL",
                    Speaker = "A Polite Voice",
                    Text = "\"Miss Drew. I'm so glad I caught you before Pine Grove.\"\n\nThe voice is unhurried. Courteous. It sounds like a man who has all the time in the world.\n\n\"It's a lovely camp. Such a shame what people say about the water. Do be careful near the lake after dark.\"",
                    Choices = new[]
                    {
                        new StoryChoice { Text = "\"Who is this?\"", Next = "pro_voice2" },
                        new StoryChoice { Text = "\"You have the wrong number.\"", Next = "pro_voice2" }
                    }
                },
                new StoryNode
                {
                    Id = "pro_voice2",
                    Location = "U.S. 12 · Lake Sevanee Road",
                    Kicker = "PROLOGUE · THE CALL",
                    Speaker = "A Polite Voice",
                    Text = "A soft, patient laugh. \"Oh, I don't think I have the wrong number, Miss Drew. I only wanted to wish you a pleasant stay at Pine Grove.\"\n\nClick.\n\nThe dial tone hums. Across the lot, Ned is watching her.",
                    AutoNext = "pro_after_call"
                },
                new StoryNode
                {
                    Id = "pro_after_call",
                    Location = "U.S. 12 · Lake Sevanee Road",
                    Kicker = "PROLOGUE · WHAT NANCY SAYS",
                    Speaker = "",
                    Text = "Nancy looks at the receiver, then at the others. Ned has already noticed. Of course he has.\n\n\"You've got your listening face on,\" he says. \"What was it?\"",
                    Choices = new[]
                    {
                        new StoryChoice { Text = "Tell Ned exactly what the caller said.", Next = "pro_tell_ned", SetFlag = "told_ned_call", Warmth = 1 },
                        new StoryChoice { Text = "\"Wrong number.\" Keep the call to yourself for now.", Next = "pro_keep_secret", SetFlag = "kept_call_secret", Warmth = -1 }
                    }
                },
                new StoryNode
                {
                    Id = "pro_tell_ned",
                    Location = "U.S. 12 · Lake Sevanee Road",
                    Kicker = "PROLOGUE · NED",
                    Speaker = "Ned Nickerson",
                    Text = "Nancy repeats it word for word. Ned's jaw tightens at 'do be careful near the lake.'\n\n\"A polite wrong number who knows your name and your itinerary,\" he says. \"We're supposed to be a team, Nancy. That means I get to worry with you, not after you.\"\n\nHe squeezes her hand. The worry doesn't quite leave his face.",
                    AutoNext = "pro_calls"
                },
                new StoryNode
                {
                    Id = "pro_keep_secret",
                    Location = "U.S. 12 · Lake Sevanee Road",
                    Kicker = "PROLOGUE · NED",
                    Speaker = "Ned Nickerson",
                    Text = "\"A feeling,\" Ned repeats slowly, once she has finished not quite telling him. \"Right.\"\n\nHe holds her gaze a moment too long, then nods. \"Okay. But I'm driving. And when you decide to tell me what the feeling was, I'm still here.\"\n\nNancy feels the small distance between them, narrow enough to step across, wide enough to notice.",
                    AutoNext = "pro_calls"
                },
                new StoryNode
                {
                    Id = "pro_calls",
                    Location = "U.S. 12 · Roadside Payphone",
                    Kicker = "PROLOGUE · PHONE FRIENDS",
                    Speaker = "",
                    Text = "The receiver is still warm in Nancy's hand. Her father and Hannah are waiting for word from the Drew home. A payphone and a handful of dimes buy two calls.\n\nCall both before the group leaves for Pine Grove. Carson and Hannah are the warm voices on the other end of the line — always by phone, always home.",
                    Choices = new[]
                    {
                        new StoryChoice { Text = "Call Carson (Dad) — legal advice and a level head.", OpenPhone = "carson", CompleteFlag = "called_carson", RequireFlagAbsent = "called_carson", Next = "pro_calls" },
                        new StoryChoice { Text = "Call Hannah — the kit, supper, and common sense.", OpenPhone = "hannah", CompleteFlag = "called_hannah", RequireFlagAbsent = "called_hannah", Next = "pro_calls" },
                        new StoryChoice { Text = "Wave the others over. Time to go.", RequireFlag = "called_carson", RequireFlag2 = "called_hannah", Next = "pro_briefing" }
                    }
                },
                new StoryNode
                {
                    Id = "pro_briefing",
                    Location = "U.S. 12 · Roadside Pull-Off",
                    Kicker = "PROLOGUE · THE MAP",
                    Speaker = "Helen Archer",
                    Text = "Helen spreads the road map across the hood. A blue pencil circle marks a lake camp in the pines.\n\n\"Five properties. Five nervous owners. And one buyer circling all of them. Pine Grove first — Lena Hart runs it, and she has had an offer she doesn't like.\"\n\nJim taps the lake. \"Our job is to find out what's really haunting these places before anyone signs anything away.\"",
                    AutoNext = "pro_ned"
                },
                new StoryNode
                {
                    Id = "pro_ned",
                    Location = "U.S. 12 · Roadside Pull-Off",
                    Kicker = "PROLOGUE · PARTNERS",
                    Speaker = "Ned Nickerson",
                    Text = "Ned has the tow line coiled and the camera in the back seat. \"I've got the signal kit. Tell me where you want me.\"\n\nThere it is — the question under the question. Nancy knows what she wants to do. She can almost see the lake through the trees.",
                    Choices = new[]
                    {
                        new StoryChoice { Text = "\"Stay close. We plan this one together.\"", Next = "pro_depart", SetFlag = "seed_team", Warmth = 1 },
                        new StoryChoice { Text = "\"Keep the engine running. I'll handle the first look.\"", Next = "pro_depart", SetFlag = "seed_solo", Warmth = -1 }
                    }
                },
                new StoryNode
                {
                    Id = "pro_depart",
                    Location = "U.S. 12 · Toward Pine Grove Camp",
                    Kicker = "PROLOGUE · DEPARTURE",
                    Speaker = "",
                    Text = "Ned holds her gaze a beat too long. \"Together,\" he says — or maybe it's a question.\n\nThe station wagon noses onto the lake road, windows down, radio low. Pine Grove Camp is ten miles ahead. The payphone shrinks in the rearview mirror.\n\nIt does not ring again.",
                    EndAction = "enter_hub"
                },

                // ---------------- NIGHT WATCH SEQUENCE ----------------
                new StoryNode
                {
                    Id = "nw_start",
                    Location = "Pine Grove Camp · Night Watch",
                    Kicker = "NIGHT WATCH · 11:00 PM",
                    Speaker = "",
                    Text = "The camp goes quiet in layers. First the children's cabins. Then the office lamp. Then the dining-porch windows, one by one.\n\nIn the boathouse, a light flickers where no light should be.",
                    AutoNext = "nw_bess"
                },
                new StoryNode
                {
                    Id = "nw_bess",
                    Location = "Kitchen Window · 9:00 PM Watch",
                    Kicker = "NIGHT WATCH · BESS & DAVE",
                    Speaker = "Bess Marvin",
                    Text = "\"Nancy — Nancy, I see it! A light in the boathouse, and the canoe is — it's moving! Nobody's in it!\"\n\nBeside her, Dave leans over the sill. \"Okay. That's a very good trick.\"\n\nBess's voice drops to a whisper. \"Please tell me it's a trick.\"",
                    AutoNext = "nw_george"
                },
                new StoryNode
                {
                    Id = "nw_george",
                    Location = "Lake Path · 10:00 PM Watch",
                    Kicker = "NIGHT WATCH · GEORGE & BURT",
                    Speaker = "George Fayne",
                    Text = "On the walkie-talkie, George's voice is flat and certain. \"White shape in the trees. Gauzy. Now it's sinking behind the reeds.\"\n\nA rustle. Then Burt: \"George, the reeds are moving. There's a — is that an octopus?\"\n\nGeorge again: \"No. Tentacles don't have seams. It's rubber. Nancy, somebody's running a puppet show out here.\"",
                    AutoNext = "nw_ned"
                },
                new StoryNode
                {
                    Id = "nw_ned",
                    Location = "Boathouse · 11:00 PM Watch",
                    Kicker = "NIGHT WATCH · NANCY & NED",
                    Speaker = "Ned Nickerson",
                    Text = "\"No one's aboard,\" Ned murmurs from the boathouse door. \"But there's a line running under the water. I can see it catch the moonlight. And I can hear a little motor.\"\n\nHe glances at Nancy. \"The drum's down there. We can recover it — or we can send their ghost boat back with a camera on it.\"\n\nThe canvas canoe slides out of the boathouse bay and into the dark.",
                    Choices = new[]
                    {
                        new StoryChoice { Text = "Photograph the canoe first, then wade in for the line.", Next = "nw_recover", SetFlag = "photo_first" },
                        new StoryChoice { Text = "Wade in now and recover the line before it can be pulled away.", Next = "nw_recover", SetFlag = "wade_first" }
                    }
                },
                new StoryNode
                {
                    Id = "nw_recover",
                    Location = "The Shallows · Night Watch",
                    Kicker = "NIGHT WATCH · THE MECHANISM",
                    Speaker = "",
                    Text = "The lake is cold enough to steal Nancy's breath. Her boots find the drop-off. Her fingers find a taut line.\n\nUnder the dock: a weighted drum, a battery motor in a crated frame, a new hemp tow line. A rubber octopus on a wire harness collapses in the reeds. The 'ghost' is a puppet; the canoe is a pulled weight.\n\nNed grins at her across the flashlight beam. \"A camera, a return line, and ten minutes. Let's give their ghost back.\"",
                    AutoNext = "nw_counter",
                    OnEnterFlags = new[] { "nightwatch_done" },
                    OnEnterEvidence = new[] { "tow_rig", "octopus_prop", "canoe_photo" }
                },
                new StoryNode
                {
                    Id = "nw_counter",
                    Location = "The Shallows · Night Watch",
                    Kicker = "NIGHT WATCH · COUNTER-HAUNT",
                    Speaker = "Ned Nickerson",
                    Text = "Dave strings fishing line and a camera through the reeds while Ned reels the drum by hand. Bess holds the flashlight with both hands and narrates. George keeps watch on the lake road.\n\nThe empty canoe glides back toward the far dock, camera flashing in the dark. Out on the water, somebody's watcher gets a very clear picture of the trick turned around.\n\nHelen's walkie-talkie crackles. \"Whoever was watching us just walked back through the trees toward the office. Let's go carefully.\"",
                    EndAction = "return_hub",
                    OnEnterFlags = new[] { "counter_haunt_ready" }
                },

                // ---------------- RESOLUTION AND CLIFFHANGER ----------------
                new StoryNode
                {
                    Id = "res_start",
                    Location = "Pine Grove Camp · The Office Porch",
                    Kicker = "RESOLUTION · LATE NIGHT",
                    Speaker = "",
                    Text = "The sheriff's headlights sweep across the pines. On the office table lie the spear-pointed recollections: a low-ball offer, a map behind a stained-glass window, a tow rig in a crate, and a seller's card that matches the buyer.\n\nLena Hart sets the offer letter down and does not sign it.",
                    AutoNext = "res_lena"
                },
                new StoryNode
                {
                    Id = "res_lena",
                    Location = "Pine Grove Camp · The Office Porch",
                    Kicker = "RESOLUTION · LENA HART",
                    Speaker = "Lena Hart",
                    Text = "\"My grandmother always said the Four Seasons Window kept the camp's oldest secret. I thought it was a pretty story.\"\n\nShe looks at the map fragment in Nancy's hand. \"A passage under the dining porch. All these years I thought the door behind the pantry was just a narrow closet.\"\n\nShe signs a statement instead of the offer and slides it across the table.",
                    AutoNext = "res_carson"
                },
                new StoryNode
                {
                    Id = "res_carson",
                    Location = "Pine Grove Camp · Telephone",
                    Kicker = "RESOLUTION · PHONE FRIENDS",
                    Speaker = "Carson Drew (by telephone)",
                    Text = "\"An option to buy the land and its service ways, with no recorded consent from the owners' association,\" Carson says. \"It won't survive a lawyer's letter, let alone a judge. Hold the papers and let the sheriff do his job.\"\n\nA pause. \"And Nancy — protection is not the same as control. You and Ned make a fine team. Don't let anyone tell you different.\"",
                    AutoNext = "res_hannah"
                },
                new StoryNode
                {
                    Id = "res_hannah",
                    Location = "Pine Grove Camp · Speakerphone",
                    Kicker = "RESOLUTION · PHONE FRIENDS",
                    Speaker = "Hannah Gruen (on speakerphone)",
                    Text = "\"I've got mushroom barley keeping warm for every one of you when you get home,\" Hannah says. \"Even the sheriff. Especially the sheriff.\"\n\nLaughter travels around the porch. It doesn't quite drown out the wind in the pines, or the feeling that someone, somewhere, is listening.",
                    AutoNext = "res_hook"
                },
                new StoryNode
                {
                    Id = "res_hook",
                    Location = "Pine Grove Camp · The Office",
                    Kicker = "EPILOGUE · THE CALL",
                    Speaker = "",
                    Text = "Later, when the porch is quiet and the sheriff's car has gone, the camp phone rings.\n\nNancy picks up. \"You found my little boat,\" says the polite voice. \"How clever. I did so want to see how you think.\"\n\nOn the drying rack in the kitchen, there is one extra bowl. The door to the narrow closet behind the pantry is open.",
                    Choices = new[]
                    {
                        new StoryChoice { Text = "Turn around.", Next = "res_end", SetFlag = "heard_intruder_call" }
                    }
                },
                new StoryNode
                {
                    Id = "res_end",
                    Location = "Pine Grove Camp · The Office",
                    Kicker = "EPILOGUE · THE INVISIBLE INTRUDER",
                    Speaker = "",
                    Text = "The line goes dead.\n\nThe Four Seasons Window glows faintly above the dining porch. According to the map, the passage behind the Winter panel runs under the boathouse to a service court on the lake road.\n\nSomewhere below the camp, a door closes softly.\n\nThe Intruder was never outside the fence. He was already inside.",
                    EndAction = "ending",
                    OnEnterFlags = new[] { "ending_seen" }
                }
            };

            Dictionary<string, StoryNode> map = new Dictionary<string, StoryNode>(StringComparer.Ordinal);
            foreach (StoryNode node in list)
            {
                map[node.Id] = node;
            }

            return map;
        }
    }
}
