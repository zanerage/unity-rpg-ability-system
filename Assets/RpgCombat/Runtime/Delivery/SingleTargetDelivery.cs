using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Delivery/Single Target", fileName = "SingleTargetDelivery")]
    public sealed class SingleTargetDelivery : AbilityDelivery
    {
        #region Inspector

        [Header("Targeting")]
        [SerializeField, Tooltip("Which side the ability can affect.")]
        internal TargetFilter filter = TargetFilter.Enemies;

        [SerializeField, Min(0f), Tooltip("Search radius around the aim point when no explicit target is given.")]
        internal float aimAssistRadius = 2f;

        #endregion

        #region Public API

        public override void Deliver(in AbilityCastContext context)
        {
            CombatEntity caster = context.Caster;
            CombatEntity target = context.ExplicitTarget;

            if (target == null)
            {
                target = CombatRegistry.Nearest(context.AimPoint, aimAssistRadius, caster, filter);
            }

            if (!CombatRegistry.Matches(target, caster, filter))
            {
                return;
            }

            float reach = context.Ability.Range + target.BodyRadius + caster.BodyRadius;

            if (CombatRegistry.PlanarDistance(caster.Position, target.Position) <= reach)
            {
                context.Ability.ApplyTargetEffects(caster, target, caster.Position);
            }
        }

        #endregion
    }
}
