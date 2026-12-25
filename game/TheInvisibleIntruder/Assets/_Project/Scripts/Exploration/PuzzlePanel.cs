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
        private readonly ExplorationHud _hud;
        private readonly Text _advice;

        protected PuzzlePanel(ExplorationHud hud, Action<string> play, string title, string task)
        {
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

        public ClaimPanel(ExplorationHud hud, Action<string> play, Action done)
            : base(hud, play, "How did she know?", "Here is what Madame told us. Decide how she could have known each thing.")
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

            Press(CheckLabel, 1130, Tall - 86, 310, 60, Check, true, 25);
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
            : base(hud, play, "The Thunder Machine", "Pull the levers in the order that makes a proper storm. The operator's card is on the left.")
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

    /// <summary>Who sat where on Thursday? Four guests, four belongings, five remarks from Madame's cards.</summary>
    public sealed class SeatingPanel : PuzzlePanel
    {
        private readonly int[] _guest = { -1, -1, -1, -1 };
        private readonly int[] _item = { -1, -1, -1, -1 };
        private readonly Button[] _guestButtons = new Button[4];
        private readonly Button[] _itemButtons = new Button[4];
        private readonly Action _solved;

        public SeatingPanel(ExplorationHud hud, Action<string> play, Action solved, Action leave)
            : base(hud, play, "Thursday's Sitting", "Four guests sat in a row. Click a card to change who sat there and what they wore.")
        {
            _solved = solved;
            Write("Madame's remarks", 60, 138, 700, 36, 27, Red, FontStyle.Italic);
            for (int i = 0; i < TentContent.SeatingRules.Length; i++)
            {
                Write("\u2022  " + TentContent.SeatingRules[i].Text, 60, 180 + i * 44, 1380, 40, 26, Ink);
            }

            Write("One more guest came: a Mr. Shore. And somebody wore a shell pin.", 60, 402, 1380, 36, 24, Brown, FontStyle.Italic);
            string[] seats = { "Far left", "Second", "Third", "Far right" };
            for (int i = 0; i < 4; i++)
            {
                int seat = i;
                float x = 60 + i * 348;
                Ui.Box(Page, "Card", x, 456, 336, 270, new Color(.82f, .75f, .60f), true);
                Write(seats[i], x, 468, 336, 36, 24, Brown, FontStyle.Italic, TextAnchor.MiddleCenter);
                _guestButtons[i] = Press("Who?", x + 18, 514, 300, 86, () => Turn(_guest, seat, TentContent.Guests, _guestButtons, "Who?"), false, 27);
                _itemButtons[i] = Press("Wearing what?", x + 18, 618, 300, 86, () => Turn(_item, seat, TentContent.Wore, _itemButtons, "Wearing what?"), false, 25);
            }

            Press("Leave it for now", 1000, Tall - 86, 210, 60, leave, false, 21);
            Press(CheckLabel, 1226, Tall - 86, 214, 60, Check, true, 21);
        }

        public void Fill()
        {
            int[] guests = { 3, 0, 2, 1 };
            int[] items = { 3, 0, 2, 1 };
            for (int i = 0; i < 4; i++)
            {
                while (_guest[i] != guests[i]) { Turn(_guest, i, TentContent.Guests, _guestButtons, "Who?"); }
                while (_item[i] != items[i]) { Turn(_item, i, TentContent.Wore, _itemButtons, "Wearing what?"); }
            }
        }

        /// <summary>Moves a card to the next name nobody else is using.</summary>
        private void Turn(int[] picks, int seat, string[] names, Button[] buttons, string blank)
        {
            Play("sfx_paper");
            Advise("");
            do
            {
                picks[seat] = picks[seat] == names.Length - 1 ? -1 : picks[seat] + 1;
            }
            while (picks[seat] >= 0 && Taken(picks, seat));
            Ui.SetButtonLabel(buttons[seat], picks[seat] < 0 ? blank : names[picks[seat]]);
            Mark(buttons[seat], picks[seat] >= 0);
        }

        private static bool Taken(int[] picks, int seat)
        {
            for (int i = 0; i < picks.Length; i++)
            {
                if (i != seat && picks[i] == picks[seat])
                {
                    return true;
                }
            }

            return false;
        }

        private void Check()
        {
            Dictionary<string, int> seats = new Dictionary<string, int>();
            for (int i = 0; i < 4; i++)
            {
                if (_guest[i] < 0 || _item[i] < 0)
                {
                    Advise("There are still gaps in the row.");
                    return;
                }

                seats[TentContent.Guests[_guest[i]]] = i;
                seats[TentContent.Wore[_item[i]]] = i;
            }

            foreach (SeatingRule rule in TentContent.SeatingRules)
            {
                if (!rule.Test(seats))
                {
                    Advise("That can't be right. The card says: " + rule.Text);
                    return;
                }
            }

            _solved();
        }
    }
}
