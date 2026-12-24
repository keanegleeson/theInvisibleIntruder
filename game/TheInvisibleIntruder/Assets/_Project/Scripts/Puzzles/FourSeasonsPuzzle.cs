using System;
using System.Collections.Generic;

namespace TheInvisibleIntruder.Puzzles
{
    public enum FourSeasonsSeason
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }

    public enum FourSeasonsJewel
    {
        Sapphire,
        Emerald,
        Pearl,
        Ruby
    }

    public sealed class FourSeasonsPanel
    {
        public string Id { get; }
        public string DisplayName { get; }
        public FourSeasonsSeason Season { get; }
        public FourSeasonsJewel Jewel { get; }
        public string BorderJewelName { get; }

        public FourSeasonsPanel(string id, string displayName, FourSeasonsSeason season, FourSeasonsJewel jewel, string borderJewelName)
        {
            Id = id;
            DisplayName = displayName;
            Season = season;
            Jewel = jewel;
            BorderJewelName = borderJewelName;
        }
    }

    /// <summary>
    /// Pure logic for "The Four Seasons Window". Placement maps slot index (0=West..3=East)
    /// to a panel index; -1 means the slot is empty.
    /// </summary>
    public sealed class FourSeasonsPuzzle
    {
        public const int SlotCount = 4;

        private readonly FourSeasonsPanel[] _panels;
        private readonly Dictionary<string, FourSeasonsPanel> _byId;

        public IReadOnlyList<FourSeasonsPanel> Panels => _panels;

        public FourSeasonsPuzzle(IEnumerable<FourSeasonsPanel> panels)
        {
            if (panels == null)
            {
                throw new ArgumentNullException(nameof(panels));
            }

            List<FourSeasonsPanel> list = new List<FourSeasonsPanel>(panels);
            if (list.Count != SlotCount)
            {
                throw new ArgumentException("The Four Seasons Window needs exactly four panels.", nameof(panels));
            }

            _panels = list.ToArray();
            _byId = new Dictionary<string, FourSeasonsPanel>(StringComparer.Ordinal);
            foreach (FourSeasonsPanel panel in _panels)
            {
                if (_byId.ContainsKey(panel.Id))
                {
                    throw new ArgumentException("Duplicate panel id: " + panel.Id, nameof(panels));
                }

                _byId.Add(panel.Id, panel);
            }
        }

        public static FourSeasonsPuzzle CreateDefault()
        {
            return new FourSeasonsPuzzle(new[]
            {
                new FourSeasonsPanel("violet", "Violet", FourSeasonsSeason.Spring, FourSeasonsJewel.Emerald, "Emerald"),
                new FourSeasonsPanel("poppy", "Poppy", FourSeasonsSeason.Summer, FourSeasonsJewel.Sapphire, "Sapphire"),
                new FourSeasonsPanel("wheat", "Wheat", FourSeasonsSeason.Autumn, FourSeasonsJewel.Pearl, "Pearl"),
                new FourSeasonsPanel("snowdrop", "Snowdrop", FourSeasonsSeason.Winter, FourSeasonsJewel.Ruby, "Ruby")
            });
        }

        public FourSeasonsPanel GetPanel(string id)
        {
            FourSeasonsPanel panel;
            if (!_byId.TryGetValue(id, out panel))
            {
                throw new KeyNotFoundException("Unknown panel id: " + id);
            }

            return panel;
        }

        public int IndexOf(string id)
        {
            for (int i = 0; i < _panels.Length; i++)
            {
                if (string.Equals(_panels[i].Id, id, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            throw new KeyNotFoundException("Unknown panel id: " + id);
        }

        public bool IsComplete(int[] placement)
        {
            if (placement == null || placement.Length != SlotCount)
            {
                return false;
            }

            bool[] seen = new bool[SlotCount];
            for (int slot = 0; slot < SlotCount; slot++)
            {
                int panel = placement[slot];
                if (panel < 0 || panel >= SlotCount || seen[panel])
                {
                    return false;
                }

                seen[panel] = true;
            }

            return true;
        }

        public bool IsSolved(int[] placement)
        {
            return IsComplete(placement) && GetViolatedClueIds(placement).Count == 0;
        }

        /// <summary>Returns the ids of every plaque constraint the board currently breaks.</summary>
        public List<string> GetViolatedClueIds(int[] placement)
        {
            if (!IsComplete(placement))
            {
                throw new ArgumentException("Placement must contain each of the four panels exactly once.", nameof(placement));
            }

            List<string> violations = new List<string>();
            int[] positionByPanel = new int[SlotCount];
            for (int slot = 0; slot < SlotCount; slot++)
            {
                positionByPanel[placement[slot]] = slot;
            }

            // I. Sapphire keeps the western gate; Snowdrop holds the eastern pane.
            if (_panels[placement[0]].Jewel != FourSeasonsJewel.Sapphire)
            {
                violations.Add("I_sapphire_west");
            }

            if (_panels[placement[3]].Id != "snowdrop")
            {
                violations.Add("I_snowdrop_east");
            }

            // II. Where Poppy blooms, the Wheat stands near, in neighboring panes.
            if (positionByPanel[IndexOf("poppy")] + 1 != positionByPanel[IndexOf("wheat")])
            {
                violations.Add("II_poppy_before_wheat");
            }

            // III. Summer warms the pane before the Pearl; the Poppy is that summer girl.
            if (positionByPanel[IndexOfSeason(FourSeasonsSeason.Summer)] + 1 != positionByPanel[IndexOfJewel(FourSeasonsJewel.Pearl)])
            {
                violations.Add("III_summer_before_pearl");
            }

            if (_panels[IndexOf("poppy")].Season != FourSeasonsSeason.Summer)
            {
                violations.Add("III_poppy_is_summer");
            }

            // IV. Emerald yields to Ruby's light, and Spring wears Violet's colors bright.
            if (positionByPanel[IndexOfJewel(FourSeasonsJewel.Emerald)] + 1 != positionByPanel[IndexOfJewel(FourSeasonsJewel.Ruby)])
            {
                violations.Add("IV_emerald_before_ruby");
            }

            if (_panels[IndexOf("violet")].Season != FourSeasonsSeason.Spring)
            {
                violations.Add("IV_violet_is_spring");
            }

            // V. Winter will not own the Wheat.
            if (_panels[IndexOfSeason(FourSeasonsSeason.Winter)].Id == "wheat")
            {
                violations.Add("V_winter_not_wheat");
            }

            return violations;
        }

        public List<int[]> FindSolutions()
        {
            List<int[]> solutions = new List<int[]>();
            int[] placement = { -1, -1, -1, -1 };
            bool[] used = new bool[SlotCount];
            Build(0, placement, used, solutions);
            return solutions;
        }

        public int CountSolutions()
        {
            return FindSolutions().Count;
        }

        public int[] GetUniqueSolution()
        {
            List<int[]> solutions = FindSolutions();
            if (solutions.Count != 1)
            {
                throw new InvalidOperationException("Expected exactly one solution, found " + solutions.Count + ".");
            }

            return solutions[0];
        }

        private void Build(int slot, int[] placement, bool[] used, List<int[]> solutions)
        {
            if (slot == SlotCount)
            {
                int[] copy = (int[])placement.Clone();
                if (IsSolved(copy))
                {
                    solutions.Add(copy);
                }

                return;
            }

            for (int panel = 0; panel < SlotCount; panel++)
            {
                if (used[panel])
                {
                    continue;
                }

                used[panel] = true;
                placement[slot] = panel;
                Build(slot + 1, placement, used, solutions);
                placement[slot] = -1;
                used[panel] = false;
            }
        }

        private int IndexOfSeason(FourSeasonsSeason season)
        {
            for (int i = 0; i < _panels.Length; i++)
            {
                if (_panels[i].Season == season)
                {
                    return i;
                }
            }

            throw new InvalidOperationException("No panel for season " + season);
        }

        private int IndexOfJewel(FourSeasonsJewel jewel)
        {
            for (int i = 0; i < _panels.Length; i++)
            {
                if (_panels[i].Jewel == jewel)
                {
                    return i;
                }
            }

            throw new InvalidOperationException("No panel for jewel " + jewel);
        }
    }
}
