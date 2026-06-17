using BaPlayerLocation.Subscriber;

namespace Speedometer
{
    internal static class VehicleMileageTracker
    {
        private const float MinSpeedKmh = 0.5f;

        private static string _activeVehicleId;

        internal static string ActiveVehicleId => _activeVehicleId;

        internal static void ResetSession()
        {
            _activeVehicleId = null;
        }

        internal static void Tick()
        {
            VehicleMileageStore.Tick();

            if (SpeedometerState.MovementKind != MovementKind.Car)
            {
                _activeVehicleId = null;
                return;
            }

            var vehicleId = VehicleAccess.GetCurrentVehicleId();
            if (string.IsNullOrEmpty(vehicleId))
                return;

            if (_activeVehicleId != vehicleId)
                _activeVehicleId = vehicleId;

            var speedKmh = SpeedometerState.MetricSpeedKmh;
            if (speedKmh < MinSpeedKmh)
                return;

            var km = speedKmh * (UnityEngine.Time.unscaledDeltaTime / 3600f);
            if (km <= 0f)
                return;

            VehicleMileageStore.AddDistanceKm(vehicleId, km);
            VehicleWearService.ApplyDistanceKm(km);
        }
    }
}
