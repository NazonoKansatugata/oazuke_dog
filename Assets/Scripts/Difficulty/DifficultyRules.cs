using UnityEngine;

namespace OazukeDog.Difficulty
{
    public static class DifficultyRules
    {
        public static DangerLevel Classify(float distance)
        {
            float clamped = Mathf.Clamp(distance, 0f, 100f);
            if (clamped >= 100f)
            {
                return DangerLevel.Mouth;
            }

            if (clamped >= 81f)
            {
                return DangerLevel.Desperate;
            }

            if (clamped >= 61f)
            {
                return DangerLevel.VeryDanger;
            }

            if (clamped >= 41f)
            {
                return DangerLevel.Danger;
            }

            if (clamped >= 21f)
            {
                return DangerLevel.Caution;
            }

            return DangerLevel.Safe;
        }

        public static float BaseDelay(float distance, float[] baseDelays)
        {
            if (distance < 21f || distance >= 100f || baseDelays == null || baseDelays.Length < 4)
            {
                return Mathf.Infinity;
            }

            if (distance < 41f)
            {
                return baseDelays[0];
            }

            if (distance < 61f)
            {
                return baseDelays[1];
            }

            if (distance < 81f)
            {
                return baseDelays[2];
            }

            return baseDelays[3];
        }

        public static float ElapsedMultiplier(
            float elapsedTime,
            float[] timeThresholds,
            float[] multipliers)
        {
            if (multipliers == null || multipliers.Length == 0)
            {
                return 1f;
            }

            if (timeThresholds == null || timeThresholds.Length == 0)
            {
                return multipliers[0];
            }

            int stage = 0;
            for (int i = 0; i < timeThresholds.Length; i++)
            {
                if (elapsedTime < timeThresholds[i])
                {
                    break;
                }

                stage++;
            }

            return multipliers[Mathf.Clamp(stage, 0, multipliers.Length - 1)];
        }

        public static float CalculateDelay(
            float distance,
            float elapsedTime,
            float[] baseDelays,
            float[] timeThresholds,
            float[] multipliers,
            float minimumDelay)
        {
            float baseDelay = BaseDelay(distance, baseDelays);
            if (float.IsInfinity(baseDelay))
            {
                return baseDelay;
            }

            float multiplier = ElapsedMultiplier(elapsedTime, timeThresholds, multipliers);
            return Mathf.Max(Mathf.Max(0f, minimumDelay), baseDelay * Mathf.Max(0f, multiplier));
        }

        public static float NextFollowUpDistance(float currentTarget, float step, float stopDistance)
        {
            float safeStep = Mathf.Max(0f, step);
            return Mathf.Max(Mathf.Max(0f, stopDistance), currentTarget - safeStep);
        }
    }
}
