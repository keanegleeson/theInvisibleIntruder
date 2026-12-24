using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TheInvisibleIntruder.Core;
using TheInvisibleIntruder.UI;

namespace TheInvisibleIntruder.Screens
{
    /// <summary>
    /// The Case Board: the player explains How, Who, and What in their own reasoning.
    /// No guessing penalty — wrong combinations explain what still doesn't fit.
    /// </summary>
    public sealed class CaseBoardScreen
    {
        private static readonly string[] ColumnTitles = { "HOW", "WHO", "WHAT" };
        private static readonly string[] ColumnPrompts =
        {
            "How did the empty canoe move across the lake?",
            "Who is behind the 'Invisible Intruder'?",
            "What is the scheme really about?"
        };

        private static readonly string[][] Options =
        {
            new[]
            {
                "A freshwater octopus really did pull the canoe out into the lake.",
                "A submerged tow rig and motor pulled the empty canoe while a rubber octopus on a wire frame played the lake monster.",
                "The wind and the current carried the canoe away by chance."
            },
            new[]
            {
                "Lena Hart staged the hauntings herself to drum up publicity for the camp.",
                "Wilbur Prizer acted alone, hoping to buy the camp cheaply for the shell trade.",
                "A buyer tied to Prizer & Son Shells, using the offer's service ways and the hidden passages to move shells unseen."
            },
            new[]
            {
                "To scare Lena into selling cheap — and to hide a shell-forgery and passage scheme behind the hauntings.",
                "A practical joke on the campers that got out of hand.",
                "A hunt for buried treasure left behind by Lena's grandmother."
            }
        };

        private static readonly int[] Correct = { 1, 2, 0 };

        private readonly GameRoot _app;
        private readonly int[] _choices = { -1, -1, -1 };
        private string _feedback = "";
        private bool _feedbackGood = true;

        public CaseBoardScreen(GameRoot app)
        {
            _app = app;
            _feedback = "Choose one answer for each question, then present the case.";
            Build();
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

        private void Build()
        {
            Ui.Background(_app.ScreenLayer, "CaseBackdrop", Art.Backdrop("office_solved"));
            Ui.Box(_app.ScreenLayer, "CaseShade", 0, 0, 1920, 1080, new Color(0.025f, 0.055f, 0.07f, 0.86f), false, false);

            Ui.Button(_app.ScreenLayer, "Back to Camp", 36, 30, 230, 54, () => _app.EnterHub("lake"), new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 20, true);
            Ui.CenteredLabel(_app.ScreenLayer, "CaseKicker", "THE CASE BOARD  ·  PINE GROVE CAMP", 0, 22, 1920, 28, 18, Ui.Amber, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "CaseTitle", "Name How, Who, and What", 0, 48, 1920, 64, 52, Ui.Cream, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "CaseSub", "Explain the trick with evidence. A story the sheriff can test has to account for every clue.", 0, 114, 1920, 34, 22, new Color(0.74f, 0.84f, 0.8f, 1f));

            for (int c = 0; c < 3; c++)
            {
                int column = c;
                float x = 70 + c * 600;
                RectTransform card = Ui.Box(_app.ScreenLayer, "Column" + c, x, 176, 580, 684, new Color(0.97f, 0.95f, 0.89f, 1f), true, false);
                Ui.Box(card, "ColAccent", 0, 0, 580, 8, Ui.Amber, false, false);
                Ui.Label(card, "ColTitle", ColumnTitles[c], 30, 24, 520, 26, 16, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(card, "ColPrompt", ColumnPrompts[c], 30, 56, 520, 66, 24, Ui.Ink, TextAnchor.UpperLeft, FontStyle.Bold);

                for (int o = 0; o < 3; o++)
                {
                    int option = o;
                    bool selected = _choices[c] == o;
                    Color bg = selected ? new Color(0.12f, 0.32f, 0.34f, 1f) : new Color(0.91f, 0.88f, 0.80f, 1f);
                    Color fg = selected ? Ui.Cream : Ui.Ink;
                    Ui.Button(card, Options[c][o], 30, 140 + o * 168, 520, 148, () =>
                    {
                        _choices[column] = option;
                        SetFeedback("Answer noted. When all three fit the evidence, present the case.", true);
                        Rebuild();
                    }, bg, fg, 19, false, TextAnchor.MiddleLeft);
                }
            }

            Ui.Button(_app.ScreenLayer, "Present the Case", 70, 898, 330, 64, OnPresent, Ui.Amber, Ui.Ink, 23, true);
            Ui.Button(_app.ScreenLayer, "Clear", 416, 898, 150, 64, () =>
            {
                _choices[0] = -1;
                _choices[1] = -1;
                _choices[2] = -1;
                SetFeedback("The board is clear. Choose one answer for each question.", true);
                Rebuild();
            }, new Color(0.86f, 0.83f, 0.76f, 1f), Ui.Ink, 21, true);
            Ui.Button(_app.ScreenLayer, "Open Journal", 582, 898, 230, 64, () => _app.OpenJournal("evidence"), new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 21, true);

            Color fgColor = _feedbackGood ? new Color(0.80f, 0.90f, 0.84f, 1f) : new Color(1f, 0.76f, 0.5f, 1f);
            Ui.Label(_app.ScreenLayer, "CaseFeedback", _feedback, 840, 898, 1010, 64, 21, fgColor, TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        private void OnPresent()
        {
            List<string> missing = new List<string>();
            List<string> wrong = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                if (_choices[i] < 0)
                {
                    missing.Add(ColumnTitles[i]);
                }
                else if (_choices[i] != Correct[i])
                {
                    wrong.Add(ColumnTitles[i]);
                }
            }

            if (missing.Count > 0)
            {
                SetFeedback("The case is incomplete — answer: " + string.Join(", ", missing) + ".", false);
                Rebuild();
                return;
            }

            if (wrong.Count > 0)
            {
                SetFeedback("Not yet. The evidence doesn't support your answer for: " + string.Join(", ", wrong) + ". Re-read the Journal and try again.", false);
                Rebuild();
                return;
            }

            _app.CompleteCaseBoard();
        }
    }
}
