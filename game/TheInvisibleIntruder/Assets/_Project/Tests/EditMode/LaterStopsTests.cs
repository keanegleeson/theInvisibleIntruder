using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheInvisibleIntruder.Exploration;

namespace TheInvisibleIntruder.Tests
{
    /// <summary>Puzzles for stops that are written but not yet built.</summary>
    public sealed class LaterStopsTests
    {
        [Test]
        public void SignalLog_HasExactlyOneAnswer()
        {
            AssertOneAnswer(StopFour.SignalLog);
        }

        [Test]
        public void FiveHaunts_HasExactlyOneAnswer()
        {
            AssertOneAnswer(StopFive.FiveHaunts);
        }

        [Test]
        public void PipesAndPulleys_FollowTheRealRules()
        {
            Assert.That(StopFour.PipeNote(.5f), Is.EqualTo(2f * StopFour.PipeNote(1f)).Within(.01f));
            Assert.That(StopFour.Pull(200f, 4), Is.EqualTo(50f));
        }

        private static void AssertOneAnswer(GridPuzzle puzzle)
        {
            List<int[]> orders = Permute(new int[0], Enumerable.Range(0, puzzle.Slots.Length).ToArray()).ToList();
            int answers = 0;
            foreach (int[] first in orders)
            {
                foreach (int[] second in orders)
                {
                    Dictionary<string, int> at = new Dictionary<string, int>();
                    for (int slot = 0; slot < puzzle.Slots.Length; slot++)
                    {
                        at[puzzle.First[first[slot]]] = slot;
                        at[puzzle.Second[second[slot]]] = slot;
                    }

                    if (puzzle.Rules.All(r => r.Test(at)))
                    {
                        answers++;
                        Assert.That(first, Is.EqualTo(puzzle.FirstAnswer));
                        Assert.That(second, Is.EqualTo(puzzle.SecondAnswer));
                    }
                }
            }

            Assert.That(answers, Is.EqualTo(1), puzzle.Title);
        }

        private static IEnumerable<int[]> Permute(int[] chosen, int[] rest)
        {
            return rest.Length == 0 ? new[] { chosen } : rest.SelectMany(n => Permute(chosen.Concat(new[] { n }).ToArray(), rest.Where(r => r != n).ToArray()));
        }
    }
}
