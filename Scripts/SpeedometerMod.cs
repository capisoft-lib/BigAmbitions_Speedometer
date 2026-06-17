using System;
using System.Threading.Tasks;
using BaPlayerLocation.Subscriber;
using BAModAPI;
using UnityEngine;

[assembly: RegisterModClass(typeof(Speedometer.SpeedometerMod))]

namespace Speedometer
{
    [ModEntryOnCityLoad]
    public sealed class SpeedometerMod : IModBigAmbitions
    {
        private IDisposable _locationSubscription;
        private GameObject _driverObject;

        public string[] RelativeAssetBundlePaths => Array.Empty<string>();

        public Task OnLoadAsync(ModContext context)
        {
            ModLog.Info(
                "Speedometer city load | mod_id=" + context.ModId +
                " | required_mod=LIB_BaPlayerLocation");

            SpeedometerConfig.Initialize(context);
            VehicleMileageStore.Initialize();
            SpeedometerState.Reset();
            VehiclePowertrainState.Reset();
            AnalogSpeedometerHud.EnsureCreated();
            AnalogTachometerHud.EnsureCreated();
            AnalogHudStripBackground.EnsureCreated();
            CornerGaugeHud.EnsureCreated();
            EngineWarningHud.EnsureCreated();
            MileageHud.EnsureCreated();
            NumericSpeedometerHud.EnsureCreated();

            _locationSubscription = PlayerLocationSubscriber.SubscribeWhenActive(OnPlayerLocationChanged);

            _driverObject = new GameObject("Speedometer_Driver");
            UnityEngine.Object.DontDestroyOnLoad(_driverObject);
            _driverObject.AddComponent<SpeedometerDriver>();

            ModLog.Info("Speedometer ready.");
            return Task.CompletedTask;
        }

        public Task OnUnloadAsync()
        {
            _locationSubscription?.Dispose();
            _locationSubscription = null;

            if (_driverObject != null)
            {
                UnityEngine.Object.Destroy(_driverObject);
                _driverObject = null;
            }

            AnalogSpeedometerHud.Destroy();
            AnalogTachometerHud.Destroy();
            AnalogHudStripBackground.Destroy();
            CornerGaugeHud.Destroy();
            EngineWarningHud.Destroy();
            MileageHud.Destroy();
            NumericSpeedometerHud.Destroy();
            VehicleMileageTracker.ResetSession();
            VehicleMileageStore.Shutdown();
            ManualTransmissionController.Reset();
            VehicleFuelState.Reset();
            VehicleConditionState.Reset();
            VehiclePowertrainState.Reset();
            SpeedometerState.Reset();
            SpeedometerConfig.Shutdown();

            ModLog.Info("Speedometer unloaded.");
            return Task.CompletedTask;
        }

        private static void OnPlayerLocationChanged(PlayerLocationSnapshot snapshot)
        {
            SpeedometerState.ApplySnapshot(snapshot);
        }
    }
}
