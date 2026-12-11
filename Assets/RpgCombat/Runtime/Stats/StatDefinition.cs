using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Stats/Stat Definition", fileName = "Stat")]
    public sealed class StatDefinition : ScriptableObject
    {
        #region Inspector

        [Header("Identity")]
        [SerializeField, Tooltip("Name shown in UI and debug tools.")]
        internal string displayName = "Stat";

        [SerializeField, Tooltip("Show the value as a percentage in UI and debug tools.")]
        internal bool isPercent;

        [Header("Range")]
        [SerializeField, Tooltip("Base value used when a stat block does not list this stat.")]
        internal float defaultValue;

        [SerializeField, Tooltip("Lowest value the stat can reach after modifiers.")]
        internal float minValue;

        [SerializeField, Tooltip("Highest value the stat can reach after modifiers.")]
        internal float maxValue = 999999f;

        #endregion

        #region Properties

        public string DisplayName => displayName;
        public bool IsPercent => isPercent;
        public float DefaultValue => defaultValue;
        public float MinValue => minValue;
        public float MaxValue => maxValue;

        #endregion

        #region Public API

        public float Clamp(float value)
        {
            return Mathf.Clamp(value, minValue, maxValue);
        }

        public string Format(float value)
        {
            return isPercent ? $"{value * 100f:0.#}%" : $"{value:0.#}";
        }

        #endregion
    }
}
