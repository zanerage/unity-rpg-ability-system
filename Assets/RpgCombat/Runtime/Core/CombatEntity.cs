using System;
using UnityEngine;

namespace RpgCombat
{
    [DisallowMultipleComponent]
    public sealed class CombatEntity : MonoBehaviour
    {
        #region Inspector

        [Header("Identity")]
        [SerializeField, Tooltip("Name shown in the combat log and on health bars.")]
        internal string displayName = "Entity";

        [SerializeField, Tooltip("Side this entity fights for. Different factions are hostile.")]
        internal Faction faction = Faction.Enemy;

        [SerializeField, Min(0f), Tooltip("Body radius used by area, cone and projectile hit checks.")]
        internal float bodyRadius = 0.5f;

        [Header("Data")]
        [SerializeField, Tooltip("Shared formulas and well-known stats.")]
        internal CombatSettings settings;

        [SerializeField, Tooltip("Base stat values for this entity.")]
        internal StatBlock baseStats;

        #endregion

        #region State

        private bool isInitialized;

        #endregion

        #region Events

        public event Action<DamageEvent> Damaged;
        public event Action<HealEvent> Healed;
        public event Action<CombatEntity, CombatEntity> Died;
        public event Action<CombatEntity> Revived;
        public event Action<Vector3> Pushed;

        #endregion

        #region Properties

        public string DisplayName => displayName;
        public Faction Faction => faction;
        public float BodyRadius => bodyRadius;
        public CombatSettings Settings => settings;
        public StatSheet Stats { get; private set; }
        public TagContainer Tags { get; private set; }
        public Vital Health { get; private set; }
        public Vital Mana { get; private set; }
        public StatusEffectController StatusEffects { get; private set; }
        public bool IsAlive { get; private set; }
        public Vector3 Position => transform.position;

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            if (isInitialized)
            {
                CombatRegistry.Register(this);
            }
        }

        private void OnDisable()
        {
            CombatRegistry.Unregister(this);
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }

        #endregion

        #region Public API

        public void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            Stats = new StatSheet(baseStats);
            Tags = new TagContainer();
            Health = new Vital(Stats.Get(settings.MaxHealth));
            Mana = new Vital(Stats.Get(settings.MaxMana));
            StatusEffects = new StatusEffectController(this);
            IsAlive = true;
            isInitialized = true;
            CombatRegistry.Register(this);
        }

        public void Tick(float deltaTime)
        {
            if (!IsAlive)
            {
                return;
            }

            Health.Restore(Stats.GetValue(settings.HealthRegen) * deltaTime);
            Mana.Restore(Stats.GetValue(settings.ManaRegen) * deltaTime);
            StatusEffects.Tick(deltaTime);
        }

        public bool IsHostileTo(CombatEntity other)
        {
            return other != null && other.faction != faction;
        }

        public DamageResult TakeDamage(float rawAmount, DamageType type, CombatEntity source, AbilityDefinition ability = null, bool canCrit = true)
        {
            if (!IsAlive)
            {
                return default;
            }

            StatSheet attackerStats = source != null ? source.Stats : null;
            DamageResult result = DamageCalculator.Calculate(rawAmount, type, attackerStats, Stats, settings, CombatRandom.Source, canCrit);

            if (result.Amount <= 0f)
            {
                return result;
            }

            Health.Drain(result.Amount);
            bool isLethal = Health.IsEmpty;
            DamageEvent damageEvent = new DamageEvent(source, this, ability, result, isLethal);
            Damaged?.Invoke(damageEvent);
            CombatEvents.RaiseDamage(damageEvent);

            if (isLethal)
            {
                Die(source);
            }

            return result;
        }

        public float Heal(float amount, CombatEntity source)
        {
            if (!IsAlive)
            {
                return 0f;
            }

            float restored = Health.Restore(amount);

            if (restored > 0f)
            {
                HealEvent healEvent = new HealEvent(source, this, restored);
                Healed?.Invoke(healEvent);
                CombatEvents.RaiseHeal(healEvent);
            }

            return restored;
        }

        public void Push(Vector3 impulse)
        {
            if (IsAlive)
            {
                Pushed?.Invoke(impulse);
            }
        }

        public void Kill(CombatEntity killer = null)
        {
            if (!IsAlive)
            {
                return;
            }

            Health.Drain(Health.Current);
            Die(killer);
        }

        public void Revive()
        {
            StatusEffects.Clear();
            IsAlive = true;
            Health.Fill();
            Mana.Fill();
            Revived?.Invoke(this);
        }

        #endregion

        #region Private Methods

        private void Die(CombatEntity killer)
        {
            IsAlive = false;
            StatusEffects.Clear();
            Died?.Invoke(this, killer);
            CombatEvents.RaiseDeath(this, killer);
        }

        #endregion
    }
}
