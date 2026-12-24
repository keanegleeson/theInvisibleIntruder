using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TheInvisibleIntruder.Puzzles;
using TheInvisibleIntruder.Screens;
using TheInvisibleIntruder.UI;

namespace TheInvisibleIntruder.Core
{
    public sealed class DialogLine
    {
        public string Speaker;
        public string Text;

        public DialogLine(string speaker, string text)
        {
            Speaker = speaker;
            Text = text;
        }
    }

    /// <summary>
    /// Application root: owns the game state, builds the uGUI layers, and runs the Pine Grove slice flow
    /// (title -> prologue -> camp hub -> puzzles -> night watch -> resolution -> ending).
    /// </summary>
    public sealed class GameRoot : MonoBehaviour
    {
        public static GameRoot Instance { get; private set; }

        public GameState State { get; private set; }
        public IAudioService Audio { get; private set; }

        private Canvas _canvas;
        private RectTransform _screenLayer;
        private RectTransform _hudLayer;
        private RectTransform _overlayLayer;
        private RectTransform _toastLayer;

        private bool _inStory;
        private int _hintStage;
        private string _lastHintObjective = "";
        private Coroutine _toastRoutine;

        public RectTransform ScreenLayer { get { return _screenLayer; } }
        public RectTransform HudLayer { get { return _hudLayer; } }
        public RectTransform OverlayLayer { get { return _overlayLayer; } }

        // ------------------------------------------------------------------ LIFECYCLE

        private void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            Ui.Init();
            BuildCanvasAndEventSystem();
            Audio = new SilentAudioService();
            State = new GameState();
            ShowTitle();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void BuildCanvasAndEventSystem()
        {
            GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(Ui.DesignWidth, Ui.DesignHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            scaler.referencePixelsPerUnit = 100f;

            _screenLayer = CreateLayer("ScreenLayer", canvasGo.transform);
            _hudLayer = CreateLayer("HudLayer", canvasGo.transform);
            _overlayLayer = CreateLayer("OverlayLayer", canvasGo.transform);
            _toastLayer = CreateLayer("ToastLayer", canvasGo.transform);

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject eventSystemGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystemGo.transform.SetParent(transform, false);
                InputSystemUIInputModule module = eventSystemGo.GetComponent<InputSystemUIInputModule>();
                module.AssignDefaultActions();
            }
        }

        private static RectTransform CreateLayer(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Ui.Stretch(rt);
            return rt;
        }

        private void ClearScreen()
        {
            Ui.DestroyChildren(_screenLayer);
        }

        private void ClearHud()
        {
            Ui.DestroyChildren(_hudLayer);
        }

        private void ClearOverlay()
        {
            Ui.DestroyChildren(_overlayLayer);
        }

        public void ClearAllOverlays()
        {
            ClearOverlay();
        }

        // ------------------------------------------------------------------ TITLE

        public void ShowTitle()
        {
            _inStory = false;
            ClearScreen();
            ClearHud();
            ClearOverlay();
            Audio.PlayMusic("title");

            Ui.Background(ScreenLayer, "TitleBackdrop", Art.Backdrop("title"));
            Ui.Box(ScreenLayer, "TitleShade", 0, 0, 1920, 1080, new Color(0.015f, 0.04f, 0.05f, 0.26f), false);

            Ui.CenteredLabel(ScreenLayer, "TitleKicker", "A   N A N C Y   D R E W   M Y S T E R Y", 0, 172, 1920, 36, 25, Ui.AmberLight, FontStyle.Bold);
            Ui.CenteredLabel(ScreenLayer, "TitleMain", "THE INVISIBLE INTRUDER", 0, 228, 1920, 128, 96, Ui.Cream, FontStyle.Bold);
            Ui.Box(ScreenLayer, "TitleRule", 800, 372, 320, 3, Ui.Amber, false, false);
            Ui.CenteredLabel(ScreenLayer, "TitleSub", "Book One  ·  Pine Grove Camp  ·  Late August 1969", 0, 392, 1920, 46, 31, Ui.Cream);
            Ui.CenteredLabel(ScreenLayer, "TitleTag", "A cozy-gothic road trip mystery", 0, 442, 1920, 34, 22, Ui.Sage, FontStyle.Italic);

            float y = 552f;
            bool hasSave = SaveService.HasSave();
            if (hasSave)
            {
                GameState preview = SaveService.Load();
                string continueLabel = preview != null && preview.endingSeen ? "Continue  ·  The Road On" : "Continue";
                Ui.Button(ScreenLayer, continueLabel, 770, y, 380, 66, ContinueGame, Ui.Amber, Ui.Ink, 25, true);
                y += 82f;
            }

            Ui.Button(ScreenLayer, "New Game", 770, y, 380, 66, () =>
            {
                State = new GameState();
                SaveService.Delete();
                StartStory("pro_start");
            }, hasSave ? new Color(0.14f, 0.34f, 0.36f, 0.92f) : Ui.Amber, hasSave ? Ui.Cream : Ui.Ink, 25, true);
            y += 82f;

            Ui.Button(ScreenLayer, "Quit", 770, y, 380, 66, Application.Quit, new Color(0.14f, 0.34f, 0.36f, 0.92f), Ui.Cream, 25, true);

            Ui.CenteredLabel(ScreenLayer, "TitleFooter", "Vertical Slice  ·  Pine Grove Camp  ·  Original story, art & puzzles", 0, 1012, 1920, 30, 17, new Color(0.72f, 0.8f, 0.78f, 0.75f));
        }

        public void ContinueGame()
        {
            GameState loaded = SaveService.Load();
            if (loaded == null)
            {
                StartNewGame();
                return;
            }

            State = loaded;
            if (State.endingSeen)
            {
                ShowEnding();
                return;
            }

            if (State.storyActive && !string.IsNullOrEmpty(State.currentStoryNodeId) && StoryContent.Get(State.currentStoryNodeId) != null)
            {
                _inStory = true;
                ShowStoryNode(State.currentStoryNodeId);
                return;
            }

            EnterHub(string.IsNullOrEmpty(State.hubTab) ? "office" : State.hubTab, false);
        }

        public void StartNewGame()
        {
            State = new GameState();
            SaveService.Delete();
            _hintStage = 0;
            _lastHintObjective = "";
            StartStory("pro_start");
        }

        public void Save()
        {
            if (State != null)
            {
                SaveService.Save(State);
            }
        }

        public void RefreshAndSave()
        {
            GameContent.RefreshNotes(State);
            Save();
        }

        // ------------------------------------------------------------------ STORY SCREEN

        public void StartStory(string nodeId)
        {
            _inStory = true;
            State.storyActive = true;
            State.currentStoryNodeId = nodeId;
            ShowStoryNode(nodeId);
        }

        private static string StoryBackdrop(StoryNode node)
        {
            if (node.Id.StartsWith("nw_", StringComparison.Ordinal))
            {
                return "night";
            }

            if (node.Id.StartsWith("res_", StringComparison.Ordinal))
            {
                return node.Id == "res_hook" || node.Id == "res_end" ? "night" : "office_solved";
            }

            return "road";
        }

        private void ShowStoryNode(string nodeId)
        {
            StoryNode node = StoryContent.Get(nodeId);
            if (node == null)
            {
                Debug.LogWarning("[GameRoot] Unknown story node: " + nodeId);
                EnterHub("office");
                return;
            }

            _inStory = true;
            State.storyActive = true;
            State.currentStoryNodeId = nodeId;

            if (node.OnEnterFlags != null)
            {
                foreach (string flag in node.OnEnterFlags)
                {
                    State.AddFlag(flag);
                }
            }

            if (node.OnEnterEvidence != null)
            {
                foreach (string evidenceId in node.OnEnterEvidence)
                {
                    State.AddEvidence(evidenceId);
                }
            }

            if (node.Id == "res_end" || node.Id == "res_hook" || node.Id == "res_start")
            {
                State.AddFlag("in_pine_grove");
            }

            GameContent.RefreshNotes(State);
            Save();

            ClearScreen();
            ClearHud();
            ClearOverlay();
            Audio.PlayMusic(node.Id.StartsWith("nw_", StringComparison.Ordinal) ? "night-watch" : node.Id.StartsWith("res_", StringComparison.Ordinal) ? "resolution" : "road-dusk");

            Ui.Background(ScreenLayer, "StoryBackdrop", Art.Backdrop(StoryBackdrop(node)));
            Ui.Box(ScreenLayer, "StoryTopShade", 0, 0, 1920, 220, new Color(0.02f, 0.05f, 0.06f, 0.62f), false);

            Ui.Label(ScreenLayer, "StoryKicker", node.Kicker ?? "", 70, 42, 1300, 30, 20, Ui.Amber, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(ScreenLayer, "StoryLocation", node.Location ?? "", 70, 76, 1300, 36, 26, Ui.Cream, TextAnchor.MiddleLeft);
            Ui.Button(ScreenLayer, "Menu", 1722, 34, 130, 48, OpenMenu, new Color(0.13f, 0.31f, 0.33f, 0.9f), Ui.Cream, 18, true);

            RectTransform card = Ui.Box(ScreenLayer, "StoryCard", 70, 476, 1780, 566, new Color(0.035f, 0.085f, 0.10f, 0.94f), true, true);
            Ui.Box(card, "StoryAccent", 0, 0, 10, 566, Ui.Amber, false);

            float proseY = 44f;
            if (!string.IsNullOrEmpty(node.Speaker))
            {
                Ui.Label(card, "Speaker", node.Speaker, 56, 30, 1600, 34, 24, Ui.AmberLight, TextAnchor.MiddleLeft, FontStyle.Bold);
                proseY = 78f;
            }

            Ui.Label(card, "Prose", node.Text ?? "", 56, proseY, 1668, 252, 28, Ui.Cream, TextAnchor.UpperLeft);

            bool hasChoices = node.Choices != null && node.Choices.Length > 0;
            if (hasChoices)
            {
                int visibleIndex = 0;
                foreach (StoryChoice choice in node.Choices)
                {
                    if (!StoryContent.IsChoiceVisible(choice, State))
                    {
                        continue;
                    }

                    StoryChoice captured = choice;
                    Ui.Button(card, choice.Text, 56, 338 + visibleIndex * 69, 1260, 60, () => ChooseStory(captured), Ui.Amber, Ui.Ink, 23, false, TextAnchor.MiddleLeft);
                    visibleIndex++;
                }
            }
            else
            {
                Ui.Button(card, "Continue", 1440, 462, 284, 62, () => AdvanceStory(node), Ui.Amber, Ui.Ink, 24, true);
            }
        }

        private void ChooseStory(StoryChoice choice)
        {
            if (!string.IsNullOrEmpty(choice.SetFlag))
            {
                State.AddFlag(choice.SetFlag);
            }

            if (choice.Warmth != 0)
            {
                State.warmth += choice.Warmth;
            }

            if (!string.IsNullOrEmpty(choice.CompleteFlag))
            {
                State.AddFlag(choice.CompleteFlag);
            }

            GameContent.RefreshNotes(State);

            if (!string.IsNullOrEmpty(choice.OpenPhone))
            {
                Save();
                OpenPhone(choice.OpenPhone, choice.Next);
                return;
            }

            if (!string.IsNullOrEmpty(choice.Next))
            {
                ShowStoryNode(choice.Next);
            }
            else
            {
                ShowStoryNode(State.currentStoryNodeId);
            }
        }

        private void AdvanceStory(StoryNode node)
        {
            if (!string.IsNullOrEmpty(node.AutoNext))
            {
                ShowStoryNode(node.AutoNext);
                return;
            }

            if (!string.IsNullOrEmpty(node.EndAction))
            {
                ExecuteStoryEndAction(node.EndAction);
            }
        }

        private void ExecuteStoryEndAction(string action)
        {
            if (action == "enter_hub")
            {
                State.AddFlag("in_pine_grove");
                EnterHub("office");
                if (!State.HasFlag("hub_tip_shown"))
                {
                    State.AddFlag("hub_tip_shown");
                    RefreshAndSave();
                    ShowResult(
                        "PINE GROVE CAMP  ·  LATE AFTERNOON",
                        "Settling in at the lake",
                        "Lena Hart runs the camp office on the porch, and the old Four Seasons Window over the dining pass stands empty.\n\nUse the scene tabs on the left to look around. The Journal keeps every piece of evidence and every applied Field Note; Phone lets you call Carson or Hannah for advice; Hint gives you a nudge if you get stuck.",
                        null);
                }
                return;
            }

            if (action == "return_hub")
            {
                EnterHub("lake");
                Toast("The counter-haunt worked. Report in — or open the Case Board on the lake shore.");
                return;
            }

            if (action == "ending")
            {
                ShowEnding();
            }
        }

        // ------------------------------------------------------------------ PHONE

        public void OpenPhone(string friend, string returnNodeId = null)
        {
            ClearOverlay();
            new PhoneOverlay(this, friend, returnNodeId);
        }

        /// <summary>Called by PhoneOverlay when the receiver goes back on the hook.</summary>
        public void EndPhone(string returnNodeId)
        {
            if (!string.IsNullOrEmpty(returnNodeId))
            {
                ShowStoryNode(returnNodeId);
            }
            else
            {
                ClearOverlay();
                if (!_inStory)
                {
                    RefreshAndSave();
                    EnterHub(State.hubTab, false);
                }
            }
        }

        public void OpenPhoneChooser()
        {
            ClearOverlay();
            Ui.FullOverlay(OverlayLayer, "PhoneChooserDim", new Color(0.02f, 0.04f, 0.05f, 0.68f));
            RectTransform card = Ui.Box(OverlayLayer, "PhoneChooser", 520, 240, 880, 600, new Color(0.98f, 0.96f, 0.90f, 1f), true, true);
            Ui.Box(card, "Accent", 0, 0, 880, 10, Ui.Amber, false);
            Ui.Label(card, "Kicker", "CAMP TELEPHONE", 54, 40, 700, 26, 17, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Title", "Who would you like to call?", 54, 74, 772, 50, 34, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Note", "Carson and Hannah are home in River Heights. They can advise, coach, and steady you by phone — but they can't come to the lake.", 54, 136, 772, 76, 20, Ui.Ink);

            Ui.Button(card, "Call Carson Drew  —  legal advice and a level head", 54, 240, 772, 80, () => OpenPhone(PhoneContent.Carson), Ui.Teal, Ui.Cream, 22, false, TextAnchor.MiddleLeft);
            Ui.Button(card, "Call Hannah Gruen  —  kitchen coaching and common sense", 54, 336, 772, 80, () => OpenPhone(PhoneContent.Hannah), Ui.Teal, Ui.Cream, 22, false, TextAnchor.MiddleLeft);
            Ui.Button(card, "Back", 644, 500, 182, 56, ClearOverlay, new Color(0.86f, 0.83f, 0.76f, 1f), Ui.Ink, 21, true);
        }

        // ------------------------------------------------------------------ OVERLAYS: RESULT / DIALOG / HINTS / MENU

        public void ShowResult(string kicker, string title, string body, Action onClose = null)
        {
            ClearOverlay();
            Ui.FullOverlay(OverlayLayer, "ResultDim", new Color(0.02f, 0.04f, 0.05f, 0.68f));
            RectTransform card = Ui.Box(OverlayLayer, "ResultCard", 360, 190, 1200, 660, new Color(0.98f, 0.96f, 0.90f, 1f), true, true);
            Ui.Box(card, "Accent", 0, 0, 1200, 10, Ui.Amber, false);
            Ui.Label(card, "Kicker", kicker, 64, 44, 1072, 26, 17, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Title", title, 64, 80, 1072, 58, 38, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Box(card, "Rule", 64, 146, 1072, 2, new Color(0.6f, 0.55f, 0.45f, 0.35f), false, false);
            Ui.Label(card, "Body", body, 64, 166, 1072, 372, 24, Ui.Ink, TextAnchor.UpperLeft);
            Ui.Button(card, "Continue", 876, 566, 260, 60, () =>
            {
                ClearOverlay();
                if (onClose != null)
                {
                    onClose();
                }
            }, Ui.Teal, Ui.Cream, 23, true);
        }

        public void ShowDialog(string kicker, DialogLine[] lines, Action onDone)
        {
            int index = 0;
            Action render = null;
            render = () =>
            {
                ClearOverlay();
                Ui.FullOverlay(OverlayLayer, "DialogDim", new Color(0.02f, 0.04f, 0.05f, 0.64f));
                RectTransform card = Ui.Box(OverlayLayer, "DialogCard", 230, 250, 1460, 560, new Color(0.98f, 0.96f, 0.90f, 1f), true, true);
                Ui.Box(card, "Accent", 0, 0, 1460, 10, Ui.Amber, false);
                Ui.Label(card, "Kicker", kicker, 56, 38, 1300, 26, 17, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(card, "Speaker", lines[index].Speaker ?? "", 56, 80, 1300, 38, 26, Ui.Teal, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(card, "Body", lines[index].Text ?? "", 56, 132, 1348, 300, 27, Ui.Ink, TextAnchor.UpperLeft);
                int page = index;
                bool last = page >= lines.Length - 1;
                Ui.Button(card, last ? "Done" : "Continue", 1148, 468, 256, 58, () =>
                {
                    if (last)
                    {
                        ClearOverlay();
                        if (onDone != null)
                        {
                            onDone();
                        }
                    }
                    else
                    {
                        index++;
                        render();
                    }
                }, Ui.Amber, Ui.Ink, 23, true);
                Ui.Label(card, "Pager", (index + 1) + " / " + lines.Length, 56, 486, 200, 30, 17, Ui.Muted, TextAnchor.MiddleLeft);
            };
            render();
        }

        public void OpenHints()
        {
            string objective = GameContent.NextObjective(State);
            if (_lastHintObjective != objective)
            {
                _lastHintObjective = objective;
                _hintStage = 0;
            }

            string[] tiers = GameContent.HintTiers(State);
            ClearOverlay();
            Ui.FullOverlay(OverlayLayer, "HintDim", new Color(0.02f, 0.04f, 0.05f, 0.66f));
            RectTransform card = Ui.Box(OverlayLayer, "HintCard", 360, 144, 1200, 792, new Color(0.98f, 0.96f, 0.90f, 1f), true, true);
            Ui.Box(card, "Accent", 0, 0, 1200, 10, Ui.Amber, false);
            Ui.Label(card, "Kicker", "HINT", 44, 32, 600, 24, 16, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Title", "A nudge from the case file", 44, 60, 900, 46, 33, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Button(card, "Close", 984, 38, 170, 50, ClearOverlay, new Color(0.86f, 0.83f, 0.76f, 1f), Ui.Ink, 20, true);

            Ui.Label(card, "ObjLabel", "CURRENT OBJECTIVE", 44, 118, 400, 22, 14, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "ObjText", objective, 44, 142, 1104, 44, 22, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);

            float rowY = 204f;
            for (int i = 0; i < tiers.Length && i < 3; i++)
            {
                RectTransform row = Ui.Box(card, "HintRow" + i, 44, rowY, 1112, 150, new Color(0.93f, 0.90f, 0.82f, 1f), true, false);
                Ui.Label(row, "HintTag", "HINT " + (i + 1), 22, 14, 400, 22, 14, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);

                if (i < _hintStage)
                {
                    Ui.Label(row, "HintText", tiers[i], 22, 40, 1068, 102, 19, Ui.Ink, TextAnchor.UpperLeft);
                }
                else if (i == _hintStage)
                {
                    int target = i + 1;
                    Ui.Button(row, "Reveal hint " + target + " of 3", 22, 46, 380, 56, () =>
                    {
                        _hintStage = Mathf.Min(tiers.Length, _hintStage + 1);
                        State.hintsUsed++;
                        RefreshAndSave();
                        OpenHints();
                    }, Ui.Amber, Ui.Ink, 21, true);
                    Ui.Label(row, "Locked", "Revealed only if you want the next step.", 424, 46, 620, 56, 18, Ui.Muted, TextAnchor.MiddleLeft);
                }
                else
                {
                    Ui.Label(row, "Locked", "Hint " + (i + 1) + " is still tucked in the case file.", 22, 46, 1000, 56, 19, Ui.Muted, TextAnchor.MiddleLeft);
                }

                rowY += 164f;
            }

            Ui.Label(card, "Foot", "Hints never block anything — the puzzle solutions are yours to find.", 44, 728, 900, 30, 17, Ui.Muted, TextAnchor.MiddleLeft);
        }

        public void OpenMenu()
        {
            ClearOverlay();
            Ui.FullOverlay(OverlayLayer, "MenuDim", new Color(0.02f, 0.04f, 0.05f, 0.70f));
            RectTransform card = Ui.Box(OverlayLayer, "MenuCard", 610, 240, 700, 600, new Color(0.98f, 0.96f, 0.90f, 1f), true, true);
            Ui.Box(card, "Accent", 0, 0, 700, 10, Ui.Amber, false);
            Ui.Label(card, "Kicker", "PAUSED", 56, 44, 500, 26, 17, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Title", "The Invisible Intruder", 56, 80, 588, 48, 34, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Place", "Pine Grove Camp  ·  Vertical Slice", 56, 132, 588, 30, 19, Ui.Muted, TextAnchor.MiddleLeft);

            Ui.Button(card, "Resume", 56, 220, 588, 66, ClearOverlay, Ui.Teal, Ui.Cream, 24, true);
            Ui.Button(card, "Save & Return to Title", 56, 302, 588, 66, () =>
            {
                ClearOverlay();
                Save();
                ShowTitle();
            }, Ui.Amber, Ui.Ink, 24, true);
            Ui.Button(card, "Quit to Desktop", 56, 384, 588, 66, Application.Quit, new Color(0.86f, 0.83f, 0.76f, 1f), Ui.Ink, 24, true);
            Ui.Label(card, "AutosaveNote", "Progress is saved automatically at every discovery.", 56, 520, 588, 30, 18, Ui.Muted, TextAnchor.MiddleLeft);
        }

        public void Toast(string message)
        {
            if (_toastRoutine != null)
            {
                StopCoroutine(_toastRoutine);
            }

            _toastRoutine = StartCoroutine(ToastRoutine(message));
        }

        private IEnumerator ToastRoutine(string message)
        {
            Ui.DestroyChildren(_toastLayer);
            RectTransform box = Ui.Box(_toastLayer, "Toast", 560, 104, 800, 56, new Color(0.03f, 0.08f, 0.10f, 0.94f), true, false);
            Ui.Label(box, "ToastText", message, 20, 0, 760, 56, 20, Ui.AmberLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            yield return new WaitForSeconds(3.6f);
            Ui.DestroyChildren(_toastLayer);
            _toastRoutine = null;
        }

        // ------------------------------------------------------------------ HUB

        private sealed class HubAction
        {
            public string Label;
            public bool Enabled;
            public bool Done;
            public Action OnClick;

            public HubAction(string label, bool enabled, bool done, Action onClick)
            {
                Label = label;
                Enabled = enabled;
                Done = done;
                OnClick = onClick;
            }
        }

        private bool _pendingHubCallback;

        public void EnterHub(string tab = null, bool save = true)
        {
            if (!string.IsNullOrEmpty(tab))
            {
                State.hubTab = tab;
            }

            if (string.IsNullOrEmpty(State.hubTab))
            {
                State.hubTab = "office";
            }

            _inStory = false;
            State.storyActive = false;
            State.currentStoryNodeId = "";
            State.AddFlag("in_pine_grove");
            ClearScreen();
            ClearOverlay();
            ClearHud();
            Audio.PlayMusic("pinegrove");
            BuildHub();
            GameContent.RefreshNotes(State);
            if (save)
            {
                Save();
            }
        }

        private static string HubSceneLabel(string tab)
        {
            switch (tab)
            {
                case "kitchen":
                    return "Kitchen";
                case "dock":
                    return "Dock & Boathouse";
                case "lake":
                    return "Lake Shore";
                default:
                    return "Office & Porch";
            }
        }

        private static string HubBackdropKey(string tab, GameState state)
        {
            switch (tab)
            {
                case "kitchen":
                    return "kitchen";
                case "dock":
                    return "dock";
                case "lake":
                    return "shore";
                default:
                    return state.windowSolved ? "office_solved" : "office";
            }
        }

        private void BuildHub()
        {
            string tab = State.hubTab;
            Ui.Box(ScreenLayer, "HubBase", 0, 0, 1920, 1080, new Color(0.03f, 0.07f, 0.08f, 1f), false, false);
            Ui.Picture(ScreenLayer, "HubScenic", Art.Backdrop(HubBackdropKey(tab, State)), 320, 88, 1600, 560).uvRect = new Rect(0f, 0.19f, 1f, 0.62f);
            Ui.Box(ScreenLayer, "HubScenicShade", 320, 528, 1600, 120, new Color(0.025f, 0.06f, 0.07f, 0.80f), false, false);

            HubSceneDef scene = null;
            foreach (HubSceneDef def in GameContent.HubScenes)
            {
                if (def.Id == tab)
                {
                    scene = def;
                    break;
                }
            }

            Ui.Label(ScreenLayer, "SceneTitle", scene != null ? scene.Title : "Pine Grove Camp", 356, 540, 1400, 42, 33, Ui.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(ScreenLayer, "SceneDesc", scene != null ? scene.Description : "", 356, 584, 1520, 54, 19, new Color(0.76f, 0.84f, 0.8f, 1f), TextAnchor.UpperLeft);

            Ui.Box(ScreenLayer, "ActionPanel", 320, 648, 1600, 432, new Color(0.98f, 0.96f, 0.90f, 1f), false, true);
            Ui.Label(ScreenLayer, "ActionKicker", "WHAT DO YOU DO?", 356, 668, 600, 26, 16, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);

            BuildTopBar();
            BuildSidebar();

            List<HubAction> actions = BuildHubActions(tab);
            for (int i = 0; i < actions.Count && i < 8; i++)
            {
                HubAction action = actions[i];
                int col = i % 2;
                int row = i / 2;
                float x = 356 + col * 764;
                float y = 706 + row * 90;
                Color bg = !action.Enabled ? new Color(0.88f, 0.85f, 0.78f, 1f)
                    : action.Done ? new Color(0.84f, 0.80f, 0.70f, 1f)
                    : Ui.Teal;
                Color fg = !action.Enabled ? new Color(0.46f, 0.48f, 0.45f, 1f)
                    : action.Done ? Ui.Ink
                    : Ui.Cream;
                Button button = Ui.Button(ScreenLayer, action.Label, x, y, 734, 76, () =>
                {
                    if (action.OnClick != null)
                    {
                        action.OnClick();
                    }
                }, bg, fg, 21, true, TextAnchor.MiddleLeft);
                if (!action.Enabled)
                {
                    button.interactable = false;
                    ColorBlock cb = button.colors;
                    cb.disabledColor = Color.white;
                    cb.colorMultiplier = 1f;
                    button.colors = cb;
                }
            }
        }

        private void BuildTopBar()
        {
            Ui.Box(HudLayer, "TopBar", 0, 0, 1920, 86, new Color(0.032f, 0.072f, 0.084f, 0.98f), false, true);
            Ui.Box(HudLayer, "TopLine", 0, 86, 1920, 2, new Color(0.85f, 0.6f, 0.24f, 0.55f), false, false);
            Ui.Label(HudLayer, "Brand", "THE INVISIBLE INTRUDER", 32, 10, 430, 34, 24, Ui.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(HudLayer, "BrandSub", "PINE GROVE CAMP  ·  LATE AUGUST 1969", 32, 45, 430, 24, 13, Ui.AmberLight, TextAnchor.MiddleLeft, FontStyle.Bold);

            Ui.Box(HudLayer, "ObjectiveBox", 460, 15, 850, 56, new Color(0.10f, 0.27f, 0.29f, 0.94f), true, false);
            Ui.Label(HudLayer, "ObjectiveKicker", "OBJECTIVE", 484, 28, 112, 30, 15, Ui.Amber, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(HudLayer, "ObjectiveText", GameContent.NextObjective(State), 594, 17, 702, 52, 19, Ui.Cream, TextAnchor.MiddleLeft);

            Ui.Button(HudLayer, "Journal", 1326, 19, 128, 48, () => OpenJournal("evidence"), new Color(0.2f, 0.43f, 0.45f, 0.95f), Ui.Cream, 18, true);
            Ui.Button(HudLayer, "Phone", 1462, 19, 128, 48, OpenPhoneChooser, new Color(0.2f, 0.43f, 0.45f, 0.95f), Ui.Cream, 18, true);
            Ui.Button(HudLayer, "Hint", 1598, 19, 128, 48, OpenHints, Ui.Amber, Ui.Ink, 18, true);
            Ui.Button(HudLayer, "Menu", 1734, 19, 128, 48, OpenMenu, new Color(0.2f, 0.43f, 0.45f, 0.95f), Ui.Cream, 18, true);
        }

        private string PartnershipLabel()
        {
            if (State.warmth >= 2)
            {
                return "Close";
            }

            if (State.warmth >= 0)
            {
                return "Steady";
            }

            return "Strained";
        }

        private void BuildSidebar()
        {
            Ui.Box(HudLayer, "Sidebar", 0, 88, 320, 992, new Color(0.032f, 0.078f, 0.092f, 0.96f), false, true);
            Ui.Box(HudLayer, "SidebarEdge", 319, 88, 2, 992, new Color(0.85f, 0.6f, 0.24f, 0.35f), false, false);
            Ui.Label(HudLayer, "SideKicker", "PINE GROVE CAMP", 22, 104, 280, 22, 14, Ui.Amber, TextAnchor.MiddleLeft, FontStyle.Bold);

            float y = 136f;
            foreach (HubSceneDef scene in GameContent.HubScenes)
            {
                bool active = scene.Id == State.hubTab;
                string id = scene.Id;
                string label = scene.TabLabel.ToUpperInvariant();
                Button button = Ui.Button(HudLayer, label, 16, y, 288, 72, () => EnterHub(id), active ? Ui.Amber : new Color(0.11f, 0.28f, 0.30f, 0.90f), active ? Ui.Ink : Ui.Cream, 21, false, TextAnchor.MiddleLeft);
                if (active)
                {
                    Ui.Box(button.transform, "ActiveBar", 0, 10, 6, 52, Ui.Ink, false, false);
                }

                y += 82f;
            }

            RectTransform file = Ui.Box(HudLayer, "CaseFileBox", 16, y + 14, 288, 262, new Color(0.055f, 0.135f, 0.155f, 0.9f), true, false);
            Ui.Label(file, "FileKicker", "CASE FILE", 22, 18, 240, 24, 14, Ui.Amber, TextAnchor.MiddleLeft, FontStyle.Bold);

            AddFileRow(file, 52, "Evidence logged", State.evidenceIds.Count + " / " + GameContent.EvidenceCatalog.Length);
            AddFileRow(file, 88, "Field Notes", State.fieldNoteIds.Count + " / " + GameContent.FieldNotes.Length);
            AddFileRow(file, 124, "Kitchen Notes", State.kitchenNoteIds.Count + " / " + GameContent.KitchenNotes.Length);
            Ui.Box(file, "FileRule", 22, 166, 244, 1, new Color(0.85f, 0.62f, 0.3f, 0.35f), false, false);
            AddFileRow(file, 180, "Ned & Nancy", PartnershipLabel());

            Ui.Label(HudLayer, "SideFoot", "Autosave active  ·  Pine Grove Slice", 22, 1018, 280, 26, 15, new Color(0.6f, 0.7f, 0.68f, 0.85f), TextAnchor.MiddleLeft);
            Ui.Label(HudLayer, "SideFoot2", "Carson & Hannah are a phone call away.", 22, 1044, 280, 24, 15, new Color(0.6f, 0.7f, 0.68f, 0.85f), TextAnchor.MiddleLeft);
        }

        private static void AddFileRow(RectTransform parent, float y, string label, string value)
        {
            Ui.Label(parent, "RowLabel", label, 22, y, 160, 28, 17, new Color(0.78f, 0.84f, 0.8f, 1f), TextAnchor.MiddleLeft);
            Ui.Label(parent, "RowValue", value, 150, y, 116, 28, 18, Ui.Cream, TextAnchor.MiddleRight, FontStyle.Bold);
        }

        private List<HubAction> BuildHubActions(string tab)
        {
            List<HubAction> actions = new List<HubAction>();
            if (tab == "office")
            {
                bool metLena = State.HasFlag("met_lena");
                actions.Add(new HubAction("Talk with Lena Hart", true, metLena, () =>
                {
                    if (State.HasFlag("met_lena"))
                    {
                        ShowDialog("CAMP OFFICE  ·  LENA HART", new[]
                        {
                            new DialogLine("Lena Hart", "The crate is in the boathouse, and the window frames are above the dining pass. If you can fit those panels back where they belong, I'll believe in old stories again."),
                            new DialogLine("Lena Hart", "And Nancy — I keep looking at that telephone. Whoever called you knew you were coming. Let's find out who around here knew it too.")
                        }, null);
                    }
                    else
                    {
                        RunLenaIntro();
                    }
                }));

                bool metElias = State.HasFlag("met_elias");
                actions.Add(new HubAction(metElias ? "Talk with Elias Prizer — shells & labels" : "Talk with Elias Prizer", true, metElias, () =>
                {
                    if (State.HasFlag("met_elias"))
                    {
                        string extra = State.HasEvidence("shell_card")
                            ? "You found a card in the rafters, didn't you? Prizer & Son. Ask yourself why a buyer signs his son's name and not his own."
                            : "Conus gloriamaris, Miss Drew. Learn the name, and learn to ask who wrote the label.";
                        ShowDialog("DINING PORCH  ·  ELIAS PRIZER", new[]
                        {
                            new DialogLine("Elias Prizer", extra)
                        }, null);
                    }
                    else
                    {
                        RunEliasIntro();
                    }
                }));

                if (!State.HasFlag("panels_found"))
                {
                    actions.Add(new HubAction("The Four Seasons Window  —  panels are missing", false, false, null));
                }
                else if (!State.windowSolved)
                {
                    actions.Add(new HubAction("Assemble the Four Seasons Window", true, false, () => OpenFourSeasons(false)));
                }
                else
                {
                    actions.Add(new HubAction("View the completed Four Seasons Window", true, true, () => OpenFourSeasons(true)));
                }

                actions.Add(new HubAction("Use the camp telephone", true, false, OpenPhoneChooser));
            }
            else if (tab == "kitchen")
            {
                bool pantry = State.HasFlag("pantry_searched");
                bool recipe = State.HasFlag("recipe_found");
                bool cooked = State.kitchenDone;

                actions.Add(new HubAction(pantry ? "Look in the pantry again" : "Search the pantry", true, pantry, () =>
                {
                    if (State.HasFlag("pantry_searched"))
                    {
                        ShowResult("KITCHEN  ·  THE PANTRY", "The locked pantry shelf", GameContent.FindEvidence("grocery_receipt").Detail, null);
                    }
                    else
                    {
                        RunPantrySearch();
                    }
                }));

                actions.Add(new HubAction(recipe ? "Read Lena's recipe card again" : (pantry ? "Find Lena's recipe card" : "Find Lena's recipe card  —  check the pantry first"), pantry, recipe, () =>
                {
                    if (pantry)
                    {
                        if (State.HasFlag("recipe_found"))
                        {
                            EvidenceDef card = GameContent.FindEvidence("recipe_card");
                            ShowResult("KITCHEN  ·  RECIPE BOX", card.Title, card.Detail, null);
                        }
                        else
                        {
                            RunRecipeCard();
                        }
                    }
                }));

                string cookLabel = cooked ? "Review Hannah's Kitchen Note" : (recipe ? "Cook mushroom barley soup" : "Cook mushroom barley soup  —  find the recipe first");
                bool canCook = cooked || recipe;
                actions.Add(new HubAction(cookLabel, canCook, cooked, () =>
                {
                    if (State.kitchenDone)
                    {
                        NoteDef note = GameContent.FindKitchenNote("cooking_with_care");
                        ShowResult("KITCHEN NOTE  ·  MUSHROOM BARLEY SOUP", note.Title, note.Body + "\n\n" + note.WhyItMatters, null);
                    }
                    else
                    {
                        OpenSoup();
                    }
                }));

                actions.Add(new HubAction("Call Hannah for kitchen advice", true, false, () => OpenPhone(PhoneContent.Hannah)));
            }
            else if (tab == "dock")
            {
                bool knowsCrate = State.HasFlag("met_lena");
                string crateLabel = State.HasFlag("panels_found") ? "Remember the opened crate" : (knowsCrate ? "Open the marked crate" : "Open the marked crate  —  ask Lena first");
                actions.Add(new HubAction(crateLabel, knowsCrate, State.HasFlag("panels_found"), () =>
                {
                    if (State.HasFlag("panels_found"))
                    {
                        ShowResult("BOATHOUSE  ·  THE CRATE", "DINING PORCH  —  GLASS", "The straw-lined crate is empty now. Its four panels — poppy, wheat, violet and snowdrop — are waiting in the dining-porch transom at the Office & Porch.", null);
                    }
                    else
                    {
                        RunOpenCrate();
                    }
                }));

                actions.Add(new HubAction(State.HasFlag("lock_checked") ? "Check the boathouse lock again" : "Check the boathouse lock", true, State.HasFlag("lock_checked"), () =>
                {
                    if (State.HasFlag("lock_checked"))
                    {
                        ShowResult("BOATHOUSE  ·  THE LOCK", "Scratches at the hasp", GameContent.FindEvidence("fresh_mud").Detail, null);
                    }
                    else
                    {
                        State.AddFlag("lock_checked");
                        ClearScreen();
                        ClearHud();
                        EnterHub("dock", false);
                        ShowEvidenceResult("fresh_mud", "CLUE LOGGED  ·  BOATHOUSE LOCK", () => EnterHub("dock"));
                    }
                }));

                actions.Add(new HubAction(State.HasFlag("cleat_found") ? "Examine the dock cleat again" : "Examine the dock cleat", true, State.HasFlag("cleat_found"), () =>
                {
                    if (State.HasFlag("cleat_found"))
                    {
                        ShowResult("DOCK  ·  THE CLEAT", "Fresh hemp fibers", GameContent.FindEvidence("rope_fibers").Detail, null);
                    }
                    else
                    {
                        State.AddFlag("cleat_found");
                        ClearScreen();
                        ClearHud();
                        EnterHub("dock", false);
                        ShowEvidenceResult("rope_fibers", "CLUE LOGGED  ·  DOCK CLEAT", () => EnterHub("dock"));
                    }
                }));

                actions.Add(new HubAction(State.HasFlag("rafters_checked") ? "Search the rafters again" : "Search the boathouse rafters", true, State.HasFlag("rafters_checked"), () =>
                {
                    if (State.HasFlag("rafters_checked"))
                    {
                        ShowResult("BOATHOUSE  ·  THE RAFTERS", "A buyer's calling card", GameContent.FindEvidence("shell_card").Detail, null);
                    }
                    else
                    {
                        State.AddFlag("rafters_checked");
                        ClearScreen();
                        ClearHud();
                        EnterHub("dock", false);
                        ShowEvidenceResult("shell_card", "CLUE LOGGED  ·  BOATHOUSE RAFTERS", () => EnterHub("dock"));
                    }
                }));
            }
            else if (tab == "lake")
            {
                bool canRead = State.HasFlag("cleat_found");
                actions.Add(new HubAction(State.HasFlag("waterline_checked") ? "Review what George found in the reeds" : (canRead ? "Read the waterline with George" : "Read the waterline with George  —  inspect the dock cleat first"), canRead, State.HasFlag("waterline_checked"), () =>
                {
                    if (canRead)
                    {
                        if (State.HasFlag("waterline_checked"))
                        {
                            ShowResult("LAKE SHORE  ·  THE REEDS", "A cable under the silt", GameContent.FindEvidence("drag_marks").Detail, null);
                        }
                        else
                        {
                            State.AddFlag("waterline_checked");
                            EnterHub("lake", false);
                            ShowEvidenceResult("drag_marks", "CLUE LOGGED  ·  THE REEDS", () => EnterHub("lake"));
                        }
                    }
                }));

                bool canRoster = State.IsPuzzlePrerequisitesForWatch();
                actions.Add(new HubAction(State.watchSolved ? "Review the Night Watch roster" : (canRoster ? "Plan the Night Watch roster" : "Plan the Night Watch roster  —  scout the lake first"), canRoster, State.watchSolved, () =>
                {
                    OpenNightWatch();
                }));

                if (State.watchSolved && !State.HasFlag("nightwatch_done"))
                {
                    actions.Add(new HubAction("Begin the Night Watch", true, false, () => StartStory("nw_start")));
                }
                else if (State.HasFlag("nightwatch_done"))
                {
                    bool canCase = State.HasFlag("counter_haunt_ready");
                    actions.Add(new HubAction(canCase ? "Open the Case Board" : "Open the Case Board  —  finish the counter-haunt first", canCase, State.caseSolved, OpenCaseBoard));
                }
                else if (!State.watchSolved && canRoster)
                {
                    actions.Add(new HubAction("Begin the Night Watch  —  solve the roster first", false, false, null));
                }
            }

            return actions;
        }

        private void ShowEvidenceResult(string evidenceId, string kicker, Action onClose)
        {
            EvidenceDef def = GameContent.FindEvidence(evidenceId);
            if (def == null)
            {
                RefreshAndSave();
                if (onClose != null)
                {
                    onClose();
                }

                return;
            }

            State.AddEvidence(evidenceId);
            RefreshAndSave();
            string next = GameContent.NextObjective(State);
            ShowResult(kicker, def.Title, def.Detail + "\n\nNext step: " + next, onClose);
        }

        // ------------------------------------------------------------------ HUB DIALOGUES AND DISCOVERIES

        private void RunLenaIntro()
        {
            ShowDialog("CAMP OFFICE  ·  LENA HART", new[]
            {
                new DialogLine("Lena Hart", "You must be Nancy Drew. Thank you for coming. I've had an offer to buy Pine Grove, and the price drops every time something strange happens on the lake."),
                new DialogLine("Nancy Drew", "What kind of strange?"),
                new DialogLine("Lena Hart", "A light in a locked boathouse. An empty canoe gliding out past the dock at dusk. And now my grandmother's Four Seasons Window has been taken down and crated like so much old lumber."),
                new DialogLine("Lena Hart", "Here is the offer. Read the part about 'appurtenances and service ways.' I don't own any service ways — or I didn't think I did. The window panels are in a crate in the boathouse. Please look around. I'd rather not lose the camp to a rumor.")
            }, () =>
            {
                State.AddFlag("met_lena");
                State.AddFlag("in_pine_grove");
                State.AddEvidence("offer_letter");
                RefreshAndSave();
                EnterHub("office", false);
                EvidenceDef letter = GameContent.FindEvidence("offer_letter");
                ShowResult("EVIDENCE LOGGED  ·  LENA'S OFFER LETTER", letter.Title, letter.Detail + "\n\nNew objective: meet the shell collector on the dining porch, and recover the window panels from the boathouse.", null);
            });
        }

        private void RunEliasIntro()
        {
            ShowDialog("DINING PORCH  ·  ELIAS PRIZER", new[]
            {
                new DialogLine("Elias Prizer", "Ah — a guest. Elias Prizer. I buy and sell shells. Only the rare ones, you understand. A quiet hobby for a quiet man."),
                new DialogLine("Nancy Drew", "Someone at this camp has an octopus in the lake, Mr. Prizer."),
                new DialogLine("Elias Prizer", "Do they? An octopus is a marine animal, Miss Drew. Eight arms with suckers, a beak, gills, three hearts. There has never been a freshwater octopus in Lake Sevanee."),
                new DialogLine("Elias Prizer", "The most expensive shell in the world is Conus gloriamaris — the Glory of the Sea. Rarity, condition, and provenance: who owned it, and where it came from. A label is only a claim, you know. Remember that when you see a dealer's card.")
            }, () =>
            {
                State.AddFlag("met_elias");
                State.AddFlag("knows_glory");
                RefreshAndSave();
                EnterHub("office", false);
                ShowResult("FIELD LESSON LEARNED", "The octopus and the Glory of the Sea", "A real octopus is marine, with suckers, a beak, and gills — so a rubber lake 'monster' is a prop.\n\nAnd Conus gloriamaris, the Glory of the Sea, is precious only when its provenance is true. A label or a dealer's card is a claim you can test.", null);
            });
        }

        private void RunPantrySearch()
        {
            State.AddFlag("pantry_searched");
            State.AddEvidence("grocery_receipt");
            RefreshAndSave();
            EnterHub("kitchen", false);
            EvidenceDef receipt = GameContent.FindEvidence("grocery_receipt");
            ShowResult("CLUE LOGGED  ·  KITCHEN PANTRY", receipt.Title, receipt.Detail + "\n\nNext step: find Lena's recipe card in the kitchen.", null);
        }

        private void RunRecipeCard()
        {
            State.AddFlag("recipe_found");
            State.AddEvidence("recipe_card");
            RefreshAndSave();
            EnterHub("kitchen", false);
            EvidenceDef card = GameContent.FindEvidence("recipe_card");
            ShowResult("EVIDENCE LOGGED  ·  LENA'S RECIPE CARD", card.Title, card.Detail + "\n\nNext step: cook mushroom barley soup with Hannah coaching by phone.", null);
        }

        private void RunOpenCrate()
        {
            State.AddFlag("panels_found");
            State.panelsFound = true;
            RefreshAndSave();
            EnterHub("office", false);
            ShowResult("THE CRATE IS OPEN", "Four panels of stained glass", "Straw parts around four leaded panels: a red poppy, golden wheat, a purple violet, and a white snowdrop. Each carries a season and a jewel.\n\nThey belong in the transom above the dining pass — the Four Seasons Window on the Office & Porch. Go assemble it.", null);
        }

        // ------------------------------------------------------------------ PUZZLE AND MINIGAME LAUNCHERS

        private void PrepareFullScreenPuzzle()
        {
            ClearScreen();
            ClearHud();
            ClearOverlay();
        }

        public void OpenFourSeasons(bool review)
        {
            PrepareFullScreenPuzzle();
            new FourSeasonsScreen(this, review);
        }

        public void OpenNightWatch()
        {
            PrepareFullScreenPuzzle();
            new NightWatchScreen(this);
        }

        public void OpenSoup()
        {
            PrepareFullScreenPuzzle();
            new SoupScreen(this);
        }

        public void OpenCaseBoard()
        {
            PrepareFullScreenPuzzle();
            new CaseBoardScreen(this);
        }

        public void CompleteFourSeasons(int[] placement)
        {
            State.windowPlacement = new[] { 0, 0, 0, 0 };
            for (int i = 0; i < 4 && i < placement.Length; i++)
            {
                State.windowPlacement[i] = placement[i];
            }

            State.windowSolved = true;
            State.AddEvidence("window_map_fragment");
            RefreshAndSave();
            EnterHub("office", false);
            ShowResult(
                "THE FOUR SEASONS WINDOW  ·  SOLVED",
                "The Winter panel swings open",
                "As the snowdrop glass settles into its lead, a thin spring latch clicks behind the frame. The panel swings inward, revealing a folded 1890s plan: service passages running from the dining porch, under the boathouse, to an old service court on the lake road.\n\nEvidence logged: Service-Passage Map.",
                null);
        }

        public void CompleteNightWatch(int[] postIndexes, int[] hours)
        {
            State.watchSolved = true;
            State.watchHours = new[] { 0, 0, 0, 0 };
            State.watchPosts = new[] { "", "", "", "" };
            string[] names = { "KitchenWindow", "LakePath", "Boathouse", "Dock" };
            for (int i = 0; i < 4; i++)
            {
                State.watchPosts[i] = postIndexes[i] >= 0 && postIndexes[i] < names.Length ? names[postIndexes[i]] : "";
                State.watchHours[i] = i < hours.Length ? hours[i] : 0;
            }

            RefreshAndSave();
            EnterHub("lake", false);
            ShowResult(
                "NIGHT WATCH ROSTER  ·  SOLVED",
                "Every pair has a post and a start time",
                "9:00 — Bess & Dave at the Kitchen Window\n10:00 — George & Burt on the Lake Path\n11:00 — Nancy & Ned in the Boathouse\n12:00 — Helen & Jim on the Dock\n\nThe lake shore is clear for the Night Watch. Begin it from Lake Shore.",
                null);
        }

        public void CompleteSoup()
        {
            State.kitchenDone = true;
            RefreshAndSave();
            EnterHub("kitchen", false);
            NoteDef note = GameContent.FindKitchenNote("cooking_with_care");
            ShowResult(
                "SUPPER IS SIMMERING  ·  KITCHEN NOTE UNLOCKED",
                "Mushroom Barley Soup for six",
                note.Body + "\n\nWhy it matters: " + note.WhyItMatters + "\n\nNext step: assemble the Four Seasons Window on the Office & Porch.",
                null);
        }

        public void CompleteCaseBoard()
        {
            State.caseSolved = true;
            RefreshAndSave();
            StartStory("res_start");
        }

        // ------------------------------------------------------------------ JOURNAL

        public void OpenJournal(string tab = "evidence")
        {
            BuildJournal(tab, -1);
        }

        private void BuildJournal(string tab, int selected)
        {
            ClearOverlay();
            Ui.FullOverlay(OverlayLayer, "JournalDim", new Color(0.02f, 0.04f, 0.05f, 0.70f));
            RectTransform card = Ui.Box(OverlayLayer, "JournalCard", 150, 70, 1620, 940, new Color(0.98f, 0.96f, 0.90f, 1f), true, true);
            Ui.Box(card, "Accent", 0, 0, 1620, 10, Ui.Amber, false);
            Ui.Label(card, "Kicker", "CASE JOURNAL", 48, 34, 500, 24, 16, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Title", "Nancy's Case Journal", 48, 58, 900, 48, 36, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Button(card, "Close", 1392, 38, 180, 52, ClearOverlay, new Color(0.86f, 0.83f, 0.76f, 1f), Ui.Ink, 20, true);

            int evidenceCount = State.evidenceIds.Count;
            int fieldCount = State.fieldNoteIds.Count;
            int kitchenCount = State.kitchenNoteIds.Count;
            float tabX = 48f;
            tabX = AddJournalTab(card, tab, "evidence", "Evidence " + evidenceCount + "/" + GameContent.EvidenceCatalog.Length, tabX);
            tabX = AddJournalTab(card, tab, "field", "Field Notes " + fieldCount + "/" + GameContent.FieldNotes.Length, tabX);
            tabX = AddJournalTab(card, tab, "kitchen", "Kitchen Notes " + kitchenCount + "/" + GameContent.KitchenNotes.Length, tabX);

            Ui.Box(card, "Rule", 48, 168, 1524, 2, new Color(0.6f, 0.55f, 0.45f, 0.35f), false, false);

            RectTransform detail = Ui.Box(card, "DetailPanel", 470, 190, 1102, 706, new Color(0.95f, 0.92f, 0.85f, 1f), true, false);

            if (tab == "evidence")
            {
                EvidenceDef[] catalog = GameContent.EvidenceCatalog;
                if (selected < 0 || selected >= catalog.Length)
                {
                    selected = 0;
                    for (int i = 0; i < catalog.Length; i++)
                    {
                        if (State.HasEvidence(catalog[i].Id))
                        {
                            selected = i;
                            break;
                        }
                    }
                }

                for (int i = 0; i < catalog.Length; i++)
                {
                    EvidenceDef def = catalog[i];
                    bool unlocked = State.HasEvidence(def.Id);
                    bool isSelected = i == selected;
                    int captured = i;
                    Button row = Ui.Button(card, unlocked ? def.Title : "— not yet logged —", 48, 190 + i * 55, 400, 49, () => BuildJournal("evidence", captured),
                        isSelected ? Ui.Teal : new Color(0.9f, 0.87f, 0.79f, 1f),
                        isSelected ? Ui.Cream : unlocked ? Ui.Ink : Ui.Muted, 18, false, TextAnchor.MiddleLeft);
                    if (!unlocked)
                    {
                        Ui.SetButtonColors(row, new Color(0.9f, 0.87f, 0.79f, 1f), Ui.Muted);
                        Text lbl = row.GetComponentInChildren<Text>();
                        if (lbl != null)
                        {
                            lbl.fontStyle = FontStyle.Italic;
                        }
                    }
                }

                EvidenceDef current = catalog[selected];
                bool have = State.HasEvidence(current.Id);
                Ui.Label(detail, "Kind", have ? current.Kind.ToUpperInvariant() : "UNLOGGED", 44, 36, 1000, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(detail, "Title", have ? current.Title : "Not yet discovered", 44, 64, 1014, 52, 36, have ? Ui.Ink : Ui.Muted, TextAnchor.MiddleLeft, FontStyle.Bold);
                if (have)
                {
                    Ui.Box(detail, "Rule", 44, 126, 1014, 2, new Color(0.6f, 0.55f, 0.45f, 0.35f), false, false);
                    Ui.Label(detail, "Summary", current.Summary, 44, 144, 1014, 84, 23, Ui.Teal, TextAnchor.UpperLeft, FontStyle.Bold);
                    Ui.Label(detail, "Detail", current.Detail, 44, 238, 1014, 360, 22, Ui.Ink, TextAnchor.UpperLeft);
                    Ui.Label(detail, "Foot", "Found at Pine Grove Camp  ·  Late August 1969", 44, 636, 1014, 30, 17, Ui.Muted, TextAnchor.MiddleLeft);
                }
                else
                {
                    Ui.Label(detail, "Locked", "Keep talking to people, looking closely at the camp, and following the strange things on the lake. New evidence will appear here as you log it.", 44, 150, 1014, 160, 24, Ui.Muted, TextAnchor.UpperLeft);
                }
            }
            else if (tab == "field")
            {
                NoteDef[] notes = GameContent.FieldNotes;
                if (selected < 0 || selected >= notes.Length)
                {
                    selected = 0;
                    for (int i = 0; i < notes.Length; i++)
                    {
                        if (State.fieldNoteIds.Contains(notes[i].Id))
                        {
                            selected = i;
                            break;
                        }
                    }
                }

                for (int i = 0; i < notes.Length; i++)
                {
                    NoteDef note = notes[i];
                    bool unlocked = State.fieldNoteIds.Contains(note.Id);
                    bool isSelected = i == selected;
                    int captured = i;
                    Ui.Button(card, unlocked ? note.Title : "— field note locked —", 48, 190 + i * 62, 400, 56, () => BuildJournal("field", captured),
                        isSelected ? Ui.Teal : new Color(0.9f, 0.87f, 0.79f, 1f),
                        isSelected ? Ui.Cream : unlocked ? Ui.Ink : Ui.Muted, 18, false, TextAnchor.MiddleLeft);
                }

                NoteDef cur = notes[selected];
                bool have = State.fieldNoteIds.Contains(cur.Id);
                Ui.Label(detail, "Kind", "FIELD NOTE", 44, 36, 1000, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(detail, "Title", cur.Title, 44, 64, 1014, 52, 34, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Box(detail, "Rule", 44, 126, 1014, 2, new Color(0.6f, 0.55f, 0.45f, 0.35f), false, false);
                if (have)
                {
                    Ui.Label(detail, "Sub", cur.Subtitle, 44, 142, 1014, 30, 20, Ui.Teal, TextAnchor.MiddleLeft, FontStyle.Bold);
                    Ui.Label(detail, "Body", cur.Body, 44, 186, 1014, 250, 22, Ui.Ink, TextAnchor.UpperLeft);
                    Ui.Box(detail, "WhyBox", 44, 452, 1014, 196, new Color(0.90f, 0.86f, 0.76f, 1f), true, false);
                    Ui.Label(detail, "WhyTag", "WHY IT MATTERS", 68, 470, 500, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
                    Ui.Label(detail, "WhyText", cur.WhyItMatters, 68, 500, 966, 136, 21, Ui.Ink, TextAnchor.UpperLeft);
                }
                else
                {
                    Ui.Label(detail, "Locked", "This note unlocks only after you discover the idea in the field and put it to use.\n\nLocked notes: " + notes.Length + "  ·  Unlocked: " + State.fieldNoteIds.Count + "\n\n" + cur.WhyItMatters, 44, 150, 1014, 320, 23, Ui.Muted, TextAnchor.UpperLeft);
                }
            }
            else
            {
                NoteDef[] notes = GameContent.KitchenNotes;
                NoteDef cur = notes[0];
                bool have = State.kitchenNoteIds.Contains(cur.Id);
                Ui.Button(card, have ? "Hannah's Kitchen Note: Cooking with Care" : "— kitchen note locked —", 48, 190, 400, 56, () => { },
                    Ui.Teal, have ? Ui.Cream : Ui.Muted, 18, false, TextAnchor.MiddleLeft);

                Ui.Label(detail, "Kind", "KITCHEN NOTE  ·  MUSHROOM BARLEY SOUP", 44, 36, 1000, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(detail, "Title", cur.Title, 44, 64, 1014, 52, 34, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Box(detail, "Rule", 44, 126, 1014, 2, new Color(0.6f, 0.55f, 0.45f, 0.35f), false, false);
                if (have)
                {
                    Ui.Label(detail, "Body", cur.Body, 44, 146, 1014, 270, 22, Ui.Ink, TextAnchor.UpperLeft);
                    Ui.Box(detail, "WhyBox", 44, 452, 1014, 196, new Color(0.90f, 0.86f, 0.76f, 1f), true, false);
                    Ui.Label(detail, "WhyTag", "WHY IT MATTERS", 68, 470, 500, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
                    Ui.Label(detail, "WhyText", cur.WhyItMatters, 68, 500, 966, 136, 21, Ui.Ink, TextAnchor.UpperLeft);
                }
                else
                {
                    Ui.Label(detail, "Locked", "Cook mushroom barley soup with Hannah coaching by phone to earn this Kitchen Note.\n\nGood cooking is care, preparation, and tasting as you go.", 44, 150, 1014, 240, 23, Ui.Muted, TextAnchor.UpperLeft);
                }
            }
        }

        private float AddJournalTab(RectTransform card, string currentTab, string tabId, string label, float x)
        {
            bool active = currentTab == tabId;
            Ui.Button(card, label, x, 112, 330, 48, () => BuildJournal(tabId, -1), active ? Ui.Teal : new Color(0.9f, 0.87f, 0.79f, 1f), active ? Ui.Cream : Ui.Ink, 19, true);
            return x + 340f;
        }

        // ------------------------------------------------------------------ ENDING

        public void ShowEnding()
        {
            _inStory = false;
            State.endingSeen = true;
            State.storyActive = false;
            State.currentStoryNodeId = "";
            Save();

            ClearScreen();
            ClearHud();
            ClearOverlay();
            Audio.PlayMusic("ending");

            Ui.Background(ScreenLayer, "EndingBackdrop", Art.Backdrop("ending"));
            Ui.Box(ScreenLayer, "EndingShade", 0, 0, 1920, 1080, new Color(0.02f, 0.05f, 0.07f, 0.28f), false);
            Ui.CenteredLabel(ScreenLayer, "EndingKicker", "E P I L O G U E", 0, 96, 1920, 32, 22, Ui.AmberLight, FontStyle.Bold);
            Ui.CenteredLabel(ScreenLayer, "EndingTitle", "THE ROAD GOES ON", 0, 134, 1920, 92, 72, Ui.Cream, FontStyle.Bold);

            RectTransform card = Ui.Box(ScreenLayer, "EndingCard", 340, 278, 1240, 648, new Color(0.035f, 0.08f, 0.095f, 0.92f), true, true);
            Ui.Box(card, "Accent", 0, 0, 1240, 10, Ui.Amber, false);
            Ui.Label(card, "CardTitle", "Pine Grove is safe for tonight.", 56, 34, 1128, 44, 30, Ui.AmberLight, TextAnchor.MiddleLeft, FontStyle.Bold);

            string p1 = "The sheriff's report names the buyer and the shell broker. The forged provenance, the hidden shipments, and the 'hauntings' all lead back to the same quiet scheme. Lena Hart signs a statement instead of an offer.";
            Ui.Label(card, "P1", p1, 56, 92, 1128, 100, 22, Ui.Cream, TextAnchor.UpperLeft);

            string p2;
            if (State.warmth >= 2)
            {
                p2 = "\"Together,\" Nancy says on the porch steps. Not a question this time. Ned's hand finds hers on the rail, and the word settles between them like a promise they have both been keeping all along.";
            }
            else if (State.warmth >= 0)
            {
                p2 = "They had argued on the road — about secrets, about who got to be brave. But when Ned's jacket settles around her shoulders and she rests her head against him, the argument is finally over. Together.";
            }
            else
            {
                p2 = "\"I should have told you everything on the road,\" Nancy says. \"And I should have given you room to work,\" Ned answers. They sit with it. Then his hand finds hers, and this time neither lets go. Together.";
            }

            Ui.Label(card, "P2", p2, 56, 200, 1128, 120, 22, Ui.Cream, TextAnchor.UpperLeft);

            string p3 = "Carson and Hannah are waiting at home with the porch light on. The phone on the camp desk rings once. Somewhere below the dining porch, a hidden door closes softly — and the next road waits.";
            Ui.Label(card, "P3", p3, 56, 332, 1128, 120, 22, Ui.Cream, TextAnchor.UpperLeft);

            Ui.Box(card, "Rule", 56, 466, 1128, 2, new Color(0.85f, 0.62f, 0.3f, 0.35f), false, false);
            string stats = "Evidence logged " + State.evidenceIds.Count + " / " + GameContent.EvidenceCatalog.Length +
                           "     ·     Field Notes " + State.fieldNoteIds.Count + " / " + GameContent.FieldNotes.Length +
                           "     ·     Kitchen Notes " + State.kitchenNoteIds.Count + " / " + GameContent.KitchenNotes.Length +
                           "     ·     Hints used " + State.hintsUsed;
            Ui.Label(card, "Stats", stats, 56, 484, 1128, 32, 19, Ui.AmberLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Next", "The Invisible Intruder will continue at Madame Tarantella's and the Red Barn — and at the Mountaintop Inn.", 56, 524, 1128, 30, 19, Ui.Sage, TextAnchor.MiddleLeft);

            Ui.Button(card, "Return to Title", 924, 566, 260, 58, ShowTitle, Ui.Amber, Ui.Ink, 22, true);

            Ui.CenteredLabel(ScreenLayer, "EndingFoot", "Vertical Slice  ·  Pine Grove Camp  ·  Original story, art & puzzles  ·  Fan-made project", 0, 990, 1920, 30, 17, new Color(0.86f, 0.88f, 0.82f, 0.85f));
        }
    }
}
