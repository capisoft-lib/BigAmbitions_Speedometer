using System.IO;
using UnityEngine;

namespace Speedometer
{
    internal static class EngineIconFactory
    {
        private const string EngineIconFileName = "engine_icon.png";
        private const float SpritePixelsPerUnit = 100f;

        internal static readonly Color NormalIconColor = new Color(0.82f, 0.85f, 0.90f, 0.95f);
        internal static readonly Color OrangeIconColor = new Color(1f, 0.58f, 0.12f, 1f);
        internal static readonly Color RedIconColor = new Color(0.95f, 0.22f, 0.18f, 1f);

        private static string _modRootPath;
        private static Sprite _engineIconSprite;

        internal static void Initialize(string modRootPath)
        {
            _modRootPath = modRootPath;
            _engineIconSprite = null;
        }

        internal static void Shutdown()
        {
            if (_engineIconSprite != null && _engineIconSprite.texture != null)
                Object.Destroy(_engineIconSprite.texture);

            if (_engineIconSprite != null)
                Object.Destroy(_engineIconSprite);

            _engineIconSprite = null;
            _modRootPath = null;
        }

        internal static Sprite CreateEngineButtonPlate()
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Clear(tex);

            var borderDark = new Color(0.30f, 0.32f, 0.36f, 1f);
            var borderLight = new Color(0.72f, 0.74f, 0.78f, 1f);
            var face = new Color(0.02f, 0.02f, 0.04f, 0.98f);

            FillRoundedRect(tex, 0, 0, size - 1, size - 1, 10, borderDark);
            FillRoundedRect(tex, 1, 1, size - 2, size - 2, 9, borderLight);
            FillRoundedRect(tex, 3, 3, size - 4, size - 4, 8, face);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), SpritePixelsPerUnit);
        }

        internal static Sprite CreateEngineIcon()
        {
            if (_engineIconSprite != null)
                return _engineIconSprite;

            if (TryLoadEngineIconFromArt(out var sprite))
            {
                _engineIconSprite = sprite;
                return _engineIconSprite;
            }

            ModLog.Warn("Engine icon PNG not found; using fallback silhouette.");
            _engineIconSprite = CreateFallbackEngineIcon();
            return _engineIconSprite;
        }

        private static bool TryLoadEngineIconFromArt(out Sprite sprite)
        {
            sprite = null;
            if (string.IsNullOrEmpty(_modRootPath))
                return false;

            var path = Path.Combine(_modRootPath, "Art", EngineIconFileName);
            if (!File.Exists(path))
                return false;

            try
            {
                var bytes = File.ReadAllBytes(path);
                var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!source.LoadImage(bytes))
                {
                    Object.Destroy(source);
                    return false;
                }

                var tintable = ToTintableWhiteSilhouette(source);
                Object.Destroy(source);

                tintable.wrapMode = TextureWrapMode.Clamp;
                tintable.filterMode = FilterMode.Bilinear;
                sprite = Sprite.Create(
                    tintable,
                    new Rect(0, 0, tintable.width, tintable.height),
                    new Vector2(0.5f, 0.5f),
                    SpritePixelsPerUnit);
                return true;
            }
            catch (System.Exception ex)
            {
                ModLog.Warn("Failed to load engine icon PNG: " + ex.Message);
                return false;
            }
        }

        /// <summary>PNG silhouette/outline → white mask for UI tinting.</summary>
        private static Texture2D ToTintableWhiteSilhouette(Texture2D source)
        {
            var width = source.width;
            var height = source.height;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var c = source.GetPixel(x, y);
                    var alpha = ResolveShapeAlpha(c);
                    tex.SetPixel(x, y, alpha <= 0.01f
                        ? Color.clear
                        : new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            return tex;
        }

        private static float ResolveShapeAlpha(Color c)
        {
            if (c.a > 0.01f)
                return c.a;

            var luminance = (c.r + c.g + c.b) / 3f;
            if (luminance > 0.04f)
                return luminance;

            return 0f;
        }

        private static Sprite CreateFallbackEngineIcon()
        {
            const int size = 96;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Clear(tex);

            var white = Color.white;
            FillRoundedRect(tex, 34, 58, 62, 72, 4, white);
            FillRect(tex, 38, 72, 58, 78, white);
            FillRoundedRect(tex, 24, 30, 72, 58, 5, white);
            FillRect(tex, 14, 36, 24, 46, white);
            FillRect(tex, 72, 36, 82, 46, white);
            FillRect(tex, 14, 48, 24, 54, white);
            FillRect(tex, 72, 48, 82, 54, white);
            FillRect(tex, 30, 22, 38, 30, white);
            FillRect(tex, 58, 22, 66, 30, white);
            FillRect(tex, 28, 18, 68, 24, white);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), SpritePixelsPerUnit);
        }

        private static void Clear(Texture2D tex)
        {
            var clear = new Color(0f, 0f, 0f, 0f);
            for (var y = 0; y < tex.height; y++)
            {
                for (var x = 0; x < tex.width; x++)
                    tex.SetPixel(x, y, clear);
            }
        }

        private static void FillRect(Texture2D tex, int xMin, int yMin, int xMax, int yMax, Color color)
        {
            xMin = Mathf.Clamp(xMin, 0, tex.width - 1);
            xMax = Mathf.Clamp(xMax, 0, tex.width);
            yMin = Mathf.Clamp(yMin, 0, tex.height - 1);
            yMax = Mathf.Clamp(yMax, 0, tex.height);

            for (var y = yMin; y < yMax; y++)
            {
                for (var x = xMin; x < xMax; x++)
                    tex.SetPixel(x, y, color);
            }
        }

        private static void FillRoundedRect(
            Texture2D tex,
            int xMin,
            int yMin,
            int xMax,
            int yMax,
            int radius,
            Color color)
        {
            var r = Mathf.Max(1, radius);
            for (var y = yMin; y < yMax; y++)
            {
                for (var x = xMin; x < xMax; x++)
                {
                    if (!InsideRoundedRect(x + 0.5f, y + 0.5f, xMin, yMin, xMax - 1, yMax - 1, r))
                        continue;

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
    }
}
