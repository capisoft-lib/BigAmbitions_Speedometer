using BaPlayerLocation.Subscriber;

using UnityEngine;



namespace Speedometer

{

    internal static class SpeedometerState

    {

        private const float KmhPerMph = 0.621371f;

        private const float IdleSpeedThresholdKmh = 0.5f;



        internal static float TargetSpeedKmh { get; private set; }
        internal static float MetricSpeedKmh { get; private set; }
        internal static float DisplaySpeedKmh { get; set; }

        internal static MovementKind MovementKind { get; private set; } = MovementKind.Unavailable;

        internal static bool IsVisible { get; private set; }



        /// <summary>Current vehicle top speed in km/h (from speed limiter or vehicle type).</summary>

        internal static float VehicleMaxSpeedKmh { get; private set; } = 100f;



        /// <summary>Dial range in the active display unit (km/h or mph).</summary>

        internal static float DialMaxSpeed =>

            SpeedometerConfig.UseMph ? VehicleMaxSpeedKmh * KmhPerMph : VehicleMaxSpeedKmh;



        internal static void Reset()

        {

            TargetSpeedKmh = 0f;
            MetricSpeedKmh = 0f;
            DisplaySpeedKmh = 0f;

            MovementKind = MovementKind.Unavailable;

            VehicleMaxSpeedKmh = 100f;

            IsVisible = false;

        }



        internal static void ApplySnapshot(PlayerLocationSnapshot snapshot)

        {

            MovementKind = snapshot.IsAvailable ? snapshot.MovementKind : MovementKind.Unavailable;
            MetricSpeedKmh = snapshot.IsAvailable ? snapshot.SpeedMps * 3.6f : 0f;
            TargetSpeedKmh = snapshot.IsAvailable ? ToDisplaySpeed(snapshot.SpeedMps) : 0f;

            RefreshVehicleMaxSpeed();

            UpdateVisibility();

        }



        internal static void RefreshVehicleMaxSpeed()

        {

            if (MovementKind != MovementKind.Car)

                return;



            VehicleMaxSpeedKmh = VehicleMaxSpeed.ResolveCurrentVehicleMaxSpeedKmh();

        }



        internal static void UpdateVisibility()

        {

            IsVisible = ShouldShow();

        }



        private static bool ShouldShow()

        {

            if (!GameState.IsPlayable())

                return false;



            if (GameState.IsInsideInterior())

                return false;



            if (SpeedometerConfig.IsNumeric && GameState.IsModOptionsTabOpen())

                return true;



            if (GameState.IsMenuOrOverlayOpen())

                return false;



            if (!SpeedometerConfig.ShowInCar)

                return false;



            return MovementKind == MovementKind.Car;

        }



        /// <summary>Rounds up so e.g. 79.2 km/h at the game cap displays as 80, not 79.</summary>

        internal static int GetRoundedDisplaySpeed()

        {

            var speed = DisplaySpeedKmh;

            if (speed < IdleSpeedThresholdKmh)

                return 0;



            return Mathf.CeilToInt(speed);

        }



        private static float ToDisplaySpeed(float speedMps)

        {

            var kmh = speedMps * 3.6f;

            return SpeedometerConfig.UseMph ? kmh * KmhPerMph : kmh;

        }

    }

}


