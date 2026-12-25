using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    public enum PointerKind
    {
        Default,
        Look,
        Walk,
        Talk,
        Back,
        Use
    }

    public sealed class Hotspot
    {
        public string Id;
        public string From;
        public Bounds Area;
        public PointerKind Pointer;
        public string WalkTo;
        public string Line;
        public string CloseUp;
        public string Sound;
    }

    public sealed class Question
    {
        public string Id;
        public string Text;
        public string[] Lines;
        public string[] Requires;

        /// <summary>Opens a puzzle. Asked again, it goes straight there without repeating the lines.</summary>
        public bool Puzzle;
    }

    /// <summary>Everything the player can touch and ask in the camp office. Positions match tools/blender/room_office.py.</summary>
    public static class OfficeContent
    {
        public static readonly Vector3 LenaFeet = Room(.36f, 2.24f, 0f);

        public static readonly Dictionary<string, Vector3> Viewpoints = new Dictionary<string, Vector3>
        {
            { "door", Room(.2f, -2f, 1.55f) },
            { "counter", Room(0f, .35f, 1.55f) },
            { "stove", Room(2f, -.9f, 1.5f) },
            { "shelf", Room(1.62f, -2.1f, 1.5f) }
        };

        /// <summary>Painted furniture that must hide a character standing behind it.</summary>
        public static readonly Bounds[] Occluders = { Area(-1.75f, 1.18f, 0f, 1.45f, 1.92f, 1.055f) };

        public static readonly Hotspot[] Hotspots =
        {
            new Hotspot { Id = "register", From = "counter", Area = Area(-.02f, 1.27f, 1.05f, .56f, 1.67f, 1.1f), Pointer = PointerKind.Look, CloseUp = "register", Line = "look_register", Sound = "sfx_paper" },
            new Hotspot { Id = "bell", From = "counter", Area = Area(-.13f, 1.29f, 1.05f, -.02f, 1.43f, 1.14f), Pointer = PointerKind.Use, Sound = "sfx_bell" },
            new Hotspot { Id = "radio", From = "counter", Area = Area(-1.5f, 1.35f, 1.05f, -.9f, 1.85f, 1.35f), Pointer = PointerKind.Look, Line = "look_radio" },
            new Hotspot { Id = "keys", From = "counter", Area = Area(-1.5f, 2.95f, 1.38f, -.2f, 3.05f, 2.12f), Pointer = PointerKind.Look, CloseUp = "keys", Line = "look_keys" },
            new Hotspot { Id = "phone", From = "counter", Area = Area(1.05f, 2.8f, 1.4f, 1.45f, 3.05f, 2f), Pointer = PointerKind.Use, CloseUp = "phone_office" },
            new Hotspot { Id = "pantry", From = "counter", Area = Area(1.95f, 2.95f, 0f, 2.9f, 3.1f, 2.1f), Pointer = PointerKind.Use, Line = "look_pantry", Sound = "sfx_locked" },
            new Hotspot { Id = "shell", From = "counter", Area = Area(-2.65f, 1.05f, .6f, -2.25f, 1.38f, .78f), Pointer = PointerKind.Look, Line = "look_shell" },
            new Hotspot { Id = "window", From = "counter", Area = Area(-3.7f, -1.9f, .95f, -3.5f, 2.2f, 2.25f), Pointer = PointerKind.Look, Line = "look_window" },
            new Hotspot { Id = "stove_look", From = "stove", Area = Area(2.5f, 0f, 0f, 3.2f, .7f, 1.4f), Pointer = PointerKind.Look, Line = "look_stove" },
            new Hotspot { Id = "book_lodge", From = "shelf", Area = Area(2.93f, -2.10f, 1.21f, 3.15f, -2.02f, 1.52f), Pointer = PointerKind.Look, CloseUp = "book_lodge", Line = "look_book_lodge", Sound = "sfx_paper" },
            new Hotspot { Id = "book_shells", From = "shelf", Area = Area(2.93f, -1.84f, 1.21f, 3.15f, -1.53f, 1.36f), Pointer = PointerKind.Look, CloseUp = "book_shells", Line = "look_book_shells", Sound = "sfx_paper" },
            new Hotspot { Id = "book_boats", From = "shelf", Area = Area(2.87f, -1.76f, .91f, 3.15f, -1.70f, 1.15f), Pointer = PointerKind.Look, CloseUp = "book_boats", Line = "look_book_boats", Sound = "sfx_paper" },
            new Hotspot { Id = "book_ghosts", From = "shelf", Area = Area(2.93f, -2.47f, 1.21f, 3.15f, -2.41f, 1.48f), Pointer = PointerKind.Look, CloseUp = "book_ghosts", Line = "look_book_ghosts", Sound = "sfx_paper" },
            new Hotspot { Id = "encyclopedia", From = "shelf", Area = Area(2.93f, -2.5f, .91f, 3.2f, -1.98f, 1.15f), Pointer = PointerKind.Look, Line = "look_shelf" },
            new Hotspot { Id = "to_shelf", From = "counter", Area = Area(2.85f, -2.76f, 0f, 3.5f, -1.44f, 1.97f), Pointer = PointerKind.Walk, WalkTo = "shelf" },
            new Hotspot { Id = "to_shelf", From = "door", Area = Area(2.85f, -2.76f, 0f, 3.5f, -1.44f, 1.97f), Pointer = PointerKind.Walk, WalkTo = "shelf" },
            new Hotspot { Id = "to_shelf", From = "stove", Area = Area(2.85f, -2.76f, 0f, 3.5f, -1.44f, 1.97f), Pointer = PointerKind.Walk, WalkTo = "shelf" },
            new Hotspot { Id = "to_stove", From = "shelf", Area = Area(2f, -.7f, 0f, 3.6f, 1.1f, 2.4f), Pointer = PointerKind.Walk, WalkTo = "stove" },
            new Hotspot { Id = "to_counter", From = "shelf", Area = Area(-1.8f, .6f, 0f, 1.5f, 3.1f, 2.2f), Pointer = PointerKind.Walk, WalkTo = "counter" },
            new Hotspot { Id = "to_door", From = "shelf", Area = Area(-3.6f, -3.1f, 0f, .4f, .4f, 2.4f), Pointer = PointerKind.Walk, WalkTo = "door" },
            new Hotspot { Id = "to_stove", From = "counter", Area = Area(2f, -2.6f, 0f, 3.6f, 1.1f, 2.4f), Pointer = PointerKind.Walk, WalkTo = "stove" },
            new Hotspot { Id = "to_stove", From = "door", Area = Area(2f, -2.2f, 0f, 3.6f, 1.1f, 2.4f), Pointer = PointerKind.Walk, WalkTo = "stove" },
            new Hotspot { Id = "to_counter", From = "door", Area = Area(-1.8f, .3f, 0f, 1.5f, 3.1f, 2.2f), Pointer = PointerKind.Walk, WalkTo = "counter" },
            new Hotspot { Id = "to_counter", From = "stove", Area = Area(-1.8f, .6f, 0f, 1.5f, 3.1f, 2.2f), Pointer = PointerKind.Walk, WalkTo = "counter" },
            new Hotspot { Id = "exit", From = "door", Area = Area(-.5f, -3.15f, 0f, .55f, -3f, 2.1f), Pointer = PointerKind.Use, Line = "look_door" },
            new Hotspot { Id = "to_door", From = "counter", Area = Area(-1.4f, -3.1f, 0f, 1.4f, -1f, 2.1f), Pointer = PointerKind.Walk, WalkTo = "door" },
            new Hotspot { Id = "to_door", From = "stove", Area = Area(-1.6f, -3.1f, 0f, .9f, -1f, 2.1f), Pointer = PointerKind.Walk, WalkTo = "door" }
        };

        public static readonly string[] Greeting = { "lena_greet_1", "lena_greet_2", "nancy_greet_1", "lena_greet_3" };
        public static readonly string[] Goodbye = { "nancy_bye", "lena_bye" };
        public static readonly string[] PhoneCall = { "voice_call_1", "voice_call_2", "nancy_call_1", "voice_call_3" };
        public const string ReturnLine = "lena_again";
        public const string DeductionLine = "look_both";
        public const string KeyQuestion = "seven";

        public static readonly Question[] Questions =
        {
            new Question { Id = "seven", Text = "Cabin Seven is closed for repairs. So where's the key?", Lines = new[] { "nancy_ask_seven", "lena_seven_1", "lena_seven_2", "nancy_seven_1" }, Requires = new[] { "keys", "register" } },
            new Question { Id = "canoe", Text = "What have you seen on the lake?", Lines = new[] { "nancy_ask_canoe", "lena_canoe_1", "lena_canoe_2" } },
            new Question { Id = "offer", Text = "Who wants to buy the camp?", Lines = new[] { "nancy_ask_offer", "lena_offer_1", "lena_offer_2" } },
            new Question { Id = "guests", Text = "Who's staying here now?", Lines = new[] { "nancy_ask_guests", "lena_guests_1", "lena_guests_2" } }
        };

        public static readonly Dictionary<string, string> JournalNotes = new Dictionary<string, string>
        {
            { "keys", "The key to Cabin 7 is missing from the office board." },
            { "register", "The register lists Cabin 7 as closed for repairs. Most other guests have cancelled." },
            { "canoe", "Lena saw an empty canoe cross the lake at dusk in a straight line. There was no wind." },
            { "offer", "Offers to buy the camp shrink after every incident. The last came the very next morning." },
            { "guests", "Guests: Miss Pruitt, who paints, and Mr. Prizer in Cabin 12, who collects shells." },
            { "seven", "Somebody took the Cabin 7 key today while Lena was in the room. She never saw them." },
            { "book_lodge", "The old lake lodges were built with staff corridors hidden inside the walls." },
            { "book_shells", "Mr. Prizer gave the camp a shell book. He prints in small, neat block capitals." },
            { "book_boats", "A thin towline sinks out of sight. Somebody marked that page in the camp's boat handbook." },
            { "book_ghosts", "The White Lady story is decades old. Anyone at the camp could have read it." },
            { "pantry", "The door behind the counter is locked. Cold air comes from under it." }
        };

        /// <summary>Converts Blender room coordinates (z up) to Unity (y up).</summary>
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
