using UnityEngine;

namespace Speedometer
{
    internal static class PanelTextureFactory
    {
        private const int Width = 200;
        private const int Height = 88;

        internal static Sprite CreateBezelSprite()
        {
            return CreateFrameSprite(Width, Height, 10f, 8f);
        }

        internal static Sprite CreateMileageFrameSprite()
        {
            return CreateFrameSprite(120, 22, 6f, 5f);
        }

        private static Sprite CreateFrameSprite(int width, int height, float outerRadius, float innerRadius)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Clear(tex, new Color(0f, 0f, 0f, 0f));

            var bezel = new Color(0.22f, 0.24f, 0.28f, 1f);
            var inner = new Color(0.04f, 0.05f, 0.07f, 0.98f);
            var highlight = new Color(0.45f, 0.48f, 0.52f, 0.35f);

            FillRoundedRect(tex, 0f, 0f, width - 1f, height - 1f, outerRadius, bezel);
            FillRoundedRect(tex, 2f, 2f, width - 3f, height - 3f, innerRadius, inner);
            DrawHorizontalLine(tex, 3, width - 4, 3, highlight);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static void Clear(Texture2D tex, Color color)
        {
            var pixels = tex.GetPixels();
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            tex.SetPixels(pixels);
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

        private static void DrawHorizontalLine(Texture2D tex, int x0, int x1, int y, Color color)
        {
            for (var x = x0; x <= x1; x++)
            {
                if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
                    tex.SetPixel(x, y, color);
            }
        }
    }
}
