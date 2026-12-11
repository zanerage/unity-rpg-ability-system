using UnityEngine;

namespace RpgCombat
{
    public enum CastResult
    {
        Success,
        InvalidSlot,
        Dead,
        Busy,
        OnCooldown,
        NotEnoughMana,
        Blocked
    }

    public readonly struct AbilityCastContext
    {
        public readonly CombatEntity Caster;
        public readonly AbilityDefinition Ability;
        public readonly Vector3 AimPoint;
        public readonly Vector3 Direction;
        public readonly CombatEntity ExplicitTarget;

        public AbilityCastContext(CombatEntity caster, AbilityDefinition ability, Vector3 aimPoint, Vector3 direction, CombatEntity explicitTarget)
        {
            Caster = caster;
            Ability = ability;
            AimPoint = aimPoint;
            Direction = direction;
            ExplicitTarget = explicitTarget;
        }
    }

    public sealed class AbilitySlot
    {
        #region Properties

        public AbilityDefinition Definition { get; }
        public float CooldownRemaining { get; private set; }
        public float CooldownDuration { get; private set; }
        public bool IsReady => CooldownRemaining <= 0f;
        public float CooldownNormalized => CooldownDuration > 0f ? Mathf.Clamp01(CooldownRemaining / CooldownDuration) : 0f;

        #endregion

        #region Public API

        public AbilitySlot(AbilityDefinition definition)
        {
            Definition = definition;
        }

        public void ResetCooldown()
        {
            CooldownRemaining = 0f;
        }

        #endregion

        #region Internal API

        internal void StartCooldown(float duration)
        {
            CooldownDuration = duration;
            CooldownRemaining = duration;
        }

        internal void Tick(float deltaTime)
        {
            if (CooldownRemaining > 0f)
            {
                CooldownRemaining = Mathf.Max(0f, CooldownRemaining - deltaTime);
            }
        }

        #endregion
    }
}
