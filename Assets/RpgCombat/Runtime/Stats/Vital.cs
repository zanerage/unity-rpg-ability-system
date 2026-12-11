using System;
using UnityEngine;

namespace RpgCombat
{
    public sealed class Vital
    {
        #region State

        private readonly Stat maxStat;
        private float current;

        #endregion

        #region Events

        public event Action<Vital, float> Changed;

        #endregion

        #region Properties

        public float Current => current;
        public float Max => maxStat.Value;
        public float Normalized => Max > 0f ? Mathf.Clamp01(current / Max) : 0f;
        public bool IsEmpty => current <= 0f;
        public bool IsFull => current >= Max;

        #endregion

        #region Public API

        public Vital(Stat maxStat)
        {
            this.maxStat = maxStat;
            current = maxStat.Value;
            maxStat.Changed += OnMaxChanged;
        }

        public float Restore(float amount)
        {
            if (amount <= 0f)
            {
                return 0f;
            }

            return Set(Mathf.Min(current + amount, Max));
        }

        public float Drain(float amount)
        {
            if (amount <= 0f)
            {
                return 0f;
            }

            return -Set(Mathf.Max(current - amount, 0f));
        }

        public void Fill()
        {
            Set(Max);
        }

        #endregion

        #region Private Methods

        private float Set(float value)
        {
            float delta = value - current;

            if (Mathf.Approximately(delta, 0f))
            {
                return 0f;
            }

            current = value;
            Changed?.Invoke(this, delta);
            return delta;
        }

        private void OnMaxChanged(Stat stat)
        {
            if (current > Max)
            {
                Set(Max);
            }
        }

        #endregion
    }
}
