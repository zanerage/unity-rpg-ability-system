using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Effects/Apply Status", fileName = "ApplyStatusAction")]
    public sealed class ApplyStatusAction : EffectAction
    {
        #region Inspector

        [Header("Status")]
        [SerializeField, Tooltip("Status effect placed on the target.")]
        internal StatusEffectDefinition status;

        [SerializeField, Min(1), Tooltip("Stacks added by one application.")]
        internal int stacks = 1;

        #endregion

        #region Public API

        public override void Execute(in EffectContext context)
        {
            if (context.Target == null || status == null)
            {
                return;
            }

            context.Target.StatusEffects.Apply(status, context.Source, stacks);
        }

        #endregion
    }
}
