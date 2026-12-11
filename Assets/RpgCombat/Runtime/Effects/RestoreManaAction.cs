using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Effects/Restore Mana", fileName = "RestoreManaAction")]
    public sealed class RestoreManaAction : EffectAction
    {
        #region Inspector

        [Header("Mana")]
        [SerializeField, Min(0f), Tooltip("Mana restored to the target.")]
        internal float amount = 10f;

        #endregion

        #region Public API

        public override void Execute(in EffectContext context)
        {
            if (context.Target == null || !context.Target.IsAlive)
            {
                return;
            }

            context.Target.Mana.Restore(amount * context.Magnitude);
        }

        #endregion
    }
}
