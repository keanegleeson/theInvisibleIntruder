using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>One of the five pipes from the fort wall.</summary>
    public sealed class Pipe
    {
        public string Label;
        public float Feet;
        public bool Plugged;
        public string Sound;

        /// <summary>A plugged pipe sounds an octave below an open one of the same length.</summary>
        public float Note { get { return StopFour.PipeNote(Feet * .3048f) * (Plugged ? .5f : 1f); } }
    }

    /// <summary>Everything the player can touch, ask and solve at the Mountaintop Inn. Positions match tools/blender/room_inn.py.</summary>
    public static class InnContent
    {
        public static readonly Dictionary<string, Vector3> Viewpoints = new Dictionary<string, Vector3>
        {
            { "porch", Room(.3f, -1.75f, 1.58f) },
            { "lobby", Room(0f, 3f, 1.55f) },
            { "tower", Room(0f, -.35f, 1.55f) },
            { "court", Room(0f, -1.2f, 1.55f) },
            { "cells", Room(0f, 1.3f, 1.55f) }
        };

        public static readonly Vector3 NedFeet = Room(-1.75f, -2.35f, 0f);
        public static readonly Vector3 NedRailFeet = Room(1.75f, -2.75f, 0f);
        public static readonly Vector3 NedTowerFeet = Room(-1.3f, 1.0f, 0f);
        public static readonly Vector3 JimFeet = Room(1.85f, -.75f, 0f);
        public static readonly Vector3 HelenFeet = Room(-1.75f, 5.0f, 0f);
        public static readonly Vector3 GeorgeFeet = Room(2.25f, 1.55f, 0f);
        public static readonly Vector3 BurtFeet = Room(-1.7f, 1.9f, 0f);

        /// <summary>The lamp across the lake, brought close enough for the camera to draw.</summary>
        public static readonly Vector3 LakeLamp = Room(6.4f, -61.3f, -2.8f);

        public static readonly Hotspot[] Hotspots =
        {
            new Hotspot { Id = "enter", From = "porch", Area = Area(-.65f, -.25f, 0f, .65f, .1f, 2.35f), Pointer = PointerKind.Walk, WalkTo = "lobby" },

            new Hotspot { Id = "phone", From = "lobby", Area = Area(2.92f, 2.26f, 1.07f, 3.24f, 2.60f, 1.27f), Pointer = PointerKind.Use, CloseUp = "phone_inn" },
            new Hotspot { Id = "register", From = "lobby", Area = Area(2.76f, 2.90f, 1.07f, 3.24f, 3.55f, 1.13f), Pointer = PointerKind.Look, CloseUp = "tunes", Line = "look_register", Sound = "sfx_paper" },
            new Hotspot { Id = "radio", From = "lobby", Area = Area(2.82f, 3.86f, 1.07f, 3.0f, 4.04f, 1.6f), Pointer = PointerKind.Use },
            new Hotspot { Id = "jib", From = "lobby", Area = Area(-4.05f, 2.85f, 0f, -3.9f, 3.75f, 2.12f), Pointer = PointerKind.Walk, WalkTo = "tower" },
            new Hotspot { Id = "clock", From = "lobby", Area = Area(-3.95f, 4.0f, 0f, -3.45f, 4.70f, 2.2f), Pointer = PointerKind.Look, Line = "look_clock" },
            new Hotspot { Id = "moose", From = "lobby", Area = Area(-3.58f, 5.1f, 1.62f, -2.65f, 6.8f, 2.9f), Pointer = PointerKind.Look, Line = "look_moose" },
            new Hotspot { Id = "tray", From = "lobby", Area = Area(.60f, 5.0f, .62f, 1.36f, 5.72f, .84f), Pointer = PointerKind.Look, Line = "look_tray" },
            new Hotspot { Id = "bars", From = "lobby", Area = Area(-1.5f, 6.95f, .9f, 1.5f, 7.3f, 2.5f), Pointer = PointerKind.Look, Line = "look_bars" },
            new Hotspot { Id = "leave", From = "lobby", Area = Area(-.65f, -.1f, 0f, .65f, .12f, 2.35f), Pointer = PointerKind.Walk, WalkTo = "porch" },

            new Hotspot { Id = "log", From = "tower", Area = Area(1.55f, -.08f, .77f, 1.98f, .45f, .83f), Pointer = PointerKind.Use },
            new Hotspot { Id = "tin", From = "tower", Area = Area(1.80f, -.62f, .77f, 2.12f, -.2f, .90f), Pointer = PointerKind.Look, Line = "look_tin" },
            new Hotspot { Id = "chair", From = "tower", Area = Area(.72f, -.2f, 0f, 1.35f, .42f, 1.0f), Pointer = PointerKind.Look, Line = "look_chair" },
            new Hotspot { Id = "tmap", From = "tower", Area = Area(-2.62f, -.7f, 1.06f, -2.5f, .7f, 2.08f), Pointer = PointerKind.Look, CloseUp = "ways", Line = "look_tmap", Sound = "sfx_paper" },
            new Hotspot { Id = "lamp", From = "tower", Area = Area(-.5f, 1.35f, .8f, .5f, 2.1f, 2.0f), Pointer = PointerKind.Look, Line = "look_lamp" },
            new Hotspot { Id = "down", From = "tower", Area = Area(-.85f, -2.5f, 0f, .85f, -1.5f, 1.05f), Pointer = PointerKind.Walk, WalkTo = "lobby" },

            new Hotspot { Id = "radio", From = "court", Area = Area(.58f, .54f, .85f, .80f, .78f, 1.6f), Pointer = PointerKind.Use },
            new Hotspot { Id = "pipes", From = "court", Area = Area(-5.2f, -1.45f, 0f, -3.75f, 1.85f, 3.12f), Pointer = PointerKind.Use },
            new Hotspot { Id = "gate", From = "court", Area = Area(-1.0f, 4.9f, 0f, 1.0f, 5.2f, 2.9f), Pointer = PointerKind.Walk, WalkTo = "cells" },
            new Hotspot { Id = "cannon", From = "court", Area = Area(1.1f, -5.3f, 0f, 2.4f, -3.0f, .8f), Pointer = PointerKind.Look, Line = "ned_look_cannon" },

            new Hotspot { Id = "radio", From = "cells", Area = Area(.63f, 3.34f, .82f, .81f, 3.56f, 1.5f), Pointer = PointerKind.Use },
            new Hotspot { Id = "turntable", From = "cells", Area = Area(-.95f, 3.2f, .74f, .60f, 3.9f, 1.3f), Pointer = PointerKind.Use },
            new Hotspot { Id = "chains", From = "cells", Area = Area(1.74f, 3.34f, 1.0f, 1.95f, 3.66f, 1.8f), Pointer = PointerKind.Look, Line = "ned_look_chains", Sound = "sfx_chain" },
            new Hotspot { Id = "whitewall", From = "cells", Area = Area(-3.8f, 9.5f, .2f, 3.8f, 9.7f, 3.0f), Pointer = PointerKind.Look, Line = "ned_look_wall" },
            new Hotspot { Id = "back", From = "cells", Area = Area(-.75f, -.75f, 0f, .75f, -.45f, 2.3f), Pointer = PointerKind.Walk, WalkTo = "court" }
        };

        public static readonly string[] NedArrival = { "ned_ihi_1", "nancy_ihi_1", "ned_ihi_2" };
        public static readonly string[] JimArrival = { "jim_hi_1", "nancy_jhi_1", "jim_hi_2" };
        public static readonly string[] HelenArrival = { "helen_hi_1", "nancy_hhi_1", "helen_hi_2" };
        public static readonly string[] GeorgeArrival = { "george_ihi_1", "ned_ghi_1", "george_ihi_2" };
        public static readonly string[] BurtArrival = { "burt_ihi_1" };
        public static readonly string[] FirstCall = { "nancy_radio_1", "ned_radio_1" };
        public static readonly string[] Singing = { "george_song_1", "ned_song_1", "george_song_2" };
        public static readonly string[] PipesSolved = { "ned_pipes_done", "ned_key" };
        public static readonly string[] ShadowSolved = { "nancy_shadow_1", "ned_shadow_1", "nancy_shadow_2", "ned_shadow_2" };
        public static readonly string[] Intruding = { "voice_i_1", "voice_i_2" };
        public static readonly string[] Waited = { "nancy_wait_1", "ned_wait_1" };
        public static readonly string[] Alone = { "nancy_alone_1", "ned_alone_1" };
        public static readonly string[] LogSolved = { "log_done_1", "log_done_2" };
        public static readonly string[] Promise = { "nancy_p_2", "ned_p_2", "nancy_p_3" };
        public static readonly string[] Together = { "nancy_p_4", "ned_p_4", "nancy_p_5", "ned_p_5" };

        /// <summary>Lines spoken by story beats rather than by a hotspot, question or list above.</summary>
        public static readonly string[] LooseLines =
        {
            "ned_iagain", "ned_ibye", "jim_again", "jim_bye", "helen_again", "helen_bye", "george_iagain", "george_ibye", "burt_iagain", "burt_ibye", "look_jib_stuck", "ned_look_gate", "ned_look_pipes",
            "ned_cells_1", "nancy_bars_1", "george_hoist_done", "ned_door_clear", "nancy_tower_1", "ned_tower_1", "look_log", "nancy_p_hid", "nancy_p_told", "ned_p_1", "ned_p_waited", "ned_p_hand", "ned_p_chair", "ned_p_3"
        };

        public static readonly Question[] NedQuestions =
        {
            new Question { Id = "ni_light", Text = "Did you see the light again?", Lines = new[] { "nancy_ask_light", "ned_light_1" } },
            new Question { Id = "ni_barn", Text = "About what I said at the barn.", Lines = new[] { "nancy_ask_barn", "ned_barn_1" } }
        };

        public static readonly Question[] JimQuestions =
        {
            new Question { Id = "j_place", Text = "What is this place?", Lines = new[] { "nancy_ask_place", "jim_place_1", "jim_place_2" } },
            new Question { Id = "split", Text = "How do we search it?", Lines = new[] { "nancy_ask_plan", "jim_plan_1", "jim_plan_2", "nancy_split", "ned_split" } }
        };

        public static readonly Question[] HelenQuestions =
        {
            new Question { Id = "h_guests", Text = "What do the guests see?", Lines = new[] { "nancy_ask_guests", "helen_guests_1", "helen_guests_2" } },
            new Question { Id = "h_song", Text = "Did anyone write down the song?", Lines = new[] { "nancy_ask_song", "helen_song_1" } },
            new Question { Id = "h_us", Text = "How do you and Jim never argue?", Lines = new[] { "nancy_ask_marriage", "helen_us_1", "helen_us_2", "helen_us_3" } }
        };

        public static readonly Question[] GeorgeQuestions =
        {
            new Question { Id = "g_pipes", Text = "What do you make of those pipes?", Lines = new[] { "ned_ask_pipes", "george_pipes_1", "george_pipes_2" } },
            new Question { Id = "g_crate", Text = "A crate is blocking the hidden door.", Lines = new[] { "ned_ask_crate", "george_crate_1" }, Requires = new[] { "door_found" }, Puzzle = true },
            new Question { Id = "g_fair", Text = "Am I being unfair to her?", Lines = new[] { "ned_ask_fair", "george_fair_1", "george_fair_2" } }
        };

        public static readonly Question[] BurtQuestions =
        {
            new Question { Id = "u_seen", Text = "Have you seen anybody?", Lines = new[] { "ned_ask_seen", "burt_seen_1" } },
            new Question { Id = "u_crates", Text = "What's in these crates?", Lines = new[] { "ned_ask_crates", "burt_crates_1" } }
        };

        // ------------------------------------------------------------------ THE PIPES

        /// <summary>The choirmaster's tune, as pitches relative to the lowest note.</summary>
        public static readonly float[] Tune = { 1.25f, 1f, 1.5f, 2f, 1f };

        public static readonly string[] TuneWords = { "a middling note", "the lowest", "a fifth above the lowest", "the very top", "the lowest again" };

        public static readonly Pipe[] Pipes =
        {
            new Pipe { Label = "4 feet", Feet = 4f, Sound = "sfx_pipe_c" },
            new Pipe { Label = "2 feet, plugged", Feet = 2f, Plugged = true, Sound = "sfx_pipe_stuffy" },
            new Pipe { Label = "3 feet 2 inches", Feet = 3.2f, Sound = "sfx_pipe_e" },
            new Pipe { Label = "2 feet", Feet = 2f, Sound = "sfx_pipe_top" },
            new Pipe { Label = "2 feet 8 inches", Feet = 2.6667f, Sound = "sfx_pipe_g" }
        };

        public static readonly int[] PipeAnswer = { 2, 0, 4, 3, 1 };

        /// <summary>Whether a pipe sings the note a slot needs. The four-foot pipe and the plugged two-foot one sound alike.</summary>
        public static bool Sings(int slot, int pipe)
        {
            return Mathf.Abs(Pipes[pipe].Note / (Tune[slot] * Pipes[0].Note) - 1f) < .02f;
        }

        // ------------------------------------------------------------------ THE HOIST

        public const float CrateWeight = 200f;
        public const float GeorgePull = 50f;
        public const float LiftFeet = 3f;
        public const float RopeFeet = 14f;

        public static bool Lifts(int strands)
        {
            return StopFour.Pull(CrateWeight, strands) <= GeorgePull && strands * LiftFeet <= RopeFeet;
        }

        // ------------------------------------------------------------------ THE LONG SHADOW

        public const float WallFeet = 24f;
        public const float MarkFeet = 6f;
        public static readonly string[] Figures = { "chains", "lantern", "tall_hat" };
        public static readonly string[] FigureNames = { "The man in chains", "The man with a lantern", "The man in a tall hat" };

        /// <summary>How tall a one-foot figure's shadow is, when it stands this many feet from the lamp.</summary>
        public static float ShadowFeet(int distance)
        {
            return WallFeet / distance;
        }

        public static bool Fits(int figure, int distance)
        {
            return figure == 1 && Mathf.Approximately(ShadowFeet(distance), MarkFeet);
        }

        public static readonly Dictionary<string, string> JournalNotes = new Dictionary<string, string>
        {
            { "ni_light", "The light in the fort shows at one o'clock, and every fifteen minutes after." },
            { "h_guests", "Guests watch shadows in chains through the barred window. The owner got a polite, low offer the next day." },
            { "register", "The song goes: middling, lowest, up a fifth, the very top, and the lowest again. The last note is stuffy." },
            { "clock", "The clock in the empty inn is right. Somebody has wound it within the last eight days." },
            { "tray", "Supper is laid for two, but only one cup has been used." },
            { "g_pipes", "A pipe half as long sounds an octave higher. Plug one end, and it drops an octave." },
            { "u_seen", "Whoever climbs the tower takes short steps, and rests on every landing." },
            { "u_crates", "The props for all five hauntings are packed in the fort's courtyard." },
            { "gatekey", "The prisoners' song is wind, blowing across five cut pipes. The key was in the plugged one." },
            { "door_found", "The shadow of a paper man bent on the wall, and gave away a hidden door." },
            { "hoisted", "With four strands of rope, George lifted 200 pounds by pulling only 50." },
            { "chair", "He ties a cushion to his chair, and eats peppermints. He's up here every night." },
            { "logged", "The signal log is in neat capitals. \"Guest has gone\" was Ned. The writer was at the seance on Thursday." },
            { "tmap", "The tunnel map shows one room with no door. It's marked \"Mr. Shore.\"" },
            { "promised", "One rule, from now on: no solo risks. Every plan, both of us." }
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
