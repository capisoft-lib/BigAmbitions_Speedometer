using BaPlayerLocation.Subscriber;
using Helpers;
using NWH.VehiclePhysics2.Powertrain;
using UnityEngine;

namespace Speedometer
{
    /// <summary>
    /// Optionally forces manual transmission and NWH "blocking gear" (holdToKeepInGear) on the player's car.
    /// </summary>
    internal static class ManualTransmissionController
    {
        private static global::NWH.VehiclePhysics2.VehicleController _trackedPhysics;
        private static TransmissionComponent.TransmissionShiftType _savedTransmissionType;
        private static bool _savedHoldToKeepInGear;
        private static bool _saved;

        internal static void Reset()
        {
            RestoreIfNeeded();
            _trackedPhysics = null;
            _saved = false;
        }

        internal static void Tick()
        {
            if (!SpeedometerConfig.ManualShifting)
            {
                RestoreIfNeeded();
                return;
            }

            if (SpeedometerState.MovementKind != MovementKind.Car || !SpeedometerState.IsVisible)
            {
                RestoreIfNeeded();
                return;
            }

            if (!VehiclePowertrainAccess.TryGetPhysics(out var physics))
            {
                RestoreIfNeeded();
                return;
            }

            if (_trackedPhysics != physics)
            {
                RestoreIfNeeded();
                RememberAndApply(physics);
            }
            else if (_saved)
            {
                Enforce(physics);
            }
        }

        private static void RememberAndApply(global::NWH.VehiclePhysics2.VehicleController physics)
        {
            var transmission = physics.powertrain.transmission;
            _savedTransmissionType = transmission.transmissionType;
            _savedHoldToKeepInGear = transmission.holdToKeepInGear;
            _saved = true;
            _trackedPhysics = physics;
            Enforce(physics);
        }

        private static void Enforce(global::NWH.VehiclePhysics2.VehicleController physics)
        {
            var transmission = physics.powertrain.transmission;
            transmission.transmissionType = TransmissionComponent.TransmissionShiftType.Manual;
            transmission.holdToKeepInGear = SpeedometerConfig.BlockingGear;
        }

        private static void RestoreIfNeeded()
        {
            if (!_saved || _trackedPhysics == null)
            {
                _trackedPhysics = null;
                _saved = false;
                return;
            }

            try
            {
                var transmission = _trackedPhysics.powertrain.transmission;
                transmission.transmissionType = _savedTransmissionType;
                transmission.holdToKeepInGear = _savedHoldToKeepInGear;
            }
            catch
            {
                // Vehicle may have been destroyed.
            }

            _trackedPhysics = null;
            _saved = false;
        }
    }
}
