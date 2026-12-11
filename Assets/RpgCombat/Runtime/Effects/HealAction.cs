using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Effects/Heal", fileName = "HealAction")]
    public sealed class HealAction : EffectAction
    {
        #region Inspector

        [Header("Healing")]
        [SerializeField, Min(0f), Tooltip("Health restored before scaling.")]
        internal float baseAmount = 10f;

        [Header("Scaling")]
        [SerializeField, Tooltip("Stat on the source that adds to the healing. Leave empty for flat healing.")]
        internal StatDefinition scalingStat;

        [SerializeField, Tooltip("Share of the scaling stat added to the healing.")]
        internal float coefficient = 1f;

        #endregion

        #region Public API

        public override void Execute(in EffectContext context)
        {
            if (context.Target == null)
            {
                return;
            }

            context.Target.Heal(Scale(baseAmount, scalingStat, coefficient, context), context.Source);
        }

        #endregion
    }
}
