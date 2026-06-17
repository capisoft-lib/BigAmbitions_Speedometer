using UnityEngine;

namespace Speedometer
{
    internal static class RpmDialScale
    {
        private const int Subdivisions = 4;

        internal static float PickMajorStep(float maxRpm)
        {
            if (maxRpm > 9000f)
                return 2000f;
            if (maxRpm > 6000f)
                return 1000f;
            return 500f;
        }

        internal static int LabelThousands(float rpm) => Mathf.RoundToInt(rpm / 1000f);

        internal static void GetTickSteps(float maxRpm, out float majorStep, out float minorStep, out int subdivisions)
        {
            majorStep = PickMajorStep(maxRpm);
            subdivisions = Subdivisions;
            minorStep = majorStep / subdivisions;
        }
    }
}
