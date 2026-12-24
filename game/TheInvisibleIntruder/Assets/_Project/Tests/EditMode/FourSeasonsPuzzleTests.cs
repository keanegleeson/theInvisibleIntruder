using System.Collections.Generic;
using NUnit.Framework;
using TheInvisibleIntruder.Puzzles;

namespace TheInvisibleIntruder.Tests
{
    public sealed class FourSeasonsPuzzleTests
    {
        private FourSeasonsPuzzle _puzzle;

        [SetUp]
        public void SetUp()
        {
            _puzzle = FourSeasonsPuzzle.CreateDefault();
        }

        [Test]
        public void DefaultPuzzle_HasExactlyOneSolution()
        {
            Assert.That(_puzzle.CountSolutions(), Is.EqualTo(1));
        }

        [Test]
        public void UniqueSolution_MatchesThePlaque()
        {
            int[] solution = _puzzle.GetUniqueSolution();
            string order = string.Join(",", System.Array.ConvertAll(solution, index => _puzzle.Panels[index].Id));
            Assert.That(order, Is.EqualTo("poppy,wheat,violet,snowdrop"));
            Assert.That(_puzzle.IsSolved(solution), Is.True);
            Assert.That(_puzzle.GetViolatedClueIds(solution), Is.Empty);
        }

        [Test]
        public void SwappingTheMiddlePanels_IsRejected()
        {
            int[] wrong =
            {
                _puzzle.IndexOf("poppy"),
                _puzzle.IndexOf("violet"),
                _puzzle.IndexOf("wheat"),
                _puzzle.IndexOf("snowdrop")
            };

            Assert.That(_puzzle.IsSolved(wrong), Is.False);
            Assert.That(_puzzle.GetViolatedClueIds(wrong), Is.Not.Empty);
        }

        [Test]
        public void NaturalSeasonOrder_IsRejected()
        {
            // The obvious West-to-East Spring/Summer/Autumn/Winter order does not satisfy the plaque.
            int[] wrong =
            {
                _puzzle.IndexOf("violet"),
                _puzzle.IndexOf("poppy"),
                _puzzle.IndexOf("wheat"),
                _puzzle.IndexOf("snowdrop")
            };

            Assert.That(_puzzle.IsSolved(wrong), Is.False);
            List<string> violations = _puzzle.GetViolatedClueIds(wrong);
            Assert.That(violations, Does.Contain("I_sapphire_west"));
            Assert.That(violations, Does.Contain("IV_emerald_before_ruby"));
        }

        [Test]
        public void IncompletePlacement_IsNotSolved()
        {
            int[] partial = { _puzzle.IndexOf("poppy"), -1, -1, -1 };
            Assert.That(_puzzle.IsSolved(partial), Is.False);
        }

        [Test]
        public void PanelLookup_ReturnsCanonicalAttributes()
        {
            FourSeasonsPanel poppy = _puzzle.GetPanel("poppy");
            Assert.That(poppy.Season, Is.EqualTo(FourSeasonsSeason.Summer));
            Assert.That(poppy.Jewel, Is.EqualTo(FourSeasonsJewel.Sapphire));

            FourSeasonsPanel snowdrop = _puzzle.GetPanel("snowdrop");
            Assert.That(snowdrop.Season, Is.EqualTo(FourSeasonsSeason.Winter));
            Assert.That(snowdrop.Jewel, Is.EqualTo(FourSeasonsJewel.Ruby));
        }
    }
}
