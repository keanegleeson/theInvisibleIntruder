using UnityEngine;

namespace TheInvisibleIntruder.Core
{
    /// <summary>
    /// Temporary boot screen used only to verify a clean Windows player build.
    /// Replaced by the real GameRoot and screen flow once the spine is in place.
    /// </summary>
    public sealed class SmokeBootstrap : MonoBehaviour
    {
        private Texture2D _background;
        private GUIStyle _eyebrow;
        private GUIStyle _title;
        private GUIStyle _subtitle;
        private GUIStyle _small;
        private GUIStyle _button;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _background = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            _background.SetPixel(0, 0, new Color(0.055f, 0.105f, 0.12f, 1f));
            _background.Apply();
        }

        private void OnDestroy()
        {
            if (_background != null)
            {
                Destroy(_background);
            }
        }

        private void EnsureStyles()
        {
            if (_title != null)
            {
                return;
            }

            float scale = Mathf.Max(1f, Screen.height / 1080f);

            _eyebrow = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(22f * scale),
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.86f, 0.68f, 0.36f, 1f) }
            };

            _title = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(84f * scale),
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                normal = { textColor = new Color(0.96f, 0.92f, 0.82f, 1f) }
            };

            _subtitle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(34f * scale),
                normal = { textColor = new Color(0.72f, 0.84f, 0.82f, 1f) }
            };

            _small = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(18f * scale),
                normal = { textColor = new Color(0.62f, 0.72f, 0.71f, 1f) }
            };

            _button = new GUIStyle(GUI.skin.button)
            {
                fontSize = Mathf.RoundToInt(20f * scale)
            };
        }

        private void OnGUI()
        {
            EnsureStyles();

            float w = Screen.width;
            float h = Screen.height;

            GUI.DrawTexture(new Rect(0f, 0f, w, h), _background);

            // Warm hairline and layered title card: deliberately minimal.
            Color previous = GUI.color;
            GUI.color = new Color(0.86f, 0.68f, 0.36f, 0.55f);
            GUI.DrawTexture(new Rect(w * 0.5f - 120f, h * 0.265f, 240f, 2f), Texture2D.whiteTexture);
            GUI.color = previous;

            GUI.Label(new Rect(0f, h * 0.29f, w, h * 0.05f), "PINE GROVE  ·  SMOKE BUILD", _eyebrow);
            GUI.Label(new Rect(0f, h * 0.35f, w, h * 0.14f), "THE INVISIBLE INTRUDER", _title);
            GUI.Label(new Rect(0f, h * 0.50f, w, h * 0.06f), "Setup build verified — Unity player is running.", _subtitle);

            string details = string.Format(
                "{0}  ·  Unity {1}  ·  {2} × {3}  ·  {4}",
                Application.productName,
                Application.unityVersion,
                Screen.width,
                Screen.height,
                Application.isEditor ? "Editor" : "Standalone player");

            GUI.Label(new Rect(0f, h * 0.60f, w, h * 0.04f), details, _small);
            GUI.Label(new Rect(0f, h * 0.655f, w, h * 0.04f), "This screen is temporary. The Pine Grove slice replaces it next.", _small);

            if (GUI.Button(new Rect(w * 0.5f - 80f, h * 0.80f, 160f, 40f), "Quit", _button))
            {
                Application.Quit();
            }
        }
    }
}
