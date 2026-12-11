using System;
using UnityEngine;

namespace RpgCombat
{
    public readonly struct DamageEvent
    {
        public readonly CombatEntity Source;
        public readonly CombatEntity Target;
        public readonly AbilityDefinition Ability;
        public readonly DamageResult Result;
        public readonly bool IsLethal;

        public DamageEvent(CombatEntity source, CombatEntity target, AbilityDefinition ability, DamageResult result, bool isLethal)
        {
            Source = source;
            Target = target;
            Ability = ability;
            Result = result;
            IsLethal = isLethal;
        }
    }

    public readonly struct HealEvent
    {
        public readonly CombatEntity Source;
        public readonly CombatEntity Target;
        public readonly float Amount;

        public HealEvent(CombatEntity source, CombatEntity target, float amount)
        {
            Source = source;
            Target = target;
            Amount = amount;
        }
    }

    public readonly struct AreaImpactEvent
    {
        public readonly Vector3 Position;
        public readonly float Radius;
        public readonly Color Color;

        public AreaImpactEvent(Vector3 position, float radius, Color color)
        {
            Position = position;
            Radius = radius;
            Color = color;
        }
    }

    public static class CombatEvents
    {
        #region Events

        public static event Action<DamageEvent> DamageDealt;
        public static event Action<HealEvent> HealingDone;
        public static event Action<CombatEntity, ActiveStatusEffect> StatusApplied;
        public static event Action<CombatEntity, ActiveStatusEffect> StatusRemoved;
        public static event Action<AbilityCastContext> AbilityExecuted;
        public static event Action<CombatEntity, CombatEntity> EntityDied;
        public static event Action<AreaImpactEvent> AreaImpact;

        #endregion

        #region Internal API

        internal static void RaiseDamage(DamageEvent damageEvent)
        {
            DamageDealt?.Invoke(damageEvent);
        }

        internal static void RaiseHeal(HealEvent healEvent)
        {
            HealingDone?.Invoke(healEvent);
        }

        internal static void RaiseStatusApplied(CombatEntity target, ActiveStatusEffect effect)
        {
            StatusApplied?.Invoke(target, effect);
        }

        internal static void RaiseStatusRemoved(CombatEntity target, ActiveStatusEffect effect)
        {
            StatusRemoved?.Invoke(target, effect);
        }

        internal static void RaiseAbilityExecuted(AbilityCastContext context)
        {
            AbilityExecuted?.Invoke(context);
        }

        internal static void RaiseDeath(CombatEntity entity, CombatEntity killer)
        {
            EntityDied?.Invoke(entity, killer);
        }

        internal static void RaiseAreaImpact(AreaImpactEvent impact)
        {
            AreaImpact?.Invoke(impact);
        }

        #endregion

        #region Private Methods

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            DamageDealt = null;
            HealingDone = null;
            StatusApplied = null;
            StatusRemoved = null;
            AbilityExecuted = null;
            EntityDied = null;
            AreaImpact = null;
        }

        #endregion
    }
}
