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
        private const string VehicleWearKey = "vehicle_wear";

        private static readonly string[] DisplayStyleChoices =
        {
            "speedometer_options_style_analog",
            "speedometer_options_style_numeric"
        };

        private static readonly string[] LegacyGameOptionJsonKeys =
        {
            "display_style",
            "use_mph",
            "show_in_car",
            "hud_scale",
            "offset_x",
            "offset_y",
            "vehicle_wear"
        };

        private static ModContext _context;
        private static string _configPath;
        private static DateTime _lastConfigWriteUtc = DateTime.MinValue;

        internal static DisplayStyle DisplayStyle { get; private set; } = DisplayStyle.Analog;
        internal static bool IsAnalog => DisplayStyle == DisplayStyle.Analog;
        internal static bool IsNumeric => DisplayStyle == DisplayStyle.Numeric;

        internal static bool UseMph { get; private set; }
        internal static float HudScale { get; private set; } = 1f;
        internal static float OffsetX { get; private set; } = 400f;
        internal static float OffsetY { get; private set; } = 36f;
        internal static float Smoothing { get; private set; } = 8f;
        internal static bool ShowInCar { get; private set; } = true;
        internal static bool ShowTachometer { get; private set; } = true;
        internal static bool ManualShifting { get; private set; }
        internal static bool BlockingGear { get; private set; }
        internal static bool VehicleWearEnabled { get; private set; } = true;

        internal static string SpeedUnitLabel => UseMph ? "mph" : "km/h";
        internal static string TachometerUnitLabel => "RPM x1000";

        internal static void Initialize(ModContext context)
        {
            _context = context;
            _configPath = context != null && !string.IsNullOrEmpty(context.ModRootPath)
                ? Path.Combine(context.ModRootPath, ConfigFileName)
                : null;

            Load();
            EngineIconFactory.Initialize(_context?.ModRootPath);
            SpeedometerOptionsScheduler.EnsureRunning();
            RegisterOptions();
        }

        internal static void RebuildOptions() => RegisterOptions();

        private static void RequestDeferredOptionsRebuild() =>
            SpeedometerOptionsScheduler.RequestRebuild();

        internal static void ReloadIfChanged()
        {
            if (string.IsNullOrEmpty(_configPath) || !File.Exists(_configPath))
                return;

            var writeTime = File.GetLastWriteTimeUtc(_configPath);
            if (writeTime <= _lastConfigWriteUtc)
                return;

            try
            {
                ApplyAdvancedJson(File.ReadAllText(_configPath));
                _lastConfigWriteUtc = writeTime;
                ModLog.Info("Reloaded " + ConfigFileName);
            }
            catch (Exception ex)
            {
                ModLog.Warn("Failed to reload " + ConfigFileName + ": " + ex.Message);
            }
        }

        internal static void Shutdown()
        {
            SpeedometerOptionsScheduler.Shutdown();
            EngineIconFactory.Shutdown();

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

            OptionsService.RemoveModOptions(_context.ModId);

            var options = new ModOptions()
                .AddHeader("speedometer_options_header")
                .AddDropdown(DisplayStyleKey, "speedometer_options_style", DisplayStyleChoices,
                    (int)DisplayStyle, index =>
                    {
                        var previousStyle = DisplayStyle;
                        DisplayStyle = (DisplayStyle)Mathf.Clamp(index, 0, DisplayStyleChoices.Length - 1);
                        if (previousStyle != DisplayStyle)
                            RequestDeferredOptionsRebuild();
                    })
                .AddToggle(UseMphKey, "speedometer_options_mph", UseMph, value => UseMph = value)
                .AddToggle(ShowInCarKey, "speedometer_options_car", ShowInCar, value => ShowInCar = value);

            if (IsNumeric)
            {
                options
                    .AddSlider(HudScaleKey, "speedometer_options_scale", 50, 200,
                        Mathf.RoundToInt(HudScale * 100f), value =>
                        {
                            HudScale = Mathf.Clamp(value, 50, 200) / 100f;
                        })
                    .AddSlider(OffsetXKey, "speedometer_options_offset_x", 0, 800,
                        Mathf.RoundToInt(OffsetX), value => OffsetX = Mathf.Clamp(value, 0, 800))
                    .AddSlider(OffsetYKey, "speedometer_options_offset_y", 0, 200,
                        Mathf.RoundToInt(OffsetY), value => OffsetY = Mathf.Clamp(value, 0, 200));
            }

            options.AddToggle(VehicleWearKey, "speedometer_options_vehicle_wear", VehicleWearEnabled,
                value => VehicleWearEnabled = value);

            OptionsService.Register(_context.ModId, options);
            ModLog.Info("Mod options registered.");
        }

        private static void Load()
        {
            ResetDefaults();
            var migrated = false;

            if (!string.IsNullOrEmpty(_configPath) && File.Exists(_configPath))
            {
                try
                {
                    var json = File.ReadAllText(_configPath);
                    if (ContainsLegacyGameOptionKeys(json))
                    {
                        MigrateLegacyJsonGameOptions(json);
                        migrated = true;
                    }

                    ApplyAdvancedJson(json);
                    _lastConfigWriteUtc = File.GetLastWriteTimeUtc(_configPath);
                    ModLog.Info("Loaded " + ConfigFileName);
                }
                catch (Exception ex)
                {
                    ModLog.Warn("Failed to read " + ConfigFileName + ": " + ex.Message);
                }
            }

            LoadGameOptions();

            if (migrated)
                SaveAdvancedConfig();
        }

        private static void LoadGameOptions()
        {
            if (_context == null)
                return;

            var modId = _context.ModId;
            DisplayStyle = (DisplayStyle)Mathf.Clamp(
                SpeedometerGameOptionPrefs.LoadInt(modId, DisplayStyleKey, (int)DisplayStyle.Analog),
                0, DisplayStyleChoices.Length - 1);
            UseMph = SpeedometerGameOptionPrefs.LoadToggle(modId, UseMphKey, false);
            ShowInCar = SpeedometerGameOptionPrefs.LoadToggle(modId, ShowInCarKey, true);
            HudScale = Mathf.Clamp(
                SpeedometerGameOptionPrefs.LoadInt(modId, HudScaleKey, 100), 50, 200) / 100f;
            OffsetX = SpeedometerGameOptionPrefs.LoadInt(modId, OffsetXKey, 400);
            OffsetY = SpeedometerGameOptionPrefs.LoadInt(modId, OffsetYKey, 36);
            VehicleWearEnabled = SpeedometerGameOptionPrefs.LoadToggle(modId, VehicleWearKey, true);
        }

        private static void MigrateLegacyJsonGameOptions(string json)
        {
            if (_context == null)
                return;

            var modId = _context.ModId;
            MigrateIntIfMissing(modId, DisplayStyleKey,
                (int)ParseDisplayStyle(ReadString(json, "display_style", "analog")));
            MigrateToggleIfMissing(modId, UseMphKey, ReadBool(json, "use_mph", false));
            MigrateToggleIfMissing(modId, ShowInCarKey, ReadBool(json, "show_in_car", true));
            MigrateIntIfMissing(modId, HudScaleKey,
                Mathf.RoundToInt(Mathf.Clamp(ReadFloat(json, "hud_scale", 1f), 0.5f, 2f) * 100f));
            MigrateIntIfMissing(modId, OffsetXKey,
                Mathf.RoundToInt(Mathf.Clamp(ReadFloat(json, "offset_x", 400f), 0f, 800f)));
            MigrateIntIfMissing(modId, OffsetYKey,
                Mathf.RoundToInt(Mathf.Clamp(ReadFloat(json, "offset_y", 36f), 0f, 200f)));
            MigrateToggleIfMissing(modId, VehicleWearKey, ReadBool(json, "vehicle_wear", true));

            ModLog.Info("Migrated in-game options from " + ConfigFileName + " to mod options (PlayerPrefs).");
        }

        private static void MigrateToggleIfMissing(string modId, string optionId, bool value)
        {
            if (!SpeedometerGameOptionPrefs.HasKey(modId, optionId))
                SpeedometerGameOptionPrefs.SaveToggle(modId, optionId, value);
        }

        private static void MigrateIntIfMissing(string modId, string optionId, int value)
        {
            if (!SpeedometerGameOptionPrefs.HasKey(modId, optionId))
                SpeedometerGameOptionPrefs.SaveInt(modId, optionId, value);
        }

        private static bool ContainsLegacyGameOptionKeys(string json)
        {
            if (string.IsNullOrEmpty(json))
                return false;

            foreach (var key in LegacyGameOptionJsonKeys)
            {
                if (json.IndexOf("\"" + key + "\"", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        private static void SaveAdvancedConfig()
        {
            if (string.IsNullOrEmpty(_configPath))
                return;

            try
            {
                File.WriteAllText(_configPath, BuildAdvancedJson(), Encoding.UTF8);
                _lastConfigWriteUtc = File.GetLastWriteTimeUtc(_configPath);
            }
            catch (Exception ex)
            {
                ModLog.Warn("Failed to write " + ConfigFileName + ": " + ex.Message);
            }
        }

        private static string BuildAdvancedJson()
        {
            var inv = CultureInfo.InvariantCulture;
            if (Mathf.Approximately(Smoothing, 8f))
                return "{\n}\n";

            return "{\n  \"smoothing\": " + Smoothing.ToString(inv) + "\n}\n";
        }

        private static void ResetDefaults()
        {
            DisplayStyle = DisplayStyle.Analog;
            UseMph = false;
            HudScale = 1f;
            OffsetX = 400f;
            OffsetY = 36f;
            Smoothing = 8f;
            ShowInCar = true;
            ShowTachometer = true;
            ManualShifting = false;
            BlockingGear = false;
            VehicleWearEnabled = true;
        }

        private static void ApplyAdvancedJson(string json)
        {
            var smoothing = ReadFloat(json, "smoothing", float.NaN);
            if (float.IsNaN(smoothing))
                smoothing = ReadFloat(json, "needle_smoothing", Smoothing);
            if (float.IsNaN(smoothing))
                smoothing = ReadFloat(json, "display_smoothing", Smoothing);
            Smoothing = Mathf.Clamp(smoothing, 1f, 30f);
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
