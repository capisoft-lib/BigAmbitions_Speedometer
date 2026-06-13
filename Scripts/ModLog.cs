using UnityEngine;

namespace Speedometer
{
    internal static class ModLog
    {
        private const string Prefix = "[Speedometer]";

        internal static void Info(string message) => Debug.Log(Prefix + " " + message);
        internal static void Warn(string message) => Debug.LogWarning(Prefix + " " + message);
    }
}
