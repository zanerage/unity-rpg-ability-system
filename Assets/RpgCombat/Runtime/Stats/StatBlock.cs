using System;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Stats/Stat Block", fileName = "StatBlock")]
    public sealed class StatBlock : ScriptableObject
    {
        #region Types

        [Serializable]
        public struct Entry
        {
            [Tooltip("Stat that receives the base value.")]
            public StatDefinition stat;

            [Tooltip("Base value before any modifiers.")]
            public float value;

            public Entry(StatDefinition stat, float value)
            {
                this.stat = stat;
                this.value = value;
            }
        }

        #endregion

        #region Inspector

        [Header("Base Values")]
        [SerializeField, Tooltip("Base stat values shared by every entity that uses this block.")]
        internal List<Entry> entries = new List<Entry>();

        #endregion

        #region Properties

        public IReadOnlyList<Entry> Entries => entries;

        #endregion
    }
}
