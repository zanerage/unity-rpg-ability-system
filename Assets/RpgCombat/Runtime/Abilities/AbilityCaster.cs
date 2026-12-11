using System;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CombatEntity))]
    public sealed class AbilityCaster : MonoBehaviour
    {
        #region Inspector

        [Header("Loadout")]
        [SerializeField, Tooltip("Abilities granted on start, in slot order.")]
        internal List<AbilityDefinition> startingAbilities = new List<AbilityDefinition>();

        #endregion

        #region State

        private readonly List<AbilitySlot> slots = new List<AbilitySlot>();
        private CombatEntity entity;
        private AbilitySlot activeSlot;
        private AbilityCastContext activeContext;
        private float castTimer;
        private bool isInitialized;

        #endregion

        #region Events

        public event Action<AbilitySlot> CastStarted;
        public event Action<AbilitySlot> CastCompleted;
        public event Action<AbilitySlot> CastInterrupted;

        #endregion

        #region Properties

        public IReadOnlyList<AbilitySlot> Slots => slots;
        public CombatEntity Entity => entity;
        public bool IsCasting => activeSlot != null;
        public AbilityDefinition CurrentAbility => activeSlot != null ? activeSlot.Definition : null;
        public float CastProgress => activeSlot != null && activeSlot.Definition.CastTime > 0f ? Mathf.Clamp01(castTimer / activeSlot.Definition.CastTime) : 0f;

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            Initialize();
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (entity != null)
            {
                entity.Died -= OnDied;
            }
        }

        #endregion

        #region Public API

        public void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            entity = GetComponent<CombatEntity>();
            entity.Initialize();
            entity.Died += OnDied;
            isInitialized = true;

            for (int i = 0; i < startingAbilities.Count; i++)
            {
                Grant(startingAbilities[i]);
            }
        }

        public AbilitySlot Grant(AbilityDefinition definition)
        {
            if (definition == null)
            {
                return null;
            }

            AbilitySlot slot = new AbilitySlot(definition);
            slots.Add(slot);
            return slot;
        }

        public CastResult CanCast(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= slots.Count)
            {
                return CastResult.InvalidSlot;
            }

            if (!entity.IsAlive)
            {
                return CastResult.Dead;
            }

            if (IsCasting)
            {
                return CastResult.Busy;
            }

            AbilitySlot slot = slots[slotIndex];

            if (!slot.IsReady)
            {
                return CastResult.OnCooldown;
            }

            if (entity.Mana.Current < slot.Definition.ManaCost)
            {
                return CastResult.NotEnoughMana;
            }

            return IsBlocked(slot.Definition) ? CastResult.Blocked : CastResult.Success;
        }

        public CastResult TryCast(int slotIndex, Vector3 aimPoint, CombatEntity explicitTarget = null)
        {
            CastResult result = CanCast(slotIndex);

            if (result != CastResult.Success)
            {
                return result;
            }

            AbilitySlot slot = slots[slotIndex];
            Vector3 direction = aimPoint - entity.Position;
            direction.y = 0f;
            direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : transform.forward;

            activeSlot = slot;
            activeContext = new AbilityCastContext(entity, slot.Definition, aimPoint, direction, explicitTarget);
            castTimer = 0f;
            CastStarted?.Invoke(slot);

            if (slot.Definition.CastTime <= 0f)
            {
                Execute();
            }

            return CastResult.Success;
        }

        public void Tick(float deltaTime)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].Tick(deltaTime);
            }

            if (activeSlot == null)
            {
                return;
            }

            if (IsBlocked(activeSlot.Definition))
            {
                Interrupt();
                return;
            }

            castTimer += deltaTime;

            if (castTimer >= activeSlot.Definition.CastTime)
            {
                Execute();
            }
        }

        public void Interrupt()
        {
            if (activeSlot == null)
            {
                return;
            }

            AbilitySlot slot = activeSlot;
            activeSlot = null;
            CastInterrupted?.Invoke(slot);
        }

        public float GetCooldown(AbilityDefinition definition)
        {
            CombatSettings settings = entity.Settings;
            float reduction = Mathf.Clamp(entity.Stats.GetValue(settings.CooldownReduction), 0f, settings.MaxCooldownReduction);
            return definition.Cooldown * (1f - reduction);
        }

        #endregion

        #region Private Methods

        private void Execute()
        {
            AbilitySlot slot = activeSlot;
            AbilityCastContext context = activeContext;
            AbilityDefinition definition = slot.Definition;
            activeSlot = null;

            if (entity.Mana.Current < definition.ManaCost)
            {
                CastInterrupted?.Invoke(slot);
                return;
            }

            entity.Mana.Drain(definition.ManaCost);
            slot.StartCooldown(GetCooldown(definition));
            definition.ApplySelfEffects(entity);

            if (definition.Delivery != null)
            {
                definition.Delivery.Deliver(context);
            }

            CombatEvents.RaiseAbilityExecuted(context);
            CastCompleted?.Invoke(slot);
        }

        private bool IsBlocked(AbilityDefinition definition)
        {
            return entity.Tags.HasAny(definition.BlockedByTags);
        }

        private void OnDied(CombatEntity dead, CombatEntity killer)
        {
            Interrupt();
        }

        #endregion
    }
}
