using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TheInvisibleIntruder.Core;
using TheInvisibleIntruder.Puzzles;
using TheInvisibleIntruder.UI;

namespace TheInvisibleIntruder.Screens
{
    /// <summary>
    /// The Four Seasons Window: an original Art Nouveau / Mucha-inspired stained-glass logic puzzle.
    /// Four panels are placed West to East so that every line of the brass plaque holds.
    /// </summary>
    public sealed class FourSeasonsScreen
    {
        private static readonly string[] SlotLabels = { "WEST PANE", "SECOND PANE", "THIRD PANE", "EAST PANE" };

        private static readonly string[] ClueLines =
        {
            "I.  Sapphire keeps the western gate;\n     Snowdrop holds the eastern pane.",
            "II.  Where Poppy blooms, the Wheat stands near,\n     in neighboring panes without a fear.",
            "III.  Summer warms the pane before the Pearl;\n     the Poppy is that summer girl.",
            "IV.  Emerald yields to Ruby's light,\n     and Spring wears Violet's colors bright.",
            "V.  Winter will not own the Wheat."
        };

        private static readonly string[] HintTexts =
        {
            "Start with the two anchors in clue I: Sapphire at the West pane and Snowdrop at the East. Clues III and IV tie Poppy to Summer, Violet to Spring, and Pearl to the pane right after Summer.",
            "Test Emerald in the second pane. Clue IV then forces Pearl into the fourth pane, which pushes Poppy to the third and Wheat to the fourth — two panels in one pane. So Emerald cannot be second.",
            "Emerald is third and Ruby fourth, so Pearl is second. Clues I and III put Poppy (Summer, Sapphire) first and Wheat (Pearl) second. Clue V forbids Winter from being Wheat, so Snowdrop is Winter in the East and Violet is Spring in the third pane."
        };

        private readonly GameRoot _app;
        private readonly FourSeasonsPuzzle _puzzle;
        private readonly bool _review;
        private readonly int[] _placement = { -1, -1, -1, -1 };
        private int _selected = -1;
        private int _hintLevel;
        private string _feedback = "";
        private bool _feedbackGood;

        public FourSeasonsScreen(GameRoot app, bool review)
        {
            _app = app;
            _puzzle = FourSeasonsPuzzle.CreateDefault();
            _review = review;

            int[] saved = app.State.windowPlacement;
            if (review || app.State.windowSolved)
            {
                int[] solved = app.State.windowSolved ? saved : _puzzle.GetUniqueSolution();
                if (_puzzle.IsSolved(solved))
                {
                    for (int i = 0; i < 4; i++)
                    {
                        _placement[i] = solved[i];
                    }
                }
                else
                {
                    int[] unique = _puzzle.GetUniqueSolution();
                    for (int i = 0; i < 4; i++)
                    {
                        _placement[i] = unique[i];
                    }
                }
            }
            else if (saved != null && saved.Length == 4)
            {
                bool[] used = new bool[4];
                bool valid = true;
                for (int i = 0; i < 4; i++)
                {
                    int p = saved[i];
                    if (p >= 0 && p < 4)
                    {
                        if (used[p])
                        {
                            valid = false;
                            break;
                        }

                        used[p] = true;
                    }
                    else if (p != -1)
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        _placement[i] = saved[i];
                    }
                }
            }

            if (_review)
            {
                _feedback = "The window is whole. Behind the Winter pane, an 1890s service-passage plan waits in your Journal.";
                _feedbackGood = true;
            }
            else
            {
                _feedback = "Select a panel from the tray, then choose its pane in the window.";
                _feedbackGood = true;
            }

            Build();
        }

        private void Rebuild()
        {
            Ui.DestroyChildren(_app.ScreenLayer);
            Build();
        }

        private void SyncAndSave()
        {
            for (int i = 0; i < 4; i++)
            {
                _app.State.windowPlacement[i] = _placement[i];
            }

            _app.Save();
        }

        private void SetFeedback(string text, bool good)
        {
            _feedback = text;
            _feedbackGood = good;
        }

        private void Build()
        {
            Ui.Background(_app.ScreenLayer, "WindowBackdrop", Art.Backdrop("office"));
            Ui.Box(_app.ScreenLayer, "WindowShade", 0, 0, 1920, 1080, new Color(0.025f, 0.06f, 0.07f, 0.82f), false, false);

            Ui.Button(_app.ScreenLayer, "Back to Camp", 36, 30, 230, 54, () => _app.EnterHub("office"), new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 20, true);
            Ui.CenteredLabel(_app.ScreenLayer, "WindowKicker", "DINING PORCH  ·  ART NOUVEAU TRANSOM", 0, 22, 1920, 28, 18, Ui.Amber, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "WindowTitle", "The Four Seasons Window", 0, 48, 1920, 64, 52, Ui.Cream, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "WindowSub", "Four panels, four panes, five lines of brass. Fit them so every line of the plaque holds true.", 0, 114, 1920, 34, 22, new Color(0.74f, 0.84f, 0.8f, 1f));

            BuildWindowFrame();
            BuildTray();
            BuildPlaqueAndControls();
        }

        private void BuildWindowFrame()
        {
            RectTransform frame = Ui.Box(_app.ScreenLayer, "WindowFrame", 110, 180, 920, 360, new Color(0.06f, 0.11f, 0.12f, 0.95f), true, false);
            Ui.Box(frame, "FrameGold", 0, 0, 920, 3, new Color(0.85f, 0.62f, 0.3f, 0.6f), false, false);

            for (int slot = 0; slot < 4; slot++)
            {
                int captured = slot;
                float x = 22 + slot * 222;
                Ui.Label(frame, "SlotLabel" + slot, SlotLabels[slot], x, 14, 188, 24, 14, Ui.AmberLight, TextAnchor.MiddleCenter, FontStyle.Bold);

                int panelIndex = _placement[slot];
                Color slotBg = panelIndex >= 0 ? new Color(0.10f, 0.18f, 0.19f, 1f)
                    : _selected >= 0 && !_review ? new Color(0.20f, 0.34f, 0.34f, 1f)
                    : new Color(0.10f, 0.17f, 0.18f, 1f);
                Button slotButton = Ui.Button(frame, panelIndex >= 0 ? "" : (_selected >= 0 && !_review ? "Place here" : "Empty pane"), x, 42, 188, 270, () => OnSlotClicked(captured), slotBg, Ui.Sage, 16, false);
                if (_review)
                {
                    slotButton.interactable = false;
                }

                if (panelIndex >= 0)
                {
                    FourSeasonsPanel panel = _puzzle.Panels[panelIndex];
                    Ui.Picture(slotButton.transform, "PanelArt", Art.Panel(panel.Id), 11, 8, 166, 222);
                    Ui.CenteredLabel(slotButton.transform, "PanelName", panel.DisplayName + "  ·  " + panel.Season + "  ·  " + panel.BorderJewelName, 8, 234, 172, 28, 13, Ui.Cream, FontStyle.Bold);
                }
                else
                {
                    Ui.CenteredLabel(slotButton.transform, "EmptyMark", "—", 8, 104, 172, 50, 34, new Color(0.48f, 0.6f, 0.58f, 0.55f));
                }
            }
        }

        private void BuildTray()
        {
            Ui.Label(_app.ScreenLayer, "TrayLabel", _review ? "THE FOUR PANELS  ·  IN THEIR PLACES" : "THE FOUR PANELS  ·  choose one, then choose its pane", 110, 560, 920, 24, 15, Ui.AmberLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            for (int i = 0; i < 4; i++)
            {
                int captured = i;
                FourSeasonsPanel panel = _puzzle.Panels[i];
                bool placed = false;
                for (int s = 0; s < 4; s++)
                {
                    if (_placement[s] == i)
                    {
                        placed = true;
                    }
                }

                bool selected = _selected == i;
                float x = 110 + i * 232;
                Color bg = _review ? new Color(0.85f, 0.82f, 0.74f, 0.9f)
                    : selected ? Ui.Amber
                    : placed ? new Color(0.72f, 0.70f, 0.64f, 1f)
                    : new Color(0.92f, 0.89f, 0.82f, 1f);
                Button card = Ui.Button(_app.ScreenLayer, "", x, 590, 212, 300, () => OnPanelClicked(captured), bg, Ui.Ink, 16, true);
                card.image.type = Image.Type.Sliced;
                if (_review && placed)
                {
                    card.interactable = false;
                }

                RawImage art = Ui.Picture(card.transform, "PanelArt", Art.Panel(panel.Id), 16, 10, 180, 240);
                if (placed && !selected)
                {
                    art.color = new Color(1f, 1f, 1f, 0.82f);
                }

                Ui.CenteredLabel(card.transform, "PanelName", panel.DisplayName, 8, 252, 196, 24, 19, Ui.Ink, FontStyle.Bold);
                Ui.CenteredLabel(card.transform, "PanelAttrs", panel.Season + "  ·  " + panel.BorderJewelName, 8, 274, 196, 22, 14, new Color(0.30f, 0.32f, 0.30f, 1f), FontStyle.Bold);
            }

            Color captionColor = _feedbackGood ? new Color(0.80f, 0.90f, 0.84f, 1f) : new Color(1f, 0.76f, 0.5f, 1f);
            Ui.Label(_app.ScreenLayer, "Feedback", _feedback, 110, 906, 920, 60, 20, captionColor, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(_app.ScreenLayer, "FootRule", "Art Nouveau transom  ·  ca. 1893  ·  leaded glass, brass plaque", 110, 980, 920, 26, 16, new Color(0.66f, 0.76f, 0.73f, 0.8f), TextAnchor.MiddleLeft);
        }

        private void BuildPlaqueAndControls()
        {
            RectTransform plaque = Ui.Box(_app.ScreenLayer, "Plaque", 1066, 180, 754, 540, new Color(0.96f, 0.92f, 0.82f, 1f), true, false);
            Ui.Box(plaque, "PlaqueTop", 0, 0, 754, 8, new Color(0.72f, 0.55f, 0.28f, 1f), false, false);
            Ui.Label(plaque, "PlaqueKicker", "THE BRASS PLAQUE", 36, 26, 600, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(plaque, "PlaqueTitle", "Inscribed beneath the dining-porch transom", 36, 52, 680, 32, 21, Ui.Muted, TextAnchor.MiddleLeft, FontStyle.Italic);
            Ui.Box(plaque, "PlaqueRule", 36, 94, 682, 2, new Color(0.55f, 0.44f, 0.28f, 0.45f), false, false);

            float y = 108f;
            for (int i = 0; i < ClueLines.Length; i++)
            {
                Ui.Label(plaque, "Clue" + i, ClueLines[i], 36, y, 682, 72, 20, Ui.Ink, TextAnchor.UpperLeft);
                y += 82f;
            }

            if (!_review)
            {
                Ui.Button(_app.ScreenLayer, "Check the Window", 1066, 744, 330, 64, OnCheck, Ui.Amber, Ui.Ink, 23, true);
                Ui.Button(_app.ScreenLayer, "Clear", 1410, 744, 160, 64, OnClear, new Color(0.86f, 0.83f, 0.76f, 1f), Ui.Ink, 21, true);
                Ui.Button(_app.ScreenLayer, "Hint", 1584, 744, 236, 64, OnHint, new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 21, true);
            }
            else
            {
                Ui.Label(_app.ScreenLayer, "SolvedTag", "WINDOW RESTORED  ·  Winter's latch has opened", 1066, 752, 754, 44, 23, Ui.AmberLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            }

            RectTransform hintBox = Ui.Box(_app.ScreenLayer, "HintBox", 1066, 830, 754, 136, new Color(0.05f, 0.12f, 0.13f, 0.92f), true, false);
            Ui.Label(hintBox, "HintTag", _hintLevel <= 0 ? "A QUIET HINT" : "HINT " + Mathf.Min(_hintLevel, 3) + " OF 3", 26, 16, 600, 22, 14, Ui.Amber, TextAnchor.MiddleLeft, FontStyle.Bold);
            string hintText = _review
                ? "The completed window shows four seasons turning in order of jewel and bloom — a map behind Winter points below the camp."
                : _hintLevel <= 0
                    ? "The plaque is the only rulebook. Ask for a hint if you want a foothold — or test an idea and press Check."
                    : HintTexts[Mathf.Clamp(_hintLevel - 1, 0, HintTexts.Length - 1)];
            Ui.Label(hintBox, "HintBody", hintText, 26, 44, 702, 84, 17, new Color(0.90f, 0.92f, 0.86f, 1f), TextAnchor.UpperLeft);
        }

        private void OnPanelClicked(int panel)
        {
            if (_review)
            {
                return;
            }

            if (_selected == panel)
            {
                _selected = -1;
            }
            else
            {
                _selected = panel;
                for (int s = 0; s < 4; s++)
                {
                    if (_placement[s] == panel)
                    {
                        _placement[s] = -1;
                    }
                }
            }

            SetFeedback(_selected >= 0
                ? _puzzle.Panels[_selected].DisplayName + " in hand — now choose a pane."
                : "Select a panel from the tray, then choose its pane in the window.", true);
            SyncAndSave();
            Rebuild();
        }

        private void OnSlotClicked(int slot)
        {
            if (_review)
            {
                return;
            }

            if (_selected < 0)
            {
                if (_placement[slot] >= 0)
                {
                    _selected = _placement[slot];
                    _placement[slot] = -1;
                    SetFeedback(_puzzle.Panels[_selected].DisplayName + " lifted from the window — choose its new pane.", true);
                }
                else
                {
                    SetFeedback("Choose a panel from the tray first, then click the pane where it belongs.", false);
                }

                SyncAndSave();
                Rebuild();
                return;
            }

            int panel = _selected;
            for (int s = 0; s < 4; s++)
            {
                if (_placement[s] == panel)
                {
                    _placement[s] = -1;
                }
            }

            _placement[slot] = panel;
            _selected = -1;
            SetFeedback(_puzzle.Panels[panel].DisplayName + " set in the " + SlotLabels[slot].ToLowerInvariant() + ".", true);
            SyncAndSave();
            Rebuild();
        }

        private void OnClear()
        {
            if (_review)
            {
                return;
            }

            for (int i = 0; i < 4; i++)
            {
                _placement[i] = -1;
            }

            _selected = -1;
            SetFeedback("The window is empty again. Select a panel from the tray to begin.", true);
            SyncAndSave();
            Rebuild();
        }

        private void OnHint()
        {
            _hintLevel = Mathf.Min(3, _hintLevel + 1);
            _app.State.hintsUsed++;
            _app.Save();
            Rebuild();
        }

        private void OnCheck()
        {
            for (int i = 0; i < 4; i++)
            {
                if (_placement[i] < 0)
                {
                    SetFeedback("Every pane must hold a panel before the window can turn.", false);
                    Rebuild();
                    return;
                }
            }

            if (_puzzle.IsSolved(_placement))
            {
                _app.State.windowSolved = true;
                SyncAndSave();
                _app.CompleteFourSeasons(_placement);
                return;
            }

            List<string> violations = _puzzle.GetViolatedClueIds(_placement);
            List<string> numerals = new List<string>();
            foreach (string id in violations)
            {
                string numeral = id.Split('_')[0];
                if (!numerals.Contains(numeral))
                {
                    numerals.Add(numeral);
                }
            }

            SetFeedback("Not yet — the window will not turn. The plaque contradicts clue" + (numerals.Count > 1 ? "s " : " ") + string.Join(", ", numerals) + ".", false);
            Rebuild();
        }
    }
}
