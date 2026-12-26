using System;
using System.Collections.Generic;
using TheInvisibleIntruder.UI;
using UnityEngine;
using UnityEngine.UI;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>A puzzle laid out on a sheet of paper over the view. Wrong answers explain themselves and never cost anything.</summary>
    public abstract class PuzzlePanel
    {
        public const string CheckLabel = "Check my answer";
        protected const float Wide = 1500f;
        protected const float Tall = 836f;
        protected static readonly Color Ink = new Color(.10f, .13f, .25f);
        protected static readonly Color Red = new Color(.56f, .14f, .10f);
        protected static readonly Color Brown = new Color(.30f, .20f, .12f);
        private static readonly Color Slip = new Color(.985f, .955f, .87f);

        protected readonly RectTransform Page;
        protected readonly Action<string> Play;

        /// <summary>Puts the puzzle down unsolved. Every puzzle has a button for it, and Escape does the same.</summary>
        public readonly Action Leave;
        private readonly ExplorationHud _hud;
        private readonly Text _advice;

        protected PuzzlePanel(ExplorationHud hud, Action<string> play, string title, string task, Action leave)
        {
            Leave = leave;
            _hud = hud;
            Play = play;
            RectTransform modal = hud.OpenPuzzle();
            Ui.Box(modal, "Cover", 200, 26, Wide + 20, Tall + 20, new Color(.16f, .07f, .06f), true, true);
            Page = Ui.Box(modal, "Page", 210, 36, Wide, Tall, new Color(.93f, .88f, .76f), true, true);
            Write(title, 60, 26, 1100, 50, 38, Ink, FontStyle.Italic);
            Write(task, 60, 80, 1380, 60, 24, Brown);
            _advice = Write("", 60, Tall - 82, 940, 66, 23, Red);
        }

        protected Text Write(string text, float x, float y, float w, float h, int size, Color colour, FontStyle style = FontStyle.Normal, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            return _hud.Style(Ui.Label(Page, "Text", text, x, y, w, h, size, colour, anchor, style));
        }

        protected Button Press(string text, float x, float y, float w, float h, Action action, bool strong = false, int size = 23)
        {
            Button button = Ui.Button(Page, text, x, y, w, h, () => action(), strong ? new Color(.12f, .27f, .29f) : Slip, strong ? Ui.Cream : Ink, size);
            _hud.Style(button.GetComponentInChildren<Text>());
            return button;
        }

        protected static void Mark(Button button, bool chosen)
        {
            Ui.SetButtonColors(button, chosen ? new Color(.80f, .56f, .22f) : Slip, Ink);
        }

        protected void Advise(string text)
        {
            _advice.text = text;
        }
    }

    /// <summary>Cold reading, taken apart: how could Madame have known each thing?</summary>
    public sealed class ClaimPanel : PuzzlePanel
    {
        private readonly int[] _picked = new int[TentContent.Claims.Length];
        private readonly Button[,] _buttons = new Button[TentContent.Claims.Length, TentContent.ClaimAnswers.Length];
        private readonly Action _done;

        public ClaimPanel(ExplorationHud hud, Action<string> play, Action done, Action leave)
            : base(hud, play, "How did she know?", "Here is what Madame told us. Decide how she could have known each thing.", leave)
        {
            _done = done;
            for (int row = 0; row < _picked.Length; row++)
            {
                float y = 158 + row * 112;
                Ui.Box(Page, "Rule", 60, y - 12, 1380, 1, new Color(.3f, .3f, .3f, .3f), false);
                Write(TentContent.Claims[row].Text, 60, y, 1380, 38, 27, Ink, FontStyle.Italic);
                _picked[row] = -1;
                for (int i = 0; i < TentContent.ClaimAnswers.Length; i++)
                {
                    int claim = row;
                    int answer = i;
                    _buttons[row, i] = Press(TentContent.ClaimAnswers[i], 60 + i * 466, y + 42, 446, 46, () => Pick(claim, answer));
                }
            }

            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press(CheckLabel, 1226, Tall - 86, 214, 60, Check, true, 21);
        }

        public void Fill(bool right)
        {
            for (int i = 0; i < _picked.Length; i++)
            {
                Pick(i, right ? TentContent.Claims[i].Answer : 0);
            }

            if (!right)
            {
                Check();
            }
        }

        private void Pick(int claim, int answer)
        {
            _picked[claim] = answer;
            Play("sfx_click");
            Advise("");
            for (int i = 0; i < TentContent.ClaimAnswers.Length; i++)
            {
                Mark(_buttons[claim, i], i == answer);
            }
        }

        private void Check()
        {
            for (int i = 0; i < _picked.Length; i++)
            {
                if (_picked[i] < 0)
                {
                    Advise("I haven't decided about all of them yet.");
                    return;
                }

                if (_picked[i] != TentContent.Claims[i].Answer)
                {
                    Advise("Something doesn't fit. " + TentContent.Claims[i].Nudge);
                    return;
                }
            }

            _done();
        }
    }

    /// <summary>Five levers that make a storm, worked in the order the operating card describes.</summary>
    public sealed class StormPanel : PuzzlePanel
    {
        private readonly RectTransform[] _arms = new RectTransform[TentContent.Levers.Length];
        private readonly List<string> _pulled = new List<string>();
        private readonly Action _solved;

        public StormPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "The Thunder Machine", "Pull the levers in the order that makes a proper storm. The operator's card is on the left.", leave)
        {
            _solved = solved;
            Texture card = Resources.Load<Texture2D>("Rooms/close_machine");
            RawImage picture = Ui.Picture(Page, "Card", card, 60, 150, 500, 590);
            const float shape = 500f / 590f;
            float across = shape / ((float)card.width / card.height);
            picture.uvRect = new Rect((1 - across) / 2, 0, across, 1);
            Ui.Box(Page, "Board", 610, 170, 830, 540, new Color(.20f, .095f, .05f), true);
            Ui.Box(Page, "Inlay", 626, 186, 798, 508, new Color(.29f, .15f, .08f), true);
            for (int i = 0; i < _arms.Length; i++)
            {
                float x = 706 + i * 160;
                string lever = TentContent.Levers[i];
                Ui.Box(Page, "Slot", x - 11, 240, 22, 330, new Color(.02f, .015f, .01f), true);
                RectTransform arm = new GameObject("Arm", typeof(RectTransform)).GetComponent<RectTransform>();
                arm.SetParent(Page, false);
                Ui.Place(arm, x - 40, 230, 80, 180);
                Ui.Box(arm, "Rod", 31, 40, 18, 130, new Color(.74f, .54f, .22f), true);
                Ui.CircleDot(arm, "Knob", 6, 0, 68, new Color(.04f, .04f, .045f));
                Ui.CircleDot(arm, "Shine", 22, 12, 18, new Color(1, 1, 1, .30f));
                _arms[i] = arm;
                Button button = Press(lever, x - 72, 606, 144, 56, () => Pull(lever), false, 22);
                Button grip = Ui.Button(Page, "", x - 60, 226, 120, 360, () => Pull(lever), new Color(0, 0, 0, 0));
                grip.name = "Grip" + lever;
                button.name = "Label" + lever;
            }

            Press("Step away", 1130, Tall - 86, 310, 60, leave, true, 25);
        }

        public void Pull(string lever)
        {
            if (_pulled.Contains(lever) || _pulled.Count == TentContent.StormOrder.Length)
            {
                return;
            }

            int index = Array.IndexOf(TentContent.Levers, lever);
            Play("sfx_lever");
            if (TentContent.StormOrder[_pulled.Count] != lever)
            {
                Play("sfx_wheeze");
                Advise(Explain(lever));
                _pulled.Clear();
                Show();
                return;
            }

            Play(TentContent.LeverSounds[index]);
            _pulled.Add(lever);
            Advise(_pulled.Count == 1 ? "The bellows are filling." : "");
            Show();
            if (_pulled.Count == TentContent.StormOrder.Length)
            {
                _solved();
            }
        }

        private string Explain(string lever)
        {
            if (_pulled.Count == 0)
            {
                return "Nothing but a wheeze. There's no air in it yet.";
            }

            switch (lever)
            {
                case "VALVE": return "I'd hear that hiss from the parlor. Something should cover it first.";
                case "PIPE": return "The pipe won't speak with its valve shut.";
                default: return "The iron came too soon. They have to feel it in their feet first.";
            }
        }

        private void Show()
        {
            for (int i = 0; i < _arms.Length; i++)
            {
                Ui.Place(_arms[i], 666 + i * 160, _pulled.Contains(TentContent.Levers[i]) ? 390 : 230, 80, 180);
            }
        }
    }

    /// <summary>A two-part logic grid: four or five slots, each needing one name from two lists, with rules that must all hold.</summary>
    public sealed class GridPuzzle
    {
        public string Title;
        public string Task;
        public string Heading;
        public string Aside;
        public string Gap;
        public string Source;
        public string[] Slots;
        public string[] First;
        public string[] Second;
        public string FirstBlank;
        public string SecondBlank;
        public SeatingRule[] Rules;
        public int[] FirstAnswer;
        public int[] SecondAnswer;
    }

    public sealed class GridPanel : PuzzlePanel
    {
        private readonly GridPuzzle _puzzle;
        private readonly int[] _first;
        private readonly int[] _second;
        private readonly Button[] _firstButtons;
        private readonly Button[] _secondButtons;
        private readonly Action _solved;

        public GridPanel(ExplorationHud hud, Action<string> play, GridPuzzle puzzle, Action solved, Action leave)
            : base(hud, play, puzzle.Title, puzzle.Task, leave)
        {
            _puzzle = puzzle;
            _solved = solved;
            int slots = puzzle.Slots.Length;
            bool tight = puzzle.Rules.Length > 5;
            float card = 1392f / slots;
            float top = tight ? 508 : 456;
            _first = new int[slots];
            _second = new int[slots];
            _firstButtons = new Button[slots];
            _secondButtons = new Button[slots];
            Write(puzzle.Heading, 60, 138, 700, 36, 27, Red, FontStyle.Italic);
            for (int i = 0; i < puzzle.Rules.Length; i++)
            {
                Write("\u2022  " + puzzle.Rules[i].Text, 60, 180 + i * (tight ? 35 : 44), 1380, 40, tight ? 24 : 26, Ink);
            }

            Write(puzzle.Aside, 60, tight ? 466 : 402, 1380, 36, 24, Brown, FontStyle.Italic);
            for (int i = 0; i < slots; i++)
            {
                int slot = i;
                float x = 60 + i * card;
                float high = (726 - top - 98) / 2;
                _first[i] = _second[i] = -1;
                Ui.Box(Page, "Card", x, top, card - 12, 726 - top, new Color(.82f, .75f, .60f), true);
                Write(puzzle.Slots[i], x, top + 12, card - 12, 36, 24, Brown, FontStyle.Italic, TextAnchor.MiddleCenter);
                _firstButtons[i] = Press(puzzle.FirstBlank, x + 18, top + 58, card - 48, high, () => Turn(_first, slot, puzzle.First, _firstButtons, puzzle.FirstBlank), false, tight ? 24 : 27);
                _secondButtons[i] = Press(puzzle.SecondBlank, x + 18, top + 76 + high, card - 48, high, () => Turn(_second, slot, puzzle.Second, _secondButtons, puzzle.SecondBlank), false, tight ? 22 : 25);
            }

            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press(CheckLabel, 1226, Tall - 86, 214, 60, Check, true, 21);
        }

        public void Fill()
        {
            for (int i = 0; i < _first.Length; i++)
            {
                while (_first[i] != _puzzle.FirstAnswer[i]) { Turn(_first, i, _puzzle.First, _firstButtons, _puzzle.FirstBlank); }
                while (_second[i] != _puzzle.SecondAnswer[i]) { Turn(_second, i, _puzzle.Second, _secondButtons, _puzzle.SecondBlank); }
            }
        }

        /// <summary>Moves a card to the next name nobody else is using.</summary>
        private void Turn(int[] picks, int slot, string[] names, Button[] buttons, string blank)
        {
            Play("sfx_paper");
            Advise("");
            do
            {
                picks[slot] = picks[slot] == names.Length - 1 ? -1 : picks[slot] + 1;
            }
            while (picks[slot] >= 0 && Taken(picks, slot));
            Ui.SetButtonLabel(buttons[slot], picks[slot] < 0 ? blank : names[picks[slot]]);
            Mark(buttons[slot], picks[slot] >= 0);
        }

        private static bool Taken(int[] picks, int slot)
        {
            for (int i = 0; i < picks.Length; i++)
            {
                if (i != slot && picks[i] == picks[slot])
                {
                    return true;
                }
            }

            return false;
        }

        private void Check()
        {
            Dictionary<string, int> places = new Dictionary<string, int>();
            for (int i = 0; i < _first.Length; i++)
            {
                if (_first[i] < 0 || _second[i] < 0)
                {
                    Advise(_puzzle.Gap);
                    return;
                }

                places[_puzzle.First[_first[i]]] = i;
                places[_puzzle.Second[_second[i]]] = i;
            }

            foreach (SeatingRule rule in _puzzle.Rules)
            {
                if (!rule.Test(places))
                {
                    Advise("That can't be right. " + _puzzle.Source + rule.Text);
                    return;
                }
            }

            _solved();
        }
    }

    /// <summary>Four lines of hoofprints. Which came from a horse, and what was the horse doing?</summary>
    public sealed class TracksPanel : PuzzlePanel
    {
        private readonly int[] _picked = { -1, -1, -1, -1 };
        private readonly Button[,] _buttons = new Button[4, 4];
        private readonly Action _done;

        public TracksPanel(ExplorationHud hud, Action<string> play, Action done, Action leave)
            : base(hud, play, "Four Lines of Hoofprints", "Drawn to scale, moving left to right. Round prints are front feet, and narrow ones are hind feet. What made each line?", leave)
        {
            _done = done;
            for (int row = 0; row < 4; row++)
            {
                float y = 150 + row * 148;
                Ui.Box(Page, "Mud", 60, y, 800, 134, new Color(.80f, .72f, .56f), true);
                Ui.Picture(Page, "Tracks", Resources.Load<Texture2D>("Rooms/tracks_" + BarnContent.TrackSheets[row]), 70, y + 12, 780, 109);
                for (int i = 0; i < 4; i++)
                {
                    int line = row;
                    int answer = i;
                    _buttons[row, i] = Press(BarnContent.TrackAnswers[i], 884 + i % 2 * 282, y + 6 + i / 2 * 64, 272, 56, () => Pick(line, answer));
                }
            }

            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press(CheckLabel, 1226, Tall - 86, 214, 60, Check, true, 21);
        }

        public void Fill(bool right)
        {
            for (int i = 0; i < 4; i++)
            {
                Pick(i, right ? BarnContent.TrackKey[i] : 0);
            }

            if (!right)
            {
                Check();
            }
        }

        private void Pick(int line, int answer)
        {
            _picked[line] = answer;
            Play("sfx_click");
            Advise("");
            for (int i = 0; i < 4; i++)
            {
                Mark(_buttons[line, i], i == answer);
            }
        }

        private void Check()
        {
            for (int i = 0; i < 4; i++)
            {
                if (_picked[i] < 0)
                {
                    Advise("I haven't decided about all of them yet.");
                    return;
                }

                if (_picked[i] != BarnContent.TrackKey[i])
                {
                    Advise("Look again at line " + (i + 1) + ". " + BarnContent.TrackNudges[i]);
                    return;
                }
            }

            _done();
        }
    }

    /// <summary>The magic lantern: a lens turns its picture over both ways, and must be drawn out to suit the distance.</summary>
    public sealed class LanternPanel : PuzzlePanel
    {
        private static readonly string[] Sheets = { "ghost_horse_blur", "ghost_horse_soft", "ghost_horse" };
        private readonly RawImage _slide;
        private readonly RawImage _wall;
        private readonly Button[] _lens = new Button[3];
        private readonly Action _solved;
        private bool _inverted;
        private bool _reversed;
        private int _focus;

        public LanternPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "The Magic Lantern", "Make the wall show what the guests saw: a sharp white horse, right way up, running left toward the pond.", leave)
        {
            _solved = solved;
            Write("The slide, in its holder", 60, 156, 520, 34, 25, Red, FontStyle.Italic);
            Ui.Box(Page, "Frame", 60, 196, 480, 360, new Color(.24f, .13f, .06f), true);
            Ui.Box(Page, "Glass", 78, 214, 444, 324, new Color(.07f, .09f, .13f), false);
            _slide = Ui.Picture(Page, "Slide", Resources.Load<Texture2D>("Rooms/ghost_horse"), 84, 218, 432, 316);
            Write("The white wall, sixty feet away", 600, 156, 840, 34, 25, Red, FontStyle.Italic);
            Ui.Box(Page, "Wall", 600, 196, 840, 520, new Color(.10f, .115f, .15f), false);
            for (int i = 0; i < 21; i++)
            {
                Ui.Box(Page, "Board", 600 + i * 40, 196, 38, 520, new Color(.17f, .19f, .24f), false);
            }

            _wall = Ui.Picture(Page, "Beam", null, 690, 206, 660, 495);
            Press("Turn it upside down", 60, 574, 232, 56, () => { _inverted = !_inverted; Moved(); }, false, 21);
            Press("Turn it back to front", 308, 574, 232, 56, () => { _reversed = !_reversed; Moved(); }, false, 21);
            string[] names = { "Lens: near", "Lens: middle", "Lens: far" };
            for (int i = 0; i < 3; i++)
            {
                int stop = i;
                _lens[i] = Press(names[i], 60 + i * 163, 646, 154, 56, () => { _focus = stop; Moved(); }, false, 21);
            }

            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press(CheckLabel, 1226, Tall - 86, 214, 60, Check, true, 21);
            Show();
        }

        public static bool Works(bool inverted, bool reversed, int focus)
        {
            return inverted && reversed && focus == 2;
        }

        public void Set(bool inverted, bool reversed, int focus)
        {
            _inverted = inverted;
            _reversed = reversed;
            _focus = focus;
            Show();
        }

        private void Moved()
        {
            Play("sfx_slide");
            Advise("");
            Show();
        }

        private void Show()
        {
            _slide.uvRect = Turned(_inverted, _reversed);
            _wall.texture = Resources.Load<Texture2D>("Rooms/" + Sheets[_focus]);
            _wall.uvRect = Turned(!_inverted, !_reversed);
            _wall.color = new Color(1, 1, 1, .62f + .19f * _focus);
            for (int i = 0; i < 3; i++)
            {
                Mark(_lens[i], i == _focus);
            }
        }

        private static Rect Turned(bool inverted, bool reversed)
        {
            return new Rect(reversed ? 1 : 0, inverted ? 1 : 0, reversed ? -1 : 1, inverted ? -1 : 1);
        }

        private void Check()
        {
            if (Works(_inverted, _reversed, _focus))
            {
                _solved();
            }
            else if (!_inverted)
            {
                Advise("A horse on its head wouldn't frighten anybody. Light crosses over as it goes through a lens.");
            }
            else if (!_reversed)
            {
                Advise("It's running the wrong way. The lens swaps left and right, too.");
            }
            else
            {
                Advise("It's only a smudge. That wall is a good long way off, and the lens should be set for it.");
            }
        }
    }

    /// <summary>Two pails and a barrel. The lift wants four gallons, and there is no four-gallon pail.</summary>
    public sealed class Pails
    {
        public const int Big = 5;
        public const int Small = 3;
        public const int Wanted = 4;

        public static readonly string[] Moves = { "Fill the 5", "Empty the 5", "Pour 5 into 3", "Fill the 3", "Empty the 3", "Pour 3 into 5" };

        public int Five { get; private set; }
        public int Three { get; private set; }

        public Pails(int five = 0, int three = 0)
        {
            Five = five;
            Three = three;
        }

        public Pails After(int move)
        {
            int down = Math.Min(Five, Small - Three);
            int up = Math.Min(Three, Big - Five);
            switch (move)
            {
                case 0: return new Pails(Big, Three);
                case 1: return new Pails(0, Three);
                case 2: return new Pails(Five - down, Three + down);
                case 3: return new Pails(Five, Small);
                case 4: return new Pails(Five, 0);
                default: return new Pails(Five + up, Three - up);
            }
        }
    }

    public sealed class PailPanel : PuzzlePanel
    {
        private const float Unit = 58f;
        private readonly RectTransform[] _water = new RectTransform[2];
        private readonly Text[] _amount = new Text[2];
        private readonly Action _solved;
        private Pails _pails = new Pails();

        public PailPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "The Grain Lift", "The hook needs a weight of exactly four gallons. There's a rain barrel with a tap, a five-gallon pail and a three-gallon pail.", leave)
        {
            _solved = solved;
            Color wood = new Color(.36f, .21f, .11f);
            Color dark = new Color(.13f, .08f, .05f);
            Color iron = new Color(.20f, .19f, .19f);
            for (int i = 0; i < 2; i++)
            {
                int size = i == 0 ? Pails.Big : Pails.Small;
                float x = i == 0 ? 170 : 560;
                float wide = i == 0 ? 270 : 220;
                float tall = size * Unit;
                float floor = 640;
                Ui.Box(Page, "Pail", x - 14, floor - tall - 18, wide + 28, tall + 32, wood, true);
                Ui.Box(Page, "Inside", x, floor - tall - 6, wide, tall + 6, dark, false);
                _water[i] = Ui.Box(Page, "Water", x, floor, wide, 0, new Color(.22f, .43f, .52f), false);
                for (int k = 1; k < size; k++)
                {
                    Ui.Box(Page, "Mark", x, floor - k * Unit, 34, 2, new Color(.85f, .75f, .55f, .7f), false);
                }

                Ui.Box(Page, "Hoop", x - 16, floor - 34, wide + 32, 12, iron, false);
                Ui.Box(Page, "Hoop", x - 16, floor - tall + 12, wide + 32, 12, iron, false);
                _amount[i] = Write("", x - 40, 664, wide + 80, 40, 27, Ink, FontStyle.Normal, TextAnchor.MiddleCenter);
            }

            for (int i = 0; i < Pails.Moves.Length; i++)
            {
                int move = i;
                Press(Pails.Moves[i], 900, 196 + i * 74, 540, 62, () => Move(move), false, 25);
            }

            Press("Hang the big pail on the hook", 900, 652, 540, 66, Hang, true, 25);
            Press("Leave it for now", 1226, Tall - 86, 214, 60, leave, false, 21);
            Show();
        }

        public void Move(int move)
        {
            Pails next = _pails.After(move);
            if (next.Five == _pails.Five && next.Three == _pails.Three)
            {
                Play("sfx_click");
                return;
            }

            Play("sfx_water");
            _pails = next;
            Advise("");
            Show();
        }

        public void Hang()
        {
            Play("sfx_lever");
            if (_pails.Five == Pails.Wanted)
            {
                _solved();
                return;
            }

            Play("sfx_groan");
            Advise(_pails.Five == 0 ? "An empty pail won't lift anything." : _pails.Five < Pails.Wanted ? "The gate shivers, and stays put. That's too light." : "It lurches and jams. That's too heavy.");
        }

        private void Show()
        {
            int[] held = { _pails.Five, _pails.Three };
            for (int i = 0; i < 2; i++)
            {
                Ui.Place(_water[i], i == 0 ? 170 : 560, 640 - held[i] * Unit, i == 0 ? 270 : 220, held[i] * Unit);
                _amount[i].text = held[i] + (held[i] == 1 ? " gallon" : " gallons");
            }
        }
    }
}