using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>Groundwork for the Mountaintop Inn. Not playable yet. See docs/STOP_FOUR_MOUNTAINTOP_INN.md.</summary>
    public static class StopFour
    {
        public static readonly string[] HintSteps = { "i_meet", "i_radio", "i_pipes", "i_cells", "i_hoist", "i_log", "i_porch" };

        public static readonly GridPuzzle SignalLog = new GridPuzzle
        {
            Title = "The Signal Log", Task = "Four lamps flashed across the valley tonight, one after another. Work out which station sent each message.", Heading = "Notes in the margin of the log",
            Aside = "Each station signs on once a night. The inn only listens.", Gap = "There's still a gap in the log.", Source = "The margin says: ",
            Slots = new[] { "1:00", "1:15", "1:30", "1:45" }, First = new[] { "The barn", "The camp", "The collection", "The field" }, Second = new[] { "All quiet", "Boat is ready", "Come home", "Guest has gone" },
            FirstBlank = "Which station?", SecondBlank = "What message?",
            Rules = new[]
            {
                new SeatingRule { Text = "The collection signs off last, as always.", Test = s => s["The collection"] == 3 },
                new SeatingRule { Text = "Only the collection may say \"Come home.\"", Test = s => s["Come home"] == s["The collection"] },
                new SeatingRule { Text = "The field answered right after the barn.", Test = s => s["The field"] == s["The barn"] + 1 },
                new SeatingRule { Text = "The camp has the only boat.", Test = s => s["Boat is ready"] == s["The camp"] },
                new SeatingRule { Text = "\"Guest has gone\" came right after \"Boat is ready.\"", Test = s => s["Guest has gone"] == s["Boat is ready"] + 1 }
            },
            FirstAnswer = new[] { 1, 0, 3, 2 }, SecondAnswer = new[] { 1, 3, 0, 2 }
        };

        /// <summary>An open pipe's lowest note: the speed of sound over twice its length in metres.</summary>
        public static float PipeNote(float metres)
        {
            return 343f / (2f * metres);
        }

        /// <summary>The pull needed on a rope when the load hangs from this many strands.</summary>
        public static float Pull(float load, int strands)
        {
            return load / Mathf.Max(1, strands);
        }
    }
}
