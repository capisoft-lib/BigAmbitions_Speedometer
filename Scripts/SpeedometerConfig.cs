using System;
using System.Globalization;
using System.IO;
using System.Text;
using BAModAPI;
using BigAmbitions.Mods;
using UnityEngine;

namespace Speedometer
{
    internal static class SpeedometerConfig
    {
        private const string ConfigFileName = "speedometer_config.json";
        private const string DisplayStyleKey = "display_style";
        private const string UseMphKey = "use_mph";
        private const string ShowInCarKey = "show_in_car";
        private const string HudScaleKey = "hud_scale";
        private const string OffsetXKey = "offset_x";
        private const string OffsetYKey = "offset_y";

        private static readonly string[] DisplayStyleChoices =
        {
            "speedometer_options_style_analog",
            "speedometer_options_style_numeric"
        };

        private static ModContext _context;
        private static string _configPath;
        private static DateTime _lastConfigWriteUtc = DateTime.MinValue;

        private const float DefaultOffsetY = 36f;

        internal static DisplayStyle DisplayStyle { get; private set; } = DisplayStyle.Analog;
        internal static bool IsAnalog => DisplayStyle == DisplayStyle.Analog;
        internal static bool IsNumeric => DisplayStyle == DisplayStyle.Numeric;

        internal static bool UseMph { get; private set; }
        internal static float HudScale { get; private set; } = 1f;
        internal static float OffsetX { get; private set; } = 400f;
        internal static float OffsetY { get; private set; } = DefaultOffsetY;
        internal static float Smoothing { get; private set; } = 8f;
        internal static bool ShowInCar { get; private set; } = true;

        internal static string SpeedUnitLabel => UseMph ? "mph" : "km/h";

        internal static void Initialize(ModContext context)
        {
            _context = context;
            _configPath = context != null && !string.IsNullOrEmpty(context.ModRootPath)
                ? Path.Combine(context.ModRootPath, ConfigFileName)
                : null;

            Load();
            RegisterOptions();
        }

        internal static void ReloadIfChanged()
        {
            if (string.IsNullOrEmpty(_configPath) || !File.Exists(_configPath))
                return;

            var writeTime = File.GetLastWriteTimeUtc(_configPath);
            if (writeTime <= _lastConfigWriteUtc)
                return;

            Load();
        }

        internal static void Shutdown()
        {
            if (_context != null)
                OptionsService.RemoveModOptions(_context.ModId);
            _context = null;
            _configPath = null;
            _lastConfigWriteUtc = DateTime.MinValue;
            ResetDefaults();
        }

        private static void RegisterOptions()
        {
            if (_context == null)
                return;

            var options = new ModOptions()
                .AddHeader("speedometer_options_header")
                .AddDropdown(DisplayStyleKey, "speedometer_options_style", DisplayStyleChoices,
                    (int)DisplayStyle, index =>
                    {
                        DisplayStyle = (DisplayStyle)Mathf.Clamp(index, 0, DisplayStyleChoices.Length - 1);
                        Save();
                    })
                .AddToggle(UseMphKey, "speedometer_options_mph", UseMph, value =>
                {
                    UseMph = value;
                    Save();
                })
                .AddToggle(ShowInCarKey, "speedometer_options_car", ShowInCar, value =>
                {
                    ShowInCar = value;
                    Save();
                })
                .AddSlider(HudScaleKey, "speedometer_options_scale", 50, 200,
                    Mathf.RoundToInt(HudScale * 100f), value =>
                    {
                        HudScale = Mathf.Clamp(value, 50, 200) / 100f;
                        Save();
                    })
                .AddSlider(OffsetXKey, "speedometer_options_offset_x", 0, 900,
                    Mathf.RoundToInt(OffsetX), value =>
                    {
                        OffsetX = Mathf.Clamp(value, 0, 900);
                        Save();
                    })
                .AddSlider(OffsetYKey, "speedometer_options_offset_y", 0, 500,
                    Mathf.RoundToInt(OffsetY), value =>
                    {
                        OffsetY = Mathf.Clamp(value, 0, 500);
                        Save();
                    });

            OptionsService.Register(_context.ModId, options);
            ModLog.Info("Mod options registered (speedometer_config.json).");
        }

        private static void Load()
        {
            ResetDefaults();

            if (string.IsNullOrEmpty(_configPath) || !File.Exists(_configPath))
                return;

            try
            {
                ApplyJson(File.ReadAllText(_configPath));
                _lastConfigWriteUtc = File.GetLastWriteTimeUtc(_configPath);
                ModLog.Info("Loaded " + ConfigFileName);
            }
            catch (Exception ex)
            {
                ModLog.Warn("Failed to read " + ConfigFileName + ": " + ex.Message);
            }
        }

        private static void Save()
        {
            if (string.IsNullOrEmpty(_configPath))
                return;

            try
            {
                var json = BuildJson();
                File.WriteAllText(_configPath, json, Encoding.UTF8);
                _lastConfigWriteUtc = File.GetLastWriteTimeUtc(_configPath);
            }
            catch (Exception ex)
            {
                ModLog.Warn("Failed to write " + ConfigFileName + ": " + ex.Message);
            }
        }

        private static string BuildJson()
        {
            var inv = CultureInfo.InvariantCulture;
            var style = DisplayStyle == DisplayStyle.Numeric ? "numeric" : "analog";
            return "{\n" +
                   "  \"display_style\": \"" + style + "\",\n" +
                   "  \"use_mph\": " + (UseMph ? "true" : "false") + ",\n" +
                   "  \"hud_scale\": " + HudScale.ToString(inv) + ",\n" +
                   "  \"offset_x\": " + OffsetX.ToString(inv) + ",\n" +
                   "  \"offset_y\": " + OffsetY.ToString(inv) + ",\n" +
                   "  \"smoothing\": " + Smoothing.ToString(inv) + ",\n" +
                   "  \"show_in_car\": " + (ShowInCar ? "true" : "false") + "\n" +
                   "}";
        }

        private static void ResetDefaults()
        {
            DisplayStyle = DisplayStyle.Analog;
            UseMph = false;
            HudScale = 1f;
            OffsetX = 400f;
            OffsetY = DefaultOffsetY;
            Smoothing = 8f;
            ShowInCar = true;
        }

        private static void ApplyJson(string json)
        {
            DisplayStyle = ParseDisplayStyle(ReadString(json, "display_style", "analog"));
            UseMph = ReadBool(json, "use_mph", UseMph);
            HudScale = Mathf.Clamp(ReadFloat(json, "hud_scale", HudScale), 0.5f, 2f);
            OffsetX = ReadFloat(json, "offset_x", OffsetX);
            OffsetY = ReadFloat(json, "offset_y", OffsetY);

            var smoothing = ReadFloat(json, "smoothing", float.NaN);
            if (float.IsNaN(smoothing))
                smoothing = ReadFloat(json, "needle_smoothing", Smoothing);
            if (float.IsNaN(smoothing))
                smoothing = ReadFloat(json, "display_smoothing", Smoothing);
            Smoothing = Mathf.Clamp(smoothing, 1f, 30f);

            ShowInCar = ReadBool(json, "show_in_car", ShowInCar);
        }

        private static DisplayStyle ParseDisplayStyle(string raw)
        {
            if (string.Equals(raw, "numeric", StringComparison.OrdinalIgnoreCase))
                return DisplayStyle.Numeric;
            return DisplayStyle.Analog;
        }

        private static string ReadString(string json, string key, string fallback)
        {
            var token = "\"" + key + "\"";
            var idx = json.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
                return fallback;

            var colon = json.IndexOf(':', idx);
            if (colon < 0)
                return fallback;

            var start = colon + 1;
            while (start < json.Length && char.IsWhiteSpace(json[start]))
                start++;

            if (start >= json.Length)
                return fallback;

            if (json[start] == '"')
            {
                start++;
                var end = json.IndexOf('"', start);
                return end < 0 ? fallback : json.Substring(start, end - start);
            }

            var lineEnd = json.IndexOfAny(new[] { ',', '}', '\n', '\r' }, start);
            if (lineEnd < 0)
                lineEnd = json.Length;

            return json.Substring(start, lineEnd - start).Trim();
        }

        private static float ReadFloat(string json, string key, float fallback)
        {
            var token = "\"" + key + "\"";
            var idx = json.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
                return fallback;

            var colon = json.IndexOf(':', idx);
            if (colon < 0)
                return fallback;

            var end = json.IndexOfAny(new[] { ',', '}', '\n', '\r' }, colon + 1);
            if (end < 0)
                end = json.Length;

            var raw = json.Substring(colon + 1, end - colon - 1).Trim();
            return float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                ? value
                : fallback;
        }

        private static bool ReadBool(string json, string key, bool fallback)
        {
            var token = "\"" + key + "\"";
            var idx = json.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
                return fallback;

            var colon = json.IndexOf(':', idx);
            if (colon < 0)
                return fallback;

            var end = json.IndexOfAny(new[] { ',', '}', '\n', '\r' }, colon + 1);
            if (end < 0)
                end = json.Length;

            var raw = json.Substring(colon + 1, end - colon - 1).Trim().Trim('"').ToLowerInvariant();
            if (raw == "true")
                return true;
            if (raw == "false")
                return false;
            return fallback;
        }
    }
}
