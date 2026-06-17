using Helpers;
using UnityEngine;

namespace Speedometer
{
    internal static class VehicleFuelState
    {
        internal static bool IsAvailable { get; private set; }
        internal static float CurrentFuel { get; private set; }
        internal static float MaxFuel { get; private set; }

        internal static float FillRatio =>
            MaxFuel > 0f ? Mathf.Clamp01(CurrentFuel / MaxFuel) : 0f;

        internal static int FillPercent => Mathf.Clamp(Mathf.CeilToInt(FillRatio * 100f), 0, 100);

        internal static void Reset()
        {
            IsAvailable = false;
            CurrentFuel = 0f;
            MaxFuel = 0f;
        }

        internal static void Refresh()
        {
            IsAvailable = false;
            CurrentFuel = 0f;
            MaxFuel = 0f;

            try
            {
                if (!VehicleHelper.IsInsideMotorVehicle())
                    return;

                var vehicle = ResolveCurrentVehicle();
                if (vehicle?.vehicleType == null || Mathf.Approximately(vehicle.vehicleType.maxFuel, 0f))
                    return;

                var save = SaveGameManager.Current;
                if (save?.gameVariables != null && save.gameVariables.disableVehicleFuel)
                    return;

                MaxFuel = vehicle.vehicleType.maxFuel;
                CurrentFuel = Mathf.Clamp(ReadCurrentFuel(vehicle), 0f, MaxFuel);
                IsAvailable = true;
            }
            catch (System.Exception ex)
            {
                ModLog.Warn("VehicleFuelState refresh failed: " + ex.Message);
            }
        }

        private static VehicleController ResolveCurrentVehicle()
        {
            var vehicle = VehicleHelper.GetCurrentVehicleBase();
            if (vehicle != null)
                return vehicle;

            if (!GameManager.IsInitialized)
                return null;

            return GameManager.Instance?.selectedVehicle;
        }

        private static float ReadCurrentFuel(VehicleController vehicle)
        {
            var fuel = vehicle.GetCurrentFuel();
            if (fuel > 0f || vehicle.vehicleInstance == null)
                return fuel;

            return vehicle.vehicleInstance.fuel;
        }
    }
}
