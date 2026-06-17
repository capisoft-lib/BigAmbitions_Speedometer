using UnityEngine;

namespace Speedometer
{
    /// <summary>
    /// Defers mod-options re-registration so we never tear down OptionsService
    /// while the game's ModOptions UI is still initializing.
    /// </summary>
    internal sealed class SpeedometerOptionsScheduler : MonoBehaviour
    {
        private static SpeedometerOptionsScheduler _instance;
        private bool _rebuildPending;

        internal static void EnsureRunning()
        {
            if (_instance != null)
                return;

            var host = new GameObject("Speedometer_OptionsScheduler");
            host.hideFlags = HideFlags.HideAndDontSave;
            Object.DontDestroyOnLoad(host);
            _instance = host.AddComponent<SpeedometerOptionsScheduler>();
        }

        internal static void RequestRebuild()
        {
            EnsureRunning();
            _instance._rebuildPending = true;
        }

        internal static void Shutdown()
        {
            if (_instance == null)
                return;

            var host = _instance.gameObject;
            _instance = null;
            Object.Destroy(host);
        }

        private void Update()
        {
            if (!_rebuildPending)
                return;

            _rebuildPending = false;
            SpeedometerConfig.RebuildOptions();
        }
    }
}
