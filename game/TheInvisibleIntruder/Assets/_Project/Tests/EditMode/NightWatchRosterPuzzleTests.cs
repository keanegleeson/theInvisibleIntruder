using System.Collections.Generic;
using NUnit.Framework;
using TheInvisibleIntruder.Puzzles;

namespace TheInvisibleIntruder.Tests
{
    public sealed class NightWatchRosterPuzzleTests
    {
        [Test]
        public void DefaultRoster_HasExactlyOneSolution()
        {
            Assert.That(NightWatchRosterPuzzle.CountSolutions(), Is.EqualTo(1));
        }

        [Test]
        public void UniqueSolution_MatchesTheRoster()
        {
            Dictionary<string, NightWatchSlot> solution = NightWatchRosterPuzzle.GetUniqueSolution();

            Assert.That(solution["bess_dave"].Post, Is.EqualTo(WatchPost.KitchenWindow));
            Assert.That(solution["bess_dave"].StartHour, Is.EqualTo(9));

            Assert.That(solution["george_burt"].Post, Is.EqualTo(WatchPost.LakePath));
            Assert.That(solution["george_burt"].StartHour, Is.EqualTo(10));

            Assert.That(solution["nancy_ned"].Post, Is.EqualTo(WatchPost.Boathouse));
            Assert.That(solution["nancy_ned"].StartHour, Is.EqualTo(11));

            Assert.That(solution["helen_jim"].Post, Is.EqualTo(WatchPost.Dock));
            Assert.That(solution["helen_jim"].StartHour, Is.EqualTo(12));

            Assert.That(NightWatchRosterPuzzle.IsSolved(solution), Is.True);
            Assert.That(NightWatchRosterPuzzle.GetViolatedClueIds(solution), Is.Empty);
        }

        [Test]
        public void AlternativeWithNancyNedAtMidnight_BreaksOnlyTheLastWatchClue()
        {
            // Satisfies clues 1-5 but puts Nancy & Ned on the last watch.
            Dictionary<string, NightWatchSlot> nearMiss = new Dictionary<string, NightWatchSlot>
            {
                { "bess_dave", new NightWatchSlot(WatchPost.Dock, 9) },
                { "helen_jim", new NightWatchSlot(WatchPost.KitchenWindow, 10) },
                { "george_burt", new NightWatchSlot(WatchPost.LakePath, 11) },
                { "nancy_ned", new NightWatchSlot(WatchPost.Boathouse, 12) }
            };

            Assert.That(NightWatchRosterPuzzle.IsSolved(nearMiss), Is.False);
            Assert.That(
                NightWatchRosterPuzzle.GetViolatedClueIds(nearMiss),
                Is.EqualTo(new List<string> { "C6_nancy_ned_not_last" }));
        }

        [Test]
        public void SwappingTheEarlyPosts_BreaksKitchenBeforeLakePath()
        {
            Dictionary<string, NightWatchSlot> wrong = new Dictionary<string, NightWatchSlot>
            {
                { "bess_dave", new NightWatchSlot(WatchPost.Dock, 9) },
                { "george_burt", new NightWatchSlot(WatchPost.LakePath, 10) },
                { "nancy_ned", new NightWatchSlot(WatchPost.Boathouse, 11) },
                { "helen_jim", new NightWatchSlot(WatchPost.KitchenWindow, 12) }
            };

            Assert.That(NightWatchRosterPuzzle.IsSolved(wrong), Is.False);
            Assert.That(
                NightWatchRosterPuzzle.GetViolatedClueIds(wrong),
                Does.Contain("C5_kitchen_before_lake_path"));
        }

        [Test]
        public void DuplicateTimes_AreNotComplete()
        {
            Dictionary<string, NightWatchSlot> duplicate = new Dictionary<string, NightWatchSlot>
            {
                { "bess_dave", new NightWatchSlot(WatchPost.KitchenWindow, 9) },
                { "george_burt", new NightWatchSlot(WatchPost.LakePath, 10) },
                { "nancy_ned", new NightWatchSlot(WatchPost.Boathouse, 11) },
                { "helen_jim", new NightWatchSlot(WatchPost.Dock, 11) }
            };

            Assert.That(NightWatchRosterPuzzle.IsComplete(duplicate), Is.False);
            Assert.That(NightWatchRosterPuzzle.IsSolved(duplicate), Is.False);
        }
    }
}
