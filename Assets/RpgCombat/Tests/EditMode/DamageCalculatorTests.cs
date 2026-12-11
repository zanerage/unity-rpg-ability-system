using NUnit.Framework;

namespace RpgCombat.Tests
{
    public sealed class DamageCalculatorTests
    {
        #region State

        private CombatTestKit kit;
        private StatSheet attacker;
        private StatSheet defender;

        #endregion

        #region Setup

        [SetUp]
        public void SetUp()
        {
            kit = new CombatTestKit();
            attacker = new StatSheet();
            defender = new StatSheet();
        }

        [TearDown]
        public void TearDown()
        {
            kit.Dispose();
        }

        #endregion

        #region Tests

        [Test]
        public void Armor_EqualToConstant_HalvesPhysicalDamage()
        {
            defender.SetBase(kit.Armor, 100f);

            DamageResult result = Calculate(100f, kit.Physical, new SequenceRandom(0.99f));

            Assert.AreEqual(50f, result.Amount, 0.001f);
            Assert.AreEqual(50f, result.Mitigated, 0.001f);
        }

        [Test]
        public void Resistance_IsCappedBySettings()
        {
            defender.SetBase(kit.FireResist, 0.95f);

            DamageResult result = Calculate(100f, kit.Fire, new SequenceRandom(0.99f));

            Assert.AreEqual(25f, result.Amount, 0.001f);
        }

        [Test]
        public void NegativeResistance_IncreasesDamage()
        {
            defender.SetBase(kit.FireResist, -0.5f);

            DamageResult result = Calculate(100f, kit.Fire, new SequenceRandom(0.99f));

            Assert.AreEqual(150f, result.Amount, 0.001f);
        }

        [Test]
        public void PureDamage_IgnoresArmorAndResistance()
        {
            defender.SetBase(kit.Armor, 500f);
            defender.SetBase(kit.FireResist, 0.75f);

            DamageResult result = Calculate(40f, kit.Pure, new SequenceRandom(0.99f));

            Assert.AreEqual(40f, result.Amount, 0.001f);
        }

        [Test]
        public void CriticalHit_AppliesAttackerMultiplier()
        {
            attacker.SetBase(kit.CritChance, 0.5f);
            attacker.SetBase(kit.CritMultiplier, 2.5f);

            DamageResult result = Calculate(100f, kit.Pure, new SequenceRandom(0.99f, 0.1f));

            Assert.IsTrue(result.IsCritical);
            Assert.AreEqual(250f, result.Amount, 0.001f);
        }

        [Test]
        public void CriticalHit_DoesNotRollWhenDisabled()
        {
            attacker.SetBase(kit.CritChance, 1f);

            DamageResult result = DamageCalculator.Calculate(100f, kit.Pure, attacker, defender, kit.Settings, new SequenceRandom(0f), false);

            Assert.IsFalse(result.IsCritical);
            Assert.AreEqual(100f, result.Amount, 0.001f);
        }

        [Test]
        public void Variance_SpreadsDamageAroundTheRawAmount()
        {
            kit.Settings.damageVariance = 0.1f;

            DamageResult low = Calculate(100f, kit.Pure, new SequenceRandom(0f));
            DamageResult high = Calculate(100f, kit.Pure, new SequenceRandom(1f));

            Assert.AreEqual(90f, low.Amount, 0.001f);
            Assert.AreEqual(110f, high.Amount, 0.001f);
        }

        [Test]
        public void MinimumDamage_AppliesAfterMitigation()
        {
            defender.SetBase(kit.Armor, 99999f);

            DamageResult result = Calculate(2f, kit.Physical, new SequenceRandom(0.99f));

            Assert.AreEqual(1f, result.Amount, 0.001f);
        }

        #endregion

        #region Private Methods

        private DamageResult Calculate(float raw, DamageType type, IRandomSource random)
        {
            return DamageCalculator.Calculate(raw, type, attacker, defender, kit.Settings, random);
        }

        #endregion
    }
}
