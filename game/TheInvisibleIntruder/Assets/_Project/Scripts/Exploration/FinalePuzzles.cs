using System;
using System.Collections.Generic;
using TheInvisibleIntruder.UI;
using UnityEngine;
using UnityEngine.UI;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>Six shells on a bench. Which grew in the sea, and which came out of a mold?</summary>
    public sealed class SpecimenPanel : PuzzlePanel
    {
        private readonly int[] _picked = { -1, -1, -1, -1, -1, -1 };
        private readonly Button[,] _buttons = new Button[6, 2];
        private readonly Image[] _frames = new Image[6];
        private readonly Text _name;
        private readonly Text _notes;
        private readonly Action _solved;

        public SpecimenPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "Real or Cast?", "Six shells from Mr. Prizer's workbench. Click each one to try it under the lens, by the lamp, and in your hand. Then decide.", leave)
        {
            _solved = solved;
            for (int i = 0; i < 6; i++)
            {
                int shell = i;
                float x = 60 + i * 233;
                _frames[i] = Ui.Box(Page, "Frame", x - 6, 144, 227, 227, Brown, true).GetComponent<Image>();
                Ui.Picture(Page, "Shell", Resources.Load<Texture2D>("Rooms/specimen_" + i), x, 150, 215, 215);
                Button look = Ui.Button(Page, "", x, 150, 215, 215, () => Look(shell), new Color(0, 0, 0, 0));
                look.name = "Look" + i;
                Write(FinaleContent.Specimens[i].Name, x, 374, 215, 32, 22, Ink, FontStyle.Italic, TextAnchor.MiddleCenter);
                _buttons[i, 0] = Press("Grew", x, 412, 104, 52, () => Pick(shell, 0), false, 22);
                _buttons[i, 1] = Press("Made", x + 111, 412, 104, 52, () => Pick(shell, 1), false, 22);
            }

            Ui.Box(Page, "Card", 60, 492, 1380, 236, new Color(.985f, .955f, .87f), true);
            _name = Write("", 90, 506, 1320, 40, 28, Red, FontStyle.Italic);
            _notes = Write("", 90, 552, 1320, 170, 26, Ink);
            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press(CheckLabel, 1226, Tall - 86, 214, 60, Check, true, 21);
            Show(0);
        }

        public void Fill(bool right)
        {
            for (int i = 0; i < 6; i++)
            {
                Pick(i, right ? FinaleContent.Specimens[i].Grown ? 0 : 1 : 0);
            }
        }

        private void Look(int shell)
        {
            Play("sfx_click");
            Show(shell);
        }

        private void Show(int shell)
        {
            Specimen specimen = FinaleContent.Specimens[shell];
            _name.text = specimen.Name;
            _notes.text = "Under the lens, its lines:  " + specimen.Lines + "\nWith the lamp held low:  " + specimen.Edge + "\nIn my hand:  " + specimen.Hand;
            for (int i = 0; i < 6; i++)
            {
                _frames[i].color = i == shell ? new Color(.80f, .56f, .22f) : Brown;
            }
        }

        private void Pick(int shell, int answer)
        {
            _picked[shell] = answer;
            Play("sfx_click");
            Advise("");
            Show(shell);
            Mark(_buttons[shell, 0], answer == 0);
            Mark(_buttons[shell, 1], answer == 1);
        }

        private void Check()
        {
            for (int i = 0; i < 6; i++)
            {
                if (_picked[i] < 0)
                {
                    Advise("I haven't decided about all of them yet.");
                    return;
                }
            }

            for (int i = 0; i < 6; i++)
            {
                if (_picked[i] == 0 != FinaleContent.Specimens[i].Grown)
                {
                    Show(i);
                    Advise(FinaleContent.Specimens[i].Nudge);
                    return;
                }
            }

            _solved();
        }
    }

    /// <summary>Nancy's half: turn the mirrors until the lamplight falls on the door that Ned is knocking on.</summary>
    public sealed class BeamPanel : PuzzlePanel
    {
        private const float Left = 150f;
        private const float Top = 206f;
        private const float Cell = 80f;
        private readonly bool[] _leans = (bool[])FinaleContent.MirrorStart.Clone();
        private readonly RectTransform[] _glasses = new RectTransform[7];
        private readonly Image[] _doors = new Image[FinaleContent.DoorCount];
        private readonly List<RectTransform> _rays = new List<RectTransform>();
        private readonly List<Vector2Int> _path = new List<Vector2Int>();
        private readonly Action _solved;
        private bool _heard;

        public BeamPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "A Light for Ned", "The room from above. The lamp shines through a slot, and the mirrors turn on their pivots. Put the light on the door Ned is behind.", leave)
        {
            _solved = solved;
            const float wide = Cell * FinaleContent.RoomSize;
            Ui.Box(Page, "Wall", Left - 34, Top - 34, wide + 68, wide + 68, new Color(.42f, .33f, .24f), true);
            Ui.Box(Page, "Floor", Left, Top, wide, wide, new Color(.13f, .11f, .10f), false);
            for (int i = 0; i < FinaleContent.DoorCount; i++)
            {
                Vector2Int door = FinaleContent.Doors[i];
                bool upright = door.x < 0 || door.x >= FinaleContent.RoomSize;
                Vector2 middle = Middle(door);
                float w = upright ? 22 : 62;
                float h = upright ? 62 : 22;
                float x = upright ? door.x < 0 ? Left - 28 : Left + wide + 6 : middle.x - 31;
                float y = upright ? middle.y - 31 : door.y < 0 ? Top - 28 : Top + wide + 6;
                _doors[i] = Ui.Box(Page, "Door", x, y, w, h, new Color(.10f, .06f, .04f), true).GetComponent<Image>();
            }

            foreach (Vector2Int pillar in FinaleContent.Pillars)
            {
                Vector2 middle = Middle(pillar);
                Ui.CircleDot(Page, "Pillar", middle.x - 26, middle.y - 26, 52, new Color(.52f, .44f, .34f));
            }

            for (int i = 0; i < 40; i++)
            {
                RectTransform ray = Ui.Box(Page, "Ray", 0, 0, 10, 5, new Color(1f, .86f, .48f), false);
                ray.gameObject.SetActive(false);
                _rays.Add(ray);
            }

            Vector2 lamp = Middle(FinaleContent.Lamp);
            Ui.CircleDot(Page, "Glow", lamp.x - 30, lamp.y - 30, 60, new Color(1f, .74f, .36f, .4f));
            Ui.CircleDot(Page, "Lamp", lamp.x - 15, lamp.y - 15, 30, new Color(1f, .90f, .62f));
            for (int i = 0; i < _glasses.Length; i++)
            {
                int mirror = i;
                Vector2 middle = Middle(FinaleContent.Mirrors[i]);
                Ui.CircleDot(Page, "Base", middle.x - 32, middle.y - 32, 64, new Color(.62f, .43f, .18f, .5f));
                _glasses[i] = Ui.Box(Page, "Glass", middle.x - 32, middle.y - 4, 64, 8, new Color(.88f, .93f, .95f), false);
                Button button = Ui.Button(Page, "", middle.x - 38, middle.y - 38, 76, 76, () => Turn(mirror), new Color(0, 0, 0, 0));
                button.name = "Mirror" + i;
            }

            Write("How it works", 800, 200, 620, 36, 27, Red, FontStyle.Italic);
            string[] facts =
            {
                "Click a mirror to turn it.", "Light leaves a mirror at the same angle it came in.", "The round pillars stop the light.", "It has to end on one door, the one with Ned behind it.",
                "When he knocks, the skulls over his door rattle."
            };
            for (int i = 0; i < facts.Length; i++)
            {
                Write("\u2022  " + facts[i], 800, 246 + i * 48, 640, 70, 25, Ink);
            }

            Press("Listen for the knock", 800, 520, 300, 70, Listen, false, 25);
            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press("Hold it there", 1226, Tall - 86, 214, 60, Check, true, 23);
            Show();
        }

        public void Fill()
        {
            FinaleContent.MirrorAnswer.CopyTo(_leans, 0);
            Show();
        }

        public void Listen()
        {
            Play("sfx_knock");
            _heard = true;
            Show();
            Advise("There! The skulls over the bottom left door just jumped.");
        }

        private static Vector2 Middle(Vector2Int cell)
        {
            return new Vector2(Left + (cell.x + .5f) * Cell, Top + (cell.y + .5f) * Cell);
        }

        private void Turn(int mirror)
        {
            Play("sfx_lever");
            _leans[mirror] = !_leans[mirror];
            Advise("");
            Show();
        }

        private void Show()
        {
            int lit = FinaleContent.Trace(_leans, _path);
            for (int i = 0; i < _glasses.Length; i++)
            {
                _glasses[i].pivot = new Vector2(.5f, .5f);
                Vector2 middle = Middle(FinaleContent.Mirrors[i]);
                Ui.Place(_glasses[i], middle.x - 32, middle.y - 4, 64, 8);
                _glasses[i].pivot = new Vector2(.5f, .5f);
                _glasses[i].anchoredPosition = new Vector2(middle.x, -middle.y);
                _glasses[i].localRotation = Quaternion.Euler(0, 0, _leans[i] ? -45 : 45);
            }

            for (int i = 0; i < _rays.Count; i++)
            {
                bool used = i < _path.Count - 1;
                _rays[i].gameObject.SetActive(used);
                if (!used)
                {
                    continue;
                }

                Vector2 a = Middle(_path[i]);
                Vector2 b = Middle(_path[i + 1]);
                float reach = i == _path.Count - 2 ? .62f : 1f;
                if (Array.IndexOf(FinaleContent.Pillars, _path[i + 1]) >= 0)
                {
                    reach = .7f;
                }

                b = Vector2.Lerp(a, b, reach);
                Ui.Place(_rays[i], Mathf.Min(a.x, b.x) - 2.5f, Mathf.Min(a.y, b.y) - 2.5f, Mathf.Abs(a.x - b.x) + 5, Mathf.Abs(a.y - b.y) + 5);
            }

            for (int i = 0; i < _doors.Length; i++)
            {
                _doors[i].color = i == lit - 1 ? new Color(1f, .86f, .48f) : _heard && i == FinaleContent.NedsDoor - 1 ? new Color(.66f, .20f, .12f) : new Color(.10f, .06f, .04f);
            }
        }

        private void Check()
        {
            int lit = FinaleContent.Trace(_leans, _path);
            if (lit == FinaleContent.NedsDoor)
            {
                _solved();
            }
            else if (!_heard)
            {
                Listen();
            }
            else
            {
                Advise(lit == 0 ? "The light stops at a wall. Follow it from the lamp, one mirror at a time." : "That's a door, but it isn't Ned's. His is at the bottom left.");
            }
        }
    }

    /// <summary>Ned's half: he sees a light under one door in a row, and the numbers were painted for people on the other side.</summary>
    public sealed class LeverPanel : PuzzlePanel
    {
        public const int LitFromLeft = 3;
        private readonly RectTransform[] _arms = new RectTransform[FinaleContent.DoorCount];
        private readonly Action _solved;

        public LeverPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "Eight Levers", "What Ned sees, from inside the wall: the backs of eight doors in a row, and a light under one of them. Which lever opens it?", leave)
        {
            _solved = solved;
            Ui.Box(Page, "Dark", 60, 146, 1380, 250, new Color(.05f, .045f, .045f), true);
            for (int i = 0; i < FinaleContent.DoorCount; i++)
            {
                float x = 92 + i * 168;
                bool lit = i == LitFromLeft - 1;
                Ui.Box(Page, "Door", x, 166, 140, 206, new Color(.17f, .11f, .07f), false);
                for (int k = 1; k < 4; k++)
                {
                    Ui.Box(Page, "Plank", x + k * 35, 166, 2, 206, new Color(.08f, .05f, .03f), false);
                }

                Ui.Box(Page, "Strap", x + 6, 196, 128, 10, new Color(.05f, .045f, .04f), false);
                Ui.Box(Page, "Strap", x + 6, 320, 128, 10, new Color(.05f, .045f, .04f), false);
                if (lit)
                {
                    Ui.Box(Page, "Spill", x - 6, 372, 152, 18, new Color(.86f, .52f, .20f, .7f), false);
                    Ui.Box(Page, "Light", x, 367, 140, 7, new Color(1f, .88f, .56f), false);
                }
            }

            Texture card = Resources.Load<Texture2D>("Rooms/card_levers");
            Ui.Picture(Page, "Card", card, 60, 420, 400, 300);
            Ui.Box(Page, "Board", 500, 420, 940, 300, new Color(.24f, .16f, .10f), true);
            for (int i = 0; i < FinaleContent.DoorCount; i++)
            {
                int lever = i + 1;
                float x = 540 + i * 110;
                Ui.Box(Page, "Slot", x + 36, 440, 14, 190, new Color(.02f, .015f, .01f), true);
                RectTransform arm = new GameObject("Arm", typeof(RectTransform)).GetComponent<RectTransform>();
                arm.SetParent(Page, false);
                Ui.Place(arm, x + 13, 440, 60, 110);
                Ui.Box(arm, "Rod", 24, 30, 12, 80, new Color(.42f, .40f, .37f), true);
                Ui.CircleDot(arm, "Knob", 6, 0, 48, new Color(.74f, .54f, .22f));
                _arms[i] = arm;
                Press(lever.ToString(), x + 4, 648, 78, 54, () => Pull(lever), false, 28);
                Button grip = Ui.Button(Page, "", x + 4, 436, 78, 200, () => Pull(lever), new Color(0, 0, 0, 0));
                grip.name = "Grip" + lever;
            }

            Press("Leave it for now", 1226, Tall - 86, 214, 60, leave, false, 21);
        }

        public void Pull(int lever)
        {
            Play("sfx_lever");
            for (int i = 0; i < _arms.Length; i++)
            {
                Ui.Place(_arms[i], 540 + i * 110 + 13, i == lever - 1 ? 516 : 440, 60, 110);
            }

            if (lever == FinaleContent.NumberFromBehind(LitFromLeft))
            {
                _solved();
                return;
            }

            Play("sfx_deskbell");
            Advise(lever == LitFromLeft
                ? "A bell rings upstairs. It's the third door for me. But the card says as the guest sees them, and the guest is on the other side."
                : "A bell rings upstairs. Wrong door. If I turned around and stood where Nancy is, which end would I start counting from?");
        }
    }
}
