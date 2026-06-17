using Helpers;

namespace Speedometer
{
    internal static class VehicleAccess
    {
        internal static VehicleController GetCurrentVehicle()
        {
            var vehicle = VehicleHelper.GetCurrentVehicleBase();
            if (vehicle != null)
                return vehicle;

            if (!GameManager.IsInitialized)
                return null;

            return GameManager.Instance?.selectedVehicle;
        }

        internal static string GetCurrentVehicleId()
        {
            try
            {
                if (!VehicleHelper.IsInsideMotorVehicle())
                    return null;

                var id = GetCurrentVehicle()?.vehicleInstance?.id;
                return string.IsNullOrEmpty(id) ? null : id;
            }
            catch
            {
                return null;
            }
        }

        internal static CarController GetCurrentCarController()
        {
            return GetCurrentVehicle() as CarController;
        }
    }
}
