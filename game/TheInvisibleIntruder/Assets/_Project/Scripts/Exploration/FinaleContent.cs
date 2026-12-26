using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>One shell on the workbench, and what a careful look at it turns up.</summary>
    public sealed class Specimen
    {
        public string Name;
        public string Lines;
        public string Edge;
        public string Hand;
        public bool Grown;
        public string Nudge;
    }

    /// <summary>Everything the player can touch, ask and solve at the shell collection. Positions match tools/blender/room_finale.py.</summary>
    public static class FinaleContent
    {
        public static readonly Dictionary<string, Vector3> Viewpoints = new Dictionary<string, Vector3>
        {
            { "drive", Room(0f, -7f, 1.58f) },
            { "museum", Room(0f, 2.6f, 1.55f) },
            { "workshop", Room(0f, 2.2f, 1.55f) },
            { "parlor", Room(0f, .75f, 1.55f) },
            { "chair", Room(.42f, 4.05f, 1.42f) },
            { "walls", Room(0f, 0f, 1.55f) },
            { "skulls", Room(0f, 0f, 1.55f) },
            { "dock", Room(0f, 0f, 1.58f) }
        };

        /// <summary>Where everybody stands in each place. Nobody listed for a place is not there.</summary>
        public static readonly Dictionary<string, Dictionary<string, Vector3>> Marks = new Dictionary<string, Dictionary<string, Vector3>>
        {
            { "drive", new Dictionary<string, Vector3> { { "ned", Room(-1.45f, -4.9f, 0f) }, { "bess", Room(.78f, -4.45f, 0f) }, { "jim", Room(3.5f, -5.7f, 0f) } } },
            { "museum", new Dictionary<string, Vector3> { { "elias", Room(-1.45f, 4.75f, 0f) }, { "bess", Room(1.75f, .75f, 0f) }, { "helen", Room(-1.9f, .75f, 0f) } } },
            { "workshop", new Dictionary<string, Vector3> { { "dave", Room(1.35f, 4.05f, 0f) }, { "george", Room(2.15f, 1.0f, 0f) }, { "burt", Room(-1.85f, .75f, 0f) }, { "ned", Room(-1.75f, 3.75f, 0f) } } },
            { "chair", new Dictionary<string, Vector3> { { "elias", Room(1.0f, .85f, 0f) } } },
            { "skulls", new Dictionary<string, Vector3> { { "ned", Room(-1.15f, 1.35f, 0f) }, { "elias", Room(.55f, 1.95f, 0f) }, { "burt", Room(1.75f, 1.35f, 0f) }, { "george", Room(1.95f, -.35f, 0f) }, { "dave", Room(1.1f, -1.6f, 0f) }, { "bess", Room(-1.9f, -.2f, 0f) } } },
            { "dock", new Dictionary<string, Vector3> { { "ned", Room(-.95f, 1.35f, 0f) }, { "bess", Room(.75f, -2.7f, 0f) }, { "george", Room(-2.05f, -1.75f, 0f) }, { "dave", Room(-.6f, -2.8f, 0f) }, { "burt", Room(1.65f, -3.0f, 0f) }, { "helen", Room(-2.2f, -3.0f, 0f) }, { "jim", Room(-1.4f, -3.2f, 0f) } } }
        };

        public static readonly Hotspot[] Hotspots =
        {
            new Hotspot { Id = "fwindow", From = "drive", Area = Area(-.85f, -.1f, 3.55f, .85f, .3f, 5.2f), Pointer = PointerKind.Look, Line = "look_fwindow" },
            new Hotspot { Id = "enter", From = "drive", Area = Area(-.6f, -.2f, .3f, .6f, .1f, 2.55f), Pointer = PointerKind.Walk, WalkTo = "museum" },
            new Hotspot { Id = "fsign", From = "drive", Area = Area(1.6f, -3.35f, 1.0f, 3.15f, -3.2f, 1.7f), Pointer = PointerKind.Look, Line = "look_fsign" },
            new Hotspot { Id = "flake", From = "drive", Area = Area(-22f, -45f, -1f, 22f, -44f, 7f), Pointer = PointerKind.Look, Line = "look_flake" },

            new Hotspot { Id = "phone", From = "museum", Area = Area(.50f, 4.90f, .79f, .82f, 5.20f, .99f), Pointer = PointerKind.Use, CloseUp = "phone_museum" },
            new Hotspot { Id = "fbell", From = "museum", Area = Area(.03f, 4.85f, .79f, .42f, 5.03f, .90f), Pointer = PointerKind.Look, Line = "look_fbell", Sound = "sfx_deskbell" },
            new Hotspot { Id = "twin_a", From = "museum", Area = Area(-4.0f, 2.7f, .42f, -3.55f, 4.2f, 2.1f), Pointer = PointerKind.Look, Line = "look_twin_a" },
            new Hotspot { Id = "cowries", From = "museum", Area = Area(-4.0f, .9f, .42f, -3.55f, 2.2f, 1.2f), Pointer = PointerKind.Look, Line = "look_cowries" },
            new Hotspot { Id = "twin_b", From = "museum", Area = Area(3.1f, 2.98f, .80f, 3.95f, 4.22f, 1.12f), Pointer = PointerKind.Look, Line = "look_twin_b" },
            new Hotspot { Id = "clam", From = "museum", Area = Area(3.0f, 1.45f, 0f, 3.95f, 2.35f, 1.3f), Pointer = PointerKind.Look, Line = "look_clam" },
            new Hotspot { Id = "staff", From = "museum", Area = Area(2.25f, 6.35f, 0f, 3.15f, 6.6f, 2.15f), Pointer = PointerKind.Walk, WalkTo = "workshop" },
            new Hotspot { Id = "stairs", From = "museum", Area = Area(-3.45f, 6.4f, 0f, -2.45f, 6.9f, 2.25f), Pointer = PointerKind.Walk, WalkTo = "parlor" },
            new Hotspot { Id = "leave", From = "museum", Area = Area(-.6f, -.1f, 0f, .6f, .12f, 2.2f), Pointer = PointerKind.Walk, WalkTo = "drive" },

            new Hotspot { Id = "bench", From = "workshop", Area = Area(-1.15f, 4.65f, .88f, .50f, 5.1f, 1.2f), Pointer = PointerKind.Use },
            new Hotspot { Id = "molds", From = "workshop", Area = Area(-3.2f, 2.35f, .30f, -2.75f, 3.45f, 1.1f), Pointer = PointerKind.Look, Line = "look_molds" },
            new Hotspot { Id = "reels", From = "workshop", Area = Area(-3.2f, 2.35f, 1.30f, -2.75f, 3.45f, 2.05f), Pointer = PointerKind.Look, Line = "look_reels" },
            new Hotspot { Id = "mints", From = "workshop", Area = Area(2.40f, 2.68f, .77f, 2.60f, 2.88f, .87f), Pointer = PointerKind.Look, Line = "look_mints" },
            new Hotspot { Id = "wages", From = "workshop", Area = Area(2.2f, 2.95f, .77f, 2.65f, 3.5f, .85f), Pointer = PointerKind.Use },
            new Hotspot { Id = "fpanel", From = "workshop", Area = Area(3.1f, .9f, 0f, 3.25f, 1.76f, 2.05f), Pointer = PointerKind.Look, Line = "look_fpanel" },
            new Hotspot { Id = "tomuseum", From = "workshop", Area = Area(-.5f, -.1f, 0f, .5f, .1f, 2.15f), Pointer = PointerKind.Walk, WalkTo = "museum" },

            new Hotspot { Id = "fbasket", From = "parlor", Area = Area(.56f, 2.38f, .50f, 1.40f, 3.02f, .92f), Pointer = PointerKind.Look, Line = "look_fbasket" },
            new Hotspot { Id = "fcup", From = "parlor", Area = Area(-1.25f, 2.42f, .60f, -.62f, 3.08f, .84f), Pointer = PointerKind.Look, Line = "look_fcup" },
            new Hotspot { Id = "wedding", From = "parlor", Area = Area(-2.6f, 1.38f, 1.25f, -2.5f, 2.12f, 1.88f), Pointer = PointerKind.Look, Line = "look_wedding" },
            new Hotspot { Id = "fshawl", From = "parlor", Area = Area(-.42f, 2.5f, .75f, .42f, 3.0f, 1.10f), Pointer = PointerKind.Look, Line = "look_fshawl" },
            new Hotspot { Id = "lady", From = "parlor", Area = Area(-.45f, 2.5f, 1.10f, .45f, 3.0f, 1.65f), Pointer = PointerKind.Walk },
            new Hotspot { Id = "downstairs", From = "parlor", Area = Area(-.5f, -.1f, 0f, .5f, .1f, 2.1f), Pointer = PointerKind.Walk, WalkTo = "museum" },

            new Hotspot { Id = "recorder", From = "chair", Area = Area(.56f, 2.38f, .50f, 1.40f, 3.02f, .92f), Pointer = PointerKind.Use },
            new Hotspot { Id = "fletter", From = "chair", Area = Area(2.0f, 1.5f, .74f, 2.4f, 1.9f, .85f), Pointer = PointerKind.Look, CloseUp = "letter", Line = "look_fletter", Sound = "sfx_paper" },

            new Hotspot { Id = "slotlamp", From = "skulls", Area = Area(-.75f, 1.12f, .95f, -.48f, 1.42f, 1.35f), Pointer = PointerKind.Use },
            new Hotspot { Id = "smirror", From = "skulls", Area = Area(.75f, 2.0f, .95f, 1.3f, 2.6f, 1.9f), Pointer = PointerKind.Look, Line = "look_smirror" },
            new Hotspot { Id = "sdoor", From = "skulls", Area = Area(-.44f, 2.6f, 0f, .44f, 2.8f, 2.08f), Pointer = PointerKind.Look, Line = "look_sdoor" },
            new Hotspot { Id = "skull", From = "skulls", Area = Area(-1.1f, 2.4f, 2.42f, 1.1f, 2.75f, 3.0f), Pointer = PointerKind.Look, Line = "look_skull" },
            new Hotspot { Id = "shellwall", From = "skulls", Area = Area(2.6f, .5f, .2f, 2.8f, 1.1f, 2.2f), Pointer = PointerKind.Look, Line = "look_shellwall" },

            new Hotspot { Id = "levers", From = "walls", Area = Area(-.48f, 1.0f, .92f, -.28f, 1.65f, 1.36f), Pointer = PointerKind.Use },
            new Hotspot { Id = "levercard", From = "walls", Area = Area(-.48f, 1.12f, 1.38f, -.42f, 1.50f, 1.66f), Pointer = PointerKind.Look, Line = "ned_look_card" },
            new Hotspot { Id = "hanky", From = "walls", Area = Area(-.48f, -.32f, .84f, -.26f, .72f, 1.72f), Pointer = PointerKind.Look, Line = "ned_look_hanky" },
            new Hotspot { Id = "hole", From = "walls", Area = Area(.38f, -.14f, 1.42f, .50f, .14f, 1.64f), Pointer = PointerKind.Look, Line = "ned_look_hole" }
        };

        public static readonly string[] NedArrival = { "ned_fhi_1", "nancy_fhi_1", "ned_fhi_2" };
        public static readonly string[] BessArrival = { "bess_fhi_1", "nancy_bfhi_1", "bess_fhi_2" };
        public static readonly string[] JimArrival = { "jim_fhi_1", "nancy_jfhi_1", "jim_fhi_2" };
        public static readonly string[] EliasArrival = { "elias_hi_1", "nancy_ehi_1", "elias_hi_2" };
        public static readonly string[] HelenArrival = { "helen_fhi_1", "nancy_hfhi_1", "helen_fhi_2" };
        public static readonly string[] DaveArrival = { "dave_fhi_1", "nancy_dfhi_1", "dave_fhi_2" };
        public static readonly string[] GeorgeArrival = { "george_fhi_1" };
        public static readonly string[] BurtArrival = { "burt_fhi_1" };
        public static readonly string[] Recognised = { "nancy_fvoice_1", "bess_fvoice_1", "nancy_fvoice_2" };
        public static readonly string[] Distraction = { "bess_talk_1", "elias_talk_1", "bess_talk_2" };
        public static readonly string[] CastSolved = { "nancy_cast_1", "dave_cast_1" };
        public static readonly string[] GridSolved = { "nancy_grid_1", "nancy_grid_2" };
        public static readonly string[] Missing = { "nancy_ask_fwall", "george_fwall_1", "george_fwall_2" };
        public static readonly string[] Plan = { "ned_fp_1", "nancy_fp_1", "ned_fp_2", "nancy_fp_2", "ned_fp_3", "nancy_fp_3", "ned_fp_4" };
        public static readonly string[] Empty = { "nancy_fempty", "adelaide_2", "elias_tape_1", "adelaide_3" };
        public static readonly string[] Upstairs = { "nancy_par_1", "adelaide_4", "nancy_par_2", "adelaide_5", "nancy_par_3" };
        public static readonly string[] Trapped = { "nancy_sk_1", "elias_sk_1", "nancy_sk_2", "elias_sk_2", "elias_sk_3", "nancy_sk_3", "elias_sk_4" };
        public static readonly string[] Caught =
        {
            "ned_sk_1", "nancy_sk_6", "ned_sk_2", "elias_end_1", "nancy_end_1", "burt_end_1", "george_end_1", "dave_end_1", "bess_end_1", "elias_end_2", "elias_end_3", "bess_end_2", "elias_end_4"
        };
        public static readonly string[] Speakerphone =
        {
            "nancy_ep_1", "carson_ep_1", "hannah_ep_1", "ned_ep_1", "hannah_ep_2", "carson_ep_2", "nancy_ep_2", "carson_ep_3", "ned_ep_2", "hannah_ep_3"
        };
        public static readonly string[] Friends = { "jim_ep_1", "helen_ep_1", "george_ep_1", "dave_ep_1", "bess_ep_1", "burt_ep_1" };
        public static readonly string[] Together = { "ned_ep_3", "nancy_ep_3", "ned_ep_4", "nancy_ep_4", "ned_ep_5" };
        public static readonly string[] LastCall = { "ned_ep_6", "nancy_ep_5" };

        /// <summary>Lines spoken by story beats rather than by a hotspot, question or list above.</summary>
        public static readonly string[] LooseLines =
        {
            "ned_fagain", "ned_fbye", "bess_fagain", "bess_fbye", "jim_fagain", "jim_fbye", "elias_again", "elias_bye", "bess_magain", "bess_mbye", "helen_fagain", "helen_fbye", "dave_fagain", "dave_fbye",
            "george_fagain", "george_fbye", "burt_fagain", "burt_fbye", "look_drawer_b", "look_fstairs", "look_fstaff", "look_wages_early", "look_fwages", "ned_fp_kiss", "ned_fp_collar", "nancy_chair_1", "nancy_chair_2",
            "nancy_chair_3", "adelaide_1", "nancy_foff", "elias_door_1", "elias_door_2", "nancy_fdark", "nancy_fdark_2", "nancy_sk_4", "nancy_sk_5", "nancy_beam_1", "ned_w_1", "ned_w_2", "ned_lever_1", "ned_ep_dance", "ned_ep_blanket"
        };

        public static readonly Question[] NedQuestions =
        {
            new Question { Id = "fn_rule", Text = "What's the rule?", Lines = new[] { "nancy_ask_frule", "ned_frule_1", "nancy_frule", "ned_frule_2" } },
            new Question { Id = "fn_others", Text = "Where are the others?", Lines = new[] { "nancy_ask_fothers", "ned_fothers_1" } }
        };

        public static readonly Question[] BessQuestions =
        {
            new Question { Id = "fb_lady", Text = "Did you see the lady in the window?", Lines = new[] { "nancy_ask_flady", "bess_flady_1" } },
            new Question { Id = "fb_job", Text = "Are you ready to keep him busy?", Lines = new[] { "nancy_ask_fjob", "bess_fjob_1" } }
        };

        public static readonly Question[] BessInsideQuestions =
        {
            new Question { Id = "fb_smile", Text = "How are you holding up?", Lines = new[] { "nancy_ask_mbess", "bess_mhi_1", "bess_mbess_1" } }
        };

        public static readonly Question[] JimQuestions =
        {
            new Question { Id = "fj_wide", Text = "What does the size of the house tell us?", Lines = new[] { "nancy_ask_fwide", "jim_fwide_1", "jim_fwide_2" } }
        };

        public static readonly Question[] EliasQuestions =
        {
            new Question { Id = "fe_left", Text = "Which one is your best shell?", Lines = new[] { "nancy_ask_left", "elias_left_1", "elias_left_2" } },
            new Question { Id = "fe_grow", Text = "How does a shell grow?", Lines = new[] { "nancy_ask_grow", "elias_grow_1", "elias_grow_2" } },
            new Question { Id = "fe_sea", Text = "Can you really hear the sea in one?", Lines = new[] { "nancy_ask_sea", "elias_sea_1", "elias_sea_2" } },
            new Question { Id = "fe_wife", Text = "Is that your wife, upstairs?", Lines = new[] { "nancy_ask_wife", "elias_wife_1", "adelaide_1", "elias_wife_2" } },
            new Question { Id = "fe_staff", Text = "Who else works here?", Lines = new[] { "nancy_ask_staff", "elias_staff_1" } }
        };

        public static readonly Question[] HelenQuestions =
        {
            new Question { Id = "fh_missing", Text = "Jim gets forty-one feet.", Lines = new[] { "nancy_ask_missing", "helen_missing_1", "helen_missing_2" } },
            new Question { Id = "fh_book", Text = "Is there anything in the visitors' book?", Lines = new[] { "nancy_ask_fbook", "helen_fbook_1" } }
        };

        public static readonly Question[] DaveQuestions =
        {
            new Question { Id = "fd_mold", Text = "How does he make them?", Lines = new[] { "nancy_ask_mold", "dave_mold_1", "dave_mold_2" } },
            new Question { Id = "fd_spot", Text = "How would I tell a real one?", Lines = new[] { "nancy_ask_spot", "dave_spot_1" } }
        };

        public static readonly Question[] GeorgeQuestions =
        {
            new Question { Id = "fg_wall", Text = "There's eight feet of house missing.", Lines = Missing },
            new Question { Id = "fg_ned", Text = "You're smiling. What is it?", Lines = new[] { "nancy_ask_fned", "george_fned_1" } }
        };

        public static readonly Question[] BurtQuestions =
        {
            new Question { Id = "fu_crew", Text = "Who's out there?", Lines = new[] { "nancy_ask_fcrew", "burt_fcrew_1", "burt_fcrew_2" } }
        };

        // ------------------------------------------------------------------ REAL OR CAST

        public static readonly Specimen[] Specimens =
        {
            new Specimen { Name = "Left-handed chank", Lines = "Wide, narrow, narrow, wide. There's a chip on the lip, and a freckle like a comma.", Edge = "Smooth all the way round.", Hand = "Cold. A minute later, it's still cold.", Grown = true, Nudge = "The two chanks have the same chip, and the very same lines. Only one of them can have grown that way. Which one stays cold?" },
            new Specimen { Name = "The other chank", Lines = "Wide, narrow, narrow, wide. The same chip, and the same comma.", Edge = "Smooth. If there was ever a bump here, somebody has sanded it off.", Hand = "Cool at first. A minute later, it's as warm as my hand.", Grown = false, Nudge = "The two chanks have the same chip, and the very same lines. Only one of them can have grown that way. Which one stays cold?" },
            new Specimen { Name = "Queen conch", Lines = "All different, and closer together near the lip.", Edge = "There's a crack. It wanders about like a river on a map.", Hand = "Cold, and heavy.", Grown = true, Nudge = "Look at that line on the conch again. Does it run straight, or does it wander?" },
            new Specimen { Name = "Scallop", Lines = "All different.", Edge = "A low ridge runs up the middle and over the top. You could draw it with a ruler.", Hand = "It's warm already.", Grown = false, Nudge = "The scallop has a ridge as straight as a ruler. Nothing in the sea grows like that." },
            new Specimen { Name = "Whelk", Lines = "All different.", Edge = "There's a ridge down one side. It's dead straight, and it carries on down the other.", Hand = "Cold. But it was standing on the windowsill.", Grown = false, Nudge = "Anything's cold if it's been sitting by a window. What about that ridge down the whelk?" },
            new Specimen { Name = "Cowrie", Lines = "None at all! But a living cowrie wraps itself around its own shell, and polishes them away.", Edge = "Smooth as a teacup.", Hand = "Cold, and it stays cold.", Grown = true, Nudge = "A cowrie doesn't have growth lines. The animal polishes the outside as it goes. What do the other two tests say?" }
        };

        // ------------------------------------------------------------------ EIGHT DOORS

        public const int RoomSize = 6;
        public const int DoorCount = 8;

        /// <summary>The door Ned is behind, counting clockwise.</summary>
        public const int NedsDoor = 6;
        public static readonly Vector2Int Lamp = new Vector2Int(3, 3);
        public static readonly Vector2Int LampAim = new Vector2Int(-1, 0);
        public static readonly Vector2Int[] Mirrors = { new Vector2Int(1, 1), new Vector2Int(2, 3), new Vector2Int(0, 3), new Vector2Int(2, 4), new Vector2Int(4, 4), new Vector2Int(5, 0), new Vector2Int(4, 1) };
        public static readonly Vector2Int[] Pillars = { new Vector2Int(5, 4), new Vector2Int(3, 2) };
        public static readonly bool[] MirrorStart = { true, true, false, true, false, false, true };
        public static readonly bool[] MirrorAnswer = { false, false, false, true, false, false, true };

        /// <summary>Doors in clockwise order from the top left, as squares just outside the room.</summary>
        public static readonly Vector2Int[] Doors =
        {
            new Vector2Int(1, -1), new Vector2Int(4, -1), new Vector2Int(6, 1), new Vector2Int(6, 4), new Vector2Int(4, 6), new Vector2Int(1, 6), new Vector2Int(-1, 4), new Vector2Int(-1, 1)
        };

        /// <summary>Follows the lamplight from mirror to mirror. Returns the number of the door it falls on, or 0 for a wall. A true mirror leans like a backslash.</summary>
        public static int Trace(bool[] leans, List<Vector2Int> path)
        {
            Vector2Int at = Lamp;
            Vector2Int going = LampAim;
            path.Clear();
            path.Add(at);
            for (int step = 0; step < 60; step++)
            {
                at += going;
                path.Add(at);
                int door = Array.IndexOf(Doors, at);
                if (door >= 0)
                {
                    return door + 1;
                }

                if (at.x < 0 || at.y < 0 || at.x >= RoomSize || at.y >= RoomSize || at == Lamp || Array.IndexOf(Pillars, at) >= 0)
                {
                    return 0;
                }

                int mirror = Array.IndexOf(Mirrors, at);
                if (mirror >= 0)
                {
                    going = leans[mirror] ? new Vector2Int(going.y, going.x) : new Vector2Int(-going.y, -going.x);
                }
            }

            return 0;
        }

        /// <summary>A door's number, from its place in the row as Ned sees it. He is behind them, so left and right change over.</summary>
        public static int NumberFromBehind(int fromLeft)
        {
            return DoorCount + 1 - fromLeft;
        }

        public static readonly Dictionary<string, string> JournalNotes = new Dictionary<string, string>
        {
            { "fj_wide", "Jim measures the house at 41 feet, from the outside." },
            { "fe_grow", "A shell grows a line at a time, at the lip. No two are ever the same." },
            { "fe_left", "Nearly every sea shell coils to the right. Mr. Prizer has a left-handed one, and says it's the only one on the continent." },
            { "fe_sea", "You don't hear the sea in a shell. You hear the room, hummed back to you." },
            { "fe_wife", "Mrs. Prizer is resting upstairs, by the window. He'd rather nobody went up." },
            { "recognised", "Mr. Prizer has the voice from the telephone. Now we have to prove it." },
            { "fh_missing", "Helen paces it out at 33 feet on the inside. Eight feet of the house is missing." },
            { "twins", "Two left-handed chanks, with the same chip and the same freckle. One of them was made." },
            { "fd_spot", "A real shell stays cold in your hand. A crack wanders, but a seam runs straight." },
            { "reels", "Boxes of recording tape: Morning. Afternoon. When we have company." },
            { "fg_wall", "The missing eight feet is a passage. Somebody has been living inside the walls." },
            { "cast", "He keeps the real shells, and sells plaster copies for two thousand dollars each." },
            { "grid", "Elias Prizer is Mr. Shore. He planned all five hauntings." },
            { "planned", "The plan: I take the stairs, and Ned takes the passage. One knock from him, and one light from me." },
            { "form", "There is no Mrs. Prizer. There's a dress form, and a tape recorder." },
            { "fletter", "Adelaide Prizer left him in 1948. \"A person can't live in a house that is always listening.\"" }
        };

        /// <summary>Converts Blender coordinates (z up) to Unity (y up).</summary>
        public static Vector3 Room(float x, float y, float z)
        {
            return new Vector3(x, z, y);
        }

        private static Bounds Area(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            Bounds bounds = new Bounds();
            bounds.SetMinMax(Room(x0, y0, z0), Room(x1, y1, z1));
            return bounds;
        }
    }
}
