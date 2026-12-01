using UnityEngine;

namespace OazukeDog.Characters
{
    public sealed class BiteAttackModel
    {
        public BiteAttackModel(float safeDistance = 20f, float targetOffset = 5f)
        {
            SafeDistance = Mathf.Max(0f, safeDistance);
            TargetOffset = Mathf.Max(0f, targetOffset);
            Reset();
        }

        public float SafeDistance { get; }
        public float TargetOffset { get; }
        public int AttackStage { get; private set; }
        public float CurrentTargetDistance { get; private set; }
        public float InitialDelay { get; private set; }
        public bool IsFollowingUp { get; private set; }

        public bool CanStartAttack(float snackDistance, bool snackHeld)
        {
            return snackHeld && snackDistance > SafeDistance && snackDistance < 100f;
        }

        public void Begin(float snackDistanceAtLungeStart, float motionDuration)
        {
            CurrentTargetDistance = Mathf.Clamp(
                Mathf.Max(
                    SafeDistance,
                    BiteAttackOutline.Calculate(snackDistanceAtLungeStart, TargetOffset)),
                SafeDistance,
                100f);
            InitialDelay = Mathf.Max(0f, motionDuration);
            AttackStage = 1;
            IsFollowingUp = false;
        }

        public bool ResolveImpact(float snackDistance)
        {
            return snackDistance >= CurrentTargetDistance;
        }

        public bool TryBeginFollowUp(float nextDistance)
        {
            float clamped = Mathf.Max(SafeDistance, nextDistance);
            if (CurrentTargetDistance <= SafeDistance || clamped >= CurrentTargetDistance)
            {
                return false;
            }

            CurrentTargetDistance = clamped;
            AttackStage++;
            IsFollowingUp = true;
            return true;
        }

        public void Reset()
        {
            AttackStage = 0;
            CurrentTargetDistance = 0f;
            InitialDelay = 0f;
            IsFollowingUp = false;
        }
    }
}
