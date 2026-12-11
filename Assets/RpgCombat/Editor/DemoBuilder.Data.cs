using System.Collections.Generic;
using RpgCombat.Demo;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RpgCombat.EditorTools
{
    public static partial class DemoBuilder
    {
        #region Types

        private sealed class DataSet
        {
            public CombatSettings Settings;
            public PlayerBindings Bindings;
            public StatBlock PlayerStats;
            public StatBlock GruntStats;
            public StatBlock ArcherStats;
            public StatBlock ShamanStats;
            public StatBlock BruteStats;
            public List<AbilityDefinition> PlayerAbilities = new List<AbilityDefinition>();
            public List<AbilityDefinition> GruntAbilities = new List<AbilityDefinition>();
            public List<AbilityDefinition> ArcherAbilities = new List<AbilityDefinition>();
            public List<AbilityDefinition> ShamanAbilities = new List<AbilityDefinition>();
            public List<AbilityDefinition> BruteAbilities = new List<AbilityDefinition>();
            public EnemyArchetype GruntArchetype;
            public EnemyArchetype ArcherArchetype;
            public EnemyArchetype ShamanArchetype;
            public EnemyArchetype BruteArchetype;
            public ProjectileDelivery FireballDelivery;
            public ProjectileDelivery ArrowDelivery;
            public AreaDelivery ThunderDelivery;
            public AreaDelivery SlamDelivery;
            public List<WaveDefinition> Waves = new List<WaveDefinition>();
        }

        private sealed class Stats
        {
            public StatDefinition MaxHealth;
            public StatDefinition MaxMana;
            public StatDefinition HealthRegen;
            public StatDefinition ManaRegen;
            public StatDefinition AttackPower;
            public StatDefinition SpellPower;
            public StatDefinition Armor;
            public StatDefinition CritChance;
            public StatDefinition CritMultiplier;
            public StatDefinition MoveSpeed;
            public StatDefinition CooldownReduction;
            public StatDefinition FireResist;
            public StatDefinition FrostResist;
            public StatDefinition LightningResist;
            public StatDefinition PoisonResist;
        }

        #endregion

        #region Data

        private static DataSet BuildData(ArtSet art)
        {
            DataSet data = new DataSet();
            Stats stats = BuildStats();

            GameplayTag stunnedTag = NewTag("Stunned");
            GameplayTag rootedTag = NewTag("Rooted");
            List<GameplayTag> blockers = new List<GameplayTag> { stunnedTag };

            CombatSettings settings = Asset<CombatSettings>("Data", "CombatSettings");
            settings.maxHealth = stats.MaxHealth;
            settings.maxMana = stats.MaxMana;
            settings.healthRegen = stats.HealthRegen;
            settings.manaRegen = stats.ManaRegen;
            settings.armor = stats.Armor;
            settings.critChance = stats.CritChance;
            settings.critMultiplier = stats.CritMultiplier;
            settings.moveSpeed = stats.MoveSpeed;
            settings.cooldownReduction = stats.CooldownReduction;
            settings.stunned = stunnedTag;
            settings.rooted = rootedTag;
            data.Settings = settings;

            DamageType physical = NewDamage("Physical", new Color(0.93f, 0.9f, 0.84f), MitigationMode.Armor, null);
            DamageType fire = NewDamage("Fire", new Color(1f, 0.55f, 0.2f), MitigationMode.Resistance, stats.FireResist);
            DamageType frost = NewDamage("Frost", new Color(0.45f, 0.85f, 1f), MitigationMode.Resistance, stats.FrostResist);
            DamageType lightning = NewDamage("Lightning", new Color(1f, 0.92f, 0.4f), MitigationMode.Resistance, stats.LightningResist);
            DamageType poison = NewDamage("Poison", new Color(0.55f, 0.9f, 0.35f), MitigationMode.Resistance, stats.PoisonResist);
            DamageType shadow = NewDamage("Shadow", new Color(0.72f, 0.45f, 0.95f), MitigationMode.None, null);

            StatusEffectDefinition burning = NewStatus("Burning", fire.Color, true, 4f, 1f, StackingPolicy.Stack, 3);
            burning.onTick = Actions(DamageEffect("BurningTick", fire, 6f, stats.SpellPower, 0.15f, false));

            StatusEffectDefinition chilled = NewStatus("Chilled", frost.Color, true, 4f, 0f, StackingPolicy.Refresh, 1);
            chilled.modifiers = Modifiers(new StatModifier(stats.MoveSpeed, ModifierType.PercentMult, -0.45f));

            StatusEffectDefinition frozen = NewStatus("Frozen", new Color(0.75f, 0.95f, 1f), true, 1.4f, 0f, StackingPolicy.Refresh, 1);
            frozen.grantedTags = new List<GameplayTag> { rootedTag };

            StatusEffectDefinition stunned = NewStatus("Stunned", lightning.Color, true, 1.6f, 0f, StackingPolicy.Refresh, 1);
            stunned.grantedTags = new List<GameplayTag> { stunnedTag };

            StatusEffectDefinition battleCry = NewStatus("Battle Cry", new Color(1f, 0.8f, 0.35f), false, 8f, 0f, StackingPolicy.Refresh, 1);
            battleCry.modifiers = Modifiers(
                new StatModifier(stats.AttackPower, ModifierType.PercentAdd, 0.4f),
                new StatModifier(stats.SpellPower, ModifierType.PercentAdd, 0.4f),
                new StatModifier(stats.CritChance, ModifierType.Flat, 0.2f),
                new StatModifier(stats.MoveSpeed, ModifierType.PercentAdd, 0.15f));

            StatusEffectDefinition rejuvenation = NewStatus("Rejuvenation", new Color(0.44f, 0.82f, 0.55f), false, 5f, 1f, StackingPolicy.Refresh, 1);
            rejuvenation.onTick = Actions(HealEffect("RejuvenationTick", 10f, stats.SpellPower, 0.2f));

            StatusEffectDefinition poisoned = NewStatus("Poisoned", poison.Color, true, 5f, 1f, StackingPolicy.Stack, 5);
            poisoned.onTick = Actions(DamageEffect("PoisonTick", poison, 4f, null, 0f, false));

            StatusEffectDefinition weakened = NewStatus("Weakened", shadow.Color, true, 6f, 0f, StackingPolicy.Refresh, 1);
            weakened.modifiers = Modifiers(
                new StatModifier(stats.Armor, ModifierType.PercentMult, -0.6f),
                new StatModifier(stats.AttackPower, ModifierType.PercentMult, -0.25f));

            StatusEffectDefinition enraged = NewStatus("Enraged", new Color(1f, 0.3f, 0.25f), false, 10f, 0f, StackingPolicy.Refresh, 1);
            enraged.modifiers = Modifiers(
                new StatModifier(stats.AttackPower, ModifierType.PercentAdd, 0.5f),
                new StatModifier(stats.MoveSpeed, ModifierType.PercentAdd, 0.35f));

            AreaDelivery cleaveCone = NewArea("CleaveCone", AreaOrigin.Caster, AreaShape.Cone, 2.8f, 110f, 0f);
            AreaDelivery novaCircle = NewArea("FrostNovaCircle", AreaOrigin.Caster, AreaShape.Circle, 5f, 360f, 0f);
            AreaDelivery thunderCircle = NewArea("ThunderstrikeCircle", AreaOrigin.AimPoint, AreaShape.Circle, 3.5f, 360f, 0.55f);
            AreaDelivery strikeCone = NewArea("StrikeCone", AreaOrigin.Caster, AreaShape.Cone, 2.6f, 110f, 0f);
            AreaDelivery smashCone = NewArea("SmashCone", AreaOrigin.Caster, AreaShape.Cone, 3.2f, 110f, 0f);
            AreaDelivery slamCircle = NewArea("SlamCircle", AreaOrigin.Caster, AreaShape.Circle, 4.2f, 360f, 0.9f);
            ProjectileDelivery fireballProjectile = NewProjectile("FireballProjectile", 20f, 0.3f, 2.4f);
            ProjectileDelivery arrowProjectile = NewProjectile("ArrowProjectile", 19f, 0.25f, 0f);
            SelfDelivery self = Asset<SelfDelivery>("Data/Delivery", "Self");
            SingleTargetDelivery allyTarget = Asset<SingleTargetDelivery>("Data/Delivery", "AllyTarget");
            allyTarget.filter = TargetFilter.Allies;
            SingleTargetDelivery enemyTarget = Asset<SingleTargetDelivery>("Data/Delivery", "EnemyTarget");
            enemyTarget.filter = TargetFilter.Enemies;
            data.FireballDelivery = fireballProjectile;
            data.ArrowDelivery = arrowProjectile;
            data.ThunderDelivery = thunderCircle;
            data.SlamDelivery = slamCircle;

            data.PlayerAbilities.Add(NewAbility("Cleave", "C", physical.Color, 0.45f, 0f, 0f, true, 2.8f, cleaveCone, blockers,
                Actions(DamageEffect("CleaveDamage", physical, 12f, stats.AttackPower, 1f, true), Knockback("CleaveKnockback", 3f)), null));
            data.PlayerAbilities.Add(NewAbility("Fireball", "F", fire.Color, 2.5f, 20f, 0f, true, 18f, fireballProjectile, blockers,
                Actions(DamageEffect("FireballDamage", fire, 25f, stats.SpellPower, 1.2f, true), ApplyStatus("FireballBurn", burning)), null));
            data.PlayerAbilities.Add(NewAbility("Frost Nova", "N", frost.Color, 8f, 30f, 0f, true, 5f, novaCircle, blockers,
                Actions(DamageEffect("FrostNovaDamage", frost, 15f, stats.SpellPower, 0.6f, true), ApplyStatus("FrostNovaFreeze", frozen), ApplyStatus("FrostNovaChill", chilled)), null));
            data.PlayerAbilities.Add(NewAbility("Thunderstrike", "T", lightning.Color, 10f, 40f, 0.5f, false, 12f, thunderCircle, blockers,
                Actions(DamageEffect("ThunderstrikeDamage", lightning, 50f, stats.SpellPower, 1.8f, true), ApplyStatus("ThunderstrikeStun", stunned)), null));
            data.PlayerAbilities.Add(NewAbility("Battle Cry", "B", battleCry.Color, 18f, 25f, 0f, true, 0f, self, blockers,
                Actions(ApplyStatus("BattleCryBuff", battleCry)), null));
            data.PlayerAbilities.Add(NewAbility("Second Wind", "W", rejuvenation.Color, 14f, 35f, 0f, true, 0f, self, blockers,
                Actions(HealEffect("SecondWindHeal", 40f, stats.SpellPower, 1f), ApplyStatus("SecondWindRegen", rejuvenation)), null));

            data.GruntAbilities.Add(NewAbility("Strike", "S", new Color(0.9f, 0.4f, 0.35f), 1.3f, 0f, 0.25f, false, 2.6f, strikeCone, blockers,
                Actions(DamageEffect("StrikeDamage", physical, 8f, stats.AttackPower, 1f, true)), null));

            data.ArcherAbilities.Add(NewAbility("Poison Arrow", "P", poison.Color, 2.2f, 0f, 0.4f, false, 16f, arrowProjectile, blockers,
                Actions(DamageEffect("PoisonArrowDamage", physical, 6f, stats.AttackPower, 0.8f, true), ApplyStatus("PoisonArrowPoison", poisoned)), null));

            data.ShamanAbilities.Add(NewAbility("Mend", "M", rejuvenation.Color, 5f, 25f, 0.6f, false, 10f, allyTarget, blockers,
                Actions(HealEffect("MendHeal", 40f, stats.SpellPower, 1f)), null));
            data.ShamanAbilities.Add(NewAbility("Hex", "H", shadow.Color, 7f, 20f, 0.5f, false, 11f, enemyTarget, blockers,
                Actions(DamageEffect("HexDamage", shadow, 8f, stats.SpellPower, 0.6f, false), ApplyStatus("HexWeaken", weakened)), null));

            data.BruteAbilities.Add(NewAbility("Smash", "S", new Color(0.95f, 0.55f, 0.2f), 1.8f, 0f, 0.3f, false, 3.2f, smashCone, blockers,
                Actions(DamageEffect("SmashDamage", physical, 10f, stats.AttackPower, 1f, true)), null));
            data.BruteAbilities.Add(NewAbility("Ground Slam", "G", new Color(1f, 0.4f, 0.2f), 6f, 0f, 0.3f, false, 4.2f, slamCircle, blockers,
                Actions(DamageEffect("GroundSlamDamage", physical, 30f, stats.AttackPower, 1f, false), Knockback("GroundSlamKnockback", 12f)), null));
            data.BruteAbilities.Add(NewAbility("Enrage", "E", enraged.Color, 30f, 0f, 0f, true, 0f, self, blockers,
                Actions(ApplyStatus("EnrageBuff", enraged)), null));

            data.PlayerStats = NewBlock("PlayerStats",
                NewEntry(stats.MaxHealth, 400f), NewEntry(stats.MaxMana, 200f), NewEntry(stats.HealthRegen, 2f), NewEntry(stats.ManaRegen, 9f),
                NewEntry(stats.AttackPower, 30f), NewEntry(stats.SpellPower, 40f), NewEntry(stats.Armor, 40f), NewEntry(stats.CritChance, 0.2f),
                NewEntry(stats.CritMultiplier, 1.8f), NewEntry(stats.MoveSpeed, 6.5f));
            data.GruntStats = NewBlock("GruntStats",
                NewEntry(stats.MaxHealth, 110f), NewEntry(stats.AttackPower, 14f), NewEntry(stats.Armor, 20f), NewEntry(stats.CritChance, 0.05f),
                NewEntry(stats.MoveSpeed, 4.2f));
            data.ArcherStats = NewBlock("ArcherStats",
                NewEntry(stats.MaxHealth, 70f), NewEntry(stats.AttackPower, 12f), NewEntry(stats.Armor, 5f), NewEntry(stats.MoveSpeed, 3.8f),
                NewEntry(stats.PoisonResist, 0.5f));
            data.ShamanStats = NewBlock("ShamanStats",
                NewEntry(stats.MaxHealth, 90f), NewEntry(stats.MaxMana, 100f), NewEntry(stats.ManaRegen, 5f), NewEntry(stats.SpellPower, 15f),
                NewEntry(stats.MoveSpeed, 3.6f), NewEntry(stats.FireResist, -0.25f));
            data.BruteStats = NewBlock("BruteStats",
                NewEntry(stats.MaxHealth, 520f), NewEntry(stats.AttackPower, 30f), NewEntry(stats.Armor, 70f), NewEntry(stats.MoveSpeed, 3.2f),
                NewEntry(stats.FrostResist, 0.3f));

            data.GruntArchetype = NewArchetype("Grunt", 1.7f, 0f, 1.6f,
                NewRule(0, RuleTarget.Enemy, 0f, 2.4f, 1f));
            data.ArcherArchetype = NewArchetype("Archer", 10f, 5f, 2f,
                NewRule(0, RuleTarget.Enemy, 3f, 15f, 1f));
            data.ShamanArchetype = NewArchetype("Shaman", 8f, 4f, 2f,
                NewRule(0, RuleTarget.WeakestAlly, 0f, 10f, 0.7f),
                NewRule(1, RuleTarget.Enemy, 0f, 11f, 1f));
            data.BruteArchetype = NewArchetype("Brute", 2.2f, 0f, 2.6f,
                NewRule(2, RuleTarget.Self, 0f, 0f, 0.5f),
                NewRule(1, RuleTarget.Enemy, 0f, 3.6f, 1f),
                NewRule(0, RuleTarget.Enemy, 0f, 3f, 1f));

            data.Bindings = BuildBindings();
            return data;
        }

        private static Stats BuildStats()
        {
            return new Stats
            {
                MaxHealth = NewStat("MaxHealth", "Max Health", 100f, 1f, 999999f, false),
                MaxMana = NewStat("MaxMana", "Max Mana", 0f, 0f, 999999f, false),
                HealthRegen = NewStat("HealthRegen", "Health Regen", 0f, 0f, 9999f, false),
                ManaRegen = NewStat("ManaRegen", "Mana Regen", 0f, 0f, 9999f, false),
                AttackPower = NewStat("AttackPower", "Attack Power", 0f, 0f, 99999f, false),
                SpellPower = NewStat("SpellPower", "Spell Power", 0f, 0f, 99999f, false),
                Armor = NewStat("Armor", "Armor", 0f, 0f, 99999f, false),
                CritChance = NewStat("CritChance", "Crit Chance", 0f, 0f, 1f, true),
                CritMultiplier = NewStat("CritMultiplier", "Crit Multiplier", 1.5f, 1f, 10f, true),
                MoveSpeed = NewStat("MoveSpeed", "Move Speed", 5f, 0f, 30f, false),
                CooldownReduction = NewStat("CooldownReduction", "Cooldown Reduction", 0f, 0f, 1f, true),
                FireResist = NewStat("FireResist", "Fire Resistance", 0f, -1f, 1f, true),
                FrostResist = NewStat("FrostResist", "Frost Resistance", 0f, -1f, 1f, true),
                LightningResist = NewStat("LightningResist", "Lightning Resistance", 0f, -1f, 1f, true),
                PoisonResist = NewStat("PoisonResist", "Poison Resistance", 0f, -1f, 1f, true)
            };
        }

        private static PlayerBindings BuildBindings()
        {
            PlayerBindings bindings = Asset<PlayerBindings>("Data", "PlayerBindings");
            bindings.abilities = new List<AbilityBinding>
            {
                new AbilityBinding { label = "LMB", key = Key.None, pointer = PointerBinding.LeftButton, holdToRepeat = true },
                new AbilityBinding { label = "1", key = Key.Digit1, pointer = PointerBinding.None },
                new AbilityBinding { label = "2", key = Key.Digit2, pointer = PointerBinding.None },
                new AbilityBinding { label = "3", key = Key.Digit3, pointer = PointerBinding.None },
                new AbilityBinding { label = "4", key = Key.Digit4, pointer = PointerBinding.None },
                new AbilityBinding { label = "5", key = Key.Digit5, pointer = PointerBinding.None }
            };
            return bindings;
        }

        private static void BuildWaves(DataSet data, PrefabSet prefabs)
        {
            data.Waves.Add(NewWave("Wave1", "Scouting Party",
                new WaveDefinition.Entry(prefabs.Grunt, 3)));
            data.Waves.Add(NewWave("Wave2", "Skirmishers",
                new WaveDefinition.Entry(prefabs.Grunt, 3), new WaveDefinition.Entry(prefabs.Archer, 2)));
            data.Waves.Add(NewWave("Wave3", "War Band",
                new WaveDefinition.Entry(prefabs.Grunt, 4), new WaveDefinition.Entry(prefabs.Archer, 2), new WaveDefinition.Entry(prefabs.Shaman, 1)));
            data.Waves.Add(NewWave("Wave4", "The Brute",
                new WaveDefinition.Entry(prefabs.Brute, 1), new WaveDefinition.Entry(prefabs.Grunt, 2), new WaveDefinition.Entry(prefabs.Archer, 2), new WaveDefinition.Entry(prefabs.Shaman, 1)));
        }

        #endregion

        #region Data Factories

        private static StatDefinition NewStat(string file, string displayName, float defaultValue, float min, float max, bool isPercent)
        {
            StatDefinition stat = Asset<StatDefinition>("Data/Stats", file);
            stat.displayName = displayName;
            stat.defaultValue = defaultValue;
            stat.minValue = min;
            stat.maxValue = max;
            stat.isPercent = isPercent;
            return stat;
        }

        private static GameplayTag NewTag(string name)
        {
            GameplayTag tag = Asset<GameplayTag>("Data/Tags", name);
            tag.displayName = name;
            return tag;
        }

        private static DamageType NewDamage(string name, Color color, MitigationMode mitigation, StatDefinition resistance)
        {
            DamageType type = Asset<DamageType>("Data/DamageTypes", name);
            type.displayName = name;
            type.color = color;
            type.mitigation = mitigation;
            type.resistanceStat = resistance;
            return type;
        }

        private static StatusEffectDefinition NewStatus(string name, Color color, bool isDebuff, float duration, float tickInterval, StackingPolicy stacking, int maxStacks)
        {
            StatusEffectDefinition status = Asset<StatusEffectDefinition>("Data/Status", name.Replace(" ", string.Empty));
            status.displayName = name;
            status.color = color;
            status.isDebuff = isDebuff;
            status.duration = duration;
            status.tickInterval = tickInterval;
            status.stacking = stacking;
            status.maxStacks = maxStacks;
            status.modifiers = new List<StatModifier>();
            status.grantedTags = new List<GameplayTag>();
            status.onApply = new List<EffectAction>();
            status.onTick = new List<EffectAction>();
            status.onExpire = new List<EffectAction>();
            return status;
        }

        private static DamageAction DamageEffect(string name, DamageType type, float baseDamage, StatDefinition scaling, float coefficient, bool canCrit)
        {
            DamageAction action = Asset<DamageAction>("Data/Effects", name);
            action.damageType = type;
            action.baseDamage = baseDamage;
            action.scalingStat = scaling;
            action.coefficient = coefficient;
            action.canCrit = canCrit;
            return action;
        }

        private static HealAction HealEffect(string name, float baseAmount, StatDefinition scaling, float coefficient)
        {
            HealAction action = Asset<HealAction>("Data/Effects", name);
            action.baseAmount = baseAmount;
            action.scalingStat = scaling;
            action.coefficient = coefficient;
            return action;
        }

        private static ApplyStatusAction ApplyStatus(string name, StatusEffectDefinition status)
        {
            ApplyStatusAction action = Asset<ApplyStatusAction>("Data/Effects", name);
            action.status = status;
            action.stacks = 1;
            return action;
        }

        private static KnockbackAction Knockback(string name, float force)
        {
            KnockbackAction action = Asset<KnockbackAction>("Data/Effects", name);
            action.force = force;
            return action;
        }

        private static AreaDelivery NewArea(string name, AreaOrigin origin, AreaShape shape, float radius, float angle, float delay)
        {
            AreaDelivery delivery = Asset<AreaDelivery>("Data/Delivery", name);
            delivery.origin = origin;
            delivery.shape = shape;
            delivery.radius = radius;
            delivery.coneAngle = angle;
            delivery.delay = delay;
            delivery.filter = TargetFilter.Enemies;
            return delivery;
        }

        private static ProjectileDelivery NewProjectile(string name, float speed, float hitRadius, float impactRadius)
        {
            ProjectileDelivery delivery = Asset<ProjectileDelivery>("Data/Delivery", name);
            delivery.speed = speed;
            delivery.hitRadius = hitRadius;
            delivery.impactRadius = impactRadius;
            delivery.filter = TargetFilter.Enemies;
            return delivery;
        }

        private static AbilityDefinition NewAbility(string name, string glyph, Color color, float cooldown, float manaCost, float castTime, bool canMoveWhileCasting, float range, AbilityDelivery delivery, List<GameplayTag> blockers, List<EffectAction> targetEffects, List<EffectAction> selfEffects)
        {
            AbilityDefinition ability = Asset<AbilityDefinition>("Data/Abilities", name.Replace(" ", string.Empty));
            ability.displayName = name;
            ability.glyph = glyph;
            ability.themeColor = color;
            ability.cooldown = cooldown;
            ability.manaCost = manaCost;
            ability.castTime = castTime;
            ability.canMoveWhileCasting = canMoveWhileCasting;
            ability.range = range;
            ability.delivery = delivery;
            ability.blockedByTags = new List<GameplayTag>(blockers);
            ability.targetEffects = targetEffects ?? new List<EffectAction>();
            ability.selfEffects = selfEffects ?? new List<EffectAction>();
            return ability;
        }

        private static StatBlock NewBlock(string name, params StatBlock.Entry[] entries)
        {
            StatBlock block = Asset<StatBlock>("Data/StatBlocks", name);
            block.entries = new List<StatBlock.Entry>(entries);
            return block;
        }

        private static StatBlock.Entry NewEntry(StatDefinition stat, float value)
        {
            return new StatBlock.Entry(stat, value);
        }

        private static EnemyArchetype NewArchetype(string name, float preferredRange, float retreatRange, float separationRadius, params AbilityRule[] rules)
        {
            EnemyArchetype archetype = Asset<EnemyArchetype>("Data/Enemies", name + "Archetype");
            archetype.preferredRange = preferredRange;
            archetype.retreatRange = retreatRange;
            archetype.separationRadius = separationRadius;
            archetype.rules = new List<AbilityRule>(rules);
            return archetype;
        }

        private static AbilityRule NewRule(int slot, RuleTarget target, float minRange, float maxRange, float healthBelow)
        {
            return new AbilityRule { slot = slot, target = target, minRange = minRange, maxRange = maxRange, healthBelow = healthBelow };
        }

        private static WaveDefinition NewWave(string file, string displayName, params WaveDefinition.Entry[] entries)
        {
            WaveDefinition wave = Asset<WaveDefinition>("Data/Waves", file);
            wave.displayName = displayName;
            wave.entries = new List<WaveDefinition.Entry>(entries);
            return wave;
        }

        private static List<EffectAction> Actions(params EffectAction[] actions)
        {
            return new List<EffectAction>(actions);
        }

        private static List<StatModifier> Modifiers(params StatModifier[] modifiers)
        {
            return new List<StatModifier>(modifiers);
        }

        #endregion
    }
}
