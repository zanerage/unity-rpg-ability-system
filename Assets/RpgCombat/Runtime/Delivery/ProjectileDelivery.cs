using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Delivery/Projectile", fileName = "ProjectileDelivery")]
    public sealed class ProjectileDelivery : AbilityDelivery
    {
        #region Inspector

        [Header("Projectile")]
        [SerializeField, Tooltip("Pooled projectile spawned for every cast.")]
        internal Projectile projectilePrefab;

        [SerializeField, Min(0.1f), Tooltip("Travel speed in units per second.")]
        internal float speed = 18f;

        [SerializeField, Min(0f), Tooltip("Extra radius added to the hit check against each target.")]
        internal float hitRadius = 0.25f;

        [SerializeField, Min(0f), Tooltip("Radius of the explosion on impact. Zero hits only the first target.")]
        internal float impactRadius;

        [Header("Targeting")]
        [SerializeField, Tooltip("Which side the projectile can hit.")]
        internal TargetFilter filter = TargetFilter.Enemies;

        [Header("Spawn")]
        [SerializeField, Tooltip("Height above the caster's feet where the projectile appears.")]
        internal float spawnHeight = 1f;

        [SerializeField, Tooltip("Distance in front of the caster where the projectile appears.")]
        internal float spawnForwardOffset = 0.6f;

        #endregion

        #region Public API

        public override void Deliver(in AbilityCastContext context)
        {
            if (projectilePrefab == null)
            {
                return;
            }

            Vector3 direction = context.Direction;
            Vector3 position = context.Caster.Position + Vector3.up * spawnHeight + direction * spawnForwardOffset;
            Projectile projectile = PrefabPool.Spawn(projectilePrefab, position, Quaternion.LookRotation(direction, Vector3.up));
            projectile.Launch(context, direction, speed, context.Ability.Range, hitRadius, impactRadius, filter);
        }

        #endregion
    }
}
