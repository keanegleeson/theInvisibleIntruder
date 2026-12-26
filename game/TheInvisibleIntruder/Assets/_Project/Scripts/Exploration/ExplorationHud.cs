using System;
using System.Collections.Generic;
using TheInvisibleIntruder.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>The thin frame around the view: subtitles, questions, journal, close-ups, fades and cursor.</summary>
    public sealed class ExplorationHud
    {
        public const float BarHeight = 178f;
        public const string LeaveLabel = "I'll take a look around.";
        private const float ViewHeight = Ui.DesignHeight - BarHeight;

        private readonly RectTransform _canvas;
        private readonly RectTransform _view;
        private readonly RectTransform _bar;
        private readonly RectTransform _words;
        private readonly RectTransform _modal;
        private readonly RectTransform _menu;
        private readonly Image _fade;
        private readonly Text _caption;
        private readonly RawImage _cursor;
        private readonly Font _serif;
        private readonly Dictionary<PointerKind, Texture2D> _pointers = new Dictionary<PointerKind, Texture2D>();

        public bool CloseUpOpen { get; private set; }
        public bool JournalOpen { get; private set; }

        public ExplorationHud(RectTransform canvas, Action openJournal, Action openPhone, Action openMenu)
        {
            _canvas = canvas;
            _serif = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Times New Roman" }, 32);
            _view = Layer("View");
            _view.offsetMin = new Vector2(0, BarHeight);
            _bar = Frame("Bar");
            _modal = Frame("Modal");
            _menu = Frame("Menu");
            RectTransform fadeLayer = Layer("Fade");
            RectTransform cursorLayer = Layer("Cursor");

            Color brass = new Color(.66f, .47f, .22f);
            Ui.Box(_bar, "Wood", -1920, ViewHeight, 5760, BarHeight + 4, new Color(.045f, .075f, .078f), false, true);
            Ui.Box(_bar, "BrassEdge", -1920, ViewHeight, 5760, 3, brass, false);
            Ui.Box(_bar, "BrassLine", -1920, ViewHeight + 8, 5760, 1, new Color(.66f, .47f, .22f, .45f), false);
            Ui.Box(_bar, "Slate", 210, ViewHeight + 20, 1500, BarHeight - 38, new Color(.012f, .02f, .022f), true);
            BarButton("Journal", 28, 26, openJournal, brass);
            BarButton("Phone", 28, 98, openPhone, brass);
            BarButton("Menu", 1738, 56, openMenu, brass);
            GameObject words = new GameObject("Words", typeof(RectTransform));
            _words = words.GetComponent<RectTransform>();
            _words.SetParent(_bar, false);
            Ui.Stretch(_words);

            _fade = Ui.FullOverlay(fadeLayer, "Black", Color.black).GetComponent<Image>();
            _fade.raycastTarget = false;
            _caption = Style(Ui.CenteredLabel(fadeLayer, "Caption", "", 0, 0, 0, 0, 44, Ui.Cream));
            Ui.Stretch(_caption.rectTransform);

            foreach (PointerKind kind in Enum.GetValues(typeof(PointerKind)))
            {
                _pointers[kind] = DrawPointer(kind);
            }

            _cursor = Ui.Picture(cursorLayer, "Pointer", _pointers[PointerKind.Default], 0, 0, 60, 60);
        }

        public void SetPointer(PointerKind kind)
        {
            _cursor.texture = _pointers[kind];
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, Mouse.current.position.ReadValue(), null, out local);
            RectTransform rect = _cursor.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.pivot = kind == PointerKind.Default ? new Vector2(.18f, .9f) : new Vector2(.5f, .5f);
            rect.anchoredPosition = local;
        }

        public void SetFade(float amount, string caption)
        {
            _fade.color = new Color(0, 0, 0, amount);
            _caption.text = caption ?? "";
            _caption.color = new Color(.96f, .92f, .84f, amount);
        }

        public void ShowLine(SpokenLine line)
        {
            Ui.DestroyChildren(_words);
            Color speaker = line.speaker == "Nancy Drew" ? new Color(.62f, .80f, .78f) : Ui.AmberLight;
            Style(Ui.Label(_words, "Speaker", line.speaker, 246, ViewHeight + 32, 1400, 28, 20, speaker, TextAnchor.MiddleLeft, FontStyle.Italic));
            Style(Ui.Label(_words, "Line", line.text, 246, ViewHeight + 64, 1428, 84, 29, Ui.Cream));
        }

        /// <summary>A thought or notice in the bar, with no voice.</summary>
        public void ShowNote(string text)
        {
            Ui.DestroyChildren(_words);
            Style(Ui.Label(_words, "Note", text, 246, ViewHeight + 32, 1428, 110, 27, new Color(.90f, .84f, .70f), TextAnchor.MiddleLeft, FontStyle.Italic));
        }

        public void ShowQuestions(List<Question> questions, HashSet<string> asked, Action<Question> ask, Action leave)
        {
            Ui.DestroyChildren(_words);
            for (int i = 0; i <= questions.Count; i++)
            {
                Question question = i < questions.Count ? questions[i] : null;
                float x = 236 + i % 2 * 740;
                float y = ViewHeight + 26 + i / 2 * 42;
                bool old = question != null && asked.Contains(question.Id);
                Button button = Ui.Button(_words, question == null ? LeaveLabel : question.Text, x, y, 726, 38,
                    () => { if (question == null) { leave(); } else { ask(question); } },
                    new Color(.10f, .16f, .165f, .9f), old ? new Color(.55f, .60f, .58f) : Ui.Cream, 23, false, TextAnchor.MiddleLeft);
                Style(button.GetComponentInChildren<Text>());
            }
        }

        public void ShowChoices(string[] options, Action<int> choose)
        {
            Ui.DestroyChildren(_words);
            for (int i = 0; i < options.Length; i++)
            {
                int index = i;
                Button button = Ui.Button(_words, options[i], 236 + i % 2 * 740, ViewHeight + 26 + i / 2 * 42, 726, 38, () => choose(index),
                    new Color(.10f, .16f, .165f, .9f), Ui.Cream, 23, false, TextAnchor.MiddleLeft);
                Style(button.GetComponentInChildren<Text>());
            }
        }

        public void ShowMenu(Action resume, Action office, Action tent, Action barn, Action inn, Action finale, Action quit)
        {
            _bar.gameObject.SetActive(false);
            Ui.DestroyChildren(_menu);
            Ui.Box(_menu, "Shade", -1920, -1080, 2400, 3240, new Color(.01f, .015f, .03f, .7f), false);
            for (int i = 0; i < 60; i++)
            {
                Ui.Box(_menu, "Shade", 480 + i * 10, -1080, 10, 3240, new Color(.01f, .015f, .03f, .7f * Mathf.SmoothStep(1f, 0f, (i + 1) / 60f)), false);
            }

            Style(Ui.Label(_menu, "Series", "Nancy Drew", 130, 150, 600, 60, 40, new Color(.90f, .74f, .42f), TextAnchor.MiddleLeft, FontStyle.Italic));
            Style(Ui.Label(_menu, "Title", "The Invisible\nIntruder", 126, 212, 640, 190, 78, Ui.Cream));
            Ui.Box(_menu, "Line", 130, 424, 420, 2, new Color(.66f, .47f, .22f), false);
            float y = 470;
            if (resume != null)
            {
                y = MenuButton("Continue", y, resume);
            }

            y = MenuButton("Stop One: Pine Grove Camp", y, office);
            y = MenuButton("Stop Two: Madame Tarantella", y, tent);
            y = MenuButton("Stop Three: The Red Barn", y, barn);
            y = MenuButton("Stop Four: The Mountaintop Inn", y, inn);
            y = MenuButton("Stop Five: The Shell Collection", y, finale);
            MenuButton("Quit", y, quit);
        }

        public void HideMenu()
        {
            Ui.DestroyChildren(_menu);
            _bar.gameObject.SetActive(true);
        }

        private float MenuButton(string label, float y, Action action)
        {
            Button button = Ui.Button(_menu, label, 126, y, 540, 64, () => action(), new Color(.075f, .13f, .135f, .92f), new Color(.95f, .86f, .68f), 27, false, TextAnchor.MiddleLeft);
            Style(button.GetComponentInChildren<Text>());
            return y + 80;
        }

        /// <summary>Clears the space above the bar for a puzzle sheet.</summary>
        public RectTransform OpenPuzzle()
        {
            CloseModal();
            Ui.Box(_modal, "Dim", -1920, -1080, 5760, 2160, new Color(0, 0, 0, .55f), false, true);
            return _modal;
        }

        public void ClearWords()
        {
            Ui.DestroyChildren(_words);
        }

        public void OpenCloseUp(string name)
        {
            CloseUpOpen = true;
            Ui.DestroyChildren(_view);
            Texture texture = Resources.Load<Texture2D>("Rooms/close_" + name);
            Ui.Background(_view, "Desk", Texture2D.whiteTexture, new Color(.035f, .018f, .013f));
            float scale = Mathf.Min(_view.rect.width / texture.width, _view.rect.height / texture.height);
            Vector2 size = new Vector2(texture.width, texture.height) * scale;
            Ui.Picture(_view, "CloseUp", texture, (_view.rect.width - size.x) / 2, (_view.rect.height - size.y) / 2, size.x, size.y);
        }

        public void OpenJournal(string title, List<string> notes, string objective)
        {
            JournalOpen = true;
            Ui.DestroyChildren(_modal);
            Ui.Box(_modal, "Dim", -1920, -1080, 5760, 2160, new Color(0, 0, 0, .55f), false, true);
            Ui.Box(_modal, "Cover", 210, 70, 1500, 780, new Color(.20f, .065f, .05f), true);
            RectTransform page = Ui.Box(_modal, "Page", 234, 88, 1452, 744, new Color(.93f, .88f, .76f), true);
            Ui.Box(page, "Fold", 724, 0, 3, 744, new Color(.35f, .25f, .15f, .35f), false);
            Color ink = new Color(.10f, .13f, .25f);
            Style(Ui.Label(page, "Title", title, 60, 34, 660, 50, 38, ink, TextAnchor.MiddleLeft, FontStyle.Italic));
            Style(Ui.Label(page, "Objective", objective, 60, 92, 620, 60, 23, new Color(.52f, .16f, .10f)));
            for (int i = 0; i < notes.Count; i++)
            {
                bool left = i < 7;
                float x = left ? 60 : 780;
                float y = left ? 166 + i * 81 : 36 + (i - 7) * 78;
                Ui.Box(page, "Rule", x, y - 8, 620, 1, new Color(.3f, .4f, .5f, .3f), false);
                Style(Ui.Label(page, "Note", notes[i], x, y, 640, 68, 20, ink));
            }
        }

        public void CloseModal()
        {
            CloseUpOpen = JournalOpen = false;
            Ui.DestroyChildren(_view);
            Ui.DestroyChildren(_modal);
        }

        private void BarButton(string label, float x, float y, Action action, Color brass)
        {
            Button button = Ui.Button(_bar, label, x, ViewHeight + y, 154, 62, () => action(), new Color(.075f, .13f, .135f), new Color(.90f, .78f, .56f), 25);
            Style(button.GetComponentInChildren<Text>());
            Ui.Box(_bar, label + "Line", x + 22, ViewHeight + y + 65, 110, 2, brass, false);
        }

        /// <summary>A 1920x1080 area that stays at the bottom centre, whatever shape the window is.</summary>
        private RectTransform Frame(string name)
        {
            RectTransform rect = Layer(name);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 0f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(Ui.DesignWidth, Ui.DesignHeight);
            return rect;
        }

        private RectTransform Layer(string name)
        {
            RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(_canvas, false);
            Ui.Stretch(rect);
            return rect;
        }

        public Text Style(Text text)
        {
            text.font = _serif;
            text.raycastTarget = false;
            return text;
        }

        private static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            return Vector2.Distance(p, a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude));
        }

        private static float Distance(PointerKind kind, Vector2 p)
        {
            switch (kind)
            {
                case PointerKind.Look:
                    return Mathf.Min(Mathf.Abs(Vector2.Distance(p, new Vector2(-.12f, .14f)) - .42f), Segment(p, new Vector2(.2f, -.18f), new Vector2(.66f, -.64f)) - .04f);
                case PointerKind.Walk:
                    return Mathf.Min(Mathf.Min(Segment(p, new Vector2(0, .6f), new Vector2(-.46f, .1f)), Segment(p, new Vector2(0, .6f), new Vector2(.46f, .1f))), Segment(p, new Vector2(0, .55f), new Vector2(0, -.6f)));
                case PointerKind.Back:
                    return Mathf.Min(Mathf.Min(Segment(p, new Vector2(0, -.6f), new Vector2(-.46f, -.1f)), Segment(p, new Vector2(0, -.6f), new Vector2(.46f, -.1f))), Segment(p, new Vector2(0, -.55f), new Vector2(0, .6f)));
                case PointerKind.Talk:
                    float bubble = Mathf.Abs(new Vector2(p.x * .82f, (p.y - .12f) * 1.15f).magnitude - .5f);
                    float dots = Mathf.Min(Vector2.Distance(p, new Vector2(-.25f, .12f)), Mathf.Min(Vector2.Distance(p, new Vector2(0, .12f)), Vector2.Distance(p, new Vector2(.25f, .12f)))) - .03f;
                    return Mathf.Min(Mathf.Min(bubble, dots), Segment(p, new Vector2(-.3f, -.3f), new Vector2(-.46f, -.66f)));
                case PointerKind.Use:
                    return Mathf.Min(Mathf.Abs(p.magnitude - .5f), p.magnitude - .12f);
                default:
                    return Mathf.Min(Mathf.Min(Segment(p, new Vector2(-.62f, .78f), new Vector2(-.62f, -.34f)), Segment(p, new Vector2(-.62f, .78f), new Vector2(.2f, .02f))), Segment(p, new Vector2(-.62f, -.34f), new Vector2(.2f, .02f)));
            }
        }

        private static Texture2D DrawPointer(PointerKind kind)
        {
            const int size = 128;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            Color[] pixels = new Color[size * size];
            Color gold = new Color(1f, .82f, .48f);
            for (int i = 0; i < pixels.Length; i++)
            {
                Vector2 p = new Vector2((i % size + .5f) / size, (i / size + .5f) / size) * 2f - Vector2.one;
                float distance = Distance(kind, p);
                float core = Mathf.Clamp01((.075f - distance) * 40f);
                float edge = Mathf.Clamp01((.15f - distance) * 22f) * .85f;
                pixels[i] = new Color(gold.r * core, gold.g * core, gold.b * core, Mathf.Max(core, edge));
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }
    }
}
