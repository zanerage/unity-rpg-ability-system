using System;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat.Tests
{
    internal sealed class SequenceRandom : IRandomSource
    {
        #region State

        private readonly Queue<float> values = new Queue<float>();
        private readonly float fallback;

        #endregion

        #region Public API

        public SequenceRandom(float fallback, params float[] sequence)
        {
            this.fallback = fallback;

            for (int i = 0; i < sequence.Length; i++)
            {
                values.Enqueue(sequence[i]);
            }
        }

        public float NextFloat()
        {
            return values.Count > 0 ? values.Dequeue() : fallback;
        }

        #endregion
    }

    internal sealed class CombatTestKit : IDisposable
    {
        #region State

        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        #endregion

        #region Properties

        public CombatSettings Settings { get; }
        public StatDefinition MaxHealth { get; }
        public StatDefinition MaxMana { get; }
        public StatDefinition Armor { get; }
        public StatDefinition CritChance { get; }
        public StatDefinition CritMultiplier { get; }
        public StatDefinition MoveSpeed { get; }
        public StatDefinition CooldownReduction { get; }
        public StatDefinition AttackPower { get; }
        public StatDefinition FireResist { get; }
        public GameplayTag Stunned { get; }
        public DamageType Physical { get; }
        public DamageType Fire { get; }
        public DamageType Pure { get; }

        #endregion

        #region Public API

        public CombatTestKit()
        {
            MaxHealth = CreateStat("Max Health", 100f, 1f, 999999f);
            MaxMana = CreateStat("Max Mana", 0f, 0f, 999999f);
            Armor = CreateStat("Armor", 0f, 0f, 99999f);
            CritChance = CreateStat("Crit Chance", 0f, 0f, 1f);
            CritMultiplier = CreateStat("Crit Multiplier", 2f, 1f, 10f);
            MoveSpeed = CreateStat("Move Speed", 5f, 0f, 30f);
            CooldownReduction = CreateStat("Cooldown Reduction", 0f, 0f, 1f);
            AttackPower = CreateStat("Attack Power", 0f, 0f, 99999f);
            FireResist = CreateStat("Fire Resist", 0f, -1f, 1f);
            Stunned = Create<GameplayTag>();

            Settings = Create<CombatSettings>();
            Settings.maxHealth = MaxHealth;
            Settings.maxMana = MaxMana;
            Settings.armor = Armor;
            Settings.critChance = CritChance;
            Settings.critMultiplier = CritMultiplier;
            Settings.moveSpeed = MoveSpeed;
            Settings.cooldownReduction = CooldownReduction;
            Settings.stunned = Stunned;
            Settings.armorConstant = 100f;
            Settings.damageVariance = 0f;
            Settings.maxResistance = 0.75f;
            Settings.maxCooldownReduction = 0.5f;
            Settings.minimumDamage = 1f;

            Physical = CreateDamageType(MitigationMode.Armor, null);
            Fire = CreateDamageType(MitigationMode.Resistance, FireResist);
            Pure = CreateDamageType(MitigationMode.None, null);
            CombatRegistry.Clear();
            CombatRandom.Source = new SequenceRandom(0.99f);
        }

        public T Create<T>() where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            created.Add(asset);
            return asset;
        }

        public StatDefinition CreateStat(string name, float defaultValue, float min, float max)
        {
            StatDefinition stat = Create<StatDefinition>();
            stat.displayName = name;
            stat.defaultValue = defaultValue;
            stat.minValue = min;
            stat.maxValue = max;
            return stat;
        }

        public DamageType CreateDamageType(MitigationMode mitigation, StatDefinition resistance)
        {
            DamageType type = Create<DamageType>();
            type.mitigation = mitigation;
            type.resistanceStat = resistance;
            return type;
        }

        public DamageAction CreateDamage(DamageType type, float amount, bool canCrit = false)
        {
            DamageAction action = Create<DamageAction>();
            action.damageType = type;
            action.baseDamage = amount;
            action.canCrit = canCrit;
            return action;
        }

        public StatusEffectDefinition CreateStatus(float duration, float tickInterval = 0f, StackingPolicy stacking = StackingPolicy.Refresh, int maxStacks = 1)
        {
            StatusEffectDefinition status = Create<StatusEffectDefinition>();
            status.duration = duration;
            status.tickInterval = tickInterval;
            status.stacking = stacking;
            status.maxStacks = maxStacks;
            return status;
        }

        public AbilityDefinition CreateAbility(AbilityDelivery delivery, float cooldown = 0f, float manaCost = 0f, float castTime = 0f, float range = 10f)
        {
            AbilityDefinition ability = Create<AbilityDefinition>();
            ability.delivery = delivery;
            ability.cooldown = cooldown;
            ability.manaCost = manaCost;
            ability.castTime = castTime;
            ability.range = range;
            ability.blockedByTags.Add(Stunned);
            return ability;
        }

        public AreaDelivery CreateArea(AreaShape shape, float radius, float angle = 90f)
        {
            AreaDelivery area = Create<AreaDelivery>();
            area.origin = AreaOrigin.Caster;
            area.shape = shape;
            area.radius = radius;
            area.coneAngle = angle;
            area.filter = TargetFilter.Enemies;
            return area;
        }

        public CombatEntity CreateEntity(Faction faction, Vector3 position, float health = 100f, float mana = 100f)
        {
            StatBlock block = Create<StatBlock>();
            block.entries.Add(new StatBlock.Entry(MaxHealth, health));
            block.entries.Add(new StatBlock.Entry(MaxMana, mana));

            GameObject gameObject = new GameObject("TestEntity");
            created.Add(gameObject);
            gameObject.transform.position = position;
            CombatEntity entity = gameObject.AddComponent<CombatEntity>();
            entity.faction = faction;
            entity.bodyRadius = 0.5f;
            entity.settings = Settings;
            entity.baseStats = block;
            entity.Initialize();
            return entity;
        }

        public AbilityCaster AddCaster(CombatEntity entity, params AbilityDefinition[] abilities)
        {
            AbilityCaster caster = entity.gameObject.AddComponent<AbilityCaster>();
            caster.startingAbilities.AddRange(abilities);
            caster.Initialize();
            return caster;
        }

        public void Dispose()
        {
            for (int i = 0; i < created.Count; i++)
            {
                if (created[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(created[i]);
                }
            }

            created.Clear();
            CombatRegistry.Clear();
            CombatRandom.Source = null;
        }

        #endregion
    }
}
