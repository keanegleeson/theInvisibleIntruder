namespace TheInvisibleIntruder.Exploration
{
    /// <summary>Groundwork for the finale. Not playable yet, and full of spoilers. See docs/STOP_FIVE_ROOM_OF_SKULLS.md.</summary>
    public static class StopFive
    {
        public static readonly string[] HintSteps = { "f_meet", "f_shells", "f_grid", "f_stairs", "f_doors" };

        public static readonly GridPuzzle FiveHaunts = new GridPuzzle
        {
            Title = "Five Haunts", Task = "Five places, five tricks, five people. Work out how each haunting was done, and who was there to do it.", Heading = "What we know",
            Aside = "One of them was seen at every stop.", Gap = "We haven't placed everyone yet.", Source = "Remember: ",
            Slots = new[] { "Pine Grove", "The tent", "The barn", "The inn", "The collection" },
            First = new[] { "Beatrice Prizer", "Jeffers", "Mabel Grubb", "Mr. Shore", "Wilbur Prizer" },
            Second = new[] { "A balloon on a line", "A lamp and cut-outs", "A lantern slide", "Bellows and a pipe", "Doors in the walls" },
            FirstBlank = "Who?", SecondBlank = "How?",
            Rules = new[]
            {
                new SeatingRule { Text = "Mabel Grubb worked the bellows and the pipe.", Test = s => s["Mabel Grubb"] == s["Bellows and a pipe"] },
                new SeatingRule { Text = "The great pipe was under the tent.", Test = s => s["Bellows and a pipe"] == 1 },
                new SeatingRule { Text = "Mr. Shore painted the lantern slide, and ran it himself.", Test = s => s["Mr. Shore"] == s["A lantern slide"] },
                new SeatingRule { Text = "The lantern slide was in the barn loft.", Test = s => s["A lantern slide"] == 2 },
                new SeatingRule { Text = "Wilbur Prizer turned the cut-outs in front of the lamp.", Test = s => s["Wilbur Prizer"] == s["A lamp and cut-outs"] },
                new SeatingRule { Text = "The cut-outs were behind the fort's last cell, at the inn.", Test = s => s["A lamp and cut-outs"] == 3 },
                new SeatingRule { Text = "The balloon was flown over water.", Test = s => s["A balloon on a line"] == 0 },
                new SeatingRule { Text = "Jeffers can't swim, and won't go near the lake.", Test = s => s["Jeffers"] != 0 }
            },
            FirstAnswer = new[] { 0, 2, 3, 4, 1 }, SecondAnswer = new[] { 0, 3, 2, 1, 4 }
        };
    }
}
