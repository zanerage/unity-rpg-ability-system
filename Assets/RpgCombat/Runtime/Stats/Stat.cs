using System;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    public sealed class Stat
    {
        #region State

        private struct Entry
        {
            public ModifierType Type;
            public float Value;
            public object Source;
        }

        private readonly List<Entry> entries = new List<Entry>();
        private float baseValue;
        private float cachedValue;
        private bool isDirty = true;

        #endregion

        #region Events

        public event Action<Stat> Changed;

        #endregion

        #region Properties

        public StatDefinition Definition { get; }
        public int ModifierCount => entries.Count;

        public float BaseValue
        {
            get => baseValue;
            set
            {
                if (Mathf.Approximately(baseValue, value))
                {
                    return;
                }

                baseValue = value;
                MarkDirty();
            }
        }

        public float Value
        {
            get
            {
                if (isDirty)
                {
                    Recalculate();
                }

                return cachedValue;
            }
        }

        #endregion

        #region Public API

        public Stat(StatDefinition definition, float baseValue)
        {
            Definition = definition;
            this.baseValue = baseValue;
        }

        public void AddModifier(ModifierType type, float value, object source)
        {
            entries.Add(new Entry { Type = type, Value = value, Source = source });
            MarkDirty();
        }

        public int RemoveModifiersFromSource(object source)
        {
            int removed = entries.RemoveAll(entry => ReferenceEquals(entry.Source, source));

            if (removed > 0)
            {
                MarkDirty();
            }

            return removed;
        }

        #endregion

        #region Private Methods

        private void Recalculate()
        {
            float flat = 0f;
            float percentAdd = 0f;
            float percentMult = 1f;

            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];

                switch (entry.Type)
                {
                    case ModifierType.Flat:
                        flat += entry.Value;
                        break;
                    case ModifierType.PercentAdd:
                        percentAdd += entry.Value;
                        break;
                    case ModifierType.PercentMult:
                        percentMult *= 1f + entry.Value;
                        break;
                }
            }

            float value = (baseValue + flat) * (1f + percentAdd) * percentMult;
            cachedValue = Definition != null ? Definition.Clamp(value) : value;
            isDirty = false;
        }

        private void MarkDirty()
        {
            isDirty = true;
            Changed?.Invoke(this);
        }

        #endregion
    }
}
