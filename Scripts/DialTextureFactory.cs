using System;
using UnityEngine;

namespace Speedometer
{
    internal static class DialTextureFactory
    {
        private const int TextureSize = 512;
        private const float RedZoneStartRatio = 0.75f;

        private static readonly Color FaceCenter = new Color(0.11f, 0.12f, 0.14f, 1f);
        private static readonly Color FaceEdge = new Color(0.05f, 0.05f, 0.07f, 1f);
        private static readonly Color ChromeLight = new Color(0.86f, 0.88f, 0.92f, 1f);
        private static readonly Color ChromeDark = new Color(0.36f, 0.38f, 0.42f, 1f);
        private static readonly Color TickWhite = new Color(0.95f, 0.96f, 0.98f, 1f);
        private static readonly Color TickRed = new Color(0.95f, 0.22f, 0.18f, 1f);
        private static readonly Color WhiteBand = new Color(0.90f, 0.92f, 0.96f, 0.18f);
        private static readonly Color RedZone = new Color(0.85f, 0.14f, 0.11f, 0.26f);

        internal static Sprite CreateDial(float maxSpeed)
        {
            var tex = NewTexture();
            var center = CenterPx;
            var outer = OuterRadius;
            var inner = InnerRadius;
            var tickOuter = inner - 4f;

            Clear(tex, new Color(0f, 0f, 0f, 0f));
            // Face extends under the inner bezel edge so no transparent ring shows through.
            FillDisk(tex, center, center, inner + 1f, FaceEdge);
            DrawFaceGradient(tex, center, center, inner + 1f);
            DrawChromeBezel(tex, center, center, inner, outer);

            var redStart = maxSpeed * RedZoneStartRatio;
            var bandInner = tickOuter - 22f;
            var bandOuter = tickOuter + 1f;
            DrawSpeedBandArc(tex, center, center, bandInner, bandOuter, 0f, redStart, maxSpeed, WhiteBand);
            DrawSpeedBandArc(tex, center, center, bandInner, bandOuter, redStart, maxSpeed, maxSpeed, RedZone);

            var majorStep = PickMajorStep(maxSpeed);
            var subdivisions = 4;
            var minorStep = majorStep / subdivisions;
            var totalMinor = Mathf.RoundToInt(maxSpeed / minorStep);

            for (var i = 0; i <= totalMinor; i++)
            {
                var speed = i * minorStep;
                if (speed > maxSpeed + 0.001f)
                    break;

                var angle = DialAngles.SpeedToTextureAngleRad(speed, maxSpeed);
                var mod = i % subdivisions;
                var isMajor = mod == 0;
                var isMedium = mod == subdivisions / 2;
                var tickLen = isMajor ? 20f : isMedium ? 12f : 7f;
                var thickness = isMajor ? 3f : isMedium ? 2f : 1.3f;
                var tickColor = speed >= redStart - 0.001f ? TickRed : TickWhite;

                DrawTickInward(tex, center, center, tickOuter, tickLen, angle, thickness, tickColor);
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, TextureSize, TextureSize), new Vector2(0.5f, 0.5f), 100f);
        }

        internal static Sprite CreateNeedleSprite()
        {
            const int width = 24;
            const int height = 120;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Clear(tex, new Color(0f, 0f, 0f, 0f));

            var mid = width * 0.5f;
            var needleRed = new Color(0.93f, 0.15f, 0.11f, 1f);
            var needleHighlight = new Color(1f, 0.50f, 0.42f, 0.9f);

            // y=0 is pivot (wide base); y=max is tip (narrow point).
            for (var y = 0; y < height; y++)
            {
                var t = y / (float)(height - 1);
                var halfWidth = Mathf.Lerp(8.5f, 1.2f, Mathf.Pow(t, 0.75f));

                for (var x = 0; x < width; x++)
                {
                    var dx = x + 0.5f - mid;
                    if (Mathf.Abs(dx) > halfWidth)
                        continue;

                    var highlight = dx < -halfWidth * 0.2f && t > 0.15f && t < 0.92f;
                    tex.SetPixel(x, y, highlight ? needleHighlight : needleRed);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.1f), 100f);
        }

        internal static Sprite CreateHubSprite()
        {
            const int size = 44;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Clear(tex, new Color(0f, 0f, 0f, 0f));

            var center = (size - 1) * 0.5f;
            var outer = size * 0.42f;
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = x - center;
                    var dy = y - center;
                    var dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist > outer)
                        continue;

                    var t = dist / outer;
                    var shade = Mathf.Lerp(0.30f, 0.07f, t);
                    var highlight = Mathf.Clamp01(1f - (dx + dy * 0.5f) / (outer * 1.2f)) * 0.1f;
                    tex.SetPixel(x, y, new Color(shade + highlight, shade + highlight, shade + highlight + 0.02f, 1f));
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        internal static Sprite CreateDigitalRecessSprite()
        {
            const int width = 108;
            const int height = 44;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Clear(tex, new Color(0f, 0f, 0f, 0f));

            var outer = new Color(0.16f, 0.17f, 0.20f, 0.92f);
            var inner = new Color(0.02f, 0.02f, 0.04f, 0.98f);
            FillRoundedRect(tex, 0f, 0f, width - 1f, height - 1f, 6f, outer);
            FillRoundedRect(tex, 2f, 2f, width - 3f, height - 3f, 5f, inner);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
        }

        internal static float PickMajorStep(float maxSpeed) =>
            maxSpeed > 120f ? 20f : maxSpeed > 50f ? 20f : 10f;

        private static float CenterPx => (TextureSize - 1) * 0.5f;
        private static float OuterRadius => CenterPx - 8f;
        private static float InnerRadius => OuterRadius - 34f;

        private static Texture2D NewTexture()
        {
            var tex = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        private static void DrawFaceGradient(Texture2D tex, float cx, float cy, float radius)
        {
            var minX = Mathf.Max(0, Mathf.FloorToInt(cx - radius));
            var maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius));
            var minY = Mathf.Max(0, Mathf.FloorToInt(cy - radius));
            var maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius));
            var r2 = radius * radius;

            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    var dx = x - cx;
                    var dy = y - cy;
                    var d2 = dx * dx + dy * dy;
                    if (d2 > r2)
                        continue;

                    var t = Mathf.Sqrt(d2) / radius;
                    tex.SetPixel(x, y, Color.Lerp(FaceCenter, FaceEdge, t * t));
                }
            }
        }

        private static void DrawChromeBezel(Texture2D tex, float cx, float cy, float inner, float outer)
        {
            FillRing(tex, cx, cy, inner, outer, ChromeDark);
            FillRing(tex, cx, cy, outer - 4f, outer, ChromeLight);
            FillRing(tex, cx, cy, inner, inner + 2f, new Color(0f, 0f, 0f, 0.25f));
        }

        /// <summary>
        /// Colored band along the 270° speed arc only (bottom gap stays empty).
        /// </summary>
        private static void DrawSpeedBandArc(
            Texture2D tex,
            float cx,
            float cy,
            float innerR,
            float outerR,
            float startSpeed,
            float endSpeed,
            float maxSpeed,
            Color color)
        {
            var t0 = startSpeed / Mathf.Max(1f, maxSpeed);
            var t1 = endSpeed / Mathf.Max(1f, maxSpeed);

            var inner2 = innerR * innerR;
            var outer2 = outerR * outerR;
            var minX = Mathf.Max(0, Mathf.FloorToInt(cx - outerR - 1f));
            var maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + outerR + 1f));
            var minY = Mathf.Max(0, Mathf.FloorToInt(cy - outerR - 1f));
            var maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + outerR + 1f));

            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    var dx = x + 0.5f - cx;
                    var dy = y + 0.5f - cy;
                    var d2 = dx * dx + dy * dy;
                    if (d2 < inner2 || d2 > outer2)
                        continue;

                    if (!TryGetSpeedArcT(dx, dy, out var t))
                        continue;

                    if (t < t0 - 0.001f || t > t1 + 0.001f)
                        continue;

                    var existing = tex.GetPixel(x, y);
                    tex.SetPixel(x, y, AlphaBlend(existing, color));
                }
            }
        }

        /// <summary>Maps a pixel to arc parameter t ∈ [0,1]. Returns false in the bottom gap.</summary>
        private static bool TryGetSpeedArcT(float dx, float dy, out float t)
        {
            t = 0f;
            var angle = Mathf.Atan2(dy, dx);
            var clockwise = 90f - angle * Mathf.Rad2Deg;
            if (clockwise < 0f)
                clockwise += 360f;

            // Bottom gap between max speed (~4:30) and zero (~7:30).
            if (clockwise > 135f && clockwise < 225f)
                return false;

            t = clockwise >= 225f
                ? (clockwise - 225f) / 270f
                : (clockwise + 360f - 225f) / 270f;

            return t >= 0f && t <= 1.001f;
        }

        private static Color AlphaBlend(Color under, Color over)
        {
            var a = over.a;
            if (a <= 0.001f)
                return under;
            if (a >= 0.999f)
                return over;

            var inv = 1f - a;
            return new Color(
                over.r * a + under.r * inv,
                over.g * a + under.g * inv,
                over.b * a + under.b * inv,
                Mathf.Clamp01(over.a + under.a * inv));
        }

        private static void DrawTickInward(
            Texture2D tex,
            float cx,
            float cy,
            float outerRadius,
            float length,
            float angleRad,
            float thickness,
            Color color)
        {
            DrawTick(tex, cx, cy, outerRadius - length, length, angleRad, thickness, color);
        }

        private static void Clear(Texture2D tex, Color color)
        {
            var pixels = tex.GetPixels();
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            tex.SetPixels(pixels);
        }

        private static void FillDisk(Texture2D tex, float cx, float cy, float radius, Color color)
        {
            var r2 = radius * radius;
            var minX = Mathf.Max(0, Mathf.FloorToInt(cx - radius));
            var maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius));
            var minY = Mathf.Max(0, Mathf.FloorToInt(cy - radius));
            var maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius));

            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    var dx = x - cx;
                    var dy = y - cy;
                    if (dx * dx + dy * dy <= r2)
                        tex.SetPixel(x, y, color);
                }
            }
        }

        private static void FillRing(Texture2D tex, float cx, float cy, float inner, float outer, Color color)
        {
            var outer2 = outer * outer;
            var inner2 = inner * inner;
            var minX = Mathf.Max(0, Mathf.FloorToInt(cx - outer));
            var maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + outer));
            var minY = Mathf.Max(0, Mathf.FloorToInt(cy - outer));
            var maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + outer));

            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    var dx = x - cx;
                    var dy = y - cy;
                    var d2 = dx * dx + dy * dy;
                    if (d2 <= outer2 && d2 >= inner2)
                        tex.SetPixel(x, y, color);
                }
            }
        }

        private static void FillRoundedRect(
            Texture2D tex,
            float x0,
            float y0,
            float x1,
            float y1,
            float radius,
            Color color)
        {
            var minX = Mathf.Max(0, Mathf.FloorToInt(x0));
            var maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(x1));
            var minY = Mathf.Max(0, Mathf.FloorToInt(y0));
            var maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(y1));
            var r = Mathf.Max(1f, radius);

            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    if (InsideRoundedRect(x + 0.5f, y + 0.5f, x0, y0, x1, y1, r))
                        tex.SetPixel(x, y, color);
                }
            }
        }

        private static bool InsideRoundedRect(
            float px,
            float py,
            float x0,
            float y0,
            float x1,
            float y1,
            float radius)
        {
            if (px < x0 || px > x1 || py < y0 || py > y1)
                return false;

            var cx = px < x0 + radius ? x0 + radius : px > x1 - radius ? x1 - radius : px;
            var cy = py < y0 + radius ? y0 + radius : py > y1 - radius ? y1 - radius : py;
            var dx = px - cx;
            var dy = py - cy;
            return dx * dx + dy * dy <= radius * radius;
        }

        private static void DrawTick(
            Texture2D tex,
            float cx,
            float cy,
            float innerRadius,
            float length,
            float angleRad,
            float thickness,
            Color color)
        {
            var dirX = Mathf.Cos(angleRad);
            var dirY = Mathf.Sin(angleRad);
            var startX = cx + dirX * innerRadius;
            var startY = cy + dirY * innerRadius;
            var endX = cx + dirX * (innerRadius + length);
            var endY = cy + dirY * (innerRadius + length);

            var steps = Mathf.CeilToInt(length * 1.5f);
            for (var i = 0; i <= steps; i++)
            {
                var t = i / (float)Math.Max(1, steps);
                var px = Mathf.Lerp(startX, endX, t);
                var py = Mathf.Lerp(startY, endY, t);
                PaintDot(tex, px, py, thickness, color);
            }
        }

        private static void PaintDot(Texture2D tex, float x, float y, float radius, Color color)
        {
            var r2 = radius * radius;
            var minX = Mathf.Max(0, Mathf.FloorToInt(x - radius));
            var maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(x + radius));
            var minY = Mathf.Max(0, Mathf.FloorToInt(y - radius));
            var maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(y + radius));

            for (var py = minY; py <= maxY; py++)
            {
                for (var px = minX; px <= maxX; px++)
                {
                    var dx = px - x;
                    var dy = py - y;
                    if (dx * dx + dy * dy <= r2)
                        tex.SetPixel(px, py, color);
                }
            }
        }
    }
}
