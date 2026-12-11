using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class HudController : MonoBehaviour
    {
        #region Types

        private sealed class AbilityView
        {
            public AbilitySlot Slot;
            public VisualElement Frame;
            public VisualElement Cooldown;
            public Label Timer;
            public int ShownTenths = -1;
        }

        private sealed class StatusView
        {
            public VisualElement Chip;
            public Label Text;
            public int ShownSeconds = -1;
            public int ShownStacks = -1;
        }

        #endregion

        #region Inspector

        [Header("Scene")]
        [SerializeField, Tooltip("Player entity shown on the HUD.")]
        internal CombatEntity player;

        [SerializeField, Tooltip("Wave director that drives the banner and wave label.")]
        internal ArenaDirector director;

        [Header("Data")]
        [SerializeField, Tooltip("Bindings used to label the ability buttons.")]
        internal PlayerBindings bindings;

        [Header("Banner")]
        [SerializeField, Min(0.1f), Tooltip("Seconds a banner stays on screen.")]
        internal float bannerDuration = 2f;

        [Header("Combat Log")]
        [SerializeField, Min(1), Tooltip("Number of lines kept in the combat log.")]
        internal int logCapacity = 8;

        #endregion

        #region State

        private readonly List<AbilityView> abilityViews = new List<AbilityView>();
        private readonly Dictionary<ActiveStatusEffect, StatusView> statusViews = new Dictionary<ActiveStatusEffect, StatusView>();
        private readonly List<ActiveStatusEffect> staleStatuses = new List<ActiveStatusEffect>();
        private AbilityCaster caster;
        private VisualElement healthFill;
        private VisualElement manaFill;
        private VisualElement castBar;
        private VisualElement castFill;
        private VisualElement statusRow;
        private VisualElement logContainer;
        private Label healthLabel;
        private Label manaLabel;
        private Label castLabel;
        private Label waveLabel;
        private Label enemyLabel;
        private Label banner;
        private Coroutine bannerRoutine;
        private int shownHealth = -1;
        private int shownMana = -1;
        private int shownEnemies = -1;

        #endregion

        #region Unity Callbacks

        private void Start()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            healthFill = root.Q<VisualElement>("health-fill");
            manaFill = root.Q<VisualElement>("mana-fill");
            castBar = root.Q<VisualElement>("cast-bar");
            castFill = root.Q<VisualElement>("cast-fill");
            statusRow = root.Q<VisualElement>("status-row");
            logContainer = root.Q<VisualElement>("combat-log");
            healthLabel = root.Q<Label>("health-label");
            manaLabel = root.Q<Label>("mana-label");
            castLabel = root.Q<Label>("cast-label");
            waveLabel = root.Q<Label>("wave-label");
            enemyLabel = root.Q<Label>("enemy-label");
            banner = root.Q<Label>("banner");
            caster = player.GetComponent<AbilityCaster>();
            BuildAbilityBar(root.Q<VisualElement>("ability-bar"));
            Subscribe();
        }

        private void OnDestroy()
        {
            CombatEvents.DamageDealt -= OnDamageDealt;
            CombatEvents.HealingDone -= OnHealingDone;
            CombatEvents.StatusApplied -= OnStatusApplied;
            CombatEvents.EntityDied -= OnEntityDied;

            if (director != null)
            {
                director.WaveStarted -= OnWaveStarted;
                director.WaveCleared -= OnWaveCleared;
                director.PlayerDefeated -= OnPlayerDefeated;
            }
        }

        private void Update()
        {
            if (healthFill == null)
            {
                return;
            }

            UpdateVitals();
            UpdateCastBar();
            UpdateAbilities();
            UpdateStatuses();
            UpdateEnemyCount();
        }

        #endregion

        #region Setup

        private void Subscribe()
        {
            CombatEvents.DamageDealt += OnDamageDealt;
            CombatEvents.HealingDone += OnHealingDone;
            CombatEvents.StatusApplied += OnStatusApplied;
            CombatEvents.EntityDied += OnEntityDied;

            if (director != null)
            {
                director.WaveStarted += OnWaveStarted;
                director.WaveCleared += OnWaveCleared;
                director.PlayerDefeated += OnPlayerDefeated;
            }
        }

        private void BuildAbilityBar(VisualElement bar)
        {
            IReadOnlyList<AbilitySlot> slots = caster.Slots;

            for (int i = 0; i < slots.Count; i++)
            {
                AbilityDefinition definition = slots[i].Definition;
                VisualElement holder = new VisualElement();
                holder.AddToClassList("ability");

                VisualElement frame = new VisualElement();
                frame.AddToClassList("ability-slot");

                VisualElement tint = new VisualElement();
                tint.AddToClassList("ability-tint");
                tint.style.backgroundColor = definition.ThemeColor;

                Label glyph = CreateLabel(definition.Glyph, "ability-glyph");
                VisualElement cooldown = new VisualElement();
                cooldown.AddToClassList("ability-cooldown");
                Label timer = CreateLabel(string.Empty, "ability-timer");
                string keyText = i < bindings.Abilities.Count ? bindings.Abilities[i].label : string.Empty;
                Label key = CreateLabel(keyText, "ability-key");
                string costText = definition.ManaCost > 0f ? definition.ManaCost.ToString("0") : string.Empty;
                Label cost = CreateLabel(costText, "ability-cost");

                frame.Add(tint);
                frame.Add(glyph);
                frame.Add(cooldown);
                frame.Add(timer);
                frame.Add(key);
                frame.Add(cost);
                holder.Add(frame);
                holder.Add(CreateLabel(definition.DisplayName, "ability-name"));
                bar.Add(holder);
                abilityViews.Add(new AbilityView { Slot = slots[i], Frame = frame, Cooldown = cooldown, Timer = timer });
            }
        }

        private static Label CreateLabel(string text, string className)
        {
            Label label = new Label(text);
            label.pickingMode = PickingMode.Ignore;
            label.AddToClassList(className);
            return label;
        }

        #endregion

        #region Per Frame

        private void UpdateVitals()
        {
            healthFill.style.width = Length.Percent(player.Health.Normalized * 100f);
            manaFill.style.width = Length.Percent(player.Mana.Normalized * 100f);
            int health = Mathf.CeilToInt(player.Health.Current);
            int mana = Mathf.FloorToInt(player.Mana.Current);

            if (health != shownHealth)
            {
                shownHealth = health;
                healthLabel.text = $"{health} / {Mathf.RoundToInt(player.Health.Max)}";
            }

            if (mana != shownMana)
            {
                shownMana = mana;
                manaLabel.text = $"{mana} / {Mathf.RoundToInt(player.Mana.Max)}";
            }
        }

        private void UpdateCastBar()
        {
            bool isCasting = caster.IsCasting && caster.CurrentAbility.CastTime > 0f;
            castBar.EnableInClassList("cast-bar--visible", isCasting);

            if (isCasting)
            {
                castFill.style.width = Length.Percent(caster.CastProgress * 100f);
                castLabel.text = caster.CurrentAbility.DisplayName;
            }
        }

        private void UpdateAbilities()
        {
            for (int i = 0; i < abilityViews.Count; i++)
            {
                AbilityView view = abilityViews[i];
                AbilitySlot slot = view.Slot;
                view.Cooldown.style.height = Length.Percent(slot.CooldownNormalized * 100f);
                int tenths = slot.CooldownRemaining > 0.05f ? Mathf.CeilToInt(slot.CooldownRemaining * 10f) : 0;

                if (tenths != view.ShownTenths)
                {
                    view.ShownTenths = tenths;
                    view.Timer.text = tenths > 0 ? (tenths / 10f).ToString("0.0") : string.Empty;
                }

                bool locked = player.Mana.Current < slot.Definition.ManaCost || player.Tags.HasAny(slot.Definition.BlockedByTags);
                view.Frame.EnableInClassList("ability-slot--locked", locked);
                view.Frame.EnableInClassList("ability-slot--cooling", tenths > 0);
                view.Frame.EnableInClassList("ability-slot--casting", caster.CurrentAbility == slot.Definition);
            }
        }

        private void UpdateStatuses()
        {
            IReadOnlyList<ActiveStatusEffect> active = player.StatusEffects.Active;

            for (int i = 0; i < active.Count; i++)
            {
                ActiveStatusEffect effect = active[i];

                if (!statusViews.TryGetValue(effect, out StatusView view))
                {
                    view = CreateStatusView(effect);
                    statusViews.Add(effect, view);
                }

                int seconds = Mathf.CeilToInt(effect.Remaining);

                if (seconds != view.ShownSeconds || effect.Stacks != view.ShownStacks)
                {
                    view.ShownSeconds = seconds;
                    view.ShownStacks = effect.Stacks;
                    string stacks = effect.Stacks > 1 ? $" x{effect.Stacks}" : string.Empty;
                    view.Text.text = $"{effect.Definition.DisplayName}{stacks}  {seconds}s";
                }
            }

            if (statusViews.Count == active.Count)
            {
                return;
            }

            staleStatuses.Clear();

            foreach (ActiveStatusEffect effect in statusViews.Keys)
            {
                if (player.StatusEffects.Find(effect.Definition) != effect)
                {
                    staleStatuses.Add(effect);
                }
            }

            for (int i = 0; i < staleStatuses.Count; i++)
            {
                statusViews[staleStatuses[i]].Chip.RemoveFromHierarchy();
                statusViews.Remove(staleStatuses[i]);
            }
        }

        private StatusView CreateStatusView(ActiveStatusEffect effect)
        {
            VisualElement chip = new VisualElement();
            chip.AddToClassList("status-chip");
            Color color = effect.Definition.Color;
            chip.style.borderLeftColor = color;
            chip.style.borderRightColor = color;
            chip.style.borderTopColor = color;
            chip.style.borderBottomColor = color;
            Label text = CreateLabel(string.Empty, "status-text");
            text.style.color = color;
            chip.Add(text);
            statusRow.Add(chip);
            return new StatusView { Chip = chip, Text = text };
        }

        private void UpdateEnemyCount()
        {
            if (director == null || director.AliveEnemies == shownEnemies)
            {
                return;
            }

            shownEnemies = director.AliveEnemies;
            enemyLabel.text = shownEnemies > 0 ? $"{shownEnemies} enemies left" : string.Empty;
        }

        #endregion

        #region Event Handlers

        private void OnWaveStarted(int number, WaveDefinition wave)
        {
            waveLabel.text = $"WAVE {number}";
            ShowBanner($"WAVE {number}\n<size=20>{wave.DisplayName}</size>", new Color(0.95f, 0.86f, 0.62f));
        }

        private void OnWaveCleared(int number)
        {
            Log($"<color=#C4964E>Wave {number} cleared.</color>");
        }

        private void OnPlayerDefeated()
        {
            ShowBanner("DEFEATED", new Color(0.86f, 0.3f, 0.28f));
        }

        private void OnDamageDealt(DamageEvent damageEvent)
        {
            if (damageEvent.Source != player && damageEvent.Target != player)
            {
                return;
            }

            DamageResult result = damageEvent.Result;
            string via = damageEvent.Ability != null ? $" with {damageEvent.Ability.DisplayName}" : string.Empty;
            string typeName = result.Type != null ? result.Type.DisplayName.ToLowerInvariant() : "damage";
            string hex = ColorUtility.ToHtmlStringRGB(result.Type != null ? result.Type.Color : Color.white);
            string crit = result.IsCritical ? " <b>CRIT</b>" : string.Empty;
            string amount = $"<color=#{hex}>{Mathf.RoundToInt(result.Amount)} {typeName}</color>{crit}";
            string targetName = damageEvent.Target.DisplayName;
            Log(damageEvent.Source != null ? $"{damageEvent.Source.DisplayName} hits {targetName}{via} for {amount}" : $"{targetName} takes {amount}");
        }

        private void OnHealingDone(HealEvent healEvent)
        {
            if (healEvent.Target == player)
            {
                Log($"{player.DisplayName} recovers <color=#6FD08C>{Mathf.RoundToInt(healEvent.Amount)} health</color>");
            }
        }

        private void OnStatusApplied(CombatEntity target, ActiveStatusEffect effect)
        {
            if (target != player && effect.Source != player)
            {
                return;
            }

            string hex = ColorUtility.ToHtmlStringRGB(effect.Definition.Color);
            Log($"{target.DisplayName} gains <color=#{hex}>{effect.Definition.DisplayName}</color>");
        }

        private void OnEntityDied(CombatEntity entity, CombatEntity killer)
        {
            Log($"<color=#9A958A>{entity.DisplayName} dies.</color>");
        }

        #endregion

        #region Private Methods

        private void Log(string message)
        {
            Label line = CreateLabel(message, "log-line");
            logContainer.Add(line);

            while (logContainer.childCount > logCapacity)
            {
                logContainer.RemoveAt(0);
            }
        }

        private void ShowBanner(string text, Color color)
        {
            if (bannerRoutine != null)
            {
                StopCoroutine(bannerRoutine);
            }

            banner.text = text;
            banner.style.color = color;
            bannerRoutine = StartCoroutine(BannerRoutine());
        }

        private IEnumerator BannerRoutine()
        {
            banner.AddToClassList("banner--visible");
            yield return new WaitForSeconds(bannerDuration);
            banner.RemoveFromClassList("banner--visible");
            bannerRoutine = null;
        }

        #endregion
    }
}
