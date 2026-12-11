using UnityEngine;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    public sealed class VfxDirector : MonoBehaviour
    {
        #region Inspector

        [Header("Prefabs")]
        [SerializeField, Tooltip("Pooled ring used for area impacts.")]
        internal ImpactRing shockwavePrefab;

        [SerializeField, Tooltip("Pooled disc used for hits and melee swings.")]
        internal ImpactRing burstPrefab;

        [Header("Timing")]
        [SerializeField, Min(0.05f), Tooltip("Seconds an area shockwave lasts.")]
        internal float shockwaveDuration = 0.45f;

        [SerializeField, Min(0.05f), Tooltip("Seconds a hit burst lasts.")]
        internal float burstDuration = 0.22f;

        [Header("Size")]
        [SerializeField, Min(0.1f), Tooltip("Radius of the burst shown on every hit.")]
        internal float hitBurstRadius = 0.7f;

        [SerializeField, Tooltip("Height above the ground where effects are drawn.")]
        internal float groundOffset = 0.06f;

        #endregion

        #region Unity Callbacks

        private void OnEnable()
        {
            CombatEvents.AreaImpact += OnAreaImpact;
            CombatEvents.DamageDealt += OnDamageDealt;
            CombatEvents.AbilityExecuted += OnAbilityExecuted;
        }

        private void OnDisable()
        {
            CombatEvents.AreaImpact -= OnAreaImpact;
            CombatEvents.DamageDealt -= OnDamageDealt;
            CombatEvents.AbilityExecuted -= OnAbilityExecuted;
        }

        #endregion

        #region Private Methods

        private void OnAreaImpact(AreaImpactEvent impact)
        {
            Play(shockwavePrefab, impact.Position, impact.Radius, impact.Color, shockwaveDuration);
        }

        private void OnDamageDealt(DamageEvent damageEvent)
        {
            Color color = damageEvent.Result.Type != null ? damageEvent.Result.Type.Color : Color.white;
            Play(burstPrefab, damageEvent.Target.Position, hitBurstRadius, color, burstDuration);
        }

        private void OnAbilityExecuted(AbilityCastContext context)
        {
            if (context.Ability.Delivery is AreaDelivery area && area.Shape == AreaShape.Cone)
            {
                Vector3 center = context.Caster.Position + context.Direction * (area.Radius * 0.55f);
                Play(burstPrefab, center, area.Radius * 0.6f, context.Ability.ThemeColor, burstDuration);
            }
        }

        private void Play(ImpactRing prefab, Vector3 position, float radius, Color color, float duration)
        {
            if (prefab == null)
            {
                return;
            }

            position.y += groundOffset;
            ImpactRing ring = PrefabPool.Spawn(prefab, position, Quaternion.identity);
            ring.Play(radius, color, duration);
        }

        #endregion
    }
}
