using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TheInvisibleIntruder.UI
{
    /// <summary>
    /// Small runtime uGUI toolkit. Screens are built in a fixed 1920x1080 design space that letterboxes
    /// inside any 16:9-friendly window. This keeps early screens consistent without editor-authored prefabs.
    /// </summary>
    public static class Ui
    {
        public const float DesignWidth = 1920f;
        public const float DesignHeight = 1080f;

        public static readonly Color Ink = new Color32(27, 36, 38, 255);
        public static readonly Color Deep = new Color32(12, 27, 31, 255);
        public static readonly Color Teal = new Color32(28, 72, 77, 255);
        public static readonly Color TealLight = new Color32(52, 108, 109, 255);
        public static readonly Color Cream = new Color32(246, 239, 225, 255);
        public static readonly Color Paper = new Color32(252, 247, 236, 255);
        public static readonly Color Amber = new Color32(217, 154, 61, 255);
        public static readonly Color AmberLight = new Color32(238, 198, 133, 255);
        public static readonly Color Rust = new Color32(165, 73, 47, 255);
        public static readonly Color Muted = new Color32(112, 124, 120, 255);
        public static readonly Color Sage = new Color32(156, 183, 163, 255);
        public static readonly Color Night = new Color32(8, 18, 22, 255);
        public static readonly Color Telephone = new Color32(46, 104, 107, 255);

        public static Font Font { get; private set; }
        public static Sprite Rounded { get; private set; }
        public static Sprite Pill { get; private set; }
        public static bool Ready { get; private set; }

        public static void Init()
        {
            if (Ready)
            {
                return;
            }

            Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (Font == null)
            {
                Font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            Rounded = MakeRoundedSprite(32, 7, "ui_rounded");
            Pill = MakeRoundedSprite(32, 15, "ui_pill");
            Ready = true;
        }

        public static void Place(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static Image CircleDot(Transform parent, string name, float x, float y, float diameter, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Place(rt, x, y, diameter, diameter);
            Image image = go.GetComponent<Image>();
            image.sprite = Pill;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static RawImage Picture(Transform parent, string name, Texture texture, float x, float y, float w, float h, bool raycast = false)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Place(rt, x, y, w, h);
            RawImage raw = go.GetComponent<RawImage>();
            raw.texture = texture;
            raw.color = Color.white;
            raw.raycastTarget = raycast;
            return raw;
        }

        public static RawImage Background(Transform parent, string name, Texture texture, Color? tint = null)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Stretch(rt);
            RawImage raw = go.GetComponent<RawImage>();
            raw.texture = texture;
            raw.color = tint ?? Color.white;
            raw.raycastTarget = false;
            return raw;
        }

        public static Sprite MakeVerticalGradient(Color top, Color bottom)
        {
            const int height = 64;
            Texture2D texture = new Texture2D(1, height, TextureFormat.RGBA32, false);
            texture.name = "ui_gradient";
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < height; y++)
            {
                float t = y / (float)(height - 1);
                texture.SetPixel(0, y, Color.Lerp(bottom, top, t));
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite MakeRoundedSprite(int size, int radius, string name)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = name;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f - half;
                    float py = y + 0.5f - half;
                    float qx = Mathf.Abs(px) - (half - radius);
                    float qy = Mathf.Abs(py) - (half - radius);
                    float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                    float distance = outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                    float alpha = Mathf.Clamp01(0.5f - distance);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            float border = radius + 1f;
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }

        public static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color color, bool rounded = true, bool raycast = false)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Place(rt, x, y, w, h);
            Image image = go.GetComponent<Image>();
            image.sprite = rounded ? Rounded : null;
            image.type = rounded ? Image.Type.Sliced : Image.Type.Simple;
            image.color = color;
            image.raycastTarget = raycast;
            return rt;
        }

        public static RectTransform FullOverlay(Transform parent, string name, Color tint)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Stretch(rt);
            Image image = go.GetComponent<Image>();
            image.color = tint;
            image.raycastTarget = true;
            return rt;
        }

        public static Text Label(Transform parent, string name, string text, float x, float y, float w, float h, int fontSize, Color color, TextAnchor alignment = TextAnchor.UpperLeft, FontStyle style = FontStyle.Normal)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Place(rt, x, y, w, h);
            Text label = go.GetComponent<Text>();
            label.font = Font;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.fontStyle = style;
            label.text = text;
            label.supportRichText = true;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            label.lineSpacing = 1.08f;
            return label;
        }

        public static Text CenteredLabel(Transform parent, string name, string text, float x, float y, float w, float h, int fontSize, Color color, FontStyle style = FontStyle.Normal)
        {
            return Label(parent, name, text, x, y, w, h, fontSize, color, TextAnchor.MiddleCenter, style);
        }

        public static Button Button(Transform parent, string text, float x, float y, float w, float h, UnityAction onClick, Color? background = null, Color? foreground = null, int fontSize = 26, bool pill = false, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            Color bg = background ?? Amber;
            Color fg = foreground ?? Ink;

            GameObject go = new GameObject("Button_" + text, typeof(RectTransform), typeof(Image), typeof(Button));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            Place(rt, x, y, w, h);

            Image image = go.GetComponent<Image>();
            image.sprite = pill ? Pill : Rounded;
            image.type = Image.Type.Sliced;
            image.color = bg;
            image.raycastTarget = true;

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.86f);
            colors.pressedColor = new Color(0.76f, 0.76f, 0.76f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.5f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.onClick.AddListener(onClick);

            Text label = Label(rt, "Label", text, alignment == TextAnchor.MiddleCenter ? 8f : 22f, 0f, w - (alignment == TextAnchor.MiddleCenter ? 16f : 34f), h, fontSize, fg, alignment, FontStyle.Bold);
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Mathf.Max(12, fontSize - 8);
            label.resizeTextMaxSize = fontSize;
            return button;
        }

        public static void SetButtonLabel(Button button, string text)
        {
            if (button == null)
            {
                return;
            }

            Text label = button.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = text;
            }
        }

        public static void SetButtonColors(Button button, Color bg, Color? fg = null)
        {
            if (button == null)
            {
                return;
            }

            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = bg;
            }

            if (fg.HasValue)
            {
                Text label = button.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.color = fg.Value;
                }
            }
        }

        public static void SetActive(Component component, bool active)
        {
            if (component != null && component.gameObject.activeSelf != active)
            {
                component.gameObject.SetActive(active);
            }
        }

        public static void DestroyChildren(Transform parent)
        {
            if (parent == null)
            {
                return;
            }

            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
            }
        }
    }
}
