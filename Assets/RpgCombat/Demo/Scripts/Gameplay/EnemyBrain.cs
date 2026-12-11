using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterMotor), typeof(AbilityCaster))]
    public sealed class EnemyBrain : MonoBehaviour
    {
        #region Inspector

        [Header("Data")]
        [SerializeField, Tooltip("Shared behavior tuning and ability rules for this enemy type.")]
        internal EnemyArchetype archetype;

        #endregion

        #region State

        private CharacterMotor motor;
        private AbilityCaster caster;
        private CombatEntity entity;
        private CombatEntity target;
        private float thinkTimer;

        #endregion

        #region Properties

        public CombatEntity Target => target;

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            motor = GetComponent<CharacterMotor>();
            caster = GetComponent<AbilityCaster>();
            entity = GetComponent<CombatEntity>();
            thinkTimer = Random.value * archetype.ThinkInterval;
        }

        private void Update()
        {
            if (!entity.IsAlive)
            {
                return;
            }

            thinkTimer -= Time.deltaTime;

            if (thinkTimer <= 0f)
            {
                thinkTimer = archetype.ThinkInterval;
                Think();
            }

            Steer();
        }

        #endregion

        #region Private Methods

        private void Think()
        {
            target = CombatRegistry.Nearest(entity.Position, archetype.AggroRange, entity, TargetFilter.Enemies);

            if (target == null || caster.IsCasting || motor.IsStunned)
            {
                return;
            }

            IReadOnlyList<AbilityRule> rules = archetype.Rules;

            for (int i = 0; i < rules.Count; i++)
            {
                if (TryRule(rules[i]))
                {
                    return;
                }
            }
        }

        private bool TryRule(AbilityRule rule)
        {
            if (caster.CanCast(rule.slot) != CastResult.Success)
            {
                return false;
            }

            CombatEntity recipient = SelectRecipient(rule);

            if (recipient == null || recipient.Health.Normalized > rule.healthBelow)
            {
                return false;
            }

            if (recipient != entity)
            {
                float distance = CombatRegistry.PlanarDistance(entity.Position, recipient.Position);

                if (distance < rule.minRange || distance > rule.maxRange)
                {
                    return false;
                }
            }

            return caster.TryCast(rule.slot, recipient.Position, recipient) == CastResult.Success;
        }

        private CombatEntity SelectRecipient(AbilityRule rule)
        {
            switch (rule.target)
            {
                case RuleTarget.Self:
                    return entity;
                case RuleTarget.WeakestAlly:
                    return FindWeakestAlly(rule.maxRange);
                default:
                    return target;
            }
        }

        private CombatEntity FindWeakestAlly(float maxRange)
        {
            IReadOnlyList<CombatEntity> entities = CombatRegistry.All;
            CombatEntity weakest = null;
            float lowest = 1f;

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity candidate = entities[i];

                if (!CombatRegistry.Matches(candidate, entity, TargetFilter.Allies))
                {
                    continue;
                }

                if (CombatRegistry.PlanarDistance(entity.Position, candidate.Position) > maxRange)
                {
                    continue;
                }

                if (candidate.Health.Normalized < lowest)
                {
                    lowest = candidate.Health.Normalized;
                    weakest = candidate;
                }
            }

            return weakest;
        }

        private void Steer()
        {
            if (target == null || !target.IsAlive)
            {
                motor.SetMoveInput(Vector3.zero);
                return;
            }

            Vector3 toTarget = target.Position - entity.Position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            Vector3 direction = distance > 0.001f ? toTarget / distance : transform.forward;
            Vector3 move = Vector3.zero;

            if (distance > archetype.PreferredRange)
            {
                move = direction;
            }
            else if (distance < archetype.RetreatRange)
            {
                move = -direction;
            }

            motor.FaceTowards(target.Position);
            motor.SetMoveInput(move + GetSeparation() * archetype.SeparationWeight);
        }

        private Vector3 GetSeparation()
        {
            IReadOnlyList<CombatEntity> entities = CombatRegistry.All;
            Vector3 push = Vector3.zero;
            float radius = archetype.SeparationRadius;

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity other = entities[i];

                if (other == entity || !CombatRegistry.Matches(other, entity, TargetFilter.Allies))
                {
                    continue;
                }

                Vector3 away = entity.Position - other.Position;
                away.y = 0f;
                float distance = away.magnitude;

                if (distance > 0.001f && distance < radius)
                {
                    push += away / distance * (1f - distance / radius);
                }
            }

            return push;
        }

        #endregion
    }
}
