using UnityEngine;

namespace RpgCombat
{
    public readonly struct DamageResult
    {
        public readonly float Amount;
        public readonly float Mitigated;
        public readonly bool IsCritical;
        public readonly DamageType Type;

        public DamageResult(float amount, float mitigated, bool isCritical, DamageType type)
        {
            Amount = amount;
            Mitigated = mitigated;
            IsCritical = isCritical;
            Type = type;
        }
    }

    public static class DamageCalculator
    {
        #region Public API

        public static DamageResult Calculate(float rawAmount, DamageType type, StatSheet attacker, StatSheet defender, CombatSettings settings, IRandomSource random, bool canCrit = true)
        {
            float amount = Mathf.Max(0f, rawAmount);

            if (amount <= 0f)
            {
                return new DamageResult(0f, 0f, false, type);
            }

            if (settings.DamageVariance > 0f)
            {
                amount *= 1f + (random.NextFloat() * 2f - 1f) * settings.DamageVariance;
            }

            bool isCritical = false;

            if (canCrit && attacker != null)
            {
                float chance = attacker.GetValue(settings.CritChance);

                if (chance > 0f && random.NextFloat() < chance)
                {
                    isCritical = true;
                    amount *= Mathf.Max(1f, attacker.GetValue(settings.CritMultiplier));
                }
            }

            float mitigation = GetMitigation(type, defender, settings);
            float final = Mathf.Max(settings.MinimumDamage, amount * (1f - mitigation));
            return new DamageResult(final, Mathf.Max(0f, amount - final), isCritical, type);
        }

        public static float GetMitigation(DamageType type, StatSheet defender, CombatSettings settings)
        {
            if (type == null || defender == null)
            {
                return 0f;
            }

            switch (type.Mitigation)
            {
                case MitigationMode.Armor:
                    return ArmorReduction(defender.GetValue(settings.Armor), settings.ArmorConstant);
                case MitigationMode.Resistance:
                    return Mathf.Clamp(defender.GetValue(type.ResistanceStat), -1f, settings.MaxResistance);
                default:
                    return 0f;
            }
        }

        public static float ArmorReduction(float armor, float armorConstant)
        {
            return armor <= 0f ? 0f : armor / (armor + armorConstant);
        }

        #endregion
    }
}
