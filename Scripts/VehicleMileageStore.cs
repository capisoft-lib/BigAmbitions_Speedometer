using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Speedometer
{
    internal static class VehicleMileageStore
    {
        private const string ModDataKey = "Speedometer.mileage.v1";
        private const float PersistIntervalSec = 2f;

        private static readonly Dictionary<string, VehicleMileageRecord> Records =
            new Dictionary<string, VehicleMileageRecord>(StringComparer.Ordinal);

        private static string _boundSaveId;
        private static bool _dirty;
        private static float _nextPersistAt;

        internal static void Initialize()
        {
            RebindSaveIfNeeded();
        }

        internal static void Shutdown()
        {
            FlushPersist(force: true);
            Records.Clear();
            _boundSaveId = null;
            _dirty = false;
        }

        internal static void Tick()
        {
            RebindSaveIfNeeded();
            if (_dirty && Time.unscaledTime >= _nextPersistAt)
                FlushPersist(force: true);
        }

        internal static float GetTotalKm(string vehicleId)
        {
            if (string.IsNullOrEmpty(vehicleId))
                return 0f;

            return Records.TryGetValue(vehicleId, out var record) ? record.TotalKm : 0f;
        }

        internal static float GetTripKm(string vehicleId)
        {
            if (string.IsNullOrEmpty(vehicleId))
                return 0f;

            return Records.TryGetValue(vehicleId, out var record) ? record.TripKm : 0f;
        }

        internal static void AddDistanceKm(string vehicleId, float km)
        {
            if (string.IsNullOrEmpty(vehicleId) || km <= 0f)
                return;

            RebindSaveIfNeeded();
            if (string.IsNullOrEmpty(_boundSaveId))
                return;

            if (!Records.TryGetValue(vehicleId, out var record))
            {
                record = new VehicleMileageRecord();
                Records[vehicleId] = record;
            }

            record.TotalKm += km;
            record.TripKm += km;
            MarkDirty();
        }

        internal static void ResetTrip(string vehicleId)
        {
            if (string.IsNullOrEmpty(vehicleId))
                return;

            RebindSaveIfNeeded();
            if (!Records.TryGetValue(vehicleId, out var record))
                return;

            record.TripKm = 0f;
            MarkDirty();
            FlushPersist(force: true);
        }

        private static void MarkDirty()
        {
            _dirty = true;
            if (_nextPersistAt <= 0f)
                _nextPersistAt = Time.unscaledTime + PersistIntervalSec;
        }

        private static void FlushPersist(bool force)
        {
            if (!_dirty && !force)
                return;

            _dirty = false;
            _nextPersistAt = Time.unscaledTime + PersistIntervalSec;
            Persist();
        }

        private static void RebindSaveIfNeeded()
        {
            var saveId = ResolveSaveId();
            if (saveId == _boundSaveId)
                return;

            FlushPersist(force: true);
            Records.Clear();
            _boundSaveId = saveId;
            Load();
        }

        private static void Load()
        {
            var save = SaveGameManager.Current;
            if (save?.modData == null || string.IsNullOrEmpty(_boundSaveId))
                return;

            if (!save.modData.TryGetValue(ModDataKey, out var json) || string.IsNullOrWhiteSpace(json))
                return;

            try
            {
                ApplyJson(json);
            }
            catch (Exception ex)
            {
                ModLog.Warn("Failed to load mileage modData: " + ex.Message);
            }
        }

        private static void Persist()
        {
            var save = SaveGameManager.Current;
            if (save == null || string.IsNullOrEmpty(_boundSaveId))
                return;

            try
            {
                save.modData ??= new Dictionary<string, string>();
                save.modData[ModDataKey] = BuildJson();
            }
            catch (Exception ex)
            {
                ModLog.Warn("Failed to write mileage modData: " + ex.Message);
            }
        }

        private static string BuildJson()
        {
            var inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.Append("{\n  \"entries\": [\n");
            var first = true;
            foreach (var pair in Records)
            {
                if (pair.Value.TotalKm <= 0f && pair.Value.TripKm <= 0f)
                    continue;

                if (!first)
                    sb.Append(",\n");
                first = false;

                sb.Append("    { \"id\": \"").Append(Escape(pair.Key)).Append("\", ");
                sb.Append("\"total_km\": ").Append(pair.Value.TotalKm.ToString(inv)).Append(", ");
                sb.Append("\"trip_km\": ").Append(pair.Value.TripKm.ToString(inv)).Append(" }");
            }

            sb.Append("\n  ]\n}");
            return sb.ToString();
        }

        private static void ApplyJson(string json)
        {
            var idx = 0;
            while (true)
            {
                var idStart = json.IndexOf("\"id\"", idx, StringComparison.OrdinalIgnoreCase);
                if (idStart < 0)
                    break;

                var id = ReadString(json, "id", idStart, null);
                if (string.IsNullOrEmpty(id))
                {
                    idx = idStart + 4;
                    continue;
                }

                var total = ReadFloat(json, "total_km", idStart, 0f);
                var trip = ReadFloat(json, "trip_km", idStart, 0f);
                Records[id] = new VehicleMileageRecord
                {
                    TotalKm = Mathf.Max(0f, total),
                    TripKm = Mathf.Max(0f, trip)
                };

                idx = idStart + 4;
            }
        }

        private static string ResolveSaveId()
        {
            try
            {
                var save = SaveGameManager.Current;
                if (save == null)
                    return null;

                var characterId = save.characterId;
                var saveName = save.SaveGameName;
                if (string.IsNullOrWhiteSpace(characterId) && string.IsNullOrWhiteSpace(saveName))
                    return null;

                return Sanitize(characterId ?? "character") + "__" + Sanitize(saveName ?? "save");
            }
            catch
            {
                return null;
            }
        }

        private static string Sanitize(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "unknown";

            var chars = value.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                var c = chars[i];
                if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                    continue;
                chars[i] = '_';
            }

            return new string(chars);
        }

        private static string Escape(string value) =>
            string.IsNullOrEmpty(value) ? string.Empty : value.Replace("\\", "\\\\").Replace("\"", "\\\"");

        private static float ReadFloat(string json, string key, int searchFrom, float fallback)
        {
            var token = "\"" + key + "\"";
            var idx = json.IndexOf(token, searchFrom, StringComparison.OrdinalIgnoreCase);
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

        private static string ReadString(string json, string key, int searchFrom, string fallback)
        {
            var token = "\"" + key + "\"";
            var idx = json.IndexOf(token, searchFrom, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
                return fallback;

            var colon = json.IndexOf(':', idx);
            if (colon < 0)
                return fallback;

            var firstQuote = json.IndexOf('"', colon + 1);
            if (firstQuote < 0)
                return fallback;

            var secondQuote = json.IndexOf('"', firstQuote + 1);
            if (secondQuote < 0)
                return fallback;

            return json.Substring(firstQuote + 1, secondQuote - firstQuote - 1);
        }

        private sealed class VehicleMileageRecord
        {
            internal float TotalKm;
            internal float TripKm;
        }
    }
}
