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

            var target = SpeedometerState.IsVisible ? SpeedometerState.TargetSpeedKmh : 0f;
            var smoothing = Mathf.Max(0.01f, SpeedometerConfig.Smoothing);
            var display = Mathf.Lerp(
                SpeedometerState.DisplaySpeedKmh,
                target,
                1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime));
            if (target > 0.5f && Mathf.Abs(display - target) < 0.3f)
                display = target;
            SpeedometerState.DisplaySpeedKmh = display;

            AnalogSpeedometerHud.UpdateDisplay();
            NumericSpeedometerHud.UpdateDisplay();
        }
    }
}
