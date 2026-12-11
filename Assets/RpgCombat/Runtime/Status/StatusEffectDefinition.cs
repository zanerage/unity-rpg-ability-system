using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    public enum StackingPolicy
    {
        Refresh,
        Stack
    }

    [CreateAssetMenu(menuName = "RPG Combat/Status/Status Effect", fileName = "StatusEffect")]
    public sealed class StatusEffectDefinition : ScriptableObject
    {
        #region Inspector

        [Header("Identity")]
        [SerializeField, Tooltip("Name shown on status chips and in the combat log.")]
        internal string displayName = "Status";

        [SerializeField, Tooltip("Color of the status chip.")]
        internal Color color = Color.white;

        [SerializeField, Tooltip("Harmful effects can be removed by cleanses, helpful ones by dispels.")]
        internal bool isDebuff = true;

        [Header("Timing")]
        [SerializeField, Min(0.1f), Tooltip("Seconds the effect lasts after it is applied or refreshed.")]
        internal float duration = 5f;

        [SerializeField, Min(0f), Tooltip("Seconds between periodic ticks. Zero disables ticking.")]
        internal float tickInterval;

        [Header("Stacking")]
        [SerializeField, Tooltip("Refresh only resets the duration. Stack also adds stacks up to the maximum.")]
        internal StackingPolicy stacking = StackingPolicy.Refresh;

        [SerializeField, Min(1), Tooltip("Highest number of stacks.")]
        internal int maxStacks = 1;

        [Header("While Active")]
        [SerializeField, Tooltip("Stat changes applied per stack while the effect is active.")]
        internal List<StatModifier> modifiers = new List<StatModifier>();

        [SerializeField, Tooltip("Tags granted while the effect is active.")]
        internal List<GameplayTag> grantedTags = new List<GameplayTag>();

        [Header("Triggers")]
        [SerializeField, Tooltip("Actions run once when the effect is first applied.")]
        internal List<EffectAction> onApply = new List<EffectAction>();

        [SerializeField, Tooltip("Actions run on every tick, scaled by the stack count.")]
        internal List<EffectAction> onTick = new List<EffectAction>();

        [SerializeField, Tooltip("Actions run when the effect runs out naturally.")]
        internal List<EffectAction> onExpire = new List<EffectAction>();

        #endregion

        #region Properties

        public string DisplayName => displayName;
        public Color Color => color;
        public bool IsDebuff => isDebuff;
        public float Duration => duration;
        public float TickInterval => tickInterval;
        public StackingPolicy Stacking => stacking;
        public int MaxStacks => maxStacks;
        public IReadOnlyList<StatModifier> Modifiers => modifiers;
        public IReadOnlyList<GameplayTag> GrantedTags => grantedTags;
        public IReadOnlyList<EffectAction> OnApply => onApply;
        public IReadOnlyList<EffectAction> OnTick => onTick;
        public IReadOnlyList<EffectAction> OnExpire => onExpire;

        #endregion
    }
}
