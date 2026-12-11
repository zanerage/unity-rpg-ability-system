using System;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    public sealed class ActiveStatusEffect
    {
        #region Properties

        public StatusEffectDefinition Definition { get; }
        public CombatEntity Source { get; internal set; }
        public int Stacks { get; internal set; }
        public float Remaining { get; internal set; }
        public float NormalizedRemaining => Definition.Duration > 0f ? Mathf.Clamp01(Remaining / Definition.Duration) : 0f;
        internal float TickTimer { get; set; }

        #endregion

        #region Public API

        public ActiveStatusEffect(StatusEffectDefinition definition, CombatEntity source, int stacks)
        {
            Definition = definition;
            Source = source;
            Stacks = stacks;
            Remaining = definition.Duration;
        }

        #endregion
    }

    public sealed class StatusEffectController
    {
        #region State

        private readonly CombatEntity owner;
        private readonly List<ActiveStatusEffect> active = new List<ActiveStatusEffect>();

        #endregion

        #region Events

        public event Action<ActiveStatusEffect> Applied;
        public event Action<ActiveStatusEffect> Refreshed;
        public event Action<ActiveStatusEffect> Removed;

        #endregion

        #region Properties

        public IReadOnlyList<ActiveStatusEffect> Active => active;

        #endregion

        #region Public API

        public StatusEffectController(CombatEntity owner)
        {
            this.owner = owner;
        }

        public ActiveStatusEffect Apply(StatusEffectDefinition definition, CombatEntity source, int stacks = 1)
        {
            if (definition == null || !owner.IsAlive)
            {
                return null;
            }

            ActiveStatusEffect existing = Find(definition);

            if (existing != null)
            {
                Refresh(existing, source, stacks);
                return existing;
            }

            ActiveStatusEffect effect = new ActiveStatusEffect(definition, source, Mathf.Clamp(stacks, 1, definition.MaxStacks));
            active.Add(effect);
            ApplyModifiers(effect);

            for (int i = 0; i < definition.GrantedTags.Count; i++)
            {
                owner.Tags.Add(definition.GrantedTags[i]);
            }

            Applied?.Invoke(effect);
            CombatEvents.RaiseStatusApplied(owner, effect);
            Run(definition.OnApply, effect, 1f);
            return effect;
        }

        public void Tick(float deltaTime)
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (i >= active.Count)
                {
                    continue;
                }

                ActiveStatusEffect effect = active[i];
                effect.Remaining -= deltaTime;
                float interval = effect.Definition.TickInterval;

                if (interval > 0f)
                {
                    effect.TickTimer += deltaTime;

                    while (effect.TickTimer >= interval)
                    {
                        effect.TickTimer -= interval;
                        Run(effect.Definition.OnTick, effect, effect.Stacks);

                        if (!owner.IsAlive)
                        {
                            return;
                        }
                    }
                }

                if (effect.Remaining <= 0f)
                {
                    Remove(effect, true);
                }
            }
        }

        public ActiveStatusEffect Find(StatusEffectDefinition definition)
        {
            for (int i = 0; i < active.Count; i++)
            {
                if (active[i].Definition == definition)
                {
                    return active[i];
                }
            }

            return null;
        }

        public bool Has(StatusEffectDefinition definition)
        {
            return Find(definition) != null;
        }

        public int GetStacks(StatusEffectDefinition definition)
        {
            ActiveStatusEffect effect = Find(definition);
            return effect != null ? effect.Stacks : 0;
        }

        public bool Remove(StatusEffectDefinition definition)
        {
            ActiveStatusEffect effect = Find(definition);

            if (effect == null)
            {
                return false;
            }

            Remove(effect, false);
            return true;
        }

        public int Dispel(bool debuffs)
        {
            int removed = 0;

            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (active[i].Definition.IsDebuff == debuffs)
                {
                    Remove(active[i], false);
                    removed++;
                }
            }

            return removed;
        }

        public void Clear()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Remove(active[i], false);
            }
        }

        #endregion

        #region Private Methods

        private void Refresh(ActiveStatusEffect effect, CombatEntity source, int stacks)
        {
            StatusEffectDefinition definition = effect.Definition;
            effect.Remaining = definition.Duration;

            if (source != null)
            {
                effect.Source = source;
            }

            if (definition.Stacking == StackingPolicy.Stack && effect.Stacks < definition.MaxStacks)
            {
                effect.Stacks = Mathf.Min(effect.Stacks + Mathf.Max(1, stacks), definition.MaxStacks);
                owner.Stats.RemoveModifiersFromSource(effect);
                ApplyModifiers(effect);
            }

            Refreshed?.Invoke(effect);
        }

        private void ApplyModifiers(ActiveStatusEffect effect)
        {
            IReadOnlyList<StatModifier> modifiers = effect.Definition.Modifiers;

            for (int i = 0; i < modifiers.Count; i++)
            {
                owner.Stats.AddModifier(modifiers[i], effect, effect.Stacks);
            }
        }

        private void Remove(ActiveStatusEffect effect, bool expired)
        {
            if (!active.Remove(effect))
            {
                return;
            }

            owner.Stats.RemoveModifiersFromSource(effect);
            IReadOnlyList<GameplayTag> tags = effect.Definition.GrantedTags;

            for (int i = 0; i < tags.Count; i++)
            {
                owner.Tags.Remove(tags[i]);
            }

            Removed?.Invoke(effect);
            CombatEvents.RaiseStatusRemoved(owner, effect);

            if (expired && owner.IsAlive)
            {
                Run(effect.Definition.OnExpire, effect, effect.Stacks);
            }
        }

        private void Run(IReadOnlyList<EffectAction> actions, ActiveStatusEffect effect, float magnitude)
        {
            if (actions.Count == 0)
            {
                return;
            }

            EffectContext context = new EffectContext(effect.Source, owner, null, owner.Position, magnitude);

            for (int i = 0; i < actions.Count; i++)
            {
                if (actions[i] != null)
                {
                    actions[i].Execute(context);
                }
            }
        }

        #endregion
    }
}
