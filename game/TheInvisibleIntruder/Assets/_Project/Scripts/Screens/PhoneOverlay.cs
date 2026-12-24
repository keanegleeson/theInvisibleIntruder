using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TheInvisibleIntruder.Core;
using TheInvisibleIntruder.UI;

namespace TheInvisibleIntruder.Screens
{
    /// <summary>
    /// Phone-friend call overlay for Carson and Hannah. They are never present in person:
    /// every interaction with them is a call like this one.
    /// </summary>
    public sealed class PhoneOverlay
    {
        private readonly GameRoot _app;
        private readonly string _friend;
        private readonly string _returnNodeId;
        private readonly List<PhoneTopic> _topics;
        private readonly string _opening;
        private readonly string[] _hintTiers;
        private int _selected = -1; // -1 opening, >=0 topic, -2 nudge
        private int _nudgeStage;

        public PhoneOverlay(GameRoot app, string friend, string returnNodeId)
        {
            _app = app;
            _friend = friend;
            _returnNodeId = returnNodeId;
            _topics = PhoneContent.GetTopics(friend, app.State);
            _opening = PhoneContent.OpeningLine(friend, app.State);
            _hintTiers = GameContent.HintTiers(app.State);
            Render();
        }

        private Color Accent
        {
            get { return _friend == PhoneContent.Hannah ? new Color(0.72f, 0.42f, 0.24f, 1f) : Ui.Teal; }
        }

        private void Render()
        {
            _app.ClearAllOverlays();
            RectTransform layer = _app.OverlayLayer;
            Ui.FullOverlay(layer, "PhoneDim", new Color(0.02f, 0.04f, 0.05f, 0.74f));

            RectTransform card = Ui.Box(layer, "PhoneCard", 300, 112, 1320, 856, new Color(0.98f, 0.96f, 0.90f, 1f), true, true);
            Ui.Box(card, "Accent", 0, 0, 1320, 12, Accent, false);

            // Header
            RectTransform avatar = Ui.Box(card, "Avatar", 56, 44, 96, 96, Accent, true, false);
            Ui.CenteredLabel(avatar, "Initial", PhoneContent.Initial(_friend), 0, 0, 96, 96, 48, Ui.Cream, FontStyle.Bold);
            Ui.Label(card, "Name", PhoneContent.DisplayName(_friend), 176, 44, 620, 46, 34, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "Role", PhoneContent.RoleLine(_friend), 176, 92, 620, 28, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);

            RectTransform live = Ui.Box(card, "LivePill", 1040, 50, 224, 38, new Color(0.87f, 0.92f, 0.84f, 1f), true, false);
            Ui.CircleDot(live, "LiveDot", 24, 19, 6f, new Color(0.27f, 0.56f, 0.36f, 1f));
            Ui.Label(live, "LiveText", "LINE CONNECTED", 40, 0, 170, 38, 14, new Color(0.2f, 0.42f, 0.28f, 1f), TextAnchor.MiddleLeft, FontStyle.Bold);

            Ui.Box(card, "HeaderRule", 56, 158, 1208, 2, new Color(0.6f, 0.55f, 0.45f, 0.35f), false, false);

            // Left: what is being said
            RectTransform stage = Ui.Box(card, "Stage", 56, 178, 760, 496, new Color(0.93f, 0.90f, 0.82f, 1f), true, false);
            Ui.Label(stage, "StageTag", "ON THE LINE", 34, 26, 400, 22, 14, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);

            string heading;
            string body;
            if (_selected == -1)
            {
                heading = PhoneContent.DisplayName(_friend) + ":";
                body = "\"" + _opening + "\"";
            }
            else if (_selected == -2)
            {
                heading = _friend == PhoneContent.Hannah ? "Hannah, thinking it over:" : "Carson, thinking it over:";
                int idx = Mathf.Clamp(_nudgeStage, 0, _hintTiers.Length - 1);
                body = _hintTiers[idx];
            }
            else
            {
                PhoneTopic topic = _topics[Mathf.Clamp(_selected, 0, _topics.Count - 1)];
                heading = _friend == PhoneContent.Hannah ? "Hannah:" : "Carson:";
                body = topic.Body;
            }

            Ui.Label(stage, "StageHeading", heading, 34, 58, 692, 32, 22, Ui.Teal, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(stage, "StageBody", body, 34, 102, 692, 368, 21, Ui.Ink, TextAnchor.UpperLeft);

            // Right: topics
            Ui.Label(card, "TopicsTag", "WHAT WOULD YOU LIKE TO ASK ABOUT?", 842, 180, 422, 22, 14, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            float ty = 212f;
            for (int i = 0; i < _topics.Count; i++)
            {
                int captured = i;
                bool active = _selected == i;
                Ui.Button(card, _topics[i].Label, 842, ty, 422, 62, () =>
                {
                    _selected = captured;
                    Render();
                }, active ? Ui.Teal : new Color(0.90f, 0.87f, 0.79f, 1f), active ? Ui.Cream : Ui.Ink, 19, true, TextAnchor.MiddleLeft);
                ty += 72f;
            }

            Ui.Label(card, "TopicNote", "Ask about as many things as you like. " + (_friend == PhoneContent.Hannah ? "Hannah knows her kitchen — and people." : "Carson listens like a lawyer and worries like a father."), 842, 596, 422, 76, 17, Ui.Muted, TextAnchor.UpperLeft);

            // Footer controls
            Ui.Button(card, _selected == -2 ? "Ask for another nudge" : "Ask for a nudge", 56, 708, 380, 60, () =>
            {
                _selected = -2;
                _app.State.hintsUsed++;
                _app.RefreshAndSave();
                _nudgeStage = Mathf.Min(_hintTiers.Length - 1, _nudgeStage + 1);
                Render();
            }, Ui.Teal, Ui.Cream, 21, true);

            Ui.Label(card, "FooterNote", "Character voices are text-only in this slice.", 470, 714, 520, 48, 17, Ui.Muted, TextAnchor.MiddleLeft);

            Ui.Button(card, "Hang up", 1034, 708, 230, 60, () =>
            {
                _app.EndPhone(_returnNodeId);
            }, Ui.Amber, Ui.Ink, 22, true);
        }
    }
}
