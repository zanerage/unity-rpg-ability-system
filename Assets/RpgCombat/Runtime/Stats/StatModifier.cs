using System;
using UnityEngine;

namespace RpgCombat
{
    public enum ModifierType
    {
        Flat,
        PercentAdd,
        PercentMult
    }

    [Serializable]
    public struct StatModifier
    {
        #region Inspector

        [Tooltip("Stat this modifier changes.")]
        public StatDefinition stat;

        [Tooltip("Flat adds to the base, PercentAdd sums with other additive percents, PercentMult multiplies the result.")]
        public ModifierType type;

        [Tooltip("Amount of the change. Percent values use 0.25 for 25%.")]
        public float value;

        #endregion

        #region Public API

        public StatModifier(StatDefinition stat, ModifierType type, float value)
        {
            this.stat = stat;
            this.type = type;
            this.value = value;
        }

        #endregion
    }
}
