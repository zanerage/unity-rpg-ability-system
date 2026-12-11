using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Effects/Damage", fileName = "DamageAction")]
    public sealed class DamageAction : EffectAction
    {
        #region Inspector

        [Header("Damage")]
        [SerializeField, Tooltip("Type that decides mitigation and display color.")]
        internal DamageType damageType;

        [SerializeField, Min(0f), Tooltip("Damage dealt before scaling.")]
        internal float baseDamage = 10f;

        [SerializeField, Tooltip("Can this hit roll a critical strike?")]
        internal bool canCrit = true;

        [Header("Scaling")]
        [SerializeField, Tooltip("Stat on the source that adds to the damage. Leave empty for flat damage.")]
        internal StatDefinition scalingStat;

        [SerializeField, Tooltip("Share of the scaling stat added to the damage.")]
        internal float coefficient = 1f;

        #endregion

        #region Public API

        public override void Execute(in EffectContext context)
        {
            if (context.Target == null)
            {
                return;
            }

            float raw = Scale(baseDamage, scalingStat, coefficient, context);
            context.Target.TakeDamage(raw, damageType, context.Source, context.Ability, canCrit);
        }

        #endregion
    }
}
