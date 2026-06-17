using UnityEngine;

namespace Speedometer
{
    internal sealed class SpeedometerDriver : MonoBehaviour
    {
        private void Update()
        {
            SpeedometerConfig.ReloadIfChanged();
            SpeedometerState.RefreshVehicleMaxSpeed();
            SpeedometerState.UpdateVisibility();
            VehiclePowertrainState.RefreshVehicleMaxRpm();
            VehiclePowertrainState.Refresh();
            VehicleFuelState.Refresh();
            VehicleConditionState.Refresh();
            VehicleMileageTracker.Tick();
            ManualTransmissionController.Tick();

            var smoothing = Mathf.Max(0.01f, SpeedometerConfig.Smoothing);

            var speedTarget = SpeedometerState.IsVisible ? SpeedometerState.TargetSpeedKmh : 0f;
            var speedDisplay = Mathf.Lerp(
                SpeedometerState.DisplaySpeedKmh,
                speedTarget,
                1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime));
            if (speedTarget > 0.5f && Mathf.Abs(speedDisplay - speedTarget) < 0.3f)
                speedDisplay = speedTarget;
            SpeedometerState.DisplaySpeedKmh = speedDisplay;

            var rpmTarget = VehiclePowertrainState.IsAvailable ? VehiclePowertrainState.TargetRpm : 0f;
            var rpmDisplay = Mathf.Lerp(
                VehiclePowertrainState.DisplayRpm,
                rpmTarget,
                1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime));
            if (rpmTarget > 50f && Mathf.Abs(rpmDisplay - rpmTarget) < 30f)
                rpmDisplay = rpmTarget;
            VehiclePowertrainState.DisplayRpm = rpmDisplay;

            AnalogSpeedometerHud.UpdateDisplay();
            AnalogTachometerHud.UpdateDisplay();
            AnalogHudStripBackground.UpdateDisplay();
            CornerGaugeHud.UpdateDisplay();
            EngineWarningHud.UpdateDisplay();
            MileageHud.UpdateDisplay();
            NumericSpeedometerHud.UpdateDisplay();
        }
    }
}
