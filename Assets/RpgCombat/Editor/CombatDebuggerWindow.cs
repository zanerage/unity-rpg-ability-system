using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RpgCombat.EditorTools
{
    public sealed class CombatDebuggerWindow : EditorWindow
    {
        #region State

        private CombatEntity selected;
        private Vector2 listScroll;
        private Vector2 detailScroll;

        #endregion

        #region Unity Callbacks

        [MenuItem("Tools/RPG Combat/Combat Debugger")]
        private static void Open()
        {
            GetWindow<CombatDebuggerWindow>("Combat Debugger");
        }

        private void OnInspectorUpdate()
        {
            if (Application.isPlaying)
            {
                Repaint();
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter Play Mode to inspect live combat entities.", MessageType.Info);
                return;
            }

            EditorGUILayout.BeginHorizontal();
            DrawEntityList();
            DrawDetails();
            EditorGUILayout.EndHorizontal();
        }

        #endregion

        #region Drawing

        private void DrawEntityList()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(200f));
            EditorGUILayout.LabelField("Entities", EditorStyles.boldLabel);
            listScroll = EditorGUILayout.BeginScrollView(listScroll);
            IReadOnlyList<CombatEntity> entities = CombatRegistry.All;

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity entity = entities[i];

                if (entity == null)
                {
                    continue;
                }

                string label = $"{entity.DisplayName}  {Mathf.CeilToInt(entity.Health.Current)}/{Mathf.RoundToInt(entity.Health.Max)}";
                GUI.backgroundColor = entity == selected ? new Color(0.6f, 0.8f, 1f) : Color.white;

                if (GUILayout.Button(label, EditorStyles.miniButton))
                {
                    selected = entity;
                    Selection.activeGameObject = entity.gameObject;
                }
            }

            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawDetails()
        {
            EditorGUILayout.BeginVertical();

            if (selected == null)
            {
                EditorGUILayout.HelpBox("Select an entity to see its stats, status effects and cooldowns.", MessageType.None);
                EditorGUILayout.EndVertical();
                return;
            }

            detailScroll = EditorGUILayout.BeginScrollView(detailScroll);
            EditorGUILayout.LabelField($"{selected.DisplayName} ({selected.Faction})", EditorStyles.boldLabel);
            DrawBar("Health", selected.Health);
            DrawBar("Mana", selected.Mana);
            DrawActions();
            DrawStats();
            DrawStatuses();
            DrawAbilities();
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private static void DrawBar(string label, Vital vital)
        {
            Rect rect = EditorGUILayout.GetControlRect(false, 18f);
            EditorGUI.ProgressBar(rect, vital.Normalized, $"{label}  {vital.Current:0} / {vital.Max:0}");
        }

        private void DrawActions()
        {
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Heal to full"))
            {
                selected.Heal(selected.Health.Max, null);
            }

            if (GUILayout.Button("Clear statuses"))
            {
                selected.StatusEffects.Clear();
            }

            if (GUILayout.Button("Kill"))
            {
                selected.Kill();
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawStats()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Stats", EditorStyles.boldLabel);

            foreach (Stat stat in selected.Stats.All)
            {
                string modifiers = stat.ModifierCount > 0 ? $"   ({stat.Definition.Format(stat.BaseValue)} base, {stat.ModifierCount} modifiers)" : string.Empty;
                EditorGUILayout.LabelField(stat.Definition.DisplayName, stat.Definition.Format(stat.Value) + modifiers);
            }
        }

        private void DrawStatuses()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Status Effects", EditorStyles.boldLabel);
            IReadOnlyList<ActiveStatusEffect> effects = selected.StatusEffects.Active;

            if (effects.Count == 0)
            {
                EditorGUILayout.LabelField("None");
                return;
            }

            for (int i = 0; i < effects.Count; i++)
            {
                ActiveStatusEffect effect = effects[i];
                Rect rect = EditorGUILayout.GetControlRect(false, 18f);
                EditorGUI.ProgressBar(rect, effect.NormalizedRemaining, $"{effect.Definition.DisplayName} x{effect.Stacks}  {effect.Remaining:0.0}s");
            }
        }

        private void DrawAbilities()
        {
            AbilityCaster caster = selected.GetComponent<AbilityCaster>();

            if (caster == null)
            {
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Abilities", EditorStyles.boldLabel);
            IReadOnlyList<AbilitySlot> slots = caster.Slots;

            for (int i = 0; i < slots.Count; i++)
            {
                AbilitySlot slot = slots[i];
                EditorGUILayout.BeginHorizontal();
                Rect rect = EditorGUILayout.GetControlRect(false, 18f);
                string state = slot.IsReady ? "ready" : $"{slot.CooldownRemaining:0.0}s";
                EditorGUI.ProgressBar(rect, 1f - slot.CooldownNormalized, $"{slot.Definition.DisplayName}  {state}");

                if (GUILayout.Button("Reset", GUILayout.Width(50f)))
                {
                    slot.ResetCooldown();
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        #endregion
    }
}
