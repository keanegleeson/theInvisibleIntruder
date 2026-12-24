using System;
using System.Collections.Generic;

namespace TheInvisibleIntruder.Puzzles
{
    public enum WatchPost
    {
        KitchenWindow,
        LakePath,
        Boathouse,
        Dock
    }

    public struct NightWatchSlot
    {
        public WatchPost Post;
        public int StartHour; // 9, 10, 11 or 12 (midnight)

        public NightWatchSlot(WatchPost post, int startHour)
        {
            Post = post;
            StartHour = startHour;
        }
    }

    /// <summary>
    /// Pure logic for the Pine Grove Night Watch roster. Each pair gets one unique post and one unique start hour.
    /// </summary>
    public sealed class NightWatchRosterPuzzle
    {
        public const int FirstHour = 9;
        public const int LastHour = 12;

        public static readonly string[] PairIds =
        {
            "bess_dave",
            "george_burt",
            "nancy_ned",
            "helen_jim"
        };

        private static readonly int[] Hours = { 9, 10, 11, 12 };
        private static readonly WatchPost[] Posts =
        {
            WatchPost.KitchenWindow,
            WatchPost.LakePath,
            WatchPost.Boathouse,
            WatchPost.Dock
        };

        public static int CountSolutions()
        {
            return FindSolutions().Count;
        }

        public static List<Dictionary<string, NightWatchSlot>> FindSolutions()
        {
            List<Dictionary<string, NightWatchSlot>> solutions = new List<Dictionary<string, NightWatchSlot>>();
            foreach (int[] hourOrder in Permutations(Hours))
            {
                foreach (WatchPost[] postOrder in Permutations(Posts))
                {
                    Dictionary<string, NightWatchSlot> assignment = new Dictionary<string, NightWatchSlot>(StringComparer.Ordinal);
                    for (int i = 0; i < PairIds.Length; i++)
                    {
                        assignment[PairIds[i]] = new NightWatchSlot(postOrder[i], hourOrder[i]);
                    }

                    if (IsSolved(assignment))
                    {
                        solutions.Add(assignment);
                    }
                }
            }

            return solutions;
        }

        public static Dictionary<string, NightWatchSlot> GetUniqueSolution()
        {
            List<Dictionary<string, NightWatchSlot>> solutions = FindSolutions();
            if (solutions.Count != 1)
            {
                throw new InvalidOperationException("Expected exactly one Night Watch roster, found " + solutions.Count + ".");
            }

            return solutions[0];
        }

        public static bool IsComplete(IReadOnlyDictionary<string, NightWatchSlot> assignment)
        {
            if (assignment == null || assignment.Count != PairIds.Length)
            {
                return false;
            }

            HashSet<WatchPost> usedPosts = new HashSet<WatchPost>();
            HashSet<int> usedHours = new HashSet<int>();
            foreach (string pairId in PairIds)
            {
                NightWatchSlot slot;
                if (!assignment.TryGetValue(pairId, out slot))
                {
                    return false;
                }

                if (slot.StartHour < FirstHour || slot.StartHour > LastHour)
                {
                    return false;
                }

                if (!usedPosts.Add(slot.Post) || !usedHours.Add(slot.StartHour))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsSolved(IReadOnlyDictionary<string, NightWatchSlot> assignment)
        {
            return IsComplete(assignment) && GetViolatedClueIds(assignment).Count == 0;
        }

        /// <summary>Returns the ids of every clue the roster currently breaks.</summary>
        public static List<string> GetViolatedClueIds(IReadOnlyDictionary<string, NightWatchSlot> assignment)
        {
            if (!IsComplete(assignment))
            {
                throw new ArgumentException("Roster must assign every pair a unique post and start hour.", nameof(assignment));
            }

            List<string> violations = new List<string>();

            NightWatchSlot bessDave = assignment["bess_dave"];
            NightWatchSlot georgeBurt = assignment["george_burt"];
            NightWatchSlot nancyNed = assignment["nancy_ned"];

            // 1. Bess & Dave take the earliest watch, 9:00.
            if (bessDave.StartHour != 9)
            {
                violations.Add("C1_bess_dave_nine");
            }

            // 2. George & Burt watch from the Lake Path.
            if (georgeBurt.Post != WatchPost.LakePath)
            {
                violations.Add("C2_george_burt_lake_path");
            }

            // 3. Nancy & Ned are assigned to the Boathouse.
            if (nancyNed.Post != WatchPost.Boathouse)
            {
                violations.Add("C3_nancy_ned_boathouse");
            }

            // 4. The Boathouse watch begins one hour after George & Burt's watch.
            if (nancyNed.StartHour != georgeBurt.StartHour + 1)
            {
                violations.Add("C4_boathouse_after_george_burt");
            }

            // 5. The Kitchen Window watch is immediately followed by the Lake Path watch.
            int kitchenHour = HourAtPost(assignment, WatchPost.KitchenWindow);
            int lakePathHour = HourAtPost(assignment, WatchPost.LakePath);
            if (kitchenHour + 1 != lakePathHour)
            {
                violations.Add("C5_kitchen_before_lake_path");
            }

            // 6. Nancy & Ned do not take the last watch.
            if (nancyNed.StartHour == 12)
            {
                violations.Add("C6_nancy_ned_not_last");
            }

            return violations;
        }

        private static int HourAtPost(IReadOnlyDictionary<string, NightWatchSlot> assignment, WatchPost post)
        {
            foreach (string pairId in PairIds)
            {
                if (assignment[pairId].Post == post)
                {
                    return assignment[pairId].StartHour;
                }
            }

            throw new InvalidOperationException("No pair is assigned to post " + post);
        }

        private static List<T[]> Permutations<T>(T[] source)
        {
            List<T[]> results = new List<T[]>();
            BuildPermutations(source, 0, results);
            return results;
        }

        private static void BuildPermutations<T>(T[] source, int index, List<T[]> results)
        {
            if (index == source.Length - 1)
            {
                results.Add((T[])source.Clone());
                return;
            }

            for (int i = index; i < source.Length; i++)
            {
                T temp = source[index];
                source[index] = source[i];
                source[i] = temp;

                BuildPermutations(source, index + 1, results);

                temp = source[index];
                source[index] = source[i];
                source[i] = temp;
            }
        }
    }
}
