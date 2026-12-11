using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Core/Combat Settings", fileName = "CombatSettings")]
    public sealed class CombatSettings : ScriptableObject
    {
        #region Inspector

        [Header("Vital Stats")]
        [SerializeField, Tooltip("Stat that sets maximum health.")]
        internal StatDefinition maxHealth;

        [SerializeField, Tooltip("Stat that sets maximum mana.")]
        internal StatDefinition maxMana;

        [SerializeField, Tooltip("Health restored per second.")]
        internal StatDefinition healthRegen;

        [SerializeField, Tooltip("Mana restored per second.")]
        internal StatDefinition manaRegen;

        [Header("Combat Stats")]
        [SerializeField, Tooltip("Stat that reduces damage from armor-mitigated damage types.")]
        internal StatDefinition armor;

        [SerializeField, Tooltip("Chance from 0 to 1 that a hit is critical.")]
        internal StatDefinition critChance;

        [SerializeField, Tooltip("Damage multiplier applied to critical hits.")]
        internal StatDefinition critMultiplier;

        [SerializeField, Tooltip("Movement speed in units per second.")]
        internal StatDefinition moveSpeed;

        [SerializeField, Tooltip("Fraction of every cooldown that is removed.")]
        internal StatDefinition cooldownReduction;

        [Header("Formula Tuning")]
        [SerializeField, Min(1f), Tooltip("Armor value that gives 50% damage reduction.")]
        internal float armorConstant = 100f;

        [SerializeField, Range(0f, 0.5f), Tooltip("Random spread applied to every hit, as a fraction of the damage.")]
        internal float damageVariance = 0.1f;

        [SerializeField, Range(0f, 1f), Tooltip("Highest resistance that can apply to a hit.")]
        internal float maxResistance = 0.75f;

        [SerializeField, Range(0f, 0.9f), Tooltip("Highest cooldown reduction that can apply to an ability.")]
        internal float maxCooldownReduction = 0.5f;

        [SerializeField, Min(0f), Tooltip("Lowest damage a hit can deal after mitigation.")]
        internal float minimumDamage = 1f;

        [Header("Control Tags")]
        [SerializeField, Tooltip("Tag that blocks movement, turning and casting.")]
        internal GameplayTag stunned;

        [SerializeField, Tooltip("Tag that blocks movement only.")]
        internal GameplayTag rooted;

        #endregion

        #region Properties

        public StatDefinition MaxHealth => maxHealth;
        public StatDefinition MaxMana => maxMana;
        public StatDefinition HealthRegen => healthRegen;
        public StatDefinition ManaRegen => manaRegen;
        public StatDefinition Armor => armor;
        public StatDefinition CritChance => critChance;
        public StatDefinition CritMultiplier => critMultiplier;
        public StatDefinition MoveSpeed => moveSpeed;
        public StatDefinition CooldownReduction => cooldownReduction;
        public float ArmorConstant => armorConstant;
        public float DamageVariance => damageVariance;
        public float MaxResistance => maxResistance;
        public float MaxCooldownReduction => maxCooldownReduction;
        public float MinimumDamage => minimumDamage;
        public GameplayTag Stunned => stunned;
        public GameplayTag Rooted => rooted;

        #endregion
    }
}
