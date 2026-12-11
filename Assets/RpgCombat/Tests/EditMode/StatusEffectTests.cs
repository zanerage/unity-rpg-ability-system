using NUnit.Framework;
using UnityEngine;

namespace RpgCombat.Tests
{
    public sealed class StatusEffectTests
    {
        #region State

        private CombatTestKit kit;
        private CombatEntity entity;

        #endregion

        #region Setup

        [SetUp]
        public void SetUp()
        {
            kit = new CombatTestKit();
            entity = kit.CreateEntity(Faction.Enemy, Vector3.zero);
        }

        [TearDown]
        public void TearDown()
        {
            kit.Dispose();
        }

        #endregion

        #region Tests

        [Test]
        public void Apply_AddsModifiersAndTags_UntilTheEffectExpires()
        {
            StatusEffectDefinition slow = kit.CreateStatus(2f);
            slow.modifiers.Add(new StatModifier(kit.MoveSpeed, ModifierType.PercentMult, -0.5f));
            slow.grantedTags.Add(kit.Stunned);

            entity.StatusEffects.Apply(slow, null);

            Assert.AreEqual(2.5f, entity.Stats.GetValue(kit.MoveSpeed), 0.001f);
            Assert.IsTrue(entity.Tags.Has(kit.Stunned));

            entity.Tick(2f);

            Assert.AreEqual(5f, entity.Stats.GetValue(kit.MoveSpeed), 0.001f);
            Assert.IsFalse(entity.Tags.Has(kit.Stunned));
            Assert.IsFalse(entity.StatusEffects.Has(slow));
        }

        [Test]
        public void Stack_AddsStacksUpToTheMaximum_AndScalesModifiers()
        {
            StatusEffectDefinition fortify = kit.CreateStatus(10f, 0f, StackingPolicy.Stack, 3);
            fortify.modifiers.Add(new StatModifier(kit.Armor, ModifierType.Flat, 10f));

            for (int i = 0; i < 4; i++)
            {
                entity.StatusEffects.Apply(fortify, null);
            }

            Assert.AreEqual(3, entity.StatusEffects.GetStacks(fortify));
            Assert.AreEqual(30f, entity.Stats.GetValue(kit.Armor), 0.001f);
        }

        [Test]
        public void Refresh_ResetsDuration_WithoutAddingStacks()
        {
            StatusEffectDefinition status = kit.CreateStatus(4f);
            ActiveStatusEffect effect = entity.StatusEffects.Apply(status, null);
            entity.Tick(3f);

            entity.StatusEffects.Apply(status, null);

            Assert.AreEqual(4f, effect.Remaining, 0.001f);
            Assert.AreEqual(1, effect.Stacks);
            Assert.AreEqual(1, entity.StatusEffects.Active.Count);
        }

        [Test]
        public void DamageOverTime_TicksOncePerInterval_ScaledByStacks()
        {
            StatusEffectDefinition burn = kit.CreateStatus(3f, 1f, StackingPolicy.Stack, 2);
            burn.onTick.Add(kit.CreateDamage(kit.Pure, 5f));
            entity.StatusEffects.Apply(burn, null);
            entity.StatusEffects.Apply(burn, null);

            entity.Tick(1f);
            entity.Tick(1f);
            entity.Tick(1f);

            Assert.AreEqual(70f, entity.Health.Current, 0.001f);
            Assert.IsFalse(entity.StatusEffects.Has(burn));
        }

        [Test]
        public void OnExpire_RunsOnlyWhenTheEffectRunsOut()
        {
            StatusEffectDefinition bomb = kit.CreateStatus(1f);
            bomb.onExpire.Add(kit.CreateDamage(kit.Pure, 10f));

            entity.StatusEffects.Apply(bomb, null);
            entity.StatusEffects.Remove(bomb);

            Assert.AreEqual(100f, entity.Health.Current, 0.001f);

            entity.StatusEffects.Apply(bomb, null);
            entity.Tick(1f);

            Assert.AreEqual(90f, entity.Health.Current, 0.001f);
        }

        [Test]
        public void Dispel_RemovesOnlyTheRequestedKind()
        {
            StatusEffectDefinition debuff = kit.CreateStatus(5f);
            debuff.isDebuff = true;
            StatusEffectDefinition buff = kit.CreateStatus(5f);
            buff.isDebuff = false;
            entity.StatusEffects.Apply(debuff, null);
            entity.StatusEffects.Apply(buff, null);

            int removed = entity.StatusEffects.Dispel(true);

            Assert.AreEqual(1, removed);
            Assert.IsFalse(entity.StatusEffects.Has(debuff));
            Assert.IsTrue(entity.StatusEffects.Has(buff));
        }

        [Test]
        public void Death_ClearsEffectsAndTheirModifiers()
        {
            StatusEffectDefinition fortify = kit.CreateStatus(10f);
            fortify.modifiers.Add(new StatModifier(kit.Armor, ModifierType.Flat, 25f));
            entity.StatusEffects.Apply(fortify, null);

            entity.TakeDamage(500f, kit.Pure, null);

            Assert.IsFalse(entity.IsAlive);
            Assert.AreEqual(0, entity.StatusEffects.Active.Count);
            Assert.AreEqual(0f, entity.Stats.GetValue(kit.Armor), 0.001f);
        }

        [Test]
        public void LethalTick_StopsFurtherTicksAndKillsTheOwner()
        {
            StatusEffectDefinition poison = kit.CreateStatus(10f, 1f);
            poison.onTick.Add(kit.CreateDamage(kit.Pure, 60f));
            entity.StatusEffects.Apply(poison, null);

            entity.Tick(5f);

            Assert.IsFalse(entity.IsAlive);
            Assert.AreEqual(0f, entity.Health.Current, 0.001f);
        }

        #endregion
    }
}
