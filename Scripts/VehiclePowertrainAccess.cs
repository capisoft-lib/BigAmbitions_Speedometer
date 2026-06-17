using Helpers;
using NWH.VehiclePhysics2.Powertrain;
using UnityEngine;

namespace Speedometer
{
    internal static class VehiclePowertrainAccess
    {
        internal static bool TryGetPhysics(out global::NWH.VehiclePhysics2.VehicleController physics)
        {
            physics = null;

            try
            {
                if (!VehicleHelper.IsInsideMotorVehicle())
                    return false;

                var vehicle = VehicleHelper.GetCurrentVehicleBase();
                if (vehicle == null)
                    return false;

                if (vehicle is CarController car && car.vehicleController != null)
                {
                    physics = car.vehicleController;
                    return true;
                }

                return ((Component)vehicle).TryGetComponent(out physics);
            }
            catch
            {
                return false;
            }
        }
    }
}
