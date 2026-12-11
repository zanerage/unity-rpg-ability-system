using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Delivery/Self", fileName = "SelfDelivery")]
    public sealed class SelfDelivery : AbilityDelivery
    {
        #region Public API

        public override void Deliver(in AbilityCastContext context)
        {
            context.Ability.ApplyTargetEffects(context.Caster, context.Caster, context.Caster.Position);
        }

        #endregion
    }
}
