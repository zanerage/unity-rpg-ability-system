using System;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat.Demo
{
    public enum RuleTarget
    {
        Enemy,
        Self,
        WeakestAlly
    }

    [Serializable]
    public struct AbilityRule
    {
        [Tooltip("Index of the ability slot this rule casts.")]
        public int slot;

        [Tooltip("Who the ability is cast on.")]
        public RuleTarget target;

        [Tooltip("Closest distance to the target at which the rule applies.")]
        public float minRange;

        [Tooltip("Farthest distance to the target at which the rule applies.")]
        public float maxRange;

        [Range(0f, 1f), Tooltip("The chosen target must be at or below this health fraction. Use 1 to always allow.")]
        public float healthBelow;
    }

    [CreateAssetMenu(menuName = "RPG Combat/Demo/Enemy Archetype", fileName = "EnemyArchetype")]
    public sealed class EnemyArchetype : ScriptableObject
    {
        #region Inspector

        [Header("Awareness")]
        [SerializeField, Min(0f), Tooltip("Distance at which the enemy notices hostile targets.")]
        internal float aggroRange = 40f;

        [SerializeField, Min(0.05f), Tooltip("Seconds between target and ability decisions.")]
        internal float thinkInterval = 0.2f;

        [Header("Positioning")]
        [SerializeField, Min(0f), Tooltip("The enemy walks toward its target until it is this close.")]
        internal float preferredRange = 1.6f;

        [SerializeField, Min(0f), Tooltip("The enemy backs away when the target is closer than this. Zero never retreats.")]
        internal float retreatRange;

        [SerializeField, Min(0f), Tooltip("Distance at which the enemy pushes away from its allies.")]
        internal float separationRadius = 1.6f;

        [SerializeField, Min(0f), Tooltip("Strength of the push away from allies.")]
        internal float separationWeight = 1.2f;

        [Header("Abilities")]
        [SerializeField, Tooltip("Rules checked top to bottom. The first rule that can fire is used.")]
        internal List<AbilityRule> rules = new List<AbilityRule>();

        #endregion

        #region Properties

        public float AggroRange => aggroRange;
        public float ThinkInterval => thinkInterval;
        public float PreferredRange => preferredRange;
        public float RetreatRange => retreatRange;
        public float SeparationRadius => separationRadius;
        public float SeparationWeight => separationWeight;
        public IReadOnlyList<AbilityRule> Rules => rules;

        #endregion
    }
}
