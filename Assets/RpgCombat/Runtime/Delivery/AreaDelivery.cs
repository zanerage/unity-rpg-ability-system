using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    public enum AreaOrigin
    {
        Caster,
        AimPoint
    }

    public enum AreaShape
    {
        Circle,
        Cone
    }

    [CreateAssetMenu(menuName = "RPG Combat/Delivery/Area", fileName = "AreaDelivery")]
    public sealed class AreaDelivery : AbilityDelivery
    {
        #region Inspector

        [Header("Shape")]
        [SerializeField, Tooltip("Where the area is centered. Aim point is limited by the ability range.")]
        internal AreaOrigin origin = AreaOrigin.Caster;

        [SerializeField, Tooltip("Circle hits everything in the radius, Cone only what is in front of the caster.")]
        internal AreaShape shape = AreaShape.Circle;

        [SerializeField, Min(0.1f), Tooltip("Radius of the circle or length of the cone.")]
        internal float radius = 3f;

        [SerializeField, Range(10f, 360f), Tooltip("Full opening angle of the cone in degrees.")]
        internal float coneAngle = 90f;

        [Header("Targeting")]
        [SerializeField, Tooltip("Which side the area can affect.")]
        internal TargetFilter filter = TargetFilter.Enemies;

        [Header("Telegraph")]
        [SerializeField, Min(0f), Tooltip("Seconds between the cast and the impact. Gives targets time to move out.")]
        internal float delay;

        [SerializeField, Tooltip("Ground marker shown during the delay.")]
        internal AreaTelegraph telegraphPrefab;

        #endregion

        #region State

        private static readonly List<CombatEntity> buffer = new List<CombatEntity>();

        #endregion

        #region Properties

        public float Radius => radius;
        public AreaShape Shape => shape;
        public float ConeAngle => coneAngle;

        #endregion

        #region Public API

        public override void Deliver(in AbilityCastContext context)
        {
            AbilityCastContext cast = context;
            Vector3 center = GetCenter(cast);

            if (delay > 0f && telegraphPrefab != null)
            {
                AreaTelegraph telegraph = PrefabPool.Spawn(telegraphPrefab, center, Quaternion.identity);
                telegraph.Begin(radius, delay, cast.Ability.ThemeColor, () => Resolve(cast, center));
                return;
            }

            Resolve(cast, center);
        }

        #endregion

        #region Private Methods

        private Vector3 GetCenter(in AbilityCastContext context)
        {
            Vector3 casterPosition = context.Caster.Position;

            if (origin == AreaOrigin.Caster)
            {
                return casterPosition;
            }

            Vector3 offset = context.AimPoint - casterPosition;
            offset.y = 0f;
            return casterPosition + Vector3.ClampMagnitude(offset, context.Ability.Range);
        }

        private void Resolve(AbilityCastContext context, Vector3 center)
        {
            if (context.Caster == null)
            {
                return;
            }

            if (shape == AreaShape.Cone)
            {
                CombatRegistry.InCone(center, context.Direction, radius, coneAngle, context.Caster, filter, buffer);
            }
            else
            {
                CombatRegistry.InCircle(center, radius, context.Caster, filter, buffer);
            }

            CombatEntity[] targets = buffer.ToArray();

            for (int i = 0; i < targets.Length; i++)
            {
                context.Ability.ApplyTargetEffects(context.Caster, targets[i], center);
            }

            if (shape == AreaShape.Circle)
            {
                CombatEvents.RaiseAreaImpact(new AreaImpactEvent(center, radius, context.Ability.ThemeColor));
            }
        }

        #endregion
    }
}
