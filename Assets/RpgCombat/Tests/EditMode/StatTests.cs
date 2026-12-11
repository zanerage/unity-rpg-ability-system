using NUnit.Framework;

namespace RpgCombat.Tests
{
    public sealed class StatTests
    {
        #region State

        private CombatTestKit kit;

        #endregion

        #region Setup

        [SetUp]
        public void SetUp()
        {
            kit = new CombatTestKit();
        }

        [TearDown]
        public void TearDown()
        {
            kit.Dispose();
        }

        #endregion

        #region Tests

        [Test]
        public void Value_AppliesFlatThenAdditiveThenMultiplicative()
        {
            Stat stat = new Stat(kit.AttackPower, 100f);
            stat.AddModifier(ModifierType.Flat, 20f, this);
            stat.AddModifier(ModifierType.PercentAdd, 0.5f, this);
            stat.AddModifier(ModifierType.PercentAdd, 0.25f, this);
            stat.AddModifier(ModifierType.PercentMult, 0.1f, this);

            Assert.AreEqual(231f, stat.Value, 0.001f);
        }

        [Test]
        public void RemoveModifiersFromSource_RemovesOnlyThatSource()
        {
            object first = new object();
            object second = new object();
            Stat stat = new Stat(kit.AttackPower, 50f);
            stat.AddModifier(ModifierType.Flat, 10f, first);
            stat.AddModifier(ModifierType.Flat, 5f, second);

            int removed = stat.RemoveModifiersFromSource(first);

            Assert.AreEqual(1, removed);
            Assert.AreEqual(55f, stat.Value, 0.001f);
        }

        [Test]
        public void Value_IsClampedToDefinitionRange()
        {
            Stat stat = new Stat(kit.CritChance, 0.5f);
            stat.AddModifier(ModifierType.Flat, 2f, this);

            Assert.AreEqual(1f, stat.Value, 0.001f);
        }

        [Test]
        public void Changed_FiresWhenModifierIsAdded()
        {
            Stat stat = new Stat(kit.AttackPower, 10f);
            int calls = 0;
            stat.Changed += changed => calls++;

            stat.AddModifier(ModifierType.Flat, 1f, this);

            Assert.AreEqual(1, calls);
        }

        [Test]
        public void StatSheet_ReturnsDefinitionDefaultForUnlistedStat()
        {
            StatSheet sheet = new StatSheet();

            Assert.AreEqual(2f, sheet.GetValue(kit.CritMultiplier), 0.001f);
        }

        [Test]
        public void Vital_ClampsCurrentWhenMaximumDrops()
        {
            StatSheet sheet = new StatSheet();
            sheet.SetBase(kit.MaxHealth, 200f);
            Vital health = new Vital(sheet.Get(kit.MaxHealth));

            sheet.AddModifier(new StatModifier(kit.MaxHealth, ModifierType.PercentMult, -0.5f), this);

            Assert.AreEqual(100f, health.Current, 0.001f);
        }

        [Test]
        public void Vital_RestoreReturnsOnlyTheAmountApplied()
        {
            StatSheet sheet = new StatSheet();
            Vital health = new Vital(sheet.Get(kit.MaxHealth));
            health.Drain(30f);

            float restored = health.Restore(50f);

            Assert.AreEqual(30f, restored, 0.001f);
            Assert.IsTrue(health.IsFull);
        }

        #endregion
    }
}
