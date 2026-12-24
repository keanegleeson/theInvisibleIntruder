using System;
using System.Collections.Generic;

namespace TheInvisibleIntruder.Core
{
    /// <summary>
    /// Every persistent fact about the player's run. Public fields only so Unity's JsonUtility can round-trip it.
    /// </summary>
    [Serializable]
    public sealed class GameState
    {
        public int schemaVersion = 1;
        public string savedAtUtc = "";
        public string currentStoryNodeId = "";
        public bool storyActive;
        public string hubTab = "office";
        public int hintsUsed;

        public List<string> flags = new List<string>();
        public List<string> evidenceIds = new List<string>();
        public List<string> fieldNoteIds = new List<string>();
        public List<string> kitchenNoteIds = new List<string>();

        // Four Seasons Window
        public bool panelsFound;
        public int[] windowPlacement = { -1, -1, -1, -1 };
        public bool windowSolved;
        public int windowHintsUsed;

        // Night Watch roster, in NightWatchRosterPuzzle.PairIds order:
        // bess_dave, george_burt, nancy_ned, helen_jim
        public string[] watchPosts = { "", "", "", "" };
        public int[] watchHours = { 0, 0, 0, 0 };
        public bool watchSolved;

        // Kitchen and case
        public bool kitchenDone;
        public bool caseSolved;
        public bool endingSeen;

        // Relationship warmth: changes dialogue flavor, never the ending.
        public int warmth;

        public bool HasFlag(string flag)
        {
            return !string.IsNullOrEmpty(flag) && flags.Contains(flag);
        }

        public void AddFlag(string flag)
        {
            if (!string.IsNullOrEmpty(flag) && !flags.Contains(flag))
            {
                flags.Add(flag);
            }
        }

        public void RemoveFlag(string flag)
        {
            if (!string.IsNullOrEmpty(flag))
            {
                flags.Remove(flag);
            }
        }

        public bool HasEvidence(string id)
        {
            return !string.IsNullOrEmpty(id) && evidenceIds.Contains(id);
        }

        public bool AddEvidence(string id)
        {
            if (string.IsNullOrEmpty(id) || evidenceIds.Contains(id))
            {
                return false;
            }

            evidenceIds.Add(id);
            return true;
        }

        public bool AddFieldNote(string id)
        {
            if (string.IsNullOrEmpty(id) || fieldNoteIds.Contains(id))
            {
                return false;
            }

            fieldNoteIds.Add(id);
            return true;
        }

        public bool AddKitchenNote(string id)
        {
            if (string.IsNullOrEmpty(id) || kitchenNoteIds.Contains(id))
            {
                return false;
            }

            kitchenNoteIds.Add(id);
            return true;
        }

        public bool IsPuzzlePrerequisitesForWatch()
        {
            return HasFlag("met_lena") && HasFlag("met_elias") && HasFlag("panels_found") && HasFlag("cleat_found");
        }
    }
}
