using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class WorldOverlay : MonoBehaviour
    {
        #region Types

        private sealed class BarView
        {
            public VisualElement Root;
            public VisualElement Fill;
            public VisualElement Statuses;
            public int ShownStatuses = -1;
        }

        private sealed class FloatingText
        {
            public Label Label;
            public Vector3 WorldPosition;
            public float Elapsed;
        }

        #endregion

        #region Inspector

        [Header("Scene")]
        [SerializeField, Tooltip("Camera used to project world positions. Falls back to the main camera.")]
        internal Camera worldCamera;

        [SerializeField, Tooltip("Entity that does not get a world health bar.")]
        internal CombatEntity player;

        [Header("Health Bars")]
        [SerializeField, Tooltip("Height above an entity's feet where its bar is drawn.")]
        internal float barHeight = 2.5f;

        [Header("Floating Text")]
        [SerializeField, Min(0.1f), Tooltip("Seconds a floating number stays visible.")]
        internal float textDuration = 0.9f;

        [SerializeField, Tooltip("Pixels a floating number rises over its lifetime.")]
        internal float textRise = 60f;

        [SerializeField, Tooltip("Height above an entity's feet where numbers appear.")]
        internal float textHeight = 2f;

        [SerializeField, Tooltip("Color of healing numbers.")]
        internal Color healColor = new Color(0.44f, 0.82f, 0.55f);

        #endregion

        #region State

        private readonly Dictionary<CombatEntity, BarView> bars = new Dictionary<CombatEntity, BarView>();
        private readonly List<CombatEntity> staleBars = new List<CombatEntity>();
        private readonly List<FloatingText> activeTexts = new List<FloatingText>();
        private readonly Stack<FloatingText> textPool = new Stack<FloatingText>();
        private VisualElement layer;

        #endregion

        #region Unity Callbacks

        private void Start()
        {
            layer = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("world-layer");

            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }

            CombatEvents.DamageDealt += OnDamageDealt;
            CombatEvents.HealingDone += OnHealingDone;
            CombatEvents.StatusApplied += OnStatusApplied;
        }

        private void OnDestroy()
        {
            CombatEvents.DamageDealt -= OnDamageDealt;
            CombatEvents.HealingDone -= OnHealingDone;
            CombatEvents.StatusApplied -= OnStatusApplied;
        }

        private void LateUpdate()
        {
            if (layer == null || layer.panel == null || worldCamera == null)
            {
                return;
            }

            UpdateBars();
            UpdateTexts();
        }

        #endregion

        #region Health Bars

        private void UpdateBars()
        {
            IReadOnlyList<CombatEntity> entities = CombatRegistry.All;

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity entity = entities[i];

                if (entity == player || !entity.IsAlive)
                {
                    continue;
                }

                if (!bars.TryGetValue(entity, out BarView view))
                {
                    view = CreateBar(entity);
                    bars.Add(entity, view);
                }

                Place(view.Root, entity.Position + Vector3.up * barHeight, 0f);
                view.Fill.style.width = Length.Percent(entity.Health.Normalized * 100f);
                SyncStatuses(view, entity);
            }

            staleBars.Clear();

            foreach (KeyValuePair<CombatEntity, BarView> pair in bars)
            {
                if (pair.Key == null || !pair.Key.IsAlive)
                {
                    staleBars.Add(pair.Key);
                }
            }

            for (int i = 0; i < staleBars.Count; i++)
            {
                bars[staleBars[i]].Root.RemoveFromHierarchy();
                bars.Remove(staleBars[i]);
            }
        }

        private BarView CreateBar(CombatEntity entity)
        {
            VisualElement root = new VisualElement { pickingMode = PickingMode.Ignore };
            root.AddToClassList("world-bar");
            Label name = new Label(entity.DisplayName) { pickingMode = PickingMode.Ignore };
            name.AddToClassList("world-bar-name");
            VisualElement track = new VisualElement();
            track.AddToClassList("world-bar-track");
            VisualElement fill = new VisualElement();
            fill.AddToClassList("world-bar-fill");
            VisualElement statuses = new VisualElement();
            statuses.AddToClassList("world-bar-statuses");
            track.Add(fill);
            root.Add(name);
            root.Add(track);
            root.Add(statuses);
            layer.Add(root);
            return new BarView { Root = root, Fill = fill, Statuses = statuses };
        }

        private static void SyncStatuses(BarView view, CombatEntity entity)
        {
            IReadOnlyList<ActiveStatusEffect> active = entity.StatusEffects.Active;

            if (active.Count == view.ShownStatuses)
            {
                return;
            }

            view.ShownStatuses = active.Count;
            view.Statuses.Clear();

            for (int i = 0; i < active.Count; i++)
            {
                VisualElement dot = new VisualElement();
                dot.AddToClassList("world-bar-status");
                dot.style.backgroundColor = active[i].Definition.Color;
                view.Statuses.Add(dot);
            }
        }

        #endregion

        #region Floating Text

        private void UpdateTexts()
        {
            for (int i = activeTexts.Count - 1; i >= 0; i--)
            {
                FloatingText text = activeTexts[i];
                text.Elapsed += Time.deltaTime;
                float progress = text.Elapsed / textDuration;

                if (progress >= 1f)
                {
                    text.Label.style.display = DisplayStyle.None;
                    activeTexts.RemoveAt(i);
                    textPool.Push(text);
                    continue;
                }

                Place(text.Label, text.WorldPosition, -textRise * progress);
                text.Label.style.opacity = 1f - progress * progress;
            }
        }

        private void Spawn(string message, Vector3 worldPosition, Color color, string modifierClass)
        {
            if (layer == null)
            {
                return;
            }

            FloatingText text = textPool.Count > 0 ? textPool.Pop() : CreateText();
            Vector2 scatter = Random.insideUnitCircle * 0.4f;
            text.WorldPosition = worldPosition + new Vector3(scatter.x, textHeight, scatter.y);
            text.Elapsed = 0f;
            text.Label.text = message;
            text.Label.style.color = color;
            text.Label.style.display = DisplayStyle.Flex;
            text.Label.EnableInClassList("floating-text--crit", modifierClass == "crit");
            text.Label.EnableInClassList("floating-text--status", modifierClass == "status");
            text.Label.BringToFront();
            activeTexts.Add(text);
        }

        private FloatingText CreateText()
        {
            Label label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("floating-text");
            layer.Add(label);
            return new FloatingText { Label = label };
        }

        #endregion

        #region Event Handlers

        private void OnDamageDealt(DamageEvent damageEvent)
        {
            DamageResult result = damageEvent.Result;
            Color color = result.Type != null ? result.Type.Color : Color.white;
            string amount = Mathf.RoundToInt(result.Amount).ToString();
            Spawn(result.IsCritical ? amount + "!" : amount, damageEvent.Target.Position, color, result.IsCritical ? "crit" : null);
        }

        private void OnHealingDone(HealEvent healEvent)
        {
            Spawn("+" + Mathf.RoundToInt(healEvent.Amount), healEvent.Target.Position, healColor, null);
        }

        private void OnStatusApplied(CombatEntity target, ActiveStatusEffect effect)
        {
            Spawn(effect.Definition.DisplayName, target.Position + Vector3.up * 0.6f, effect.Definition.Color, "status");
        }

        #endregion

        #region Private Methods

        private void Place(VisualElement element, Vector3 worldPosition, float pixelOffsetY)
        {
            Vector2 panelPosition = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, worldPosition, worldCamera);
            element.style.left = panelPosition.x;
            element.style.top = panelPosition.y + pixelOffsetY;
        }

        #endregion
    }
}
