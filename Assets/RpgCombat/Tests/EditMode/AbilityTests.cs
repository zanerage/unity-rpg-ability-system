using NUnit.Framework;
using UnityEngine;

namespace RpgCombat.Tests
{
    public sealed class AbilityTests
    {
        #region State

        private CombatTestKit kit;
        private CombatEntity hero;

        #endregion

        #region Setup

        [SetUp]
        public void SetUp()
        {
            kit = new CombatTestKit();
            hero = kit.CreateEntity(Faction.Player, Vector3.zero);
        }

        [TearDown]
        public void TearDown()
        {
            kit.Dispose();
        }

        #endregion

        #region Cost And Cooldown

        [Test]
        public void TryCast_SpendsManaAndStartsCooldown()
        {
            AbilityCaster caster = kit.AddCaster(hero, kit.CreateAbility(kit.Create<SelfDelivery>(), 5f, 30f));

            CastResult first = caster.TryCast(0, Vector3.forward);
            CastResult second = caster.TryCast(0, Vector3.forward);

            Assert.AreEqual(CastResult.Success, first);
            Assert.AreEqual(CastResult.OnCooldown, second);
            Assert.AreEqual(70f, hero.Mana.Current, 0.001f);
            Assert.AreEqual(5f, caster.Slots[0].CooldownRemaining, 0.001f);
        }

        [Test]
        public void TryCast_FailsWithoutEnoughMana()
        {
            AbilityCaster caster = kit.AddCaster(hero, kit.CreateAbility(kit.Create<SelfDelivery>(), 1f, 150f));

            Assert.AreEqual(CastResult.NotEnoughMana, caster.TryCast(0, Vector3.forward));
            Assert.IsTrue(caster.Slots[0].IsReady);
        }

        [Test]
        public void Cooldown_IsReadyAgainAfterItsDuration()
        {
            AbilityCaster caster = kit.AddCaster(hero, kit.CreateAbility(kit.Create<SelfDelivery>(), 2f));
            caster.TryCast(0, Vector3.forward);

            caster.Tick(1f);
            Assert.AreEqual(CastResult.OnCooldown, caster.CanCast(0));

            caster.Tick(1f);
            Assert.AreEqual(CastResult.Success, caster.CanCast(0));
        }

        [Test]
        public void CooldownReduction_IsCappedBySettings()
        {
            AbilityCaster caster = kit.AddCaster(hero, kit.CreateAbility(kit.Create<SelfDelivery>(), 10f));
            hero.Stats.SetBase(kit.CooldownReduction, 0.9f);

            caster.TryCast(0, Vector3.forward);

            Assert.AreEqual(5f, caster.Slots[0].CooldownRemaining, 0.001f);
        }

        #endregion

        #region Casting

        [Test]
        public void CastTime_DelaysTheEffectUntilTheCastCompletes()
        {
            AbilityDefinition ability = kit.CreateAbility(kit.CreateArea(AreaShape.Circle, 5f), 3f, 20f, 1f);
            ability.targetEffects.Add(kit.CreateDamage(kit.Pure, 25f));
            AbilityCaster caster = kit.AddCaster(hero, ability);
            CombatEntity enemy = kit.CreateEntity(Faction.Enemy, new Vector3(2f, 0f, 0f));

            caster.TryCast(0, enemy.Position);
            caster.Tick(0.5f);

            Assert.IsTrue(caster.IsCasting);
            Assert.AreEqual(100f, enemy.Health.Current, 0.001f);
            Assert.AreEqual(100f, hero.Mana.Current, 0.001f);

            caster.Tick(0.5f);

            Assert.IsFalse(caster.IsCasting);
            Assert.AreEqual(75f, enemy.Health.Current, 0.001f);
            Assert.AreEqual(80f, hero.Mana.Current, 0.001f);
        }

        [Test]
        public void Stun_InterruptsTheCast_WithoutCostOrCooldown()
        {
            AbilityCaster caster = kit.AddCaster(hero, kit.CreateAbility(kit.Create<SelfDelivery>(), 5f, 20f, 1f));
            StatusEffectDefinition stun = kit.CreateStatus(2f);
            stun.grantedTags.Add(kit.Stunned);
            int interrupts = 0;
            caster.CastInterrupted += slot => interrupts++;
            caster.TryCast(0, Vector3.forward);

            hero.StatusEffects.Apply(stun, null);
            caster.Tick(0.1f);

            Assert.IsFalse(caster.IsCasting);
            Assert.AreEqual(1, interrupts);
            Assert.AreEqual(100f, hero.Mana.Current, 0.001f);
            Assert.IsTrue(caster.Slots[0].IsReady);
            Assert.AreEqual(CastResult.Blocked, caster.CanCast(0));
        }

        [Test]
        public void DeadCaster_CannotCast()
        {
            AbilityCaster caster = kit.AddCaster(hero, kit.CreateAbility(kit.Create<SelfDelivery>()));

            hero.Kill();

            Assert.AreEqual(CastResult.Dead, caster.TryCast(0, Vector3.forward));
        }

        [Test]
        public void SelfEffects_ApplyToTheCaster()
        {
            StatusEffectDefinition buff = kit.CreateStatus(5f);
            buff.modifiers.Add(new StatModifier(kit.AttackPower, ModifierType.Flat, 15f));
            ApplyStatusAction applyBuff = kit.Create<ApplyStatusAction>();
            applyBuff.status = buff;
            AbilityDefinition ability = kit.CreateAbility(kit.Create<SelfDelivery>());
            ability.selfEffects.Add(applyBuff);
            AbilityCaster caster = kit.AddCaster(hero, ability);

            caster.TryCast(0, Vector3.forward);

            Assert.AreEqual(15f, hero.Stats.GetValue(kit.AttackPower), 0.001f);
        }

        #endregion

        #region Targeting

        [Test]
        public void CircleArea_HitsOnlyEnemiesInsideTheRadius()
        {
            AbilityDefinition ability = kit.CreateAbility(kit.CreateArea(AreaShape.Circle, 4f));
            ability.targetEffects.Add(kit.CreateDamage(kit.Pure, 10f));
            AbilityCaster caster = kit.AddCaster(hero, ability);
            CombatEntity near = kit.CreateEntity(Faction.Enemy, new Vector3(3f, 0f, 0f));
            CombatEntity far = kit.CreateEntity(Faction.Enemy, new Vector3(9f, 0f, 0f));
            CombatEntity ally = kit.CreateEntity(Faction.Player, new Vector3(1f, 0f, 0f));

            caster.TryCast(0, Vector3.forward);

            Assert.AreEqual(90f, near.Health.Current, 0.001f);
            Assert.AreEqual(100f, far.Health.Current, 0.001f);
            Assert.AreEqual(100f, ally.Health.Current, 0.001f);
            Assert.AreEqual(100f, hero.Health.Current, 0.001f);
        }

        [Test]
        public void CircleArea_CountsTheTargetBodyRadius()
        {
            AbilityDefinition ability = kit.CreateAbility(kit.CreateArea(AreaShape.Circle, 4f));
            ability.targetEffects.Add(kit.CreateDamage(kit.Pure, 10f));
            AbilityCaster caster = kit.AddCaster(hero, ability);
            CombatEntity edge = kit.CreateEntity(Faction.Enemy, new Vector3(4.4f, 0f, 0f));

            caster.TryCast(0, Vector3.forward);

            Assert.AreEqual(90f, edge.Health.Current, 0.001f);
        }

        [Test]
        public void ConeArea_IgnoresTargetsBehindTheCaster()
        {
            AbilityDefinition ability = kit.CreateAbility(kit.CreateArea(AreaShape.Cone, 4f, 90f));
            ability.targetEffects.Add(kit.CreateDamage(kit.Pure, 10f));
            AbilityCaster caster = kit.AddCaster(hero, ability);
            CombatEntity front = kit.CreateEntity(Faction.Enemy, new Vector3(0f, 0f, 2f));
            CombatEntity behind = kit.CreateEntity(Faction.Enemy, new Vector3(0f, 0f, -2f));
            CombatEntity side = kit.CreateEntity(Faction.Enemy, new Vector3(3f, 0f, 0.5f));

            caster.TryCast(0, new Vector3(0f, 0f, 5f));

            Assert.AreEqual(90f, front.Health.Current, 0.001f);
            Assert.AreEqual(100f, behind.Health.Current, 0.001f);
            Assert.AreEqual(100f, side.Health.Current, 0.001f);
        }

        [Test]
        public void SingleTarget_UsesTheExplicitTarget_WhenInRange()
        {
            SingleTargetDelivery delivery = kit.Create<SingleTargetDelivery>();
            delivery.filter = TargetFilter.Enemies;
            AbilityDefinition ability = kit.CreateAbility(delivery, 0f, 0f, 0f, 5f);
            ability.targetEffects.Add(kit.CreateDamage(kit.Pure, 10f));
            AbilityCaster caster = kit.AddCaster(hero, ability);
            CombatEntity close = kit.CreateEntity(Faction.Enemy, new Vector3(4f, 0f, 0f));
            CombatEntity distant = kit.CreateEntity(Faction.Enemy, new Vector3(12f, 0f, 0f));

            caster.TryCast(0, close.Position, close);
            caster.TryCast(0, distant.Position, distant);

            Assert.AreEqual(90f, close.Health.Current, 0.001f);
            Assert.AreEqual(100f, distant.Health.Current, 0.001f);
        }

        [Test]
        public void DamageScaling_AddsTheSourceStatTimesCoefficient()
        {
            DamageAction damage = kit.CreateDamage(kit.Pure, 10f);
            damage.scalingStat = kit.AttackPower;
            damage.coefficient = 0.5f;
            AbilityDefinition ability = kit.CreateAbility(kit.CreateArea(AreaShape.Circle, 4f));
            ability.targetEffects.Add(damage);
            AbilityCaster caster = kit.AddCaster(hero, ability);
            hero.Stats.SetBase(kit.AttackPower, 40f);
            CombatEntity enemy = kit.CreateEntity(Faction.Enemy, new Vector3(2f, 0f, 0f));

            caster.TryCast(0, Vector3.forward);

            Assert.AreEqual(70f, enemy.Health.Current, 0.001f);
        }

        #endregion
    }
}
