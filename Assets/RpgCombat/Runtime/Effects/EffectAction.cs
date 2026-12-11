using UnityEngine;

namespace RpgCombat
{
    public readonly struct EffectContext
    {
        public readonly CombatEntity Source;
        public readonly CombatEntity Target;
        public readonly AbilityDefinition Ability;
        public readonly Vector3 Origin;
        public readonly float Magnitude;

        public EffectContext(CombatEntity source, CombatEntity target, AbilityDefinition ability, Vector3 origin, float magnitude = 1f)
        {
            Source = source;
            Target = target;
            Ability = ability;
            Origin = origin;
            Magnitude = magnitude;
        }
    }

    public abstract class EffectAction : ScriptableObject
    {
        #region Public API

        public abstract void Execute(in EffectContext context);

        #endregion

        #region Protected Methods

        protected static float Scale(float baseAmount, StatDefinition scalingStat, float coefficient, in EffectContext context)
        {
            float scaled = baseAmount;

            if (scalingStat != null && context.Source != null)
            {
                scaled += context.Source.Stats.GetValue(scalingStat) * coefficient;
            }

            return scaled * context.Magnitude;
        }

        #endregion
    }
}
