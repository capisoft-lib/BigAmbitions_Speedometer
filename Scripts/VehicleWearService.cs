using UnityEngine;

namespace Speedometer
{
    internal static class VehicleWearService
    {
        private const float WearPerKm = 0.01f;

        internal static void ApplyDistanceKm(float km)
        {
            if (!SpeedometerConfig.VehicleWearEnabled || km <= 0f)
                return;

            try
            {
                var save = SaveGameManager.Current;
                if (save?.gameVariables != null && save.gameVariables.disableVehicleDamage)
                    return;

                var car = VehicleAccess.GetCurrentCarController();
                if (car?.vehicleInstance == null)
                    return;

                var damage = Mathf.Clamp01(car.GetCurrentCondition() + km * WearPerKm);
                if (Mathf.Approximately(damage, car.GetCurrentCondition()))
                    return;

                car.SetDamage(damage);
                GlobalEvents.onVehicleVariablesChanged?.Invoke();
            }
            catch (System.Exception ex)
            {
                ModLog.Warn("VehicleWearService failed: " + ex.Message);
            }
        }
    }
}
