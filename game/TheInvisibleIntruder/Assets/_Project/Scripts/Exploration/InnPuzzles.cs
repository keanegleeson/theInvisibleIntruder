using System;
using System.Collections.Generic;
using TheInvisibleIntruder.UI;
using UnityEngine;
using UnityEngine.UI;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>Five cut pipes and five slots. The right order plays the tune in the register.</summary>
    public sealed class PipePanel : PuzzlePanel
    {
        private const float Floor = 560f;
        private readonly int[] _slots = { -1, -1, -1, -1, -1 };
        private readonly Button[] _slotButtons = new Button[5];
        private readonly Button[] _pipeButtons = new Button[5];
        private readonly RectTransform[] _tubes = new RectTransform[5];
        private readonly RectTransform[] _plugs = new RectTransform[5];
        private readonly Action<string, float> _later;
        private readonly Action _solved;
        private int _held = -1;

        public PipePanel(ExplorationHud hud, Action<string> play, Action<string, float> later, Action solved, Action leave)
            : base(hud, play, "The Prisoners' Song", "Pick a pipe to hear it, then click a slot to stand it there. The wind plays them from left to right.", leave)
        {
            _later = later;
            _solved = solved;
            Write("What Nancy read out", 60, 140, 420, 36, 27, Red, FontStyle.Italic);
            for (int i = 0; i < 5; i++)
            {
                Write(i + 1 + ".  " + InnContent.TuneWords[i], 60, 188 + i * 46, 400, 40, 25, Ink);
            }

            Write("The last one sounded stuffy, as if it had a cold.", 60, 430, 380, 80, 23, Brown, FontStyle.Italic);
            Ui.Box(Page, "Wall", 480, 140, 960, 440, new Color(.30f, .28f, .26f), true);
            Ui.Box(Page, "Gap", 500, 160, 920, 400, new Color(.06f, .07f, .09f), false);
            for (int i = 0; i < 5; i++)
            {
                int slot = i;
                float x = 520 + i * 180;
                _slotButtons[i] = Ui.Button(Page, "", x, 170, 160, 380, () => Stand(slot), new Color(.16f, .17f, .20f));
                _tubes[i] = Ui.Box(Page, "Tube", x + 58, Floor, 44, 0, new Color(.62f, .60f, .55f), true);
                Ui.Box(_tubes[i], "Shine", 9, 6, 7, 1000, new Color(1f, 1f, 1f, .28f), false);
                _tubes[i].gameObject.AddComponent<RectMask2D>();
                _plugs[i] = Ui.Box(Page, "Plug", x + 54, Floor, 52, 24, new Color(.55f, .15f, .12f), true);
                Ui.Box(Page, "Socket", x + 44, Floor - 12, 72, 18, new Color(.66f, .47f, .22f), true);
            }

            for (int i = 0; i < 5; i++)
            {
                int pipe = i;
                _pipeButtons[i] = Press(InnContent.Pipes[i].Label, 60 + i * 278, 616, 264, 62, () => Hold(pipe), false, 25);
            }

            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press("Let the wind blow", 1226, Tall - 86, 214, 60, Check, true, 21);
            Show();
        }

        public void Fill(bool right)
        {
            for (int i = 0; i < 5; i++)
            {
                _slots[i] = right ? InnContent.PipeAnswer[i] : i;
            }

            Advise("");

            Show();
        }

        private void Hold(int pipe)
        {
            _held = pipe;
            Play(InnContent.Pipes[pipe].Sound);
            Advise("");
            Show();
        }

        private void Stand(int slot)
        {
            Play("sfx_click");
            Advise("");
            if (_held < 0)
            {
                _slots[slot] = -1;
            }
            else
            {
                for (int i = 0; i < 5; i++)
                {
                    if (_slots[i] == _held)
                    {
                        _slots[i] = -1;
                    }
                }

                _slots[slot] = _held;
                _held = -1;
            }

            Show();
        }

        private void Show()
        {
            for (int i = 0; i < 5; i++)
            {
                int pipe = _slots[i];
                float tall = pipe < 0 ? 0 : InnContent.Pipes[pipe].Feet * 88f;
                float x = 520 + i * 180;
                Ui.Place(_tubes[i], x + 58, Floor - 6 - tall, 44, tall);
                Ui.Place(_plugs[i], x + 54, Floor - 14 - tall, 52, 24);
                _plugs[i].gameObject.SetActive(pipe >= 0 && InnContent.Pipes[pipe].Plugged);
                Mark(_pipeButtons[i], i == _held);
                _pipeButtons[i].GetComponentInChildren<Text>().color = Array.IndexOf(_slots, i) >= 0 ? new Color(.55f, .52f, .46f) : Ink;
            }
        }

        private void Check()
        {
            if (Array.IndexOf(_slots, -1) >= 0)
            {
                Advise("There's still an empty slot.");
                return;
            }

            int wrong = -1;
            for (int i = 4; i >= 0; i--)
            {
                if (!InnContent.Sings(i, _slots[i]))
                {
                    wrong = i;
                }
            }

            if (wrong < 0)
            {
                _solved();
                return;
            }

            for (int i = 0; i <= wrong; i++)
            {
                _later(InnContent.Pipes[_slots[i]].Sound, i * .55f);
            }

            bool high = InnContent.Pipes[_slots[wrong]].Note > InnContent.Tune[wrong] * InnContent.Pipes[0].Note;
            Advise("Note " + (wrong + 1) + " should be " + InnContent.TuneWords[wrong] + ", and that one's too " + (high ? "high. It wants a longer pipe, or a plugged one." : "low. It wants a shorter pipe."));
        }
    }

    /// <summary>One rope, some pulleys, a heavy crate and a limited supply of rope.</summary>
    public sealed class HoistPanel : PuzzlePanel
    {
        private const int Most = 6;
        private readonly RectTransform[] _strands = new RectTransform[Most];
        private readonly RectTransform[] _wheels = new RectTransform[Most * 2];
        private readonly RectTransform _pull;
        private readonly Text _george;
        private readonly Text _count;
        private readonly Action _solved;
        private int _held = 1;

        public HoistPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "The Hoist", "Thread the rope so George can lift the crate. Every strand that holds the crate takes an equal share of the weight.", leave)
        {
            _solved = solved;
            Ui.Box(Page, "Sky", 60, 146, 760, 590, new Color(.16f, .19f, .25f), true);
            Ui.Box(Page, "Beam", 90, 176, 700, 30, new Color(.36f, .21f, .11f), true);
            for (int i = 0; i < Most; i++)
            {
                _strands[i] = Ui.Box(Page, "Strand", 0, 0, 6, 0, new Color(.80f, .66f, .42f), false);
            }

            for (int i = 0; i < _wheels.Length; i++)
            {
                _wheels[i] = Ui.CircleDot(Page, "Wheel", 0, 0, 46, new Color(.72f, .52f, .22f)).rectTransform;
                Ui.CircleDot(_wheels[i], "Hub", 17, 17, 12, new Color(.16f, .10f, .05f));
            }

            _pull = Ui.Box(Page, "Pull", 0, 0, 6, 0, new Color(.94f, .84f, .60f), false);
            _george = Write("George", 0, 0, 110, 32, 23, new Color(.94f, .84f, .60f), FontStyle.Italic, TextAnchor.MiddleCenter);
            RectTransform crate = Ui.Box(Page, "Crate", 260, 560, 360, 150, new Color(.45f, .30f, .17f), true);
            for (int i = 1; i < 6; i++)
            {
                Ui.Box(crate, "Board", i * 60, 6, 3, 138, new Color(.24f, .15f, .08f), false);
            }

            Ui.Box(crate, "Label", 80, 48, 200, 54, new Color(.45f, .30f, .17f), false);
            hud.Style(Ui.CenteredLabel(crate, "Weight", "200 POUNDS", 60, 44, 240, 62, 32, new Color(.08f, .05f, .03f), FontStyle.Bold));
            Write("What we know", 860, 146, 560, 36, 27, Red, FontStyle.Italic);
            string[] facts =
            {
                "The crate weighs 200 pounds.", "George can pull 50 pounds, and hold it.", "The crate has to come up 3 feet.", "There are 14 feet of rope to pull in.",
                "To raise the crate one foot, every strand has to get a foot shorter."
            };
            for (int i = 0; i < facts.Length; i++)
            {
                Write("\u2022  " + facts[i], 860, 192 + i * 46, 580, 70, 25, Ink);
            }

            _count = Write("", 860, 470, 580, 40, 29, Ink, FontStyle.Normal, TextAnchor.MiddleCenter);
            Press("Take off a pulley", 860, 526, 280, 66, () => Thread(-1), false, 25);
            Press("Add a pulley", 1160, 526, 280, 66, () => Thread(1), false, 25);
            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press("Pull!", 1226, Tall - 86, 214, 60, Pull, true, 25);
            Show();
        }

        public void Set(int strands)
        {
            _held = strands;
            Advise("");
            Show();
        }

        private void Thread(int change)
        {
            int next = Mathf.Clamp(_held + change, 1, Most);
            Play(next == _held ? "sfx_click" : "sfx_slide");
            _held = next;
            Advise("");
            Show();
        }

        private void Show()
        {
            float left = 440 - (_held - 1) * 30f;
            for (int i = 0; i < Most; i++)
            {
                bool used = i < _held;
                _strands[i].gameObject.SetActive(used);
                Ui.Place(_strands[i], left + i * 60 - 3, 206, 6, 354);
                bool top = i < _held && (_held - i) % 2 == 1;
                bool bottom = i < _held - 1 && (_held - i) % 2 == 0;
                _wheels[i].gameObject.SetActive(top);
                _wheels[Most + i].gameObject.SetActive(bottom);
                Ui.Place(_wheels[i], left + i * 60 + 7, 212, 46, 46);
                Ui.Place(_wheels[Most + i], left + i * 60 + 7, 506, 46, 46);
            }

            Ui.Place(_pull, left + _held * 60 - 3, 230, 6, 210);
            Ui.Place(_george.rectTransform, left + _held * 60 - 55, 444, 110, 32);
            _count.text = _held == 1 ? "One strand holds the crate" : _held + " strands hold the crate";
        }

        private void Pull()
        {
            float pull = StopFour.Pull(InnContent.CrateWeight, _held);
            float rope = _held * InnContent.LiftFeet;
            if (InnContent.Lifts(_held))
            {
                _solved();
            }
            else if (pull > InnContent.GeorgePull)
            {
                Play("sfx_groan");
                Advise("It doesn't budge. With " + (_held == 1 ? "one strand" : _held + " strands") + ", George would have to pull " + Mathf.RoundToInt(pull) + " pounds.");
            }
            else
            {
                Play("sfx_groan");
                Advise("Up it goes, and then the rope runs out. " + _held + " strands, 3 feet each, would take " + Mathf.RoundToInt(rope) + " feet. Nothing's free.");
            }
        }
    }

    /// <summary>Ned moves a paper man between a lamp and a wall. Nancy, at the window, sees what it does to the shadow.</summary>
    public sealed class ShadowPanel : PuzzlePanel
    {
        private const float WallX = 760f;
        private const float LampX = 90f;
        private const float Ground = 452f;
        private const float Foot = 27.75f;
        private const float LampHeight = 3f;
        private readonly RawImage _shadow;
        private readonly RawImage _figure;
        private readonly RectTransform _upper;
        private readonly RectTransform _lower;
        private readonly RectTransform _patch;
        private readonly Text _where;
        private readonly Button[] _figures = new Button[3];
        private readonly Action _solved;
        private int _picked;
        private int _distance = 8;

        public ShadowPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "The Long Shadow", "Someone has chalked a line on the wall, six feet high, with a little lantern beside it. Make a shadow that fits.", leave)
        {
            _solved = solved;
            Write("What Ned sees: the lamp, a paper man one foot tall, and the wall", 60, 138, 760, 36, 25, Red, FontStyle.Italic);
            RectTransform room = Ui.Box(Page, "Room", 60, 180, 740, 330, new Color(.47f, .42f, .36f), false);
            room.gameObject.AddComponent<RectMask2D>();
            _patch = Ui.Box(room, "Dark", WallX - 74, 0, 10, 0, new Color(.02f, .02f, .02f), false);
            Ui.Box(room, "Wall", WallX - 64, 0, 44, 330, new Color(.86f, .82f, .72f), false);
            Ui.Box(room, "Floor", 0, Ground - 180, 740, 60, new Color(.26f, .22f, .19f), false);
            _patch.SetAsLastSibling();
            _upper = Ray(room);
            _lower = Ray(room);
            _figure = Ui.Picture(room, "Figure", null, 0, 0, 30, 60);
            Ui.CircleDot(room, "Glow", LampX - 60 - 22, Ground - 180 - LampHeight - 22, 44, new Color(1f, .74f, .36f, .35f));
            Ui.CircleDot(room, "Flame", LampX - 60 - 8, Ground - 180 - LampHeight - 8, 16, new Color(1f, .90f, .62f));
            for (int i = 1; i < 6; i++)
            {
                float x = LampX - 60 + (WallX - 64 - LampX + 60) * i * 4 / InnContent.WallFeet;
                Ui.Box(room, "Tick", x, Ground - 180, 2, 14, new Color(.85f, .75f, .55f), false);
                hud.Style(Ui.CenteredLabel(room, "Feet", i * 4 + " ft", x - 30, Ground - 164, 60, 26, 18, new Color(.85f, .75f, .55f)));
            }

            Write("What Nancy sees, through the bars", 840, 138, 600, 36, 25, Red, FontStyle.Italic);
            RectTransform wall = Ui.Box(Page, "White", 840, 180, 600, 540, new Color(.80f, .76f, .66f), false);
            wall.gameObject.AddComponent<RectMask2D>();
            _shadow = Ui.Picture(wall, "Shadow", null, 0, 0, 10, 10);
            float mark = 510 - InnContent.MarkFeet * 62f;
            Ui.Box(wall, "Mark", 214, mark, 172, 4, new Color(.98f, .97f, .94f), false);
            Ui.Box(wall, "Mark", 394, mark - 4, 22, 26, new Color(.98f, .97f, .94f), true);
            Ui.Box(wall, "Mark", 401, mark - 14, 8, 10, new Color(.98f, .97f, .94f), false);
            for (int i = 0; i < 6; i++)
            {
                Ui.Box(wall, "Bar", 30 + i * 108, 0, 14, 540, new Color(.07f, .06f, .06f), false);
            }

            for (int i = 0; i < 3; i++)
            {
                int figure = i;
                _figures[i] = Press(InnContent.FigureNames[i], 60 + i * 250, 530, 240, 56, () => { _picked = figure; Moved(); }, false, 22);
            }

            Press("Nearer the lamp", 60, 604, 240, 62, () => Slide(-1), false, 24);
            Press("Nearer the wall", 560, 604, 240, 62, () => Slide(1), false, 24);
            _where = Write("", 306, 604, 248, 62, 24, Ink, FontStyle.Normal, TextAnchor.MiddleCenter);
            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press("Hold it there", 1226, Tall - 86, 214, 60, Check, true, 23);
            Show();
        }

        public void Set(int figure, int distance)
        {
            _picked = figure;
            _distance = distance;
            Advise("");
            Show();
        }

        private static RectTransform Ray(Transform parent)
        {
            RectTransform ray = Ui.Box(parent, "Ray", 0, 0, 10, 2, new Color(1f, .90f, .58f, .95f), false);
            ray.pivot = new Vector2(0f, .5f);
            return ray;
        }

        private static void Aim(RectTransform ray, float x0, float y0, float x1, float y1)
        {
            Ui.Place(ray, x0, y0, Vector2.Distance(new Vector2(x0, y0), new Vector2(x1, y1)), 2);
            ray.pivot = new Vector2(0f, .5f);
            ray.localRotation = Quaternion.Euler(0, 0, -Mathf.Atan2(y1 - y0, x1 - x0) * Mathf.Rad2Deg);
        }

        private void Slide(int change)
        {
            _distance = Mathf.Clamp(_distance + change, 2, 12);
            Moved();
        }

        private void Moved()
        {
            Play("sfx_slide");
            Advise("");
            Show();
        }

        private void Show()
        {
            Texture2D picture = Resources.Load<Texture2D>("Rooms/figure_" + InnContent.Figures[_picked]);
            float shape = (float)picture.width / picture.height;
            float tall = InnContent.ShadowFeet(_distance);
            _shadow.texture = _figure.texture = picture;
            _shadow.color = new Color(1f, 1f, 1f, .84f);
            float high = tall * 62f;
            Ui.Place(_shadow.rectTransform, 300 - high * shape / 2, 510 - high, high * shape, high);

            float lampX = LampX - 60;
            float wallX = WallX - 64;
            float floor = Ground - 180;
            float x = lampX + (wallX - lampX) * _distance / InnContent.WallFeet;
            float lampY = floor - LampHeight;
            float size = Foot;
            _figure.color = Color.white;
            Ui.Place(_figure.rectTransform, x - size * shape / 2, floor - size, size * shape, size);
            float top = lampY + (floor - size - lampY) * (wallX - lampX) / (x - lampX);
            Aim(_upper, lampX, lampY, wallX, top);
            Aim(_lower, lampX, lampY, wallX, lampY + (floor - lampY) * (wallX - lampX) / (x - lampX));
            float from = Mathf.Max(0, top);
            Ui.Place(_patch, wallX, from, 12, floor - from);
            _where.text = _distance + " feet from the lamp";
            for (int i = 0; i < 3; i++)
            {
                Mark(_figures[i], i == _picked);
            }
        }

        private void Check()
        {
            float tall = InnContent.ShadowFeet(_distance);
            if (InnContent.Fits(_picked, _distance))
            {
                _solved();
            }
            else if (_picked != 1)
            {
                Advise("There's a lantern chalked beside that line. Which of the paper men would that be?");
            }
            else
            {
                Advise("Nancy says it's about " + tall.ToString("0.#") + " feet tall, and the mark's at six. The wall is " + tall.ToString("0.#") + " times as far from the lamp as the paper man is.");
            }
        }
    }
}
