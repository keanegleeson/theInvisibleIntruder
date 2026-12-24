using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.UI
{
    /// <summary>
    /// Original procedurally painted placeholders for scenic backdrops and the Four Seasons panels.
    /// These stand in for final illustrated plates; every pixel here is generated in-house so the
    /// slice has a cohesive dusk-teal and amber look without external art dependencies.
    /// </summary>
    public static class Art
    {
        private static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

        public static Texture2D Backdrop(string key)
        {
            Texture2D cached;
            if (Cache.TryGetValue("bg_" + key, out cached) && cached != null)
            {
                return cached;
            }

            Canvas c;
            switch (key)
            {
                case "title":
                    c = BuildTitle();
                    break;
                case "road":
                    c = BuildRoad();
                    break;
                case "lake":
                    c = BuildLakeshore();
                    break;
                case "dock":
                    c = BuildDock();
                    break;
                case "shore":
                    c = BuildShore();
                    break;
                case "night":
                    c = BuildNight();
                    break;
                case "office":
                    c = BuildOffice(false);
                    break;
                case "office_solved":
                    c = BuildOffice(true);
                    break;
                case "kitchen":
                    c = BuildKitchen();
                    break;
                case "ending":
                    c = BuildEnding();
                    break;
                default:
                    c = BuildLakeshore();
                    break;
            }

            Texture2D texture = c.Finish("bg_" + key);
            Cache["bg_" + key] = texture;
            return texture;
        }

        public static Texture2D Panel(string id)
        {
            Texture2D cached;
            if (Cache.TryGetValue("panel_" + id, out cached) && cached != null)
            {
                return cached;
            }

            Canvas c = new Canvas(180, 240);
            switch (id)
            {
                case "poppy":
                    BuildPoppyPanel(c);
                    break;
                case "wheat":
                    BuildWheatPanel(c);
                    break;
                case "violet":
                    BuildVioletPanel(c);
                    break;
                default:
                    BuildSnowdropPanel(c);
                    break;
            }

            Texture2D texture = c.Finish("panel_" + id);
            Cache["panel_" + id] = texture;
            return texture;
        }

        // ------------------------------------------------------------------ TITLE

        private static Canvas BuildTitle()
        {
            Canvas c = new Canvas(960, 540);
            float hy = 330f;
            // Sky
            for (int y = 0; y < c.H; y++)
            {
                Color col;
                if (y < hy)
                {
                    float t = y / hy;
                    Color top = C(5, 14, 24);
                    Color mid = C(20, 48, 62);
                    Color low = C(58, 84, 86);
                    col = t < 0.62f ? Color.Lerp(top, mid, t / 0.62f) : Color.Lerp(mid, low, (t - 0.62f) / 0.38f);
                }
                else
                {
                    float t = (y - hy) / (c.H - hy);
                    col = Color.Lerp(C(22, 48, 56), C(5, 13, 18), t);
                }

                c.HLine(0, y, c.W, col);
            }

            // Stars
            uint seed = 1234567u;
            for (int i = 0; i < 150; i++)
            {
                float x = Rand(ref seed) * 960f;
                float y = Rand(ref seed) * 250f;
                float a = 0.25f + Rand(ref seed) * 0.55f * (1f - y / 250f);
                c.Circle(x, y, 0.6f + Rand(ref seed) * 1.1f, C(235, 242, 235), a, 1.2f);
            }

            // Moon and halo
            c.Glow(672, 118, 210, C(244, 214, 160), 0.34f);
            c.Circle(672, 118, 54, C(248, 236, 205), 1f, 1.4f);
            c.Circle(656, 104, 11, C(228, 214, 184), 0.5f, 2f);
            c.Circle(688, 134, 8, C(228, 214, 184), 0.45f, 2f);
            c.Circle(664, 140, 5, C(228, 214, 184), 0.4f, 2f);

            // Low horizon haze
            c.Glow(480, hy, 360, C(226, 148, 86), 0.30f);

            // Distant ridgeline
            c.FillBelowCurve(hy, 26f, 90f, 0.0052f, C(13, 34, 42), 1f, hy + 20f);
            // Far pines
            for (int i = 0; i < 70; i++)
            {
                float x = Rand(ref seed) * 960f;
                Pine(c, x, hy + 6, 10f + Rand(ref seed) * 8f, 26f + Rand(ref seed) * 34f, C(9, 25, 32), 0.92f);
            }

            // Left and right pine mass
            for (int i = 0; i < 26; i++)
            {
                float x = -20f + Rand(ref seed) * 250f;
                float h = 110f + Rand(ref seed) * 130f;
                Pine(c, x, hy + 30, 20f + Rand(ref seed) * 14f, h, C(6, 17, 22), 1f);
            }

            for (int i = 0; i < 22; i++)
            {
                float x = 760f + Rand(ref seed) * 220f;
                float h = 100f + Rand(ref seed) * 140f;
                Pine(c, x, hy + 22, 18f + Rand(ref seed) * 14f, h, C(6, 17, 22), 1f);
            }

            // Small far-shore cabin with one warm window
            c.Rect(748, 296, 44, 26, C(8, 18, 22));
            c.Tri(new Vector2(744, 297), new Vector2(796, 297), new Vector2(770, 276), C(6, 14, 18));
            c.Rect(762, 304, 9, 10, C(255, 205, 120), 1f);
            c.Glow(766, 309, 26, C(255, 190, 100), 0.45f);

            // Moon path on water
            for (int i = 0; i < 46; i++)
            {
                float t = i / 46f;
                float y = hy + 6 + t * (c.H - hy - 6);
                float w = 18f + t * 90f + Rand(ref seed) * 30f * t;
                float x = 672f + (Rand(ref seed) - 0.5f) * (14f + t * 90f);
                c.Rect(x - w * 0.5f, y, w, 1.6f + t * 1.6f, C(246, 214, 160), (1f - t) * 0.5f + 0.08f);
            }

            // Water ripples
            for (int i = 0; i < 70; i++)
            {
                float y = hy + 8 + Rand(ref seed) * (c.H - hy - 10);
                float x = Rand(ref seed) * 960f;
                c.Rect(x, y, 30f + Rand(ref seed) * 90f, 1.2f, C(120, 168, 170), 0.10f + Rand(ref seed) * 0.08f);
            }

            // Foreground reeds and bank
            c.Rect(0, 512, 960, 28, C(4, 11, 13));
            for (int i = 0; i < 46; i++)
            {
                float x = Rand(ref seed) * 280f;
                float h = 40f + Rand(ref seed) * 80f;
                c.Rect(x, 540 - h, 2.2f, h, C(4, 11, 13), 0.95f);
                if (Rand(ref seed) > 0.55f)
                {
                    c.Ellipse(x + 1, 540 - h, 3.2f, 10f, C(10, 20, 18), 0.95f);
                }
            }

            for (int i = 0; i < 18; i++)
            {
                float x = 900f + Rand(ref seed) * 80f;
                float h = 50f + Rand(ref seed) * 70f;
                c.Rect(x, 540 - h, 2.2f, h, C(4, 11, 13), 0.95f);
            }

            // Mist band at horizon
            c.Rect(0, hy - 4, 960, 10, C(230, 190, 150), 0.10f);
            return c;
        }

        // ------------------------------------------------------------------ ROADSIDE PAYPHONE

        private static Canvas BuildRoad()
        {
            Canvas c = new Canvas(960, 540);
            uint seed = 424242u;
            float hy = 300f;

            for (int y = 0; y < c.H; y++)
            {
                if (y < hy)
                {
                    float t = y / hy;
                    Color top = C(16, 32, 48);
                    Color mid = C(52, 82, 98);
                    Color low = C(232, 152, 88);
                    Color col = t < 0.68f ? Color.Lerp(top, mid, t / 0.68f) : Color.Lerp(mid, low, (t - 0.68f) / 0.32f);
                    c.HLine(0, y, c.W, col);
                }
                else
                {
                    float t = (y - hy) / (c.H - hy);
                    c.HLine(0, y, c.W, Color.Lerp(C(52, 66, 62), C(18, 27, 28), t));
                }
            }

            // Sun hanging low over the trees
            c.Glow(548, 286, 190, C(255, 186, 104), 0.5f);
            c.Circle(548, 286, 42, C(255, 214, 146), 1f, 2f);

            // Cloud bars
            c.Ellipse(300, 118, 150, 14, C(230, 170, 130), 0.20f);
            c.Ellipse(660, 86, 190, 17, C(214, 156, 130), 0.18f);
            c.Ellipse(430, 176, 120, 9, C(244, 190, 140), 0.22f);

            // Far tree line
            for (int i = 0; i < 90; i++)
            {
                float x = Rand(ref seed) * 960f;
                float h = 26f + Rand(ref seed) * 44f;
                float gap = Mathf.Abs(x - 500f) < 40f ? 0.35f : 1f;
                Pine(c, x, hy + 2, 11f + Rand(ref seed) * 7f, h * gap, C(20, 45, 52), 0.95f);
            }

            // Road surface
            c.Quad(new Vector2(452, hy), new Vector2(508, hy), new Vector2(800, 540), new Vector2(160, 540), C(40, 46, 52));
            // Shoulder lines
            c.Quad(new Vector2(450, hy), new Vector2(458, hy), new Vector2(190, 540), new Vector2(150, 540), C(196, 180, 150), 0.55f);
            c.Quad(new Vector2(502, hy), new Vector2(510, hy), new Vector2(810, 540), new Vector2(770, 540), C(196, 180, 150), 0.55f);

            // Center dashes, widening toward viewer
            for (int i = 0; i < 7; i++)
            {
                float t0 = i / 7f;
                float t1 = t0 + 0.055f;
                float y0 = Mathf.Lerp(hy + 4, 540, t0 * t0 * 0.8f + t0 * 0.2f);
                float y1 = Mathf.Lerp(hy + 4, 540, t1 * t1 * 0.8f + t1 * 0.2f);
                float w0 = Mathf.Lerp(1.5f, 9f, t0);
                float w1 = Mathf.Lerp(1.5f, 11f, t1);
                c.Quad(new Vector2(480 - w0, y0), new Vector2(480 + w0, y0), new Vector2(480 + w1, y1), new Vector2(480 - w1, y1), C(226, 168, 82), 0.9f);
            }

            // Warm sun streak on asphalt
            c.Quad(new Vector2(490, hy), new Vector2(540, hy), new Vector2(640, 540), new Vector2(470, 540), C(236, 156, 92), 0.13f);

            // Left foreground pine wall
            for (int i = 0; i < 16; i++)
            {
                float x = -10f + Rand(ref seed) * 210f;
                float h = 190f + Rand(ref seed) * 170f;
                Pine(c, x, 470 + Rand(ref seed) * 60f, 34f + Rand(ref seed) * 22f, h, C(7, 19, 24), 1f);
            }

            // Right background pines behind the booth
            for (int i = 0; i < 11; i++)
            {
                float x = 730f + Rand(ref seed) * 240f;
                float h = 140f + Rand(ref seed) * 150f;
                Pine(c, x, 398 + Rand(ref seed) * 40f, 26f + Rand(ref seed) * 16f, h, C(9, 24, 29), 1f);
            }

            // Ground shoulder at the booth
            c.Ellipse(712, 396, 150, 26, C(16, 26, 24), 0.9f);

            // Payphone booth
            float bx = 676f;
            float by = 214f;
            float bw = 86f;
            float bh = 176f;
            c.Rect(bx - 5, by + bh - 6, bw + 10, 10, C(9, 20, 22));
            c.Rect(bx, by, bw, bh, C(28, 86, 92));
            c.Rect(bx, by, 10, bh, C(20, 66, 72));
            c.Rect(bx + bw - 10, by, 10, bh, C(20, 66, 72));
            // Roof
            c.Rect(bx - 8, by - 16, bw + 16, 18, C(16, 44, 50));
            c.Rect(bx - 2, by - 24, bw + 4, 9, C(236, 190, 110), 0.85f);
            c.Glow(bx + bw * 0.5f, by - 18, 90, C(255, 190, 100), 0.28f);
            // Glass recess
            c.Rect(bx + 12, by + 14, bw - 24, 112, C(14, 38, 44));
            c.Rect(bx + 15, by + 18, bw - 30, 50, C(72, 138, 142), 0.55f);
            c.Rect(bx + 15, by + 70, bw - 30, 2.2f, C(200, 220, 210), 0.35f);
            // Phone unit
            c.Rect(bx + 32, by + 76, 24, 42, C(14, 22, 26));
            c.Rect(bx + 36, by + 82, 16, 14, C(58, 86, 88));
            c.Rect(bx + 30, by + 66, 28, 7, C(12, 18, 20));
            // Cord
            for (int i = 0; i < 9; i++)
            {
                c.Circle(bx + 28 - i * 1.2f, by + 98 + i * 6f, 1.6f, C(12, 18, 20), 0.9f, 1.2f);
            }

            // Little roadside sign post left of the booth
            c.Rect(556, 330, 5, 70, C(22, 34, 36));
            c.Rect(534, 322, 50, 24, C(232, 214, 176), 0.92f);
            c.Rect(542, 330, 34, 3, C(46, 82, 84), 0.8f);
            c.Rect(542, 337, 22, 3, C(46, 82, 84), 0.8f);

            // Two birds
            c.Line(300, 84, 310, 78, C(20, 34, 40), 1.4f);
            c.Line(310, 78, 320, 84, C(20, 34, 40), 1.4f);
            c.Line(344, 100, 352, 95, C(20, 34, 40), 1.2f);
            c.Line(352, 95, 360, 100, C(20, 34, 40), 1.2f);

            // Vignette
            c.Vignette(0.42f);
            return c;
        }

        // ------------------------------------------------------------------ LAKESHORE (DAY / GOLDEN HOUR)

        private static Canvas BuildLakeshore()
        {
            Canvas c = new Canvas(960, 540);
            uint seed = 99881u;
            float hy = 262f;

            for (int y = 0; y < c.H; y++)
            {
                if (y < hy)
                {
                    float t = y / hy;
                    Color top = C(46, 98, 112);
                    Color mid = C(104, 152, 156);
                    Color low = C(246, 200, 138);
                    Color col = t < 0.66f ? Color.Lerp(top, mid, t / 0.66f) : Color.Lerp(mid, low, (t - 0.66f) / 0.34f);
                    c.HLine(0, y, c.W, col);
                }
                else
                {
                    float t = (y - hy) / (c.H - hy);
                    c.HLine(0, y, c.W, Color.Lerp(C(96, 146, 148), C(22, 56, 64), Mathf.Pow(t, 0.8f)));
                }
            }

            c.Glow(700, 188, 230, C(255, 220, 150), 0.5f);
            c.Circle(700, 188, 38, C(255, 240, 204), 1f, 2f);

            // Clouds
            c.Ellipse(250, 96, 170, 16, C(255, 244, 226), 0.35f);
            c.Ellipse(330, 116, 110, 11, C(255, 238, 212), 0.28f);
            c.Ellipse(760, 84, 130, 12, C(255, 242, 222), 0.3f);

            // Hills
            c.FillBelowCurve(hy, 20f, 42f, 0.0038f, C(52, 92, 100), 0.9f, hy + 20f);
            c.FillBelowCurve(hy + 8, 14f, 26f, 0.007f, C(34, 68, 76), 0.95f, hy + 22f);

            // Far pines
            for (int i = 0; i < 80; i++)
            {
                float x = Rand(ref seed) * 960f;
                Pine(c, x, hy + 2, 10f + Rand(ref seed) * 7f, 22f + Rand(ref seed) * 34f, C(30, 62, 68), 0.95f);
            }

            // Sun path on water
            for (int i = 0; i < 50; i++)
            {
                float t = i / 50f;
                float y = hy + 4 + t * (c.H - hy);
                float w = 20f + t * 130f + Rand(ref seed) * 40f * t;
                float x = 700f + (Rand(ref seed) - 0.5f) * (16f + t * 130f);
                c.Rect(x - w * 0.5f, y, w, 1.8f + t * 2.4f, C(255, 226, 168), (1f - t) * 0.55f + 0.06f);
            }

            // Ripple bands
            for (int i = 0; i < 64; i++)
            {
                float y = hy + 8 + Rand(ref seed) * (c.H - hy - 10);
                float x = Rand(ref seed) * 960f;
                c.Rect(x, y, 36f + Rand(ref seed) * 100f, 1.3f, C(212, 236, 228), 0.10f);
            }

            // Near bank on the left
            c.FillBelowCurve(474, 520f, 46f, 0.0036f, C(26, 48, 42), 1f);
            for (int i = 0; i < 70; i++)
            {
                float x = Rand(ref seed) * 520f;
                float baseY = 540f - Mathf.Max(0f, (330f - x) * 0.14f);
                float h = 40f + Rand(ref seed) * 110f;
                c.Rect(x, baseY - h, 2.4f + Rand(ref seed) * 2f, h, Color.Lerp(C(22, 44, 34), C(74, 96, 54), Rand(ref seed)), 0.95f);
                if (Rand(ref seed) > 0.62f)
                {
                    c.Ellipse(x + 1.5f, baseY - h, 3.6f, 12f, C(92, 72, 42), 0.95f);
                }
            }

            // Small rowboat at the far end of the dock
            c.Ellipse(352, 418, 62, 10, C(18, 34, 40), 0.95f);
            c.Ellipse(352, 415, 56, 8, C(126, 84, 48), 0.95f);
            c.Rect(300, 398, 104, 4, C(88, 56, 34), 0.95f);
            c.Rect(306, 402, 5, 14, C(88, 56, 34));
            c.Rect(394, 402, 5, 14, C(88, 56, 34));

            c.Vignette(0.36f);
            return c;
        }

        // ------------------------------------------------------------------ DOCK & BOATHOUSE

        private static Canvas BuildDock()
        {
            Canvas c = new Canvas(960, 540);
            uint seed = 77812u;
            float hy = 258f;

            for (int y = 0; y < c.H; y++)
            {
                if (y < hy)
                {
                    float t = y / hy;
                    Color top = C(22, 56, 68);
                    Color mid = C(74, 122, 128);
                    Color low = C(240, 172, 104);
                    Color col = t < 0.68f ? Color.Lerp(top, mid, t / 0.68f) : Color.Lerp(mid, low, (t - 0.68f) / 0.32f);
                    c.HLine(0, y, c.W, col);
                }
                else
                {
                    float t = (y - hy) / (c.H - hy);
                    c.HLine(0, y, c.W, Color.Lerp(C(56, 104, 108), C(10, 30, 38), Mathf.Pow(t, 0.75f)));
                }
            }

            c.Glow(212, 236, 190, C(255, 196, 120), 0.52f);
            c.Circle(212, 236, 36, C(255, 226, 172), 1f, 2f);
            c.Ellipse(420, 92, 170, 14, C(240, 186, 140), 0.22f);
            c.Ellipse(600, 130, 110, 9, C(240, 190, 146), 0.18f);

            // Far hills and pines
            c.FillBelowCurve(hy, 16f, 40f, 0.004f, C(40, 74, 82), 0.92f, hy + 20f);
            for (int i = 0; i < 60; i++)
            {
                float x = Rand(ref seed) * 620f;
                Pine(c, x, hy + 3, 10f + Rand(ref seed) * 7f, 24f + Rand(ref seed) * 34f, C(22, 48, 56), 0.96f);
            }

            // Sun path
            for (int i = 0; i < 44; i++)
            {
                float t = i / 44f;
                float y = hy + 4 + t * (c.H - hy);
                float w = 18f + t * 110f + Rand(ref seed) * 30f * t;
                float x = 212f + (Rand(ref seed) - 0.5f) * (14f + t * 100f);
                c.Rect(x - w * 0.5f, y, w, 1.8f + t * 2f, C(255, 214, 150), (1f - t) * 0.5f + 0.05f);
            }

            // Ripples
            for (int i = 0; i < 60; i++)
            {
                float y = hy + 10 + Rand(ref seed) * (c.H - hy - 12);
                float x = Rand(ref seed) * 960f;
                c.Rect(x, y, 30f + Rand(ref seed) * 90f, 1.4f, C(200, 228, 222), 0.09f);
            }

            // Boathouse shadow on water
            c.Ellipse(790, 440, 170, 24, C(6, 18, 24), 0.5f);

            // Boathouse pilings
            for (int i = 0; i < 5; i++)
            {
                c.Rect(614 + i * 72, 396, 12, 90, C(16, 26, 28));
            }

            // Boathouse body
            c.Rect(606, 196, 330, 210, C(46, 58, 54));
            for (int i = 0; i < 14; i++)
            {
                c.Rect(606, 204 + i * 15, 330, 1.4f, C(34, 44, 42), 0.8f);
            }

            // Boathouse roof
            c.Quad(new Vector2(586, 200), new Vector2(956, 200), new Vector2(940, 166), new Vector2(614, 166), C(28, 34, 36));
            c.Quad(new Vector2(594, 168), new Vector2(946, 168), new Vector2(910, 128), new Vector2(652, 128), C(20, 26, 30));
            c.Rect(586, 196, 372, 8, C(16, 22, 24));

            // Open bay with warm lantern
            c.Rect(652, 242, 176, 164, C(7, 14, 18));
            c.Rect(652, 242, 176, 12, C(24, 32, 32));
            c.Rect(652, 242, 10, 164, C(24, 32, 32));
            c.Rect(818, 242, 10, 164, C(24, 32, 32));
            c.Circle(742, 274, 5, C(255, 206, 120), 1f, 1f);
            c.Glow(742, 274, 86, C(255, 186, 96), 0.5f);
            // Winch wheel silhouette in the bay
            c.Circle(706, 368, 20, C(22, 32, 34), 1f, 1.2f);
            c.Circle(706, 368, 12, C(7, 14, 18), 1f, 1.2f);
            c.Rect(704, 340, 4, 30, C(22, 32, 34));

            // Side window (warm-lit)
            c.Rect(862, 256, 46, 54, C(28, 40, 40));
            c.Rect(868, 262, 34, 42, C(244, 186, 104), 0.88f);
            c.Glow(885, 283, 44, C(255, 190, 100), 0.35f);
            c.Rect(884, 262, 3, 42, C(28, 40, 40));
            c.Rect(868, 282, 34, 3, C(28, 40, 40));

            // Small sign board above bay
            c.Rect(704, 212, 72, 24, C(226, 204, 160), 0.9f);
            c.Rect(712, 220, 56, 3, C(40, 66, 68), 0.8f);
            c.Rect(712, 227, 34, 3, C(40, 66, 68), 0.8f);

            // Dock perspective planks, lower-left toward the bay
            c.Quad(new Vector2(0, 540), new Vector2(360, 540), new Vector2(700, 408), new Vector2(640, 398), C(122, 92, 58));
            for (int i = 1; i < 9; i++)
            {
                float t = i / 9f;
                float yL = Mathf.Lerp(540f, 402f, t);
                float yR = Mathf.Lerp(540f, 398f, t);
                float xL = Mathf.Lerp(-10f, 648f, t);
                float xR = Mathf.Lerp(380f, 704f, t);
                c.Rect(xL, yL, xR - xL, 2.4f, C(58, 40, 26), 0.75f);
            }

            // Dock edge shadow
            c.Quad(new Vector2(0, 540), new Vector2(380, 540), new Vector2(704, 410), new Vector2(700, 421), C(20, 26, 28), 0.85f);

            // Dock posts
            c.Rect(322, 452, 15, 88, C(56, 38, 24));
            c.Rect(318, 442, 23, 12, C(76, 54, 34));
            c.Rect(628, 372, 12, 58, C(56, 38, 24));
            c.Rect(624, 364, 20, 10, C(76, 54, 34));

            // A coil of old rope on the dock post
            c.Ellipse(330, 470, 15, 6, C(176, 152, 108), 0.9f);
            c.Ellipse(330, 472, 9, 3.2f, C(84, 62, 36), 0.9f);

            // Empty canoe drifting beyond the dock
            c.Ellipse(438, 452, 100, 13, C(10, 24, 28), 0.9f);
            c.Ellipse(438, 449, 96, 11, C(150, 62, 44), 1f);
            c.Ellipse(438, 447, 80, 6, C(96, 40, 32), 0.95f);
            c.Rect(430, 449, 16, 3, C(226, 200, 160), 0.7f);
            for (int i = 0; i < 3; i++)
            {
                c.Rect(360 + i * 52, 464 + i * 2, 44, 1.6f, C(200, 224, 220), 0.22f);
            }

            // Foreground reeds at far left
            for (int i = 0; i < 26; i++)
            {
                float x = Rand(ref seed) * 150f;
                float h = 60f + Rand(ref seed) * 110f;
                c.Rect(x, 540 - h, 2.4f, h, C(7, 18, 20), 0.95f);
            }

            c.Vignette(0.36f);
            return c;
        }

        // ------------------------------------------------------------------ SHORE AT DUSK

        private static Canvas BuildShore()
        {
            Canvas c = new Canvas(960, 540);
            uint seed = 51515u;
            float hy = 272f;

            for (int y = 0; y < c.H; y++)
            {
                if (y < hy)
                {
                    float t = y / hy;
                    Color top = C(10, 30, 42);
                    Color mid = C(44, 86, 98);
                    Color low = C(228, 146, 94);
                    Color col = t < 0.68f ? Color.Lerp(top, mid, t / 0.68f) : Color.Lerp(mid, low, (t - 0.68f) / 0.32f);
                    c.HLine(0, y, c.W, col);
                }
                else
                {
                    float t = (y - hy) / (c.H - hy);
                    c.HLine(0, y, c.W, Color.Lerp(C(38, 78, 88), C(8, 22, 30), Mathf.Pow(t, 0.8f)));
                }
            }

            // Afterglow
            c.Glow(470, hy + 4, 280, C(240, 140, 82), 0.42f);
            c.Rect(0, hy - 26, 960, 28, C(246, 158, 92), 0.16f);
            uint starSeed = 77u;
            for (int i = 0; i < 50; i++)
            {
                c.Circle(Rand(ref starSeed) * 960f, Rand(ref starSeed) * 150f, 0.8f, C(235, 240, 235), 0.2f + Rand(ref starSeed) * 0.4f, 1.2f);
            }

            // Far shore pines
            c.FillBelowCurve(hy, 12f, 22f, 0.006f, C(16, 38, 46), 0.95f, hy + 18f);
            for (int i = 0; i < 66; i++)
            {
                float x = Rand(ref seed) * 960f;
                Pine(c, x, hy + 2, 10f + Rand(ref seed) * 7f, 24f + Rand(ref seed) * 38f, C(10, 26, 34), 0.96f);
            }

            // Porch light across the water
            c.Circle(702, 262, 3.6f, C(255, 212, 130), 1f, 1f);
            c.Glow(702, 262, 54, C(255, 184, 96), 0.42f);
            for (int i = 0; i < 12; i++)
            {
                c.Rect(696 + (Rand(ref seed) - 0.5f) * 22f, hy + 18 + i * 12f, 12f - i * 0.5f, 1.6f, C(255, 200, 120), 0.28f * (1f - i / 14f));
            }

            // Water streaks
            for (int i = 0; i < 70; i++)
            {
                float y = hy + 8 + Rand(ref seed) * (c.H - hy - 10);
                float x = Rand(ref seed) * 960f;
                c.Rect(x, y, 26f + Rand(ref seed) * 90f, 1.4f, C(170, 196, 190), 0.08f);
            }

            // Dark foreground bank
            c.FillBelowCurve(488, 560f, 40f, 0.0034f, C(8, 20, 22), 1f);

            // Reeds
            for (int i = 0; i < 110; i++)
            {
                float x = Rand(ref seed) * 960f;
                float h = 70f + Rand(ref seed) * 150f;
                float sway = (Rand(ref seed) - 0.5f) * 18f;
                Color stem = Color.Lerp(C(6, 16, 18), C(30, 48, 40), Rand(ref seed));
                c.Line(x, 540, x + sway, 540 - h, stem, 2.2f + Rand(ref seed) * 1.6f);
                if (Rand(ref seed) > 0.6f)
                {
                    c.Ellipse(x + sway, 540 - h, 3.6f, 12f, C(40, 30, 22), 0.95f);
                }
            }

            // A flat rock and a half-buried cable hint in the silt
            c.Ellipse(770, 492, 58, 16, C(16, 28, 28), 0.95f);
            c.Rect(640, 506, 90, 4, C(52, 64, 62), 0.6f);
            c.Rect(718, 502, 36, 5, C(12, 20, 24), 0.9f);

            c.Vignette(0.42f);
            return c;
        }

        // ------------------------------------------------------------------ NIGHT WATCH

        private static Canvas BuildNight()
        {
            Canvas c = new Canvas(960, 540);
            uint seed = 31313u;
            float hy = 300f;

            for (int y = 0; y < c.H; y++)
            {
                if (y < hy)
                {
                    float t = y / hy;
                    Color top = C(4, 10, 18);
                    Color mid = C(11, 32, 46);
                    Color low = C(30, 72, 82);
                    Color col = t < 0.7f ? Color.Lerp(top, mid, t / 0.7f) : Color.Lerp(mid, low, (t - 0.7f) / 0.3f);
                    c.HLine(0, y, c.W, col);
                }
                else
                {
                    float t = (y - hy) / (c.H - hy);
                    c.HLine(0, y, c.W, Color.Lerp(C(16, 46, 58), C(4, 12, 18), t));
                }
            }

            // Stars
            for (int i = 0; i < 190; i++)
            {
                float x = Rand(ref seed) * 960f;
                float y = Rand(ref seed) * 286f;
                float a = 0.2f + Rand(ref seed) * 0.65f * (1f - y / 300f);
                c.Circle(x, y, 0.6f + Rand(ref seed) * 1.1f, C(226, 238, 240), a, 1.2f);
            }

            // Moon
            c.Glow(196, 118, 190, C(160, 206, 214), 0.32f);
            c.Circle(196, 118, 40, C(234, 240, 232), 1f, 1.4f);
            c.Circle(184, 108, 8, C(206, 216, 212), 0.5f, 2f);
            c.Circle(208, 130, 6, C(206, 216, 212), 0.45f, 2f);

            // Far shore
            c.FillBelowCurve(hy, 16f, 34f, 0.0046f, C(6, 18, 26), 1f, hy + 18f);
            for (int i = 0; i < 80; i++)
            {
                float x = Rand(ref seed) * 960f;
                Pine(c, x, hy + 3, 10f + Rand(ref seed) * 7f, 22f + Rand(ref seed) * 40f, C(4, 13, 20), 0.98f);
            }

            // Moon glitter path
            for (int i = 0; i < 52; i++)
            {
                float t = i / 52f;
                float y = hy + 5 + t * (c.H - hy);
                float w = 16f + t * 110f + Rand(ref seed) * 36f * t;
                float x = 196f + (Rand(ref seed) - 0.5f) * (12f + t * 100f);
                c.Rect(x - w * 0.5f, y, w, 1.6f + t * 2f, C(196, 228, 232), (1f - t) * 0.5f + 0.05f);
            }

            // Ripples
            for (int i = 0; i < 60; i++)
            {
                float y = hy + 10 + Rand(ref seed) * (c.H - hy - 12);
                float x = Rand(ref seed) * 960f;
                c.Rect(x, y, 30f + Rand(ref seed) * 80f, 1.3f, C(120, 164, 176), 0.08f);
            }

            // Boathouse silhouette (right)
            c.Rect(640, 250, 300, 190, C(6, 16, 22));
            c.Quad(new Vector2(622, 254), new Vector2(956, 254), new Vector2(928, 214), new Vector2(650, 214), C(4, 11, 16));
            c.Rect(676, 292, 120, 148, C(2, 7, 12));
            c.Rect(676, 292, 120, 8, C(10, 22, 28));
            // lantern in bay
            c.Circle(740, 312, 4.6f, C(255, 214, 138), 1f, 1f);
            c.Glow(740, 312, 70, C(255, 186, 100), 0.5f);
            c.Rect(742, 312, 3, 80, C(4, 11, 16), 0.6f);
            // lantern reflection
            for (int i = 0; i < 12; i++)
            {
                c.Rect(730 + (Rand(ref seed) - 0.5f) * 20f, 404 + i * 9, 20f - i * 0.9f, 1.8f, C(255, 190, 110), 0.32f * (1f - i / 14f));
            }

            // Dock silhouette bottom-left
            c.Quad(new Vector2(0, 540), new Vector2(332, 540), new Vector2(668, 446), new Vector2(612, 434), C(5, 13, 17));
            c.Rect(292, 450, 14, 90, C(5, 13, 17));
            c.Rect(604, 412, 10, 44, C(5, 13, 17));

            // Reeds silhouettes
            for (int i = 0; i < 60; i++)
            {
                float x = Rand(ref seed) * 240f;
                float h = 60f + Rand(ref seed) * 120f;
                c.Rect(x, 540 - h, 2.4f, h, C(2, 7, 10), 0.95f);
            }

            // Low mist
            c.Rect(0, hy - 4, 960, 12, C(160, 200, 200), 0.08f);
            c.Vignette(0.46f);
            return c;
        }

        // ------------------------------------------------------------------ CAMP OFFICE

        private static Canvas BuildOffice(bool solved)
        {
            Canvas c = new Canvas(960, 540);

            // Wall
            for (int y = 0; y < c.H; y++)
            {
                float t = y / (float)c.H;
                c.HLine(0, y, c.W, Color.Lerp(C(30, 74, 74), C(12, 36, 38), t));
            }

            // Subtle vertical wallpaper stripes
            for (int x = 0; x < 960; x += 26)
            {
                c.Rect(x, 0, 6, 420, C(255, 236, 204), 0.025f);
            }

            // Wainscot
            c.Rect(0, 392, 960, 30, C(48, 34, 24));
            c.Rect(0, 422, 960, 118, C(30, 22, 18));
            for (int x = 0; x < 960; x += 120)
            {
                c.Rect(x + 8, 434, 104, 92, C(42, 30, 22), 0.9f);
            }

            // Big window on the right, dusk lake beyond
            float wx = 566, wy = 58, ww = 334, wh = 300;
            c.Rect(wx - 16, wy - 16, ww + 32, wh + 32, C(72, 50, 34));
            c.Rect(wx - 6, wy - 6, ww + 12, wh + 12, C(34, 24, 18));
            for (int y = 0; y < (int)wh; y++)
            {
                float t = y / wh;
                Color sky = Color.Lerp(C(24, 52, 66), C(232, 158, 98), Mathf.SmoothStep(0f, 1f, t));
                if (t > 0.6f)
                {
                    sky = Color.Lerp(C(232, 158, 98), C(22, 52, 60), Mathf.SmoothStep(0f, 1f, (t - 0.6f) / 0.4f));
                }

                c.Rect(wx, wy + y, ww, 1, sky);
            }

            // Window sun and far pines
            c.Glow(wx + 214, wy + 188, 120, C(255, 200, 120), 0.45f);
            c.Circle(wx + 214, wy + 186, 22, C(255, 226, 172), 1f, 1.5f);
            for (int i = 0; i < 34; i++)
            {
                uint s = (uint)(900 + i * 37);
                float px = wx + Rand(ref s) * ww;
                float ph = 22f + Rand(ref s) * 46f;
                Pine(c, px, wy + 208, 8f + Rand(ref s) * 5f, ph, C(10, 28, 34), 0.98f);
            }

            for (int i = 0; i < 16; i++)
            {
                uint s = (uint)(300 + i * 53);
                c.Rect(wx + 150 + (Rand(ref s) - 0.5f) * 120f, wy + 214 + i * 5f, 34f - i, 1.6f, C(255, 214, 150), 0.35f);
            }

            // Mullions
            c.Rect(wx + ww / 2 - 5, wy, 10, wh, C(56, 38, 26));
            c.Rect(wx, wy + wh / 2 - 4, ww, 8, C(56, 38, 26));

            // Sill and small potted fern
            c.Rect(wx - 30, wy + wh + 16, ww + 60, 14, C(84, 58, 38));
            c.Rect(wx + 34, wy + wh - 6, 34, 24, C(150, 86, 58));
            for (int i = 0; i < 7; i++)
            {
                float a = -1.2f + i * 0.4f;
                c.Line(wx + 51, wy + wh - 6, wx + 51 + Mathf.Sin(a) * 36f, wy + wh - 6 - Mathf.Cos(a) * 38f, C(58, 108, 82), 3f);
            }

            // Four Seasons transom over the pass (center-left)
            float tx = 132, ty = 74, tw = 384, th = 130;
            c.Rect(tx - 16, ty - 16, tw + 32, th + 32, C(66, 46, 32));
            c.Rect(tx - 6, ty - 6, tw + 12, th + 12, C(30, 22, 18));
            Color[] glass =
            {
                solved ? C(214, 92, 58) : C(28, 62, 70),
                solved ? C(228, 180, 82) : C(30, 68, 74),
                solved ? C(132, 96, 182) : C(26, 58, 68),
                solved ? C(198, 224, 234) : C(24, 54, 64)
            };
            Color[] glow =
            {
                C(246, 140, 92), C(246, 206, 120), C(168, 132, 216), C(224, 240, 248)
            };

            for (int i = 0; i < 4; i++)
            {
                float px = tx + i * 96;
                // arched pane = rect plus semicircle cap
                float paneW = 84;
                c.Rect(px + 6, ty + 34, paneW, th - 40, glass[i]);
                c.Circle(px + 6 + paneW * 0.5f, ty + 36, paneW * 0.5f, glass[i], 1f, 1.2f);
                c.Rect(px + 6, ty + 34, paneW, th - 40, glass[i]);
                if (solved)
                {
                    c.Glow(px + 48, ty + 68, 54, glow[i], 0.42f);
                    c.Circle(px + 48, ty + 70, 15, glow[i], 0.9f, 3f);
                    c.Circle(px + 48, ty + 70, 6, C(40, 30, 26), 0.75f, 1.5f);
                }
                else
                {
                    // faint leading lines of the empty panes
                    c.Line(px + 22, ty + 92, px + 74, ty + 92, C(160, 190, 190), 0.16f);
                    c.Line(px + 48, ty + 50, px + 48, ty + 116, C(160, 190, 190), 0.12f);
                }
            }

            // Counter / desk
            c.Rect(0, 432, 960, 108, C(58, 38, 24));
            c.Rect(0, 432, 960, 12, C(128, 88, 54));
            c.Rect(0, 444, 960, 5, C(30, 20, 14), 0.8f);

            // Paper stack and key
            c.Rect(520, 420, 86, 14, C(236, 226, 204));
            c.Rect(528, 412, 80, 10, C(246, 238, 218));
            c.Rect(534, 408, 76, 6, C(228, 214, 186));

            // Coffee urn
            c.Rect(786, 356, 64, 80, C(56, 66, 66));
            c.Ellipse(818, 356, 32, 9, C(84, 94, 92));
            c.Rect(800, 340, 36, 16, C(40, 48, 48));
            c.Circle(818, 334, 7, C(30, 36, 36));
            c.Rect(848, 402, 16, 7, C(26, 32, 32));
            c.Rect(880, 400, 14, 14, C(214, 200, 172));

            // Camp telephone on the desk (left)
            c.Rect(96, 410, 92, 28, C(26, 34, 36));
            c.Rect(104, 400, 76, 12, C(40, 50, 52));
            c.Rect(110, 390, 64, 10, C(18, 24, 26));
            c.Ellipse(100, 402, 12, 8, C(18, 24, 26));
            c.Ellipse(184, 402, 12, 8, C(18, 24, 26));
            c.Circle(142, 424, 15, C(78, 96, 96), 0.9f, 1.5f);
            c.Circle(142, 424, 9, C(24, 32, 34), 1f, 1.5f);
            for (int i = 0; i < 8; i++)
            {
                c.Circle(196 + i * 2f, 402 + i * 6f, 1.5f, C(18, 24, 26), 0.9f, 1.2f);
            }

            // Warm lamp pool on wall
            c.Glow(330, 250, 320, C(255, 200, 130), 0.10f);
            c.Vignette(0.42f);
            return c;
        }

        // ------------------------------------------------------------------ KITCHEN

        private static Canvas BuildKitchen()
        {
            Canvas c = new Canvas(960, 540);
            uint seed = 6161u;

            // Wall
            for (int y = 0; y < 420; y++)
            {
                float t = y / 420f;
                c.HLine(0, y, c.W, Color.Lerp(C(48, 86, 74), C(26, 52, 46), t));
            }

            // Tile backsplash
            for (int y = 330; y < 420; y += 22)
            {
                for (int x = -10; x < 960; x += 40)
                {
                    c.Rect(x + ((y / 22) % 2) * 20, y, 38, 20, C(232, 224, 198), 0.14f);
                }

                c.Rect(0, y, 960, 2, C(12, 28, 26), 0.35f);
            }

            // Open shelf with jars (left)
            c.Rect(44, 156, 360, 12, C(62, 42, 28));
            c.Rect(52, 168, 10, 20, C(40, 28, 20));
            c.Rect(386, 168, 10, 20, C(40, 28, 20));
            Color[] jarColors = { C(214, 150, 74), C(182, 74, 54), C(232, 214, 174), C(112, 140, 84), C(200, 170, 110) };
            for (int i = 0; i < 5; i++)
            {
                float jx = 66 + i * 68;
                float jh = 48 + (i % 2) * 14;
                c.Rect(jx, 156 - jh, 42, jh, C(226, 222, 204), 0.22f);
                c.Rect(jx + 4, 156 - jh + 16, 34, jh - 20, jarColors[i], 0.9f);
                c.Rect(jx + 6, 156 - jh - 8, 30, 9, C(70, 58, 44));
            }

            // Hanging copper pans (right of window)
            c.Rect(876, 60, 8, 90, C(40, 30, 22));
            c.Circle(880, 168, 34, C(178, 112, 64), 1f, 1.5f);
            c.Circle(880, 168, 24, C(132, 80, 46), 1f, 2f);
            c.Circle(900, 240, 24, C(168, 102, 58), 1f, 1.5f);
            c.Circle(900, 240, 16, C(120, 72, 42), 1f, 2f);

            // Window (center)
            float wx = 474, wy = 52, ww = 300, wh = 250;
            c.Rect(wx - 16, wy - 16, ww + 32, wh + 32, C(212, 196, 160));
            c.Rect(wx - 6, wy - 6, ww + 12, wh + 12, C(40, 30, 22));
            for (int y = 0; y < (int)wh; y++)
            {
                float t = y / wh;
                Color col = Color.Lerp(C(70, 122, 132), C(244, 206, 150), t);
                if (t > 0.64f)
                {
                    col = Color.Lerp(C(244, 206, 150), C(40, 86, 94), (t - 0.64f) / 0.36f);
                }

                c.Rect(wx, wy + y, ww, 1, col);
            }

            c.Glow(wx + 196, wy + 150, 130, C(255, 226, 160), 0.4f);
            for (int i = 0; i < 30; i++)
            {
                float px = wx + Rand(ref seed) * ww;
                Pine(c, px, wy + 168, 8f + Rand(ref seed) * 4f, 22f + Rand(ref seed) * 38f, C(24, 56, 60), 0.95f);
            }

            for (int i = 0; i < 14; i++)
            {
                c.Rect(wx + 150 + (Rand(ref seed) - 0.5f) * 90f, wy + 176 + i * 4.6f, 40f - i * 1.6f, 1.6f, C(255, 228, 172), 0.35f);
            }

            c.Rect(wx + ww / 2 - 4, wy, 8, wh, C(212, 196, 160));
            c.Rect(wx, wy + wh / 2 - 4, ww, 8, C(212, 196, 160));
            // Curtain edges
            c.Quad(new Vector2(wx - 12, wy - 10), new Vector2(wx + 40, wy - 10), new Vector2(wx + 16, wy + 220), new Vector2(wx - 18, wy + 220), C(232, 214, 186), 0.9f);
            c.Quad(new Vector2(wx + ww - 40, wy - 10), new Vector2(wx + ww + 12, wy - 10), new Vector2(wx + ww + 18, wy + 220), new Vector2(wx + ww - 16, wy + 220), C(232, 214, 186), 0.9f);
            // Herb pots on the sill
            c.Rect(wx + 30, wy + wh - 10, 34, 26, C(170, 96, 62));
            c.Rect(wx + ww - 70, wy + wh - 10, 34, 26, C(170, 96, 62));
            for (int i = 0; i < 5; i++)
            {
                c.Line(wx + 47, wy + wh - 10, wx + 47 + (i - 2) * 9f, wy + wh - 44 - (i % 2) * 8f, C(90, 140, 100), 3f);
                c.Line(wx + ww - 53, wy + wh - 10, wx + ww - 53 + (i - 2) * 9f, wy + wh - 44 - (i % 2) * 8f, C(90, 140, 100), 3f);
            }

            // Counter and range
            c.Rect(0, 420, 960, 120, C(26, 34, 32));
            c.Rect(0, 420, 960, 12, C(150, 142, 122));
            c.Rect(0, 432, 960, 4, C(12, 18, 18), 0.8f);

            // Cutting board with mushrooms (left)
            c.Rect(70, 448, 180, 46, C(156, 112, 64));
            c.Rect(70, 448, 180, 6, C(190, 146, 92));
            for (int i = 0; i < 5; i++)
            {
                float mx = 92 + i * 30;
                float my = 464 + (i % 2) * 10;
                c.Rect(mx + 6, my + 6, 8, 12, C(232, 218, 190));
                c.Ellipse(mx + 10, my + 4, 16, 10, C(170, 126, 86));
            }

            // Knife
            c.Quad(new Vector2(186, 470), new Vector2(238, 458), new Vector2(240, 464), new Vector2(188, 476), C(212, 218, 216));
            c.Rect(238, 458, 34, 8, C(52, 34, 24));

            // Stove burner and soup pot (center-right)
            c.Ellipse(600, 446, 96, 16, C(14, 20, 20));
            c.Ellipse(600, 444, 70, 9, C(46, 52, 52), 0.9f);
            // flame hints
            for (int i = 0; i < 7; i++)
            {
                c.Ellipse(560 + i * 13, 444, 5, 4, C(96, 156, 196), 0.55f);
            }

            // Pot body
            c.Rect(526, 366, 148, 74, C(52, 62, 64));
            c.Ellipse(600, 440, 74, 12, C(34, 42, 44));
            c.Ellipse(600, 366, 74, 14, C(28, 36, 38));
            c.Ellipse(600, 362, 78, 15, C(76, 88, 90));
            c.Ellipse(600, 363, 68, 10, C(186, 140, 78));
            for (int i = 0; i < 9; i++)
            {
                float mx = 548 + Rand(ref seed) * 104f;
                float my = 356 + Rand(ref seed) * 10f;
                c.Circle(mx, my, 4f + Rand(ref seed) * 3f, C(224, 200, 158), 0.95f, 1.2f);
            }

            // Pot handles
            c.Rect(508, 386, 22, 9, C(34, 42, 44));
            c.Rect(670, 386, 22, 9, C(34, 42, 44));

            // Steam curls
            for (int i = 0; i < 16; i++)
            {
                float t = i / 16f;
                float y = 348 - t * 120f;
                float x = 600 + Mathf.Sin(t * 9f + 1f) * 16f * t;
                c.Circle(x, y, 7f + t * 11f, C(232, 238, 232), 0.16f * (1f - t * 0.7f), 4f);
            }

            // Warm light wash
            c.Glow(600, 200, 360, C(255, 224, 170), 0.12f);
            c.Vignette(0.4f);
            return c;
        }

        // ------------------------------------------------------------------ ENDING (DAWN ROAD)

        private static Canvas BuildEnding()
        {
            Canvas c = new Canvas(960, 540);
            uint seed = 202020u;
            float hy = 318f;

            for (int y = 0; y < c.H; y++)
            {
                if (y < hy)
                {
                    float t = y / hy;
                    Color top = C(36, 58, 86);
                    Color mid = C(126, 118, 138);
                    Color low = C(248, 178, 116);
                    Color col = t < 0.55f ? Color.Lerp(top, mid, t / 0.55f) : Color.Lerp(mid, low, (t - 0.55f) / 0.45f);
                    c.HLine(0, y, c.W, col);
                }
                else
                {
                    float t = (y - hy) / (c.H - hy);
                    c.HLine(0, y, c.W, Color.Lerp(C(64, 78, 82), C(18, 30, 34), t));
                }
            }

            // Rising sun
            c.Glow(480, hy - 6, 300, C(255, 200, 130), 0.55f);
            c.Circle(480, hy - 4, 54, C(255, 236, 190), 1f, 2f);

            // Clouds with dawn colour
            c.Ellipse(220, 110, 180, 16, C(250, 190, 170), 0.28f);
            c.Ellipse(320, 136, 110, 10, C(252, 204, 172), 0.22f);
            c.Ellipse(720, 96, 190, 15, C(244, 182, 166), 0.26f);
            c.Ellipse(600, 158, 120, 9, C(252, 208, 170), 0.18f);

            // Far hills
            c.FillBelowCurve(hy, 16f, 36f, 0.0038f, C(56, 74, 82), 0.9f, hy + 22f);
            for (int i = 0; i < 70; i++)
            {
                float x = Rand(ref seed) * 960f;
                float h = 26f + Rand(ref seed) * 44f;
                Pine(c, x, hy + 4, 11f + Rand(ref seed) * 7f, h, C(34, 54, 62), 0.96f);
            }

            // Road curving toward the sunrise
            c.Quad(new Vector2(440, 540), new Vector2(560, 540), new Vector2(504, hy + 8), new Vector2(468, hy + 8), C(52, 58, 64));
            c.Quad(new Vector2(440, 540), new Vector2(452, 540), new Vector2(468, hy + 8), new Vector2(464, hy + 8), C(214, 190, 150), 0.5f);
            c.Quad(new Vector2(548, 540), new Vector2(560, 540), new Vector2(508, hy + 8), new Vector2(504, hy + 8), C(214, 190, 150), 0.5f);
            for (int i = 0; i < 6; i++)
            {
                float t0 = i / 6f;
                float t1 = t0 + 0.07f;
                float y0 = Mathf.Lerp(hy + 10, 540, t0);
                float y1 = Mathf.Lerp(hy + 10, 540, t1);
                float w0 = Mathf.Lerp(1.4f, 7f, t0);
                float w1 = Mathf.Lerp(1.4f, 9f, t1);
                c.Quad(new Vector2(486 - w0, y0), new Vector2(486 + w0, y0), new Vector2(500 + w1, y1), new Vector2(500 - w1, y1), C(238, 190, 110), 0.9f);
            }

            // Sun glare on the road
            c.Quad(new Vector2(466, hy + 8), new Vector2(506, hy + 8), new Vector2(560, 540), new Vector2(440, 540), C(255, 208, 146), 0.16f);

            // Warm ground shoulders
            c.Quad(new Vector2(0, 540), new Vector2(440, 540), new Vector2(468, hy + 8), new Vector2(420, hy + 8), C(26, 44, 40), 0.9f);
            c.Quad(new Vector2(560, 540), new Vector2(960, 540), new Vector2(540, hy + 8), new Vector2(504, hy + 8), C(26, 44, 40), 0.9f);

            // Pines along both sides
            for (int i = 0; i < 18; i++)
            {
                float x = Rand(ref seed) * 270f;
                float h = 150f + Rand(ref seed) * 170f;
                Pine(c, x, 480 + Rand(ref seed) * 60f, 30f + Rand(ref seed) * 20f, h, C(8, 20, 26), 1f);
            }

            for (int i = 0; i < 18; i++)
            {
                float x = 690f + Rand(ref seed) * 270f;
                float h = 150f + Rand(ref seed) * 170f;
                Pine(c, x, 480 + Rand(ref seed) * 60f, 30f + Rand(ref seed) * 20f, h, C(8, 20, 26), 1f);
            }

            // Camp gate sign on the right shoulder
            c.Rect(704, 348, 9, 116, C(42, 30, 22));
            c.Rect(798, 348, 9, 116, C(42, 30, 22));
            c.Rect(690, 330, 130, 40, C(214, 186, 138));
            c.Rect(690, 330, 130, 4, C(248, 230, 190), 0.8f);
            c.Rect(702, 342, 106, 5, C(46, 74, 74), 0.85f);
            c.Rect(702, 352, 64, 4, C(46, 74, 74), 0.7f);

            // Birds wheeling in the dawn
            for (int i = 0; i < 5; i++)
            {
                float x = 300 + i * 46 + Rand(ref seed) * 20f;
                float y = 96 + Rand(ref seed) * 46f;
                c.Line(x, y, x + 9, y - 5, C(34, 40, 50), 1.4f);
                c.Line(x + 9, y - 5, x + 18, y, C(34, 40, 50), 1.4f);
            }

            c.Vignette(0.34f);
            return c;
        }

        // ------------------------------------------------------------------ FOUR SEASONS PANELS

        private static void PanelBase(Canvas c, Color top, Color bottom, Color jewel, Color innerLine)
        {
            for (int y = 0; y < c.H; y++)
            {
                c.HLine(0, y, c.W, Color.Lerp(top, bottom, y / (float)c.H));
            }

            // Soft halo in the centre
            c.Glow(90, 96, 96, C(255, 250, 236), 0.3f);
            // Jewelled border
            float b = 11;
            c.Rect(0, 0, c.W, b, jewel);
            c.Rect(0, c.H - b, c.W, b, jewel);
            c.Rect(0, 0, b, c.H, jewel);
            c.Rect(c.W - b, 0, b, c.H, jewel);
            c.Rect(b, b, c.W - b * 2, 2.2f, innerLine, 0.85f);
            c.Rect(b, c.H - b - 2.2f, c.W - b * 2, 2.2f, innerLine, 0.85f);
            c.Rect(b, b, 2.2f, c.H - b * 2, innerLine, 0.85f);
            c.Rect(c.W - b - 2.2f, b, 2.2f, c.H - b * 2, innerLine, 0.85f);
            // Corner gems
            float[] gx = { 17, c.W - 17, 17, c.W - 17 };
            float[] gy = { 17, 17, c.H - 17, c.H - 17 };
            for (int i = 0; i < 4; i++)
            {
                c.Circle(gx[i], gy[i], 6.5f, jewel, 1f, 1.2f);
                c.Circle(gx[i] - 1.5f, gy[i] - 1.5f, 2f, C(255, 255, 255), 0.6f, 1.2f);
            }
        }

        private static void BuildPoppyPanel(Canvas c)
        {
            Color jewel = C(52, 92, 172);
            PanelBase(c, C(250, 222, 168), C(232, 150, 86), jewel, C(246, 214, 150));
            // Stem and leaves
            c.Line(92, 200, 88, 130, C(70, 112, 66), 4f);
            c.Line(88, 160, 62, 142, C(70, 112, 66), 3.4f);
            c.Line(88, 172, 116, 156, C(70, 112, 66), 3.4f);
            c.Ellipse(60, 140, 14, 6, C(80, 126, 74));
            c.Ellipse(120, 156, 15, 6, C(80, 126, 74));
            // Poppy petals
            float[] px = { 62, 116, 66, 112 };
            float[] py = { 104, 108, 140, 138 };
            for (int i = 0; i < 4; i++)
            {
                c.Circle(px[i], py[i], 27, i % 2 == 0 ? C(214, 70, 48) : C(230, 92, 58), 0.96f, 2f);
            }

            c.Circle(90, 118, 18, C(180, 48, 40), 0.95f, 2f);
            c.Circle(90, 118, 11, C(38, 26, 24), 1f, 1.5f);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                c.Circle(90 + Mathf.Cos(a) * 7f, 118 + Mathf.Sin(a) * 7f, 1.8f, C(244, 206, 110), 0.95f, 1.2f);
            }
        }

        private static void BuildWheatPanel(Canvas c)
        {
            Color jewel = C(238, 228, 210);
            PanelBase(c, C(246, 218, 160), C(198, 120, 62), jewel, C(160, 96, 48));
            // Stalk
            c.Line(90, 204, 90, 66, C(160, 112, 44), 4.2f);
            // Grains
            for (int i = 0; i < 7; i++)
            {
                float y = 150 - i * 12.5f;
                c.Ellipse(76, y, 13, 6.5f, C(228, 172, 70));
                c.Ellipse(104, y, 13, 6.5f, C(214, 156, 58));
                c.Circle(74, y - 1.5f, 2f, C(252, 226, 160), 0.7f, 1.2f);
                c.Circle(102, y - 1.5f, 2f, C(252, 226, 160), 0.7f, 1.2f);
            }

            c.Ellipse(90, 56, 6, 13, C(236, 186, 84));
            // Awns
            c.Line(80, 60, 62, 36, C(180, 126, 52), 1.8f);
            c.Line(90, 54, 90, 28, C(180, 126, 52), 1.8f);
            c.Line(100, 60, 118, 36, C(180, 126, 52), 1.8f);
            // Ribbon band (Pearl)
            c.Rect(68, 176, 44, 9, C(248, 242, 228), 0.95f);
            c.Rect(68, 176, 44, 2, C(210, 200, 182), 0.9f);
        }

        private static void BuildVioletPanel(Canvas c)
        {
            Color jewel = C(46, 142, 108);
            PanelBase(c, C(214, 234, 204), C(112, 166, 142), jewel, C(208, 232, 210));
            // Leaves
            c.Ellipse(62, 162, 22, 10, C(64, 128, 92), 0.95f);
            c.Ellipse(120, 166, 22, 10, C(72, 138, 98), 0.95f);
            c.Line(90, 190, 90, 120, C(58, 112, 82), 3.6f);
            // 5 petals
            for (int i = 0; i < 5; i++)
            {
                float a = -Mathf.PI / 2f + i * Mathf.PI * 2f / 5f;
                float px = 90 + Mathf.Cos(a) * 27f;
                float py = 104 + Mathf.Sin(a) * 27f;
                c.Circle(px, py, 21, i % 2 == 0 ? C(122, 82, 182) : C(146, 104, 202), 0.96f, 2f);
                c.Circle(px - Mathf.Cos(a) * 8f, py - Mathf.Sin(a) * 8f, 3f, C(214, 186, 240), 0.55f, 2f);
            }

            c.Circle(90, 104, 11, C(246, 214, 110), 1f, 1.5f);
            c.Circle(88, 102, 3.2f, C(255, 240, 190), 0.8f, 1.2f);
            // tiny buds
            c.Circle(56, 88, 7, C(128, 88, 188), 0.9f, 1.5f);
            c.Circle(126, 80, 6, C(140, 98, 198), 0.9f, 1.5f);
        }

        private static void BuildSnowdropPanel(Canvas c)
        {
            Color jewel = C(168, 52, 66);
            PanelBase(c, C(226, 238, 246), C(136, 174, 198), jewel, C(244, 228, 224));
            // Stem arching over
            c.Line(96, 202, 94, 122, C(58, 112, 86), 4f);
            c.Line(94, 124, 80, 108, C(58, 112, 86), 3.4f);
            c.Line(80, 108, 88, 124, C(58, 112, 86), 1.6f);
            // Bell flower
            c.Ellipse(84, 132, 15, 20, C(250, 252, 250), 0.98f);
            c.Ellipse(72, 140, 8, 16, C(236, 242, 244), 0.95f);
            c.Ellipse(96, 140, 8, 16, C(240, 246, 248), 0.95f);
            c.Ellipse(84, 124, 6, 6, C(116, 162, 116), 0.95f);
            // Second smaller bloom
            c.Line(100, 164, 118, 150, C(58, 112, 86), 2.6f);
            c.Ellipse(122, 152, 8, 11, C(246, 250, 250), 0.96f);
            // Snowflakes
            float[] sx = { 50, 132, 68, 140, 112 };
            float[] sy = { 70, 92, 188, 184, 50 };
            for (int i = 0; i < sx.Length; i++)
            {
                c.Circle(sx[i], sy[i], 2.4f, C(255, 255, 255), 0.8f, 1.2f);
            }

            // Leaves
            c.Ellipse(70, 186, 18, 6, C(70, 122, 98), 0.9f);
            c.Ellipse(120, 194, 18, 6, C(70, 122, 98), 0.9f);
        }

        // ------------------------------------------------------------------ PRIMITIVES

        private static Color C(int r, int g, int b, float a = 1f)
        {
            return new Color(r / 255f, g / 255f, b / 255f, a);
        }

        private static float Rand(ref uint state)
        {
            state = state * 1664525u + 1013904223u;
            return ((state >> 8) & 0xFFFFFF) / 16777215f;
        }

        private static void Pine(Canvas c, float x, float baseY, float halfW, float height, Color col, float alpha = 1f)
        {
            Vector2 a0 = new Vector2(x, baseY - height);
            Vector2 a1 = new Vector2(x - halfW * 0.58f, baseY - height * 0.46f);
            Vector2 a2 = new Vector2(x + halfW * 0.58f, baseY - height * 0.46f);
            c.Tri(a0, a1, a2, col, alpha);

            Vector2 b0 = new Vector2(x, baseY - height * 0.72f);
            Vector2 b1 = new Vector2(x - halfW * 0.86f, baseY - height * 0.16f);
            Vector2 b2 = new Vector2(x + halfW * 0.86f, baseY - height * 0.16f);
            c.Tri(b0, b1, b2, col, alpha);

            Vector2 d0 = new Vector2(x, baseY - height * 0.44f);
            Vector2 d1 = new Vector2(x - halfW, baseY);
            Vector2 d2 = new Vector2(x + halfW, baseY);
            c.Tri(d0, d1, d2, col, alpha);

            c.Rect(x - Mathf.Max(1.4f, halfW * 0.14f), baseY - height * 0.08f, Mathf.Max(2.8f, halfW * 0.28f), height * 0.10f + 2f, col, alpha);
        }

        private sealed class Canvas
        {
            public readonly int W;
            public readonly int H;
            private readonly Color[] _pixels;

            public Canvas(int width, int height)
            {
                W = width;
                H = height;
                _pixels = new Color[width * height];
            }

            public void HLine(int x, int y, int width, Color col)
            {
                if (y < 0 || y >= H)
                {
                    return;
                }

                int x0 = Mathf.Clamp(x, 0, W);
                int x1 = Mathf.Clamp(x + width, 0, W);
                int row = y * W;
                for (int px = x0; px < x1; px++)
                {
                    _pixels[row + px] = col;
                }
            }

            public void Rect(float x, float y, float w, float h, Color col, float alpha = 1f)
            {
                int x0 = Mathf.Clamp(Mathf.FloorToInt(x), 0, W);
                int x1 = Mathf.Clamp(Mathf.CeilToInt(x + w), 0, W);
                int y0 = Mathf.Clamp(Mathf.FloorToInt(y), 0, H);
                int y1 = Mathf.Clamp(Mathf.CeilToInt(y + h), 0, H);
                for (int py = y0; py < y1; py++)
                {
                    int row = py * W;
                    for (int px = x0; px < x1; px++)
                    {
                        Blend(px, py, col, alpha);
                    }
                }
            }

            public void Circle(float cx, float cy, float r, Color col, float alpha = 1f, float feather = 1f)
            {
                float rr = r + feather;
                int x0 = Mathf.Clamp(Mathf.FloorToInt(cx - rr), 0, W);
                int x1 = Mathf.Clamp(Mathf.CeilToInt(cx + rr), 0, W);
                int y0 = Mathf.Clamp(Mathf.FloorToInt(cy - rr), 0, H);
                int y1 = Mathf.Clamp(Mathf.CeilToInt(cy + rr), 0, H);
                float fr = Mathf.Max(0.001f, feather);
                for (int py = y0; py < y1; py++)
                {
                    float dy = py + 0.5f - cy;
                    for (int px = x0; px < x1; px++)
                    {
                        float dx = px + 0.5f - cx;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = Mathf.Clamp01((r + fr * 0.5f - d) / fr) * alpha;
                        if (a > 0f)
                        {
                            Blend(px, py, col, a);
                        }
                    }
                }
            }

            public void Ellipse(float cx, float cy, float rx, float ry, Color col, float alpha = 1f)
            {
                int x0 = Mathf.Clamp(Mathf.FloorToInt(cx - rx - 1), 0, W);
                int x1 = Mathf.Clamp(Mathf.CeilToInt(cx + rx + 1), 0, W);
                int y0 = Mathf.Clamp(Mathf.FloorToInt(cy - ry - 1), 0, H);
                int y1 = Mathf.Clamp(Mathf.CeilToInt(cy + ry + 1), 0, H);
                for (int py = y0; py < y1; py++)
                {
                    float ny = (py + 0.5f - cy) / ry;
                    for (int px = x0; px < x1; px++)
                    {
                        float nx = (px + 0.5f - cx) / rx;
                        float d = Mathf.Sqrt(nx * nx + ny * ny);
                        float a = Mathf.Clamp01((1f - d) * Mathf.Min(rx, ry)) * alpha;
                        if (a > 0f)
                        {
                            Blend(px, py, col, a);
                        }
                    }
                }
            }

            public void Glow(float cx, float cy, float radius, Color col, float strength)
            {
                int x0 = Mathf.Clamp(Mathf.FloorToInt(cx - radius), 0, W);
                int x1 = Mathf.Clamp(Mathf.CeilToInt(cx + radius), 0, W);
                int y0 = Mathf.Clamp(Mathf.FloorToInt(cy - radius), 0, H);
                int y1 = Mathf.Clamp(Mathf.CeilToInt(cy + radius), 0, H);
                for (int py = y0; py < y1; py++)
                {
                    float dy = py + 0.5f - cy;
                    for (int px = x0; px < x1; px++)
                    {
                        float dx = px + 0.5f - cx;
                        float d = Mathf.Sqrt(dx * dx + dy * dy) / radius;
                        if (d < 1f)
                        {
                            float t = 1f - d;
                            Blend(px, py, col, strength * t * t);
                        }
                    }
                }
            }

            public void Line(float x0, float y0, float x1, float y1, Color col, float thickness)
            {
                float minX = Mathf.Min(x0, x1) - thickness;
                float maxX = Mathf.Max(x0, x1) + thickness;
                float minY = Mathf.Min(y0, y1) - thickness;
                float maxY = Mathf.Max(y0, y1) + thickness;
                int ix0 = Mathf.Clamp(Mathf.FloorToInt(minX), 0, W);
                int ix1 = Mathf.Clamp(Mathf.CeilToInt(maxX), 0, W);
                int iy0 = Mathf.Clamp(Mathf.FloorToInt(minY), 0, H);
                int iy1 = Mathf.Clamp(Mathf.CeilToInt(maxY), 0, H);
                float dx = x1 - x0;
                float dy = y1 - y0;
                float lenSq = dx * dx + dy * dy;
                float half = thickness * 0.5f;
                for (int py = iy0; py < iy1; py++)
                {
                    for (int px = ix0; px < ix1; px++)
                    {
                        float t = lenSq <= 0.0001f ? 0f : Mathf.Clamp01(((px - x0) * dx + (py - y0) * dy) / lenSq);
                        float qx = x0 + dx * t - px;
                        float qy = y0 + dy * t - py;
                        float d = Mathf.Sqrt(qx * qx + qy * qy);
                        float a = Mathf.Clamp01(half + 0.5f - d);
                        if (a > 0f)
                        {
                            Blend(px, py, col, a * col.a);
                        }
                    }
                }
            }

            public void Tri(Vector2 a, Vector2 b, Vector2 c, Color col, float alpha = 1f)
            {
                float minX = Mathf.Min(a.x, Mathf.Min(b.x, c.x));
                float maxX = Mathf.Max(a.x, Mathf.Max(b.x, c.x));
                float minY = Mathf.Min(a.y, Mathf.Min(b.y, c.y));
                float maxY = Mathf.Max(a.y, Mathf.Max(b.y, c.y));
                int x0 = Mathf.Clamp(Mathf.FloorToInt(minX), 0, W);
                int x1 = Mathf.Clamp(Mathf.CeilToInt(maxX), 0, W);
                int y0 = Mathf.Clamp(Mathf.FloorToInt(minY), 0, H);
                int y1 = Mathf.Clamp(Mathf.CeilToInt(maxY), 0, H);
                float area = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y);
                if (Mathf.Abs(area) < 0.0001f)
                {
                    return;
                }

                for (int py = y0; py < y1; py++)
                {
                    for (int px = x0; px < x1; px++)
                    {
                        float w0 = ((b.x - px) * (c.y - py) - (c.x - px) * (b.y - py)) / area;
                        float w1 = ((c.x - px) * (a.y - py) - (a.x - px) * (c.y - py)) / area;
                        float w2 = 1f - w0 - w1;
                        if (w0 >= -0.001f && w1 >= -0.001f && w2 >= -0.001f)
                        {
                            Blend(px, py, col, alpha * col.a);
                        }
                    }
                }
            }

            public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color col, float alpha = 1f)
            {
                Tri(a, b, c, col, alpha);
                Tri(a, c, d, col, alpha);
            }

            public void FillBelowCurve(float baseY, float amp, float phase, float freq, Color col, float alpha = 1f, float bottomY = -1f)
            {
                int limit = bottomY < 0f ? H : Mathf.Clamp(Mathf.CeilToInt(bottomY), 0, H);
                int y0 = Mathf.Clamp(Mathf.FloorToInt(baseY - amp), 0, limit);
                for (int px = 0; px < W; px++)
                {
                    float wave = baseY - amp * 0.5f - amp * 0.5f * Mathf.Sin(px * freq * Mathf.PI * 2f + phase * 0.05f);
                    int start = Mathf.Clamp(Mathf.FloorToInt(wave), 0, limit);
                    for (int py = Mathf.Max(start, y0); py < limit; py++)
                    {
                        Blend(px, py, col, alpha);
                    }
                }
            }

            public void Vignette(float strength)
            {
                float cx = W * 0.5f;
                float cy = H * 0.5f;
                float maxD = Mathf.Sqrt(cx * cx + cy * cy);
                for (int py = 0; py < H; py++)
                {
                    float dy = (py - cy) / maxD;
                    for (int px = 0; px < W; px++)
                    {
                        float dx = (px - cx) / maxD;
                        float d = Mathf.Sqrt(dx * dx + dy * dy) * 1.35f;
                        float a = Mathf.Clamp01((d - 0.42f) / 0.58f);
                        if (a > 0f)
                        {
                            Blend(px, py, new Color(0.02f, 0.04f, 0.05f, 1f), a * a * strength);
                        }
                    }
                }
            }

            private void Blend(int x, int y, Color col, float alpha)
            {
                if (alpha <= 0f)
                {
                    return;
                }

                if (alpha > 1f)
                {
                    alpha = 1f;
                }

                int i = y * W + x;
                Color dst = _pixels[i];
                _pixels[i] = new Color(
                    dst.r + (col.r - dst.r) * alpha,
                    dst.g + (col.g - dst.g) * alpha,
                    dst.b + (col.b - dst.b) * alpha,
                    1f);
            }

            public Texture2D Finish(string name)
            {
                Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
                tex.name = name;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.SetPixels(_pixels);
                tex.Apply(false, false);
                return tex;
            }
        }
    }
}
