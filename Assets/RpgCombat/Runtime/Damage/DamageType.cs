using UnityEngine;

namespace RpgCombat
{
    public enum MitigationMode
    {
        None,
        Armor,
        Resistance
    }

    [CreateAssetMenu(menuName = "RPG Combat/Damage/Damage Type", fileName = "DamageType")]
    public sealed class DamageType : ScriptableObject
    {
        #region Inspector

        [Header("Identity")]
        [SerializeField, Tooltip("Name shown in the combat log.")]
        internal string displayName = "Damage";

        [SerializeField, Tooltip("Color used for floating numbers and log entries.")]
        internal Color color = Color.white;

        [Header("Mitigation")]
        [SerializeField, Tooltip("How the defender reduces this damage.")]
        internal MitigationMode mitigation = MitigationMode.Armor;

        [SerializeField, Tooltip("Stat read as a 0 to 1 resistance when the mode is Resistance.")]
        internal StatDefinition resistanceStat;

        #endregion

        #region Properties

        public string DisplayName => displayName;
        public Color Color => color;
        public MitigationMode Mitigation => mitigation;
        public StatDefinition ResistanceStat => resistanceStat;

        #endregion
    }
}
