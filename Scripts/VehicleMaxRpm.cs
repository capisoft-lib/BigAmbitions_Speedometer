using NWH.VehiclePhysics2.Powertrain;
using UnityEngine;

namespace Speedometer
{
    /// <summary>
    /// Resolves dial max RPM from the live NWH powertrain on the spawned vehicle instance.
    /// Works for vanilla and modded cars — each prefab sets engine/transmission values in VehiclePhysics2.
    /// </summary>
    internal static class VehicleMaxRpm
    {
        private const float DefaultMaxRpm = 7000f;
        private const float MinValidRpm = 100f;

        internal static float ResolveCurrentVehicleMaxRpm()
        {
            try
            {
                if (!VehiclePowertrainAccess.TryGetPhysics(out var physics))
                    return DefaultMaxRpm;

                return ResolveFromPowertrain(physics.powertrain.engine, physics.powertrain.transmission);
            }
            catch
            {
                return DefaultMaxRpm;
            }
        }

        internal static float ResolveFromPowertrain(EngineComponent engine, TransmissionComponent transmission)
        {
            if (engine == null)
                return DefaultMaxRpm;

            if (engine.revLimiterRPM > MinValidRpm)
                return engine.revLimiterRPM;

            if (transmission != null)
            {
                if (transmission.TargetUpshiftRPM > MinValidRpm)
                    return EstimateRedlineFromShiftPoint(transmission.TargetUpshiftRPM);

                if (transmission.UpshiftRPM > MinValidRpm)
                    return EstimateRedlineFromShiftPoint(transmission.UpshiftRPM);
            }

            if (engine.EstimatedPeakPowerRPM > MinValidRpm)
                return EstimateRedlineFromShiftPoint(engine.EstimatedPeakPowerRPM);

            return DefaultMaxRpm;
        }

        /// <summary>Headroom above shift/peak RPM so the dial matches typical rev-limiter placement.</summary>
        private static float EstimateRedlineFromShiftPoint(float rpm)
        {
            return Mathf.Max(MinValidRpm * 10f, rpm * 1.1f);
        }
    }
}
