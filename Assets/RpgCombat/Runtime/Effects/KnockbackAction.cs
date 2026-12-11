using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Effects/Knockback", fileName = "KnockbackAction")]
    public sealed class KnockbackAction : EffectAction
    {
        #region Inspector

        [Header("Knockback")]
        [SerializeField, Min(0f), Tooltip("Speed of the push away from the effect origin.")]
        internal float force = 8f;

        #endregion

        #region Public API

        public override void Execute(in EffectContext context)
        {
            if (context.Target == null)
            {
                return;
            }

            Vector3 direction = context.Target.Position - context.Origin;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f && context.Source != null)
            {
                direction = context.Source.transform.forward;
            }

            context.Target.Push(direction.normalized * force * context.Magnitude);
        }

        #endregion
    }
}
