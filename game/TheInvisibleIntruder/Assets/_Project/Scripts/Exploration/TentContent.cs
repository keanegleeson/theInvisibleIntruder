using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>One of Madame's statements, and how she could have known it.</summary>
    public sealed class Claim
    {
        public string Text;
        public int Answer;
        public string Nudge;
    }

    /// <summary>A rule from the guest cards. Test takes seat index by name, 0 being furthest left.</summary>
    public sealed class SeatingRule
    {
        public string Text;
        public Func<Dictionary<string, int>, bool> Test;
    }

    /// <summary>Everything the player can touch, ask and solve at Madame Tarantella's. Positions match tools/blender/room_tent.py.</summary>
    public static class TentContent
    {
        public static readonly Dictionary<string, Vector3> Viewpoints = new Dictionary<string, Vector3>
        {
            { "field", Room(.3f, -8.2f, 1.58f) },
            { "generator", Room(4.4f, -5.4f, 1.45f) },
            { "parlor", Room(0f, -2.15f, 1.55f) },
            { "table", Room(0f, -.62f, 1.24f) },
            { "back", Room(.35f, 3.95f, 1.55f) }
        };

        public static readonly Vector3 GeorgeFeet = Room(1.35f, -5.75f, 0f);
        public static readonly Vector3 MadameFeet = Room(.05f, 1.60f, -.32f);
        public static readonly Vector3 BessFeet = Room(-.76f, 1.30f, -.35f);

        public static readonly Occluder[] Occluders =
        {
            new Occluder { Set = "parlor", Area = Area(-3f, -3f, -.8f, 3f, 3f, 0f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Cylinder, Area = Area(-.68f, .02f, 0f, .68f, 1.38f, .776f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Sphere, Area = Area(-.092f, .648f, .83f, .092f, .832f, 1.014f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Cylinder, Area = Area(-.433f, .987f, .77f, -.407f, 1.013f, 1.022f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Cylinder, Area = Area(-.513f, .867f, .77f, -.487f, .893f, .952f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Cylinder, Area = Area(.487f, .707f, .77f, .513f, .733f, .982f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Sphere, Area = Area(-.4255f, .9945f, 1.034f, -.4145f, 1.0055f, 1.070f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Sphere, Area = Area(-.5055f, .8745f, .964f, -.4945f, .8855f, 1.000f) },
            new Occluder { Set = "parlor", Shape = BlockShape.Sphere, Area = Area(.4945f, .7145f, .994f, .5055f, .7255f, 1.030f) }
        };

        public static readonly Hotspot[] Hotspots =
        {
            new Hotspot { Id = "sign", From = "field", Area = Area(-2.4f, -6.25f, .4f, -1.5f, -5.6f, 1.7f), Pointer = PointerKind.Look, Line = "look_sign" },
            new Hotspot { Id = "sale", From = "field", Area = Area(-4.75f, -7.85f, .6f, -4.4f, -6.95f, 1.25f), Pointer = PointerKind.Look, CloseUp = "sale", Line = "look_sale" },
            new Hotspot { Id = "enter", From = "field", Area = Area(-.85f, -4.7f, 0f, .85f, -4.3f, 2.5f), Pointer = PointerKind.Walk, WalkTo = "parlor" },
            new Hotspot { Id = "to_generator", From = "field", Area = Area(3.6f, -4.2f, 0f, 7.6f, -1.2f, 1.6f), Pointer = PointerKind.Walk, WalkTo = "generator" },
            new Hotspot { Id = "sky", From = "field", Area = Area(-40f, 24f, 16f, 40f, 30f, 60f), Pointer = PointerKind.Look, Line = "look_sky" },
            new Hotspot { Id = "phone", From = "field", Area = Area(4.8f, -8.9f, 0f, 5.8f, -7.9f, 2.35f), Pointer = PointerKind.Use, CloseUp = "phone_field" },
            new Hotspot { Id = "hose", From = "generator", Area = Area(2.9f, -4.0f, 0f, 4.9f, -1.6f, .16f), Pointer = PointerKind.Look, Line = "look_hose" },
            new Hotspot { Id = "generator", From = "generator", Area = Area(5.0f, -3.3f, 0f, 7.3f, -1.5f, 1.05f), Pointer = PointerKind.Look, Line = "look_generator" },
            new Hotspot { Id = "to_field", From = "generator", Area = Area(-2.5f, -10f, 0f, 2.2f, -5.2f, 2.4f), Pointer = PointerKind.Walk, WalkTo = "field" },

            new Hotspot { Id = "ball", From = "table", Area = Area(-.1f, .60f, .77f, .15f, .84f, 1.02f), Pointer = PointerKind.Look, Line = "look_ball" },
            new Hotspot { Id = "ball", From = "parlor", Area = Area(-.12f, .60f, .77f, .16f, .84f, 1.02f), Pointer = PointerKind.Look, Line = "look_ball" },
            new Hotspot { Id = "vent", From = "parlor", Area = Area(1.05f, -.85f, 0f, 1.65f, -.28f, .16f), Pointer = PointerKind.Look, Line = "look_vent" },
            new Hotspot { Id = "vent", From = "table", Area = Area(1.05f, -.85f, 0f, 1.65f, -.28f, .16f), Pointer = PointerKind.Look, Line = "look_vent" },
            new Hotspot { Id = "chart", From = "parlor", Area = Area(2.78f, .14f, .7f, 2.9f, 1.36f, 2.35f), Pointer = PointerKind.Look, Line = "look_chart" },
            new Hotspot { Id = "chart", From = "table", Area = Area(2.78f, .14f, .7f, 2.9f, 1.36f, 2.35f), Pointer = PointerKind.Look, Line = "look_chart" },
            new Hotspot { Id = "cabinet", From = "parlor", Area = Area(-2.88f, 1.85f, 0f, -1.22f, 2.9f, 2.25f), Pointer = PointerKind.Look, Line = "look_cabinet" },
            new Hotspot { Id = "cabinet", From = "table", Area = Area(-2.88f, 1.85f, 0f, -1.22f, 2.9f, 2.25f), Pointer = PointerKind.Look, Line = "look_cabinet" },
            new Hotspot { Id = "mirror", From = "parlor", Area = Area(-2.95f, .1f, .98f, -2.8f, 1f, 2.15f), Pointer = PointerKind.Look, Line = "look_mirror" },
            new Hotspot { Id = "mirror", From = "table", Area = Area(-2.95f, .1f, .98f, -2.8f, 1f, 2.15f), Pointer = PointerKind.Look, Line = "look_mirror" },
            new Hotspot { Id = "curtain", From = "parlor", Area = Area(1.05f, 2.75f, 0f, 2.4f, 3f, 2.5f), Pointer = PointerKind.Walk, WalkTo = "back" },
            new Hotspot { Id = "curtain", From = "table", Area = Area(1.05f, 2.75f, 0f, 2.4f, 3f, 2.5f), Pointer = PointerKind.Walk, WalkTo = "back" },
            new Hotspot { Id = "leave", From = "parlor", Area = Area(-.72f, -3.2f, 0f, .72f, -2.95f, 2.5f), Pointer = PointerKind.Walk, WalkTo = "field" },
            new Hotspot { Id = "to_table", From = "parlor", Area = Area(-.7f, 0f, 0f, .7f, 1.4f, .78f), Pointer = PointerKind.Walk, WalkTo = "table" },
            new Hotspot { Id = "to_parlor", From = "table", Area = Area(-3f, -3.1f, 0f, 3f, -1.6f, 2.5f), Pointer = PointerKind.Back, WalkTo = "parlor" },

            new Hotspot { Id = "phone", From = "back", Area = Area(2.27f, 5.20f, .82f, 2.52f, 5.46f, 1.02f), Pointer = PointerKind.Use, CloseUp = "phone_desk" },
            new Hotspot { Id = "machine", From = "back", Area = Area(-1.3f, 5.05f, .02f, .2f, 5.42f, 1.25f), Pointer = PointerKind.Use },
            new Hotspot { Id = "machine_card", From = "back", Area = Area(-1.74f, 5.38f, 1.19f, -1.37f, 5.5f, 1.65f), Pointer = PointerKind.Look, CloseUp = "machine" },
            new Hotspot { Id = "machine", From = "back", Area = Area(-2.65f, 5.5f, 0f, 1.25f, 6.6f, 2.45f), Pointer = PointerKind.Use },
            new Hotspot { Id = "cards", From = "back", Area = Area(1.95f, 5.52f, .82f, 2.22f, 5.79f, .94f), Pointer = PointerKind.Use },
            new Hotspot { Id = "orders", From = "back", Area = Area(1.92f, 5.14f, .815f, 2.24f, 5.50f, .85f), Pointer = PointerKind.Look, CloseUp = "orders", Line = "look_orders", Sound = "sfx_paper" },
            new Hotspot { Id = "receipt", From = "back", Area = Area(1.98f, 4.80f, .815f, 2.44f, 5.12f, .85f), Pointer = PointerKind.Look, CloseUp = "receipt", Line = "look_receipt", Sound = "sfx_paper" },
            new Hotspot { Id = "map", From = "back", Area = Area(2.8f, 4.82f, 1.24f, 2.95f, 5.88f, 2.0f), Pointer = PointerKind.Look, CloseUp = "map", Line = "look_map" },
            new Hotspot { Id = "crate", From = "back", Area = Area(1.98f, 3.70f, .02f, 2.74f, 4.24f, .5f), Pointer = PointerKind.Look, Line = "look_crate" },
            new Hotspot { Id = "tube", From = "back", Area = Area(-2.85f, 4.2f, .0f, -2.4f, 4.5f, 1.6f), Pointer = PointerKind.Look, Line = "look_tube" },
            new Hotspot { Id = "to_front", From = "back", Area = Area(1.0f, 3.05f, 0f, 2.42f, 3.25f, 2.5f), Pointer = PointerKind.Walk, WalkTo = "parlor" }
        };

        public static readonly string[] Arrival = { "george_hi_1", "nancy_hi_1", "george_hi_2", "george_hi_3" };
        public static readonly string[] Welcome = { "mt_hi_1", "nancy_in_1", "bess_in_1", "mt_hi_2" };
        public static readonly string[] SeanceOne = { "mt_s_1", "mt_s_2", "bess_s_1", "mt_s_3", "bess_s_2", "mt_s_4", "mt_s_5", "nancy_s_1" };
        public static readonly string[] SeanceTwo = { "mt_s_6" };
        public static readonly string[] SeanceThree = { "mt_s_7", "bess_s_3" };
        public static readonly string[] AfterNote = { "nancy_s_2", "nancy_s_3" };
        public static readonly string[] TellNed = { "nancy_ned_tell", "george_ned_tell" };
        public static readonly string[] WaitNed = { "nancy_ned_wait", "george_ned_wait" };
        public static readonly string[] AccuseOne = { "nancy_c_1", "mt_c_1" };
        public static readonly string[] Thunder = { "mabel_c_1", "bess_c_1", "mabel_c_2" };
        public static readonly string[] AccuseTwo = { "nancy_c_3", "mabel_c_3" };
        public static readonly string[] AccuseThree = { "nancy_c_4", "mabel_c_4", "mabel_c_5", "nancy_c_5", "mabel_c_6" };
        public static readonly string[] VoiceBelow = { "voice_t_1", "voice_t_2" };
        public static readonly string[] Ending = { "bess_end", "nancy_end" };

        /// <summary>Lines spoken by story beats rather than by a hotspot, question or list above.</summary>
        public static readonly string[] LooseLines =
        {
            "look_too_soon", "look_machine", "machine_done", "look_cards", "seating_done", "ready_confront", "nancy_c_2", "mt_wrong", "mabel_wrong", "nancy_sort_done", "bess_sort_done"
        };

        public static readonly Question[] GeorgeQuestions =
        {
            new Question { Id = "g_thunder", Text = "Where's the thunder coming from?", Lines = new[] { "nancy_ask_thunder", "george_thunder_1", "george_thunder_2" } },
            new Question { Id = "g_field", Text = "Who owns this field?", Lines = new[] { "nancy_ask_field", "george_field_1", "george_field_2" } },
            new Question { Id = "g_ned", Text = "Where's Ned?", Lines = new[] { "nancy_ask_ned", "george_ned_1", "george_ned_2" } },
            new Question { Id = "g_hose", Text = "Did you see that hose?", Lines = new[] { "nancy_ask_hose", "george_hose_1" }, Requires = new[] { "hose" } }
        };

        public static readonly Question[] MadameQuestions =
        {
            new Question { Id = "m_gift", Text = "How long have you been telling fortunes?", Lines = new[] { "nancy_ask_gift", "mt_gift_1" } },
            new Question { Id = "m_thursday", Text = "Who came to your sitting last Thursday?", Lines = new[] { "nancy_ask_thursday", "mt_thursday_1" } },
            new Question { Id = "m_told", Text = "How did you know about Cabin Seven?", Lines = new[] { "nancy_ask_told", "mt_told_1" } }
        };

        public static readonly Question[] BessQuestions =
        {
            new Question { Id = "b_lavender", Text = "How could she know about your grandmother?", Lines = new[] { "nancy_ask_lavender", "bess_lavender_1", "bess_lavender_2" } },
            new Question { Id = "b_curtain", Text = "Did you notice anybody behind you?", Lines = new[] { "nancy_ask_curtain", "bess_curtain_1" } },
            new Question { Id = "b_sort", Text = "Let's go over what she told us.", Lines = new[] { "nancy_ask_sort" }, Requires = new[] { "b_lavender", "ball" }, Puzzle = true },
            new Question { Id = "b_distract", Text = "Can you get her outside for ten minutes?", Lines = new[] { "nancy_ask_distract", "bess_distract_1", "bess_distract_2", "mt_distract_1" }, Requires = new[] { "sorted" } }
        };

        public static readonly string[] ClaimAnswers = { "True of nearly anyone", "She could notice it", "Somebody told her" };

        public static readonly Claim[] Claims =
        {
            new Claim { Text = "\"I have been expecting you.\"", Answer = 1, Nudge = "There was a little mirror under the crystal, tipped toward the door." },
            new Claim { Text = "\"You are generous, and people take advantage.\"", Answer = 0, Nudge = "Who wouldn't agree that they're generous, and a little unappreciated?" },
            new Claim { Text = "\"You have lost someone who wore lavender.\"", Answer = 1, Nudge = "Bess is carrying her grandmother's sachet. Anyone close by could smell it." },
            new Claim { Text = "\"You laugh, and sometimes you do not mean it.\"", Answer = 0, Nudge = "Everybody laughs to be polite now and then." },
            new Claim { Text = "\"A key. The number seven. An empty cabin.\"", Answer = 2, Nudge = "The key only went missing today. You can't guess that, and you can't smell it." }
        };

        public static readonly string[] Levers = { "PIPE", "BELLOWS", "SHEET", "VALVE", "RAIN" };
        public static readonly string[] LeverSounds = { "sfx_pipe", "sfx_bellows", "sfx_sheet", "sfx_valve", "sfx_rain" };
        public static readonly string[] StormOrder = { "BELLOWS", "RAIN", "VALVE", "PIPE", "SHEET" };

        public static readonly string[] Guests = { "Mrs. Halloran", "Mr. Voss", "Miss Pruitt", "Mr. Shore" };
        public static readonly string[] Wore = { "a pearl brooch", "gray gloves", "a green hat", "a shell pin" };

        public static readonly SeatingRule[] SeatingRules =
        {
            new SeatingRule { Text = "Miss Pruitt's green hat blocked my view all evening.", Test = s => s["Miss Pruitt"] == s["a green hat"] },
            new SeatingRule { Text = "Mr. Voss sat just to the right of the green hat.", Test = s => s["Mr. Voss"] == s["a green hat"] + 1 },
            new SeatingRule { Text = "Mrs. Halloran wore the pearl brooch. She keeps touching it.", Test = s => s["Mrs. Halloran"] == s["a pearl brooch"] },
            new SeatingRule { Text = "Mrs. Halloran will not sit on the end of a row. Drafts.", Test = s => s["Mrs. Halloran"] == 1 || s["Mrs. Halloran"] == 2 },
            new SeatingRule { Text = "The gray gloves were nowhere beside the brooch.", Test = s => Mathf.Abs(s["gray gloves"] - s["a pearl brooch"]) != 1 }
        };

        public static readonly GridPuzzle Seating = new GridPuzzle
        {
            Title = "Thursday's Sitting", Task = "Four guests sat in a row. Click a card to change who sat there and what they wore.", Heading = "Madame's remarks",
            Aside = "One more guest came: a Mr. Shore. And somebody wore a shell pin.", Gap = "There are still gaps in the row.", Source = "The card says: ",
            Slots = new[] { "Far left", "Second", "Third", "Far right" }, First = Guests, Second = Wore, FirstBlank = "Who?", SecondBlank = "Wearing what?", Rules = SeatingRules,
            FirstAnswer = new[] { 3, 0, 2, 1 }, SecondAnswer = new[] { 3, 0, 2, 1 }
        };

        public static readonly Dictionary<string, string> JournalNotes = new Dictionary<string, string>
        {
            { "g_thunder", "George heard thunder inside the tent only. She felt it in her feet before she heard it." },
            { "g_field", "Mrs. Halloran owns this field. She found a note in her pocket on Thursday. By Saturday it was for sale." },
            { "hose", "An air hose runs from the generator under the canvas." },
            { "seance", "Madame Tarantella knew about the key, Cabin 7 and Bess's grandmother." },
            { "note", "A note was planted in Bess's pocket: tell the Hart woman to sell. Small, neat capitals." },
            { "b_curtain", "Bess saw the curtain move and smelled peppermint. Someone stood behind her." },
            { "ball", "A mirror under the crystal ball shows Madame who is at the door." },
            { "vent", "The mouth of a big pipe is hidden under the parlor rug." },
            { "sorted", "Most of the reading was guesses and sharp eyes. But somebody told her about Cabin 7." },
            { "machine", "The thunder is a machine: bellows, a great pipe and a sheet of iron. Deep notes are felt before they are heard." },
            { "orders", "Madame gets written orders in neat capitals. She is told what to say, and paid for it." },
            { "seated", "A Mr. Shore, with a shell pin, sat at Mrs. Halloran's left on Thursday. He could reach her pocket." },
            { "receipt", "The same rare shell was sold twice, for $2,000 each time. Somebody is selling copies." },
            { "crate", "Crates of \"theatrical equipment\" are full of seashells, some of them plaster." },
            { "map", "A map circles five places. The Red Barn is next." },
            { "tube", "A speaking tube goes down into the ground. Somebody can listen from below." }
        };

        /// <summary>Converts Blender coordinates (z up) to Unity (y up).</summary>
        private static Vector3 Room(float x, float y, float z)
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
