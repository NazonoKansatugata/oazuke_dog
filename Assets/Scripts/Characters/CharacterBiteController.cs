using System;
using System.Collections;
using OazukeDog.Core;
using OazukeDog.Difficulty;
using OazukeDog.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace OazukeDog.Characters
{
    public sealed class CharacterBiteController : MonoBehaviour
    {
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private SnackController snackController;
        [SerializeField] private DifficultyManager difficultyManager;
        [SerializeField] private RectTransform characterVisual;
        [SerializeField] private Text attackText;
        [SerializeField, Range(0f, 1f)] private float followUpChance = 0.45f;
        [SerializeField, Min(1)] private int maximumAttackStages = 4;
        [SerializeField, Min(0f)] private float lungeDistance = 70f;
        [SerializeField, Min(0f)] private float recoveryDuration = 0.2f;

        public event Action<BiteState> StateChanged;
        public event Action<int, float> FollowUpStarted;
        public event Action BiteEvaded;
        public event Action SnackCaptured;

        public BiteState State { get; private set; } = BiteState.Idle;
        public int AttackStage => model.AttackStage;
        public float AttackTargetDistance => model.CurrentTargetDistance;
        public DogReactionStage ReactionStage { get; private set; } = DogReactionStage.Idle;

        private readonly BiteAttackModel model = new BiteAttackModel();
        private float windupRemaining;
        private Coroutine attackRoutine;
        private Vector2 restingPosition;
        private bool hasRestingPosition;
        private System.Random random = new System.Random();

        private void Awake()
        {
            StoreRestingPosition();
            UpdateAttackText("待機中");
        }

        private void OnEnable()
        {
            if (screenManager != null)
            {
                screenManager.ScreenChanged += HandleScreenChanged;
            }

            if (snackController != null)
            {
                snackController.DistanceChanged += HandleDistanceChanged;
                snackController.RoundSucceeded += ResetAttack;
                snackController.SnackFailed += HandleSnackFailed;
            }
        }

        private void OnDisable()
        {
            if (screenManager != null)
            {
                screenManager.ScreenChanged -= HandleScreenChanged;
            }

            if (snackController != null)
            {
                snackController.DistanceChanged -= HandleDistanceChanged;
                snackController.RoundSucceeded -= ResetAttack;
                snackController.SnackFailed -= HandleSnackFailed;
            }

            StopAttackRoutine();
        }

        private void Update()
        {
            if (State != BiteState.Windup ||
                screenManager == null ||
                screenManager.CurrentScreen != ScreenId.Game ||
                snackController == null)
            {
                return;
            }

            windupRemaining -= Time.unscaledDeltaTime;
            UpdateAttackText(
                $"{GetReactionLabel(ReactionStage)} {Mathf.Max(0f, windupRemaining):0.00} 秒");
            if (windupRemaining <= 0f)
            {
                BeginLunge();
            }
        }

        public void OnBiteImpact()
        {
            if (State != BiteState.Lunging || snackController == null)
            {
                return;
            }

            ResolveImpact();
        }

        public void ResetAttack()
        {
            StopAttackRoutine();
            model.Reset();
            ReactionStage = DogReactionStage.Idle;
            SetState(BiteState.Idle);
            RestoreRestingPosition();
            UpdateAttackText("待機中");
        }

        private void HandleScreenChanged(ScreenId previous, ScreenId current)
        {
            if (current == ScreenId.Game)
            {
                StoreRestingPosition();
                ResetAttack();
            }
            else
            {
                ResetAttack();
            }
        }

        private void HandleDistanceChanged(float distance)
        {
            if (State == BiteState.Idle &&
                snackController != null &&
                model.CanStartAttack(distance, snackController.IsHeld))
            {
                BeginInitialAttack(distance);
            }

            if (distance <= 0f)
            {
                ResetAttack();
            }
        }

        private void BeginInitialAttack(float distance)
        {
            DangerLevel danger = DifficultyRules.Classify(distance);
            float reactionDelay = difficultyManager != null
                ? difficultyManager.GetReactionDelay(danger)
                : 0.6f;
            if (float.IsInfinity(reactionDelay))
            {
                return;
            }

            windupRemaining = reactionDelay;
            ReactionStage = GetReactionStage(danger);
            SetState(BiteState.Windup);
            UpdateAttackText($"{GetReactionLabel(ReactionStage)} {windupRemaining:0.00} 秒");
        }

        private void BeginLunge()
        {
            StopAttackRoutine();
            ReactionStage = DogReactionStage.Idle;
            float distance = snackController.Distance;
            float motionDuration = difficultyManager != null
                ? difficultyManager.GetAttackDelay(distance)
                : 1f;
            if (distance <= model.SafeDistance || float.IsInfinity(motionDuration))
            {
                ResetAttack();
                return;
            }

            model.Begin(distance, motionDuration);
            SetState(BiteState.Lunging);
            UpdateAttackText($"噛みつき！ 捕獲ライン {model.CurrentTargetDistance:0}");
            attackRoutine = StartCoroutine(LungeRoutine());
        }

        private IEnumerator LungeRoutine()
        {
            if (characterVisual == null)
            {
                OnBiteImpact();
                yield break;
            }

            Vector2 start = characterVisual.anchoredPosition;
            Vector2 impact = start + Vector2.down * lungeDistance;
            yield return AnimatePosition(start, impact, model.InitialDelay);

            OnBiteImpact();

            if (State != BiteState.Lunging)
            {
                yield break;
            }

            yield return AnimatePosition(impact, start, recoveryDuration);
            RecoverAfterEvade();
        }

        private IEnumerator AnimatePosition(Vector2 start, Vector2 end, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - progress, 3f);
                characterVisual.anchoredPosition = Vector2.Lerp(start, end, eased);
                yield return null;
            }

            characterVisual.anchoredPosition = end;
        }

        private void ResolveImpact()
        {
            bool captured = model.ResolveImpact(snackController.Distance);
            if (captured)
            {
                SnackCaptured?.Invoke();
                snackController.CaptureByBite();
                ResetAttack();
                return;
            }

            BiteEvaded?.Invoke();
            SetState(BiteState.Recovering);
            attackRoutine = StartCoroutine(FollowUpDecisionRoutine());
        }

        private IEnumerator FollowUpDecisionRoutine()
        {
            yield return new WaitForSecondsRealtime(recoveryDuration);
            RestoreRestingPosition();

            if (TryStartFollowUp())
            {
                yield break;
            }

            RecoverAfterEvade();
        }

        private bool TryStartFollowUp()
        {
            if (model.AttackStage >= maximumAttackStages ||
                model.CurrentTargetDistance <= model.SafeDistance ||
                random.NextDouble() > followUpChance)
            {
                return false;
            }

            float nextTarget = difficultyManager != null
                ? difficultyManager.GetNextFollowUpDistance(model.CurrentTargetDistance)
                : Mathf.Max(20f, model.CurrentTargetDistance - 20f);
            if (!model.TryBeginFollowUp(nextTarget))
            {
                return false;
            }

            SetState(BiteState.Lunging);
            FollowUpStarted?.Invoke(model.AttackStage, model.CurrentTargetDistance);
            UpdateAttackText($"追撃 {model.AttackStage}段目 / 地点{model.CurrentTargetDistance:0}");
            attackRoutine = StartCoroutine(LungeRoutine());
            return true;
        }

        private void RecoverAfterEvade()
        {
            StopAttackRoutine();
            SetState(BiteState.Recovering);
            RestoreRestingPosition();
            UpdateAttackText("攻撃回避");
            attackRoutine = StartCoroutine(RecoverRoutine());
        }

        private IEnumerator RecoverRoutine()
        {
            yield return new WaitForSecondsRealtime(recoveryDuration);
            attackRoutine = null;
            SetState(BiteState.Idle);
            UpdateAttackText("待機中");
        }

        private void HandleSnackFailed(SnackReleaseOutcome outcome)
        {
            ResetAttack();
        }

        private void StoreRestingPosition()
        {
            if (characterVisual == null)
            {
                return;
            }

            restingPosition = characterVisual.anchoredPosition;
            hasRestingPosition = true;
        }

        private void RestoreRestingPosition()
        {
            if (hasRestingPosition && characterVisual != null)
            {
                characterVisual.anchoredPosition = restingPosition;
            }
        }

        private void SetState(BiteState state)
        {
            if (State == state)
            {
                return;
            }

            State = state;
            StateChanged?.Invoke(State);
        }

        private void StopAttackRoutine()
        {
            if (attackRoutine != null)
            {
                StopCoroutine(attackRoutine);
                attackRoutine = null;
            }
        }

        private void UpdateAttackText(string message)
        {
            if (attackText != null)
            {
                attackText.text = message;
            }
        }

        private static DogReactionStage GetReactionStage(DangerLevel danger)
        {
            switch (danger)
            {
                case DangerLevel.Danger:
                    return DogReactionStage.Interested;
                case DangerLevel.VeryDanger:
                    return DogReactionStage.Hungry;
                case DangerLevel.Desperate:
                case DangerLevel.Mouth:
                    return DogReactionStage.Limit;
                case DangerLevel.Caution:
                    return DogReactionStage.Discovered;
                default:
                    return DogReactionStage.Idle;
            }
        }

        private static string GetReactionLabel(DogReactionStage stage)
        {
            switch (stage)
            {
                case DogReactionStage.Discovered:
                    return "発見！";
                case DogReactionStage.Interested:
                    return "興味…";
                case DogReactionStage.Hungry:
                    return "食べたい…";
                case DogReactionStage.Limit:
                    return "限界！";
                default:
                    return "待機中";
            }
        }
    }
}
