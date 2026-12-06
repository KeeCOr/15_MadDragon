// Assets/_Game/Scripts/Units/Unit.cs
using System;
using UnityEngine;
using MedievalRTS.Core;
using MedievalRTS.Data;
using MedievalRTS.Progression;
using MedievalRTS.Feedback;

namespace MedievalRTS.Units
{
    public class Unit : MonoBehaviour
    {
        public UnitData Data { get; private set; }
        public int CurrentHp { get; private set; }
        public bool IsAlive => CurrentHp > 0;
        public bool IsPlayerUnit { get; private set; }
        public int EffectiveDamage => _effectiveDamage;

        private int _effectiveDamage;
        private Animator _animator;
        private Vector3 _previousPosition;
        private static readonly int MovingParameter = Animator.StringToHash("IsMoving");
        private static readonly int AttackTrigger = Animator.StringToHash("Attack");
        private static readonly int HitTrigger = Animator.StringToHash("Hit");
        private static readonly int DeathTrigger = Animator.StringToHash("Death");

        public event Action<Unit> OnDied;

        private void Awake() { RefreshAnimator(); }

        private void Update()
        {
            if (_animator == null) RefreshAnimator();
            if (_animator == null || !IsAlive) return;
            var currentPosition = transform.position;
            _animator.SetBool(MovingParameter, (currentPosition - _previousPosition).sqrMagnitude > 0.000025f);
            _previousPosition = currentPosition;
        }

        public void PlayAttackAnimation()
        {
            if (_animator == null) RefreshAnimator();
            if (_animator != null && IsAlive) _animator.SetTrigger(AttackTrigger);
        }

        private void RefreshAnimator()
        {
            _animator = GetComponentInChildren<Animator>(true);
            _previousPosition = transform.position;
            if (_animator != null) _animator.applyRootMotion = false;
        }

        public void Initialize(UnitData data, bool isPlayerUnit, SaveData save = null)
        {
            RefreshAnimator();
            Data = data;
            if (isPlayerUnit && save != null)
            {
                CurrentHp = UnitUpgradeSystem.GetMaxHp(data, save);
                _effectiveDamage = UnitUpgradeSystem.GetDamage(data, save);
            }
            else
            {
                CurrentHp = data.maxHp;
                _effectiveDamage = data.damage;
            }
            IsPlayerUnit = isPlayerUnit;
            gameObject.tag = isPlayerUnit ? "PlayerUnit" : "EnemyUnit";
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive) return;
            int before = CurrentHp;
            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            if (CurrentHp > 0 && _animator != null) _animator.SetTrigger(HitTrigger);
            if (CurrentHp < before) BattleFeedback.Emit(BattleCue.Hit, transform.position);
            if (CurrentHp == 0) Die();
        }

        public void Heal(int amount)
        {
            if (!IsAlive) return;
            int before = CurrentHp;
            CurrentHp = Mathf.Min(CurrentHp + amount, Data.maxHp);
            if (CurrentHp > before) BattleFeedback.Emit(BattleCue.Heal, transform.position);
        }

        private void Die()
        {
            if (_animator == null) RefreshAnimator();
            if (_animator != null) _animator.SetTrigger(DeathTrigger);
            foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
            var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null && agent.enabled) agent.enabled = false;
            BattleFeedback.Emit(BattleCue.Death, transform.position);
            OnDied?.Invoke(this);
            EventBus.Publish(new UnitDiedEvent(this));
            Destroy(gameObject, DeathAnimationDuration());
        }

        private float DeathAnimationDuration()
        {
            if (_animator == null || _animator.runtimeAnimatorController == null) return 0.3f;
            float duration = 0.3f;
            foreach (var clip in _animator.runtimeAnimatorController.animationClips)
                if (clip != null && clip.name.IndexOf("death", StringComparison.OrdinalIgnoreCase) >= 0)
                    duration = Mathf.Max(duration, clip.length);
            return Mathf.Clamp(duration, 0.3f, 2.5f);
        }
    }
}
