using Helpers;
using NWH.VehiclePhysics2.Modules.SpeedLimiter;
using UnityEngine;

namespace Speedometer
{
    internal static class VehicleMaxSpeed
    {
        private const float DefaultMaxSpeedKmh = 100f;

        internal static float ResolveCurrentVehicleMaxSpeedKmh()
        {
            try
            {
                if (!VehicleHelper.IsInsideMotorVehicle())
                    return DefaultMaxSpeedKmh;

                var vehicle = VehicleHelper.GetCurrentVehicleBase();
                if (vehicle == null)
                    return DefaultMaxSpeedKmh;

                var limiter = vehicle.GetComponent<SpeedLimiterModuleWrapper>();
                if (limiter != null && limiter.module.speedLimit > 0f)
                    return limiter.module.speedLimit;

                if (vehicle.vehicleType != null && vehicle.vehicleType.maxSpeed > 0)
                    return vehicle.vehicleType.maxSpeed;
            }
            catch
            {
                // ignore — fall back below
            }

            return DefaultMaxSpeedKmh;
        }
    }
}
