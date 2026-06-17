using UnityEngine;

namespace Speedometer
{
    internal static class StripTextureFactory
    {
        private static readonly Color ChromeLight = new Color(0.86f, 0.88f, 0.92f, 1f);
        private static readonly Color ChromeDark = new Color(0.36f, 0.38f, 0.42f, 1f);
        private static readonly Color StripFill = new Color(0.34f, 0.36f, 0.40f, 0.92f);

        internal static Sprite CreateStripSliceSprite(int lightBandPx, int darkBandPx)
        {
            lightBandPx = Mathf.Max(1, lightBandPx);
            darkBandPx = Mathf.Max(1, darkBandPx);
            var edgeBandPx = lightBandPx + darkBandPx;
            const int width = 64;
            var height = edgeBandPx * 2 + 4;

            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Clear(tex);

            DrawTopChrome(tex, width, height, lightBandPx, darkBandPx);
            DrawBottomChrome(tex, width, height, lightBandPx, darkBandPx);
            FillCenter(tex, width, height, edgeBandPx, StripFill);

            tex.Apply();
            return Sprite.Create(
                tex,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f),
                100f,
                0u,
                SpriteMeshType.FullRect,
                new Vector4(0f, edgeBandPx, 0f, edgeBandPx));
        }

        private static void DrawTopChrome(Texture2D tex, int width, int height, int lightBandPx, int darkBandPx)
        {
            var topY = height - 1;
            for (var y = topY; y > topY - lightBandPx; y--)
                DrawRow(tex, width, y, ChromeLight);

            for (var y = topY - lightBandPx; y > topY - lightBandPx - darkBandPx; y--)
            {
                var t = (topY - lightBandPx - y) / (float)darkBandPx;
                DrawRow(tex, width, y, Color.Lerp(ChromeLight, ChromeDark, t));
            }
        }

        private static void DrawBottomChrome(Texture2D tex, int width, int height, int lightBandPx, int darkBandPx)
        {
            for (var y = 0; y < lightBandPx; y++)
                DrawRow(tex, width, y, ChromeLight);

            for (var y = lightBandPx; y < lightBandPx + darkBandPx; y++)
            {
                var t = (y - lightBandPx) / (float)darkBandPx;
                DrawRow(tex, width, y, Color.Lerp(ChromeLight, ChromeDark, t));
            }
        }

        private static void FillCenter(Texture2D tex, int width, int height, int edgeBandPx, Color color)
        {
            for (var y = edgeBandPx; y < height - edgeBandPx; y++)
                DrawRow(tex, width, y, color);
        }

        private static void DrawRow(Texture2D tex, int width, int y, Color color)
        {
            if (y < 0 || y >= tex.height)
                return;

            for (var x = 0; x < width; x++)
                tex.SetPixel(x, y, color);
        }

        private static void Clear(Texture2D tex)
        {
            var pixels = tex.GetPixels();
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = new Color(0f, 0f, 0f, 0f);
            tex.SetPixels(pixels);
        }
    }
}
