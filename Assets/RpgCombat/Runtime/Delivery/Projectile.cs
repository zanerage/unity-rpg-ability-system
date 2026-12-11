using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    public sealed class Projectile : MonoBehaviour
    {
        #region Inspector

        [Header("Visuals")]
        [SerializeField, Tooltip("Renderer tinted with the ability color.")]
        internal Renderer body;

        [SerializeField, Tooltip("Optional trail tinted with the ability color.")]
        internal TrailRenderer trail;

        [SerializeField, Min(0f), Tooltip("Emission strength applied on top of the ability color.")]
        internal float emissionIntensity = 3f;

        #endregion

        #region State

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly List<CombatEntity> buffer = new List<CombatEntity>();
        private MaterialPropertyBlock block;
        private AbilityCastContext context;
        private Vector3 direction;
        private float speed;
        private float remainingDistance;
        private float hitRadius;
        private float impactRadius;
        private TargetFilter filter;
        private bool isFlying;

        #endregion

        #region Unity Callbacks

        private void Update()
        {
            if (!isFlying)
            {
                return;
            }

            if (context.Caster == null)
            {
                Finish();
                return;
            }

            float step = Mathf.Min(speed * Time.deltaTime, remainingDistance);
            transform.position += direction * step;
            remainingDistance -= step;
            CombatEntity hit = FindHit();

            if (hit != null)
            {
                Impact(hit);
                return;
            }

            if (remainingDistance <= 0f)
            {
                Finish();
            }
        }

        #endregion

        #region Public API

        public void Launch(AbilityCastContext castContext, Vector3 travelDirection, float travelSpeed, float maxDistance, float targetHitRadius, float explosionRadius, TargetFilter targetFilter)
        {
            context = castContext;
            direction = travelDirection;
            speed = travelSpeed;
            remainingDistance = maxDistance;
            hitRadius = targetHitRadius;
            impactRadius = explosionRadius;
            filter = targetFilter;
            isFlying = true;
            Tint(castContext.Ability.ThemeColor);
        }

        #endregion

        #region Private Methods

        private CombatEntity FindHit()
        {
            IReadOnlyList<CombatEntity> entities = CombatRegistry.All;

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity candidate = entities[i];

                if (!CombatRegistry.Matches(candidate, context.Caster, filter))
                {
                    continue;
                }

                if (CombatRegistry.PlanarDistance(transform.position, candidate.Position) <= hitRadius + candidate.BodyRadius)
                {
                    return candidate;
                }
            }

            return null;
        }

        private void Impact(CombatEntity hit)
        {
            Vector3 center = transform.position;
            center.y = hit.Position.y;

            if (impactRadius > 0f)
            {
                CombatRegistry.InCircle(center, impactRadius, context.Caster, filter, buffer);
                CombatEntity[] targets = buffer.ToArray();

                for (int i = 0; i < targets.Length; i++)
                {
                    context.Ability.ApplyTargetEffects(context.Caster, targets[i], center);
                }

                CombatEvents.RaiseAreaImpact(new AreaImpactEvent(center, impactRadius, context.Ability.ThemeColor));
            }
            else
            {
                context.Ability.ApplyTargetEffects(context.Caster, hit, center);
            }

            Finish();
        }

        private void Finish()
        {
            isFlying = false;
            PrefabPool.Release(gameObject);
        }

        private void Tint(Color color)
        {
            if (body != null)
            {
                block ??= new MaterialPropertyBlock();
                body.GetPropertyBlock(block);
                block.SetColor(BaseColorId, color);
                block.SetColor(EmissionColorId, color * emissionIntensity);
                body.SetPropertyBlock(block);
            }

            if (trail != null)
            {
                trail.Clear();
                trail.startColor = color;
                trail.endColor = new Color(color.r, color.g, color.b, 0f);
            }
        }

        #endregion
    }
}
