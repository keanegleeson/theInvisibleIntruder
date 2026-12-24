using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TheInvisibleIntruder.Core;
using TheInvisibleIntruder.Puzzles;
using TheInvisibleIntruder.UI;

namespace TheInvisibleIntruder.Screens
{
    /// <summary>
    /// Night Watch Roster: a 4x4x4 logic-grid puzzle assigning each companion pair a lake post and a start hour.
    /// </summary>
    public sealed class NightWatchScreen
    {
        private static readonly string[] PairNames = { "Bess & Dave", "George & Burt", "Nancy & Ned", "Helen & Jim" };
        private static readonly string[] PairSubs = { "The early birds", "The lake-path pair", "The boathouse duo", "The midnight relief" };
        private static readonly string[] PostNames = { "Kitchen Window", "Lake Path", "Boathouse", "Dock" };
        private static readonly int[] Hours = { 9, 10, 11, 12 };

        private static readonly string[] Clues =
        {
            "1.  Bess & Dave take the earliest watch — 9:00.",
            "2.  George & Burt watch from the Lake Path.",
            "3.  Nancy & Ned are assigned to the Boathouse.",
            "4.  The Boathouse watch begins one hour after George & Burt's watch.",
            "5.  The Kitchen Window watch is immediately followed by the Lake Path watch.",
            "6.  Nancy & Ned do not take the last watch (12:00); they must be off the lake by midnight."
        };

        private readonly GameRoot _app;
        private readonly int[] _posts = { -1, -1, -1, -1 };
        private readonly int[] _hours = { 0, 0, 0, 0 };
        private string _feedback = "";
        private bool _feedbackGood = true;
        private string _tip;

        public NightWatchScreen(GameRoot app)
        {
            _app = app;
            _tip = "Use the arrows to assign every pair one post and one start time. Check tests the whole roster against all six clues.";

            for (int i = 0; i < 4; i++)
            {
                string post = app.State.watchPosts != null && i < app.State.watchPosts.Length ? app.State.watchPosts[i] : "";
                for (int p = 0; p < PostNames.Length; p++)
                {
                    if (post == PostNames[p])
                    {
                        _posts[i] = p;
                    }
                }

                int hour = app.State.watchHours != null && i < app.State.watchHours.Length ? app.State.watchHours[i] : 0;
                for (int h = 0; h < Hours.Length; h++)
                {
                    if (hour == Hours[h])
                    {
                        _hours[i] = hour;
                    }
                }
            }

            if (app.State.watchSolved)
            {
                SetFeedback("Solved roster restored. Change any assignment and press Check to test it again.", true);
            }
            else
            {
                SetFeedback("Every pair needs one post and one start time before the roster can be checked.", true);
            }

            Build();
        }

        private static string HourLabel(int hour)
        {
            switch (hour)
            {
                case 9:
                    return "9:00 PM";
                case 10:
                    return "10:00 PM";
                case 11:
                    return "11:00 PM";
                case 12:
                    return "12:00 midnight";
                default:
                    return "— choose time —";
            }
        }

        private static int NextHour(int hour)
        {
            switch (hour)
            {
                case 0:
                    return 9;
                case 9:
                    return 10;
                case 10:
                    return 11;
                case 11:
                    return 12;
                default:
                    return 0;
            }
        }

        private static int PrevHour(int hour)
        {
            switch (hour)
            {
                case 0:
                    return 12;
                case 9:
                    return 0;
                case 10:
                    return 9;
                case 11:
                    return 10;
                default:
                    return 11;
            }
        }

        private void SetFeedback(string text, bool good)
        {
            _feedback = text;
            _feedbackGood = good;
        }

        private void Rebuild()
        {
            Ui.DestroyChildren(_app.ScreenLayer);
            Build();
        }

        private void SaveRoster()
        {
            for (int i = 0; i < 4; i++)
            {
                _app.State.watchPosts[i] = _posts[i] >= 0 ? PostNames[_posts[i]] : "";
                _app.State.watchHours[i] = _hours[i];
            }

            _app.Save();
        }

        private void Build()
        {
            Ui.Background(_app.ScreenLayer, "WatchBackdrop", Art.Backdrop("shore"));
            Ui.Box(_app.ScreenLayer, "WatchShade", 0, 0, 1920, 1080, new Color(0.025f, 0.06f, 0.075f, 0.84f), false, false);

            Ui.Button(_app.ScreenLayer, "Back to Camp", 36, 30, 230, 54, () => _app.EnterHub("lake"), new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 20, true);
            Ui.CenteredLabel(_app.ScreenLayer, "WatchKicker", "LAKE SHORE  ·  AFTER SUPPER", 0, 22, 1920, 28, 18, Ui.Amber, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "WatchTitle", "Night Watch Roster", 0, 48, 1920, 64, 52, Ui.Cream, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "WatchSub", "Four pairs, four posts, four start times. Assign the watches so that every witness clue holds.", 0, 114, 1920, 34, 22, new Color(0.74f, 0.84f, 0.8f, 1f));

            BuildRoster();
            BuildClues();
        }

        private void BuildRoster()
        {
            RectTransform card = Ui.Box(_app.ScreenLayer, "RosterCard", 70, 176, 1140, 760, new Color(0.97f, 0.95f, 0.89f, 1f), true, true);
            Ui.Box(card, "RosterAccent", 0, 0, 1140, 8, Ui.Amber, false, false);

            Ui.Label(card, "ColPair", "PAIR", 54, 30, 250, 26, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "ColPost", "WATCH POST", 350, 30, 300, 26, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "ColTime", "START TIME", 760, 30, 300, 26, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);

            for (int i = 0; i < 4; i++)
            {
                int row = i;
                RectTransform rowBox = Ui.Box(card, "Row" + i, 30, 66 + i * 144, 1080, 130, new Color(0.92f, 0.89f, 0.81f, 1f), true, false);

                Ui.Label(rowBox, "PairName", PairNames[i], 24, 30, 250, 34, 25, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(rowBox, "PairSub", PairSubs[i], 24, 66, 250, 26, 16, Ui.Muted, TextAnchor.MiddleLeft, FontStyle.Italic);

                Ui.Button(rowBox, "<", 280, 37, 56, 58, () =>
                {
                    _posts[row] = _posts[row] <= -1 ? 3 : _posts[row] - 1;
                    SaveRoster();
                    Rebuild();
                }, new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 26, true);

                RectTransform postBox = Ui.Box(rowBox, "PostValue", 342, 37, 260, 58, _posts[i] >= 0 ? new Color(0.82f, 0.88f, 0.86f, 1f) : new Color(0.85f, 0.82f, 0.75f, 1f), true, false);
                Ui.CenteredLabel(postBox, "PostText", _posts[i] >= 0 ? PostNames[_posts[i]] : "— choose post —", 6, 0, 248, 58, 20, _posts[i] >= 0 ? Ui.Ink : Ui.Muted, FontStyle.Bold);

                Ui.Button(rowBox, ">", 608, 37, 56, 58, () =>
                {
                    _posts[row] = _posts[row] >= 3 ? -1 : _posts[row] + 1;
                    SaveRoster();
                    Rebuild();
                }, new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 26, true);

                Ui.Button(rowBox, "<", 704, 37, 56, 58, () =>
                {
                    _hours[row] = PrevHour(_hours[row]);
                    SaveRoster();
                    Rebuild();
                }, new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 26, true);

                RectTransform hourBox = Ui.Box(rowBox, "HourValue", 766, 37, 212, 58, _hours[i] > 0 ? new Color(0.93f, 0.86f, 0.74f, 1f) : new Color(0.85f, 0.82f, 0.75f, 1f), true, false);
                Ui.CenteredLabel(hourBox, "HourText", HourLabel(_hours[i]), 4, 0, 204, 58, 19, _hours[i] > 0 ? Ui.Ink : Ui.Muted, FontStyle.Bold);

                Ui.Button(rowBox, ">", 984, 37, 56, 58, () =>
                {
                    _hours[row] = NextHour(_hours[row]);
                    SaveRoster();
                    Rebuild();
                }, new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 26, true);
            }

            Ui.Button(card, "Check the Roster", 30, 666, 300, 62, OnCheck, Ui.Amber, Ui.Ink, 23, true);
            Ui.Button(card, "Clear", 346, 666, 150, 62, OnClear, new Color(0.86f, 0.83f, 0.76f, 1f), Ui.Ink, 21, true);
            Ui.Button(card, "Hint", 512, 666, 150, 62, OnHint, new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 21, true);

            Color captionColor = _feedbackGood ? new Color(0.80f, 0.90f, 0.84f, 1f) : new Color(1f, 0.76f, 0.5f, 1f);
            Ui.Label(_app.ScreenLayer, "WatchFeedback", _feedback, 70, 946, 1140, 56, 21, captionColor, TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        private void BuildClues()
        {
            RectTransform card = Ui.Box(_app.ScreenLayer, "ClueCard", 1240, 176, 610, 600, new Color(0.05f, 0.12f, 0.135f, 0.94f), true, false);
            Ui.Box(card, "ClueAccent", 0, 0, 610, 6, new Color(0.85f, 0.62f, 0.3f, 0.8f), false, false);
            Ui.Label(card, "ClueKicker", "WITNESS CLUES", 34, 24, 500, 24, 15, Ui.Amber, TextAnchor.MiddleLeft, FontStyle.Bold);

            for (int i = 0; i < Clues.Length; i++)
            {
                float y = 64 + i * 86;
                Ui.Label(card, "ClueNum" + i, Clues[i].Substring(0, 2), 34, y, 40, 30, 20, Ui.AmberLight, TextAnchor.UpperLeft, FontStyle.Bold);
                Ui.Label(card, "ClueText" + i, Clues[i].Substring(3), 80, y, 500, 76, 20, Ui.Cream, TextAnchor.UpperLeft);
            }

            RectTransform tip = Ui.Box(_app.ScreenLayer, "TipCard", 1240, 796, 610, 140, new Color(0.97f, 0.95f, 0.89f, 1f), true, false);
            Ui.Label(tip, "TipKicker", "ROSTER TIP", 28, 16, 500, 22, 14, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(tip, "TipText", _tip, 28, 44, 554, 86, 17, Ui.Ink, TextAnchor.UpperLeft);
        }

        private void OnClear()
        {
            for (int i = 0; i < 4; i++)
            {
                _posts[i] = -1;
                _hours[i] = 0;
            }

            _feedbackGood = true;
            _feedback = "Roster cleared. Start with the clues that name a pair outright.";
            SaveRoster();
            Rebuild();
        }

        private void OnHint()
        {
            string[] tiers = GameContent.HintTiers(_app.State);
            _tip = tiers[1];
            _app.State.hintsUsed++;
            _app.Save();
            Rebuild();
        }

        private void OnCheck()
        {
            for (int i = 0; i < 4; i++)
            {
                if (_posts[i] < 0 || _hours[i] == 0)
                {
                    SetFeedback("Not yet — every pair needs both a watch post and a start time.", false);
                    Rebuild();
                    return;
                }
            }

            for (int i = 0; i < 4; i++)
            {
                for (int j = i + 1; j < 4; j++)
                {
                    if (_posts[i] == _posts[j] || _hours[i] == _hours[j])
                    {
                        SetFeedback("Two pairs cannot share a post or a start time. Give every pair its own post and hour.", false);
                        Rebuild();
                        return;
                    }
                }
            }

            Dictionary<string, NightWatchSlot> assignment = new Dictionary<string, NightWatchSlot>();
            for (int i = 0; i < 4; i++)
            {
                WatchPost post = (WatchPost)_posts[i];
                assignment[NightWatchRosterPuzzle.PairIds[i]] = new NightWatchSlot(post, _hours[i]);
            }

            if (NightWatchRosterPuzzle.IsSolved(assignment))
            {
                SaveRoster();
                _app.CompleteNightWatch(_posts, _hours);
                return;
            }

            List<string> violations = NightWatchRosterPuzzle.GetViolatedClueIds(assignment);
            List<string> numbers = new List<string>();
            foreach (string id in violations)
            {
                string numeral = id.Substring(1, 1);
                if (!numbers.Contains(numeral))
                {
                    numbers.Add(numeral);
                }
            }

            SetFeedback("Not yet — the roster breaks witness clue" + (numbers.Count > 1 ? "s " : " ") + string.Join(", ", numbers) + ".", false);
            Rebuild();
        }
    }
}
