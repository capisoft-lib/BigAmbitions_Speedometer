using BaPlayerLocation.Subscriber;
using NWH.VehiclePhysics2.Powertrain;
using UnityEngine;

namespace Speedometer
{
    internal static class VehiclePowertrainState
    {
        private const float IdleRpmThreshold = 200f;

        internal static float TargetRpm { get; private set; }
        internal static float DisplayRpm { get; set; }
        internal static float MaxRpm { get; private set; } = 7000f;
        internal static int Gear { get; private set; }
        internal static string GearLabel { get; private set; } = "N";
        internal static bool IsAvailable { get; private set; }
        internal static bool IsManualTransmission { get; private set; }
        internal static bool UsesBlockingGear { get; private set; }

        internal static void Reset()
        {
            TargetRpm = 0f;
            DisplayRpm = 0f;
            MaxRpm = 7000f;
            Gear = 0;
            GearLabel = "N";
            IsAvailable = false;
            IsManualTransmission = false;
            UsesBlockingGear = false;
        }

        internal static void Refresh()
        {
            if (SpeedometerState.MovementKind != MovementKind.Car || !SpeedometerState.IsVisible)
            {
                IsAvailable = false;
                TargetRpm = 0f;
                return;
            }

            RefreshVehicleMaxRpm();

            if (!TryReadCurrentPowertrain(out var rpm, out var gear, out var gearLabel,
                    out var isManual, out var blockingGear))
            {
                IsAvailable = false;
                TargetRpm = 0f;
                return;
            }

            IsAvailable = true;
            TargetRpm = rpm;
            Gear = gear;
            GearLabel = string.IsNullOrEmpty(gearLabel) ? FormatGear(gear) : gearLabel;
            IsManualTransmission = isManual;
            UsesBlockingGear = blockingGear;
        }

        internal static void RefreshVehicleMaxRpm()
        {
            if (SpeedometerState.MovementKind != MovementKind.Car)
                return;

            MaxRpm = Mathf.Max(1000f, VehicleMaxRpm.ResolveCurrentVehicleMaxRpm());
        }

        internal static int GetRoundedDisplayRpm()
        {
            var rpm = DisplayRpm;
            if (rpm < IdleRpmThreshold)
                return 0;

            return Mathf.RoundToInt(rpm);
        }

        private static bool TryReadCurrentPowertrain(
            out float rpm,
            out int gear,
            out string gearLabel,
            out bool isManual,
            out bool blockingGear)
        {
            rpm = 0f;
            gear = 0;
            gearLabel = "N";
            isManual = false;
            blockingGear = false;

            try
            {
                if (!VehiclePowertrainAccess.TryGetPhysics(out var physics))
                    return false;

                var engine = physics.powertrain.engine;
                var transmission = physics.powertrain.transmission;

                rpm = Mathf.Max(0f, engine.InputRPM);
                gear = transmission.Gear;
                gearLabel = transmission.GearName;
                isManual = transmission.transmissionType == TransmissionComponent.TransmissionShiftType.Manual;
                blockingGear = transmission.holdToKeepInGear;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string FormatGear(int gear)
        {
            if (gear < 0)
                return "R";
            if (gear == 0)
                return "N";
            return gear.ToString();
        }
    }
}
