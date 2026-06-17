using Helpers;

using UnityEngine;



namespace Speedometer

{

    internal static class VehicleConditionState

    {

        internal const int OrangeThresholdPercent = 50;

        internal const int RedThresholdPercent = 30;



        internal static bool IsAvailable { get; private set; }

        internal static int HealthPercent { get; private set; } = 100;



        internal static void Reset()

        {

            IsAvailable = false;

            HealthPercent = 100;

        }



        internal static void Refresh()

        {

            IsAvailable = false;

            HealthPercent = 100;



            try

            {

                if (!VehicleHelper.IsInsideMotorVehicle())

                    return;



                var vehicle = ResolveCurrentVehicle();

                if (vehicle?.vehicleType == null || Mathf.Approximately(vehicle.vehicleType.maxFuel, 0f))

                    return;



                var save = SaveGameManager.Current;

                if (save?.gameVariables != null && save.gameVariables.disableVehicleDamage)

                    return;



                HealthPercent = Mathf.Clamp(

                    Mathf.CeilToInt((1f - vehicle.GetCurrentCondition()) * 100f),

                    0,

                    100);

                IsAvailable = true;

            }

            catch (System.Exception ex)

            {

                ModLog.Warn("VehicleConditionState refresh failed: " + ex.Message);

            }

        }



        internal static EngineWarningLevel GetWarningLevel()

        {

            if (HealthPercent <= RedThresholdPercent)

                return EngineWarningLevel.Red;

            if (HealthPercent <= OrangeThresholdPercent)

                return EngineWarningLevel.Orange;

            return EngineWarningLevel.Normal;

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

    }



    internal enum EngineWarningLevel

    {

        Normal,

        Orange,

        Red

    }

}


