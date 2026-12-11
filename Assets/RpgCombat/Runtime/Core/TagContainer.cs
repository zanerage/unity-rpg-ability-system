using System;
using System.Collections.Generic;

namespace RpgCombat
{
    public sealed class TagContainer
    {
        #region State

        private readonly Dictionary<GameplayTag, int> counts = new Dictionary<GameplayTag, int>();

        #endregion

        #region Events

        public event Action Changed;

        #endregion

        #region Properties

        public IReadOnlyCollection<GameplayTag> Active => counts.Keys;

        #endregion

        #region Public API

        public void Add(GameplayTag tag)
        {
            if (tag == null)
            {
                return;
            }

            counts.TryGetValue(tag, out int count);
            counts[tag] = count + 1;

            if (count == 0)
            {
                Changed?.Invoke();
            }
        }

        public void Remove(GameplayTag tag)
        {
            if (tag == null || !counts.TryGetValue(tag, out int count))
            {
                return;
            }

            if (count > 1)
            {
                counts[tag] = count - 1;
                return;
            }

            counts.Remove(tag);
            Changed?.Invoke();
        }

        public bool Has(GameplayTag tag)
        {
            return tag != null && counts.ContainsKey(tag);
        }

        public bool HasAny(IReadOnlyList<GameplayTag> tags)
        {
            if (tags == null)
            {
                return false;
            }

            for (int i = 0; i < tags.Count; i++)
            {
                if (Has(tags[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public void Clear()
        {
            if (counts.Count == 0)
            {
                return;
            }

            counts.Clear();
            Changed?.Invoke();
        }

        #endregion
    }
}
