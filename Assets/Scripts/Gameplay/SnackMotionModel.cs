using UnityEngine;

namespace OazukeDog.Gameplay
{
    public static class SnackMotionModel
    {
        public static float ClampY(float pointerY, float homeY, float mouthY)
        {
            return Mathf.Clamp(pointerY, Mathf.Min(homeY, mouthY), Mathf.Max(homeY, mouthY));
        }

        public static float DistanceFromY(float snackY, float homeY, float mouthY)
        {
            if (Mathf.Approximately(homeY, mouthY))
            {
                return 0f;
            }

            return Mathf.Clamp01(Mathf.InverseLerp(homeY, mouthY, snackY)) * 100f;
        }

        public static float YFromDistance(float distance, float homeY, float mouthY)
        {
            return Mathf.Lerp(homeY, mouthY, Mathf.Clamp01(distance / 100f));
        }

        public static SnackReleaseOutcome ResolveRelease(
            float distance,
            float successTolerance)
        {
            if (distance >= 100f)
            {
                return SnackReleaseOutcome.Eaten;
            }

            return distance <= Mathf.Max(0f, successTolerance)
                ? SnackReleaseOutcome.Success
                : SnackReleaseOutcome.Dropped;
        }
    }
}
