using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>Everything the player can touch, ask and solve at the Red Barn. Positions match tools/blender/room_barn.py.</summary>
    public static class BarnContent
    {
        public static readonly Dictionary<string, Vector3> Viewpoints = new Dictionary<string, Vector3>
        {
            { "yard", Room(.6f, -8.5f, 1.58f) },
            { "floor", Room(.2f, 7.2f, 1.55f) },
            { "loft", Room(.35f, 3f, 4.95f) },
            { "cellar", Room(0f, -.35f, 1.45f) }
        };

        public static readonly Vector3 NedFeet = Room(-.85f, -5.9f, 0f);
        public static readonly Vector3 DaveFeet = Room(3.35f, -7.2f, 0f);
        public static readonly Vector3 BurtFeet = Room(-1.35f, 9.7f, 0f);
        public static readonly Vector3 BurtYardFeet = Room(.95f, -5.7f, 0f);

        /// <summary>The front wall around the loft window, and the lantern, which must hide the ghost out in the yard.</summary>
        public static readonly Occluder[] Occluders =
        {
            new Occluder { Set = "loft", Area = Area(-5f, -.1f, 3.3f, -1.15f, .1f, 8.2f) },
            new Occluder { Set = "loft", Area = Area(1.15f, -.1f, 3.3f, 5f, .1f, 8.2f) },
            new Occluder { Set = "loft", Area = Area(-5f, -.1f, 3.3f, 5f, .1f, 4.15f) },
            new Occluder { Set = "loft", Area = Area(-5f, -.1f, 6.1f, 5f, .1f, 8.2f) },
            new Occluder { Set = "loft", Area = Area(-.74f, .84f, 4.02f, -.5f, 1.55f, 4.38f) },
            new Occluder { Set = "loft", Area = Area(-.68f, 1.33f, 4.38f, -.56f, 1.45f, 4.55f) }
        };

        public static readonly Hotspot[] Hotspots =
        {
            new Hotspot { Id = "flashlight", From = "yard", Area = Area(-1.8f, -5.55f, 0f, -1.1f, -4.95f, .22f), Pointer = PointerKind.Look, Line = "look_flashlight" },
            new Hotspot { Id = "drag", From = "yard", Area = Area(-3.9f, -4.6f, 0f, -1.7f, -.2f, .1f), Pointer = PointerKind.Look, Line = "look_drag" },
            new Hotspot { Id = "barn_sign", From = "yard", Area = Area(-1.35f, -.2f, 3.15f, 1.35f, -.1f, 3.95f), Pointer = PointerKind.Look, Line = "look_barn_sign" },
            new Hotspot { Id = "window_up", From = "yard", Area = Area(-1.3f, -.2f, 4f, 1.3f, 0f, 6.2f), Pointer = PointerKind.Look, Line = "look_window_up" },
            new Hotspot { Id = "prints", From = "yard", Area = Area(1.2f, -6.75f, 0f, 6.6f, -4.5f, .08f), Pointer = PointerKind.Look, Line = "look_prints" },
            new Hotspot { Id = "phone", From = "yard", Area = Area(3.5f, -.5f, .95f, 4.4f, -.04f, 2.25f), Pointer = PointerKind.Use, CloseUp = "phone_barn" },
            new Hotspot { Id = "enter", From = "yard", Area = Area(-1.45f, -.3f, 0f, 1.45f, 0f, 2.95f), Pointer = PointerKind.Walk, WalkTo = "floor" },
            new Hotspot { Id = "whitewash", From = "yard", Area = Area(-7.2f, -17.1f, 0f, 5.4f, -16.9f, 3.4f), Pointer = PointerKind.Look, Line = "look_whitewash" },

            new Hotspot { Id = "guestbook", From = "floor", Area = Area(2.55f, 7.7f, .76f, 3.05f, 8.4f, .86f), Pointer = PointerKind.Use },
            new Hotspot { Id = "deedbox", From = "floor", Area = Area(2.66f, 8.6f, .76f, 3.05f, 9.05f, 1.12f), Pointer = PointerKind.Look, Line = "look_deedbox" },
            new Hotspot { Id = "tack", From = "floor", Area = Area(-4.9f, 6.15f, 1.35f, -4.7f, 8.35f, 2.2f), Pointer = PointerKind.Look, Line = "look_tack" },
            new Hotspot { Id = "piano", From = "floor", Area = Area(.4f, 11.1f, .2f, 1.92f, 11.8f, 1.5f), Pointer = PointerKind.Use, Line = "look_piano", Sound = "sfx_piano" },
            new Hotspot { Id = "ladder", From = "floor", Area = Area(-3.15f, 5.7f, 0f, -2.4f, 6.65f, 3.6f), Pointer = PointerKind.Walk, WalkTo = "loft" },
            new Hotspot { Id = "leave", From = "floor", Area = Area(-1.4f, -.1f, 0f, 1.4f, .2f, 2.95f), Pointer = PointerKind.Walk, WalkTo = "yard" },

            new Hotspot { Id = "lantern", From = "loft", Area = Area(-.86f, .82f, 4.0f, -.38f, 1.72f, 4.56f), Pointer = PointerKind.Use },
            new Hotspot { Id = "coconut", From = "loft", Area = Area(.66f, 1.29f, 3.7f, 1.38f, 1.81f, 3.95f), Pointer = PointerKind.Use, Line = "look_coconut", Sound = "sfx_coconut" },
            new Hotspot { Id = "paint", From = "loft", Area = Area(1.6f, 1.95f, 3.35f, 2.65f, 2.95f, 4.5f), Pointer = PointerKind.Look, Line = "look_paint" },
            new Hotspot { Id = "schedule", From = "loft", Area = Area(-1.68f, 1.78f, 4.8f, -1.6f, 2.08f, 5.16f), Pointer = PointerKind.Look, CloseUp = "schedule", Line = "look_schedule", Sound = "sfx_paper" },
            new Hotspot { Id = "peephole", From = "loft", Area = Area(-4.1f, 2.6f, 3.4f, -3.4f, 3.45f, 5.75f), Pointer = PointerKind.Look, Line = "look_peephole" },
            new Hotspot { Id = "down", From = "loft", Area = Area(-3.2f, 5.5f, 3.35f, -2.3f, 6.3f, 4.6f), Pointer = PointerKind.Walk, WalkTo = "floor" },

            new Hotspot { Id = "tag", From = "cellar", Area = Area(1.49f, 2.35f, 1.4f, 1.95f, 2.5f, 1.7f), Pointer = PointerKind.Look, CloseUp = "lift", Line = "ned_look_tag" },
            new Hotspot { Id = "pails", From = "cellar", Area = Area(.72f, 1.15f, 0f, 1.65f, 1.9f, .5f), Pointer = PointerKind.Use },
            new Hotspot { Id = "pails", From = "cellar", Area = Area(1.4f, .55f, 0f, 2.3f, 1.35f, 1.1f), Pointer = PointerKind.Use },
            new Hotspot { Id = "lift", From = "cellar", Area = Area(-.9f, 2.3f, 0f, 1.45f, 2.6f, 2.25f), Pointer = PointerKind.Use },
            new Hotspot { Id = "scrap", From = "cellar", Area = Area(-.64f, -2.24f, 0f, -.2f, -1.86f, .04f), Pointer = PointerKind.Look, CloseUp = "scrap", Line = "ned_look_scrap", Sound = "sfx_paper" },
            new Hotspot { Id = "tunnel", From = "cellar", Area = Area(-.75f, -2.7f, 0f, .75f, -2.45f, 1.95f), Pointer = PointerKind.Look, Line = "ned_look_tunnel" },
            new Hotspot { Id = "supper", From = "cellar", Area = Area(-1.78f, 1.32f, .5f, -1.32f, 1.78f, .7f), Pointer = PointerKind.Look, Line = "ned_look_supper" }
        };

        public static readonly string[] Meeting = { "ned_hi_1", "nancy_bhi_1" };
        public static readonly string[] DaveArrival = { "dave_hi_1", "nancy_dhi_1", "dave_hi_2" };
        public static readonly string[] BurtArrival = { "burt_hi_1", "nancy_uhi_1", "burt_hi_2" };
        public static readonly string[] SharePlan = { "nancy_plan_share", "ned_plan_share" };
        public static readonly string[] HidePlan = { "nancy_plan_hide", "ned_plan_hide" };
        public static readonly string[] Show = { "dave_show_1", "burt_show_1" };
        public static readonly string[] VoiceInWall = { "voice_b_1", "voice_b_2" };
        public static readonly string[] Gone = { "dave_gone_1", "burt_gone_1" };
        public static readonly string[] Waking = { "ned_c_1", "ned_c_2" };
        public static readonly string[] Reunion = { "nancy_r_1", "ned_r_1" };
        public static readonly string[] Quarrel = { "nancy_r_2", "ned_r_2", "nancy_r_3", "ned_r_3", "burt_r_1" };

        /// <summary>Lines spoken by story beats rather than by a hotspot, question or list above.</summary>
        public static readonly string[] LooseLines =
        {
            "ned_hi_told", "ned_hi_waits", "ned_hi_2", "ned_again", "ned_bye", "dave_again", "dave_bye", "burt_again", "burt_bye", "dave_tracks_done", "look_guestbook", "times_done",
            "look_ladder_no", "look_lantern", "lantern_done", "nancy_show_1", "nancy_show_2", "ned_look_lift", "ned_lift_done", "ned_r_told", "ned_r_hid"
        };

        public static readonly string[] HintSteps = { "b_meet", "b_tracks", "b_times", "b_loft", "b_lantern", "b_plan", "b_gone" };

        public static readonly Question[] NedQuestions =
        {
            new Question { Id = "n_plan", Text = "I know how he does it.", Lines = new[] { "nancy_plan_1", "ned_plan_1" }, Requires = new[] { "lantern", "schedule" } },
            new Question { Id = "n_horse", Text = "Did you see the horse?", Lines = new[] { "nancy_ask_horse", "ned_horse_1", "ned_horse_2" } },
            new Question { Id = "n_owner", Text = "What does the owner say?", Lines = new[] { "nancy_ask_owner", "ned_owner_1", "ned_owner_2" } },
            new Question { Id = "n_us", Text = "Are we all right?", Lines = new[] { "nancy_ask_us", "ned_us_1" } }
        };

        public static readonly Question[] DaveQuestions =
        {
            new Question { Id = "d_tracks", Text = "Walk me through the tracks.", Lines = new[] { "nancy_ask_tracks", "dave_tracks_1", "dave_tracks_2", "dave_tracks_3" }, Puzzle = true },
            new Question { Id = "d_horse", Text = "Could somebody hide a real horse?", Lines = new[] { "nancy_ask_dhorse", "dave_horse_1" } },
            new Question { Id = "d_hoof", Text = "What else can a hoof tell you?", Lines = new[] { "nancy_ask_hoof", "dave_hoof_1", "dave_hoof_2" }, Requires = new[] { "tracked" } }
        };

        public static readonly Question[] BurtQuestions =
        {
            new Question { Id = "u_steps", Text = "You heard footsteps?", Lines = new[] { "nancy_ask_steps", "burt_steps_1", "burt_steps_2" } },
            new Question { Id = "u_book", Text = "Did the guests write it down?", Lines = new[] { "nancy_ask_book", "burt_book_1" } }
        };

        public static readonly string[] TrackSheets = { "trot", "fake", "gallop", "walk" };
        public static readonly string[] TrackAnswers = { "A horse, walking", "A horse, trotting", "A horse, galloping", "Not a horse" };
        public static readonly int[] TrackKey = { 1, 3, 2, 0 };

        public static readonly string[] TrackNudges =
        {
            "Each beat is two feet at once, on opposite corners. He's bouncing from one diagonal to the other.",
            "All round, so all front feet. Same shoe, same distance, one straight row. A horse built like that would be famous.",
            "Four quick beats, then a long stretch of clean dirt. Where was the horse in between?",
            "The narrow hind prints land right on top of the round front ones. He wasn't in any hurry."
        };

        public static readonly string[] Witnesses = { "Mr. Ames", "Mrs. Beck", "Miss Dunn", "Mr. Lyle" };
        public static readonly string[] Places = { "The gate", "The orchard", "The pond", "The white wall" };

        public static readonly GridPuzzle Sightings = new GridPuzzle
        {
            Title = "What the Guests Saw", Task = "Four guests saw the horse, one after another, in four different places. Click a card to change who saw it, and where.", Heading = "From the guest book",
            Aside = "They saw it at half past seven, eight, half past eight and nine. Somebody saw it on the white wall, too.", Gap = "I haven't placed everyone yet.", Source = "The book says: ",
            Slots = new[] { "7:30", "8:00", "8:30", "9:00" }, First = Witnesses, Second = Places, FirstBlank = "Who?", SecondBlank = "Where?",
            Rules = new[]
            {
                new SeatingRule { Text = "\"It went right past me at the gate. No head!\"  Mr. Ames", Test = s => s["Mr. Ames"] == s["The gate"] },
                new SeatingRule { Text = "\"I was the last of us to see it. Never again.\"  Miss Dunn", Test = s => s["Miss Dunn"] == 3 },
                new SeatingRule { Text = "\"I never went near the pond, and I saw it all the same.\"  Mrs. Beck", Test = s => s["Mrs. Beck"] != s["The pond"] },
                new SeatingRule { Text = "\"Somebody saw it in the orchard just before Mr. Ames did.\"  Mr. Lyle", Test = s => s["The orchard"] == s["Mr. Ames"] - 1 },
                new SeatingRule { Text = "\"The first of all was at the pond.\"  Mr. Lyle", Test = s => s["The pond"] == 0 }
            },
            FirstAnswer = new[] { 3, 1, 0, 2 }, SecondAnswer = new[] { 2, 1, 0, 3 }
        };

        public static readonly Dictionary<string, string> JournalNotes = new Dictionary<string, string>
        {
            { "n_horse", "Ned saw a white horse and a rider with no head. No sound at first. The hoofbeats came after." },
            { "n_owner", "Mrs. Coulter's deed was taken from a locked box. The box was locked again afterward." },
            { "tracked", "Three lines of tracks are from a real horse. The fourth is one left front shoe, on a stick." },
            { "u_steps", "Burt heard slow footsteps in the loft, but nobody came through the door. He smelled peppermint." },
            { "deedbox", "The empty deed box had one peppermint in it." },
            { "tack", "A left front horseshoe is missing from the tack wall." },
            { "timed", "The horse was seen at the pond, the orchard, the gate and the white wall. One loft window overlooks them all." },
            { "whitewash", "Somebody painted the milk house wall fresh white. It would make a good picture screen." },
            { "lantern", "The ghost is a slide in a magic lantern. A lens turns a picture upside down and back to front." },
            { "coconut", "Coconut shells on gravel make the hoofbeats, as they do on the radio." },
            { "paint", "Paint that glows in the dark, and the missing horseshoe on a stick." },
            { "schedule", "A timetable in neat capitals. The last line: 9:15, Mr. Nickerson. Gently." },
            { "peephole", "There's a gap between two walls, wide enough to walk through. That's how he comes and goes." },
            { "taken", "Ned was taken while we all watched the horse. Two sets of prints go to the barn wall." },
            { "scrap", "Ned found part of a map. Tunnels join all five places." },
            { "supper", "Ned's kidnapper left him a blanket, a sandwich and a peppermint." }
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
