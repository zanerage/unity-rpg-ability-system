using System;
using System.Collections.Generic;

namespace RpgCombat
{
    public sealed class StatSheet
    {
        #region State

        private readonly Dictionary<StatDefinition, Stat> stats = new Dictionary<StatDefinition, Stat>();

        #endregion

        #region Events

        public event Action<Stat> StatChanged;

        #endregion

        #region Properties

        public IReadOnlyCollection<Stat> All => stats.Values;

        #endregion

        #region Public API

        public StatSheet()
        {
        }

        public StatSheet(StatBlock block)
        {
            if (block == null)
            {
                return;
            }

            IReadOnlyList<StatBlock.Entry> entries = block.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                SetBase(entries[i].stat, entries[i].value);
            }
        }

        public Stat Get(StatDefinition definition)
        {
            if (definition == null)
            {
                return null;
            }

            if (!stats.TryGetValue(definition, out Stat stat))
            {
                stat = new Stat(definition, definition.DefaultValue);
                stat.Changed += OnStatChanged;
                stats.Add(definition, stat);
            }

            return stat;
        }

        public float GetValue(StatDefinition definition)
        {
            Stat stat = Get(definition);
            return stat != null ? stat.Value : 0f;
        }

        public void SetBase(StatDefinition definition, float value)
        {
            Stat stat = Get(definition);

            if (stat != null)
            {
                stat.BaseValue = value;
            }
        }

        public void AddModifier(StatModifier modifier, object source, float scale = 1f)
        {
            Stat stat = Get(modifier.stat);

            if (stat != null)
            {
                stat.AddModifier(modifier.type, modifier.value * scale, source);
            }
        }

        public void RemoveModifiersFromSource(object source)
        {
            foreach (Stat stat in stats.Values)
            {
                stat.RemoveModifiersFromSource(source);
            }
        }

        #endregion

        #region Private Methods

        private void OnStatChanged(Stat stat)
        {
            StatChanged?.Invoke(stat);
        }

        #endregion
    }
}
