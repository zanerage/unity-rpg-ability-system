using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Abilities/Ability", fileName = "Ability")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        #region Inspector

        [Header("Identity")]
        [SerializeField, Tooltip("Name shown on the ability bar and in the combat log.")]
        internal string displayName = "Ability";

        [SerializeField, TextArea, Tooltip("Short description for tooltips.")]
        internal string description;

        [SerializeField, Tooltip("One or two letters drawn on the ability button.")]
        internal string glyph = "A";

        [SerializeField, Tooltip("Color used for the button, projectiles and area effects.")]
        internal Color themeColor = Color.white;

        [Header("Cost")]
        [SerializeField, Min(0f), Tooltip("Seconds before the ability can be used again.")]
        internal float cooldown = 1f;

        [SerializeField, Min(0f), Tooltip("Mana spent when the cast completes.")]
        internal float manaCost;

        [SerializeField, Min(0f), Tooltip("Seconds of channeling before the ability fires. Zero is instant.")]
        internal float castTime;

        [SerializeField, Tooltip("Can the caster keep moving during the cast time?")]
        internal bool canMoveWhileCasting;

        [Header("Targeting")]
        [SerializeField, Min(0f), Tooltip("Longest distance the ability reaches.")]
        internal float range = 5f;

        [SerializeField, Tooltip("How the ability finds and reaches its targets.")]
        internal AbilityDelivery delivery;

        [Header("Effects")]
        [SerializeField, Tooltip("Actions run on every target the delivery finds.")]
        internal List<EffectAction> targetEffects = new List<EffectAction>();

        [SerializeField, Tooltip("Actions run on the caster when the ability fires.")]
        internal List<EffectAction> selfEffects = new List<EffectAction>();

        [Header("Rules")]
        [SerializeField, Tooltip("The ability cannot start, and its cast is interrupted, while the caster has any of these tags.")]
        internal List<GameplayTag> blockedByTags = new List<GameplayTag>();

        #endregion

        #region Properties

        public string DisplayName => displayName;
        public string Description => description;
        public string Glyph => glyph;
        public Color ThemeColor => themeColor;
        public float Cooldown => cooldown;
        public float ManaCost => manaCost;
        public float CastTime => castTime;
        public bool CanMoveWhileCasting => canMoveWhileCasting;
        public float Range => range;
        public AbilityDelivery Delivery => delivery;
        public IReadOnlyList<EffectAction> TargetEffects => targetEffects;
        public IReadOnlyList<EffectAction> SelfEffects => selfEffects;
        public IReadOnlyList<GameplayTag> BlockedByTags => blockedByTags;

        #endregion

        #region Public API

        public void ApplyTargetEffects(CombatEntity caster, CombatEntity target, Vector3 origin)
        {
            Run(targetEffects, new EffectContext(caster, target, this, origin));
        }

        public void ApplySelfEffects(CombatEntity caster)
        {
            Run(selfEffects, new EffectContext(caster, caster, this, caster.Position));
        }

        #endregion

        #region Private Methods

        private static void Run(List<EffectAction> actions, in EffectContext context)
        {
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
