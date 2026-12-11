using System;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat.Demo
{
    [CreateAssetMenu(menuName = "RPG Combat/Demo/Wave", fileName = "Wave")]
    public sealed class WaveDefinition : ScriptableObject
    {
        #region Types

        [Serializable]
        public struct Entry
        {
            [Tooltip("Enemy prefab to spawn.")]
            public CombatEntity prefab;

            [Min(1), Tooltip("How many of this enemy to spawn.")]
            public int count;

            public Entry(CombatEntity prefab, int count)
            {
                this.prefab = prefab;
                this.count = count;
            }
        }

        #endregion

        #region Inspector

        [Header("Identity")]
        [SerializeField, Tooltip("Name shown on the wave banner.")]
        internal string displayName = "Wave";

        [Header("Enemies")]
        [SerializeField, Tooltip("Enemies spawned when the wave starts.")]
        internal List<Entry> entries = new List<Entry>();

        #endregion

        #region Properties

        public string DisplayName => displayName;
        public IReadOnlyList<Entry> Entries => entries;

        #endregion
    }
}
