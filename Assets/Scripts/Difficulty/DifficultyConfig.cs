using UnityEngine;

namespace OazukeDog.Difficulty
{
    [CreateAssetMenu(
        fileName = "DifficultyConfig",
        menuName = "OazukeDog/Difficulty Config")]
    public sealed class DifficultyConfig : ScriptableObject
    {
        [Header("Distance Delay")]
        [SerializeField] private float[] baseDelays = { 1.5f, 1f, 0.7f, 0.5f };

        [Header("Elapsed Time")]
        [SerializeField] private float[] elapsedThresholds = { 15f, 30f, 45f, 60f };
        [SerializeField] private float[] elapsedMultipliers = { 1f, 0.9f, 0.8f, 0.7f, 0.6f };
        [SerializeField, Min(0f)] private float minimumDelay = 0.25f;
        [SerializeField] private float[] reactionDelays = { 0.8f, 0.65f, 0.45f, 0.25f };

        [Header("Follow-up Bite")]
        [SerializeField, Min(0f)] private float followUpDistanceStep = 20f;
        [SerializeField, Min(0f)] private float followUpStopDistance = 20f;

        public float BaseDelay(float distance) =>
            DifficultyRules.BaseDelay(distance, baseDelays);

        public float ElapsedMultiplier(float elapsedTime) =>
            DifficultyRules.ElapsedMultiplier(elapsedTime, elapsedThresholds, elapsedMultipliers);

        public float ReactionDelay(DangerLevel danger)
        {
            if (reactionDelays == null || reactionDelays.Length == 0)
            {
                return 0.6f;
            }

            int index;
            switch (danger)
            {
                case DangerLevel.Danger:
                    index = 1;
                    break;
                case DangerLevel.VeryDanger:
                    index = 2;
                    break;
                case DangerLevel.Desperate:
                case DangerLevel.Mouth:
                    index = 3;
                    break;
                default:
                    index = 0;
                    break;
            }

            return Mathf.Max(0f, reactionDelays[Mathf.Min(index, reactionDelays.Length - 1)]);
        }

        public float CalculateDelay(float distance, float elapsedTime) =>
            DifficultyRules.CalculateDelay(
                distance,
                elapsedTime,
                baseDelays,
                elapsedThresholds,
                elapsedMultipliers,
                minimumDelay);

        public float NextFollowUpDistance(float currentTarget) =>
            DifficultyRules.NextFollowUpDistance(
                currentTarget,
                followUpDistanceStep,
                followUpStopDistance);
    }
}
