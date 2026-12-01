using UnityEngine;

namespace OazukeDog.Characters
{
    public static class BiteAttackOutline
    {
        public static float Calculate(float snackDistanceAtLungeStart, float offset)
        {
            return Mathf.Clamp(
                snackDistanceAtLungeStart - Mathf.Max(0f, offset),
                0f,
                100f);
        }
    }
}
