using UnityEngine;

namespace OazukeDog.Characters
{
    public sealed class BiteAttackModel
    {
        public BiteAttackModel(float safeDistance = 20f)
        {
            SafeDistance = Mathf.Max(0f, safeDistance);
            Reset();
        }

        public float SafeDistance { get; }
        public int AttackStage { get; private set; }
        public float CurrentTargetDistance { get; private set; }
        public float InitialDelay { get; private set; }
        public bool IsFollowingUp { get; private set; }

        public bool CanStartAttack(float snackDistance, bool snackHeld)
        {
            return snackHeld && snackDistance > SafeDistance && snackDistance < 100f;
        }

        public void Begin(float targetDistance, float delay)
        {
            CurrentTargetDistance = Mathf.Max(SafeDistance, targetDistance);
            InitialDelay = Mathf.Max(0f, delay);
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
