using System;
using UnityEngine;

namespace RpgCombat
{
    public sealed class AreaTelegraph : MonoBehaviour
    {
        #region Inspector

        [Header("Visuals")]
        [SerializeField, Tooltip("Disc that shows the full area for the whole delay.")]
        internal Renderer outline;

        [SerializeField, Tooltip("Disc that grows from the center until the impact.")]
        internal Renderer fill;

        [SerializeField, Range(0f, 1f), Tooltip("Opacity of the outline disc.")]
        internal float outlineAlpha = 0.18f;

        [SerializeField, Range(0f, 1f), Tooltip("Opacity of the growing disc.")]
        internal float fillAlpha = 0.45f;

        #endregion

        #region State

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock block;
        private Action onComplete;
        private float duration;
        private float elapsed;
        private bool isRunning;

        #endregion

        #region Unity Callbacks

        private void Update()
        {
            if (!isRunning)
            {
                return;
            }

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            fill.transform.localScale = new Vector3(progress, progress, 1f);

            if (elapsed < duration)
            {
                return;
            }

            isRunning = false;
            Action callback = onComplete;
            onComplete = null;
            callback?.Invoke();
            PrefabPool.Release(gameObject);
        }

        #endregion

        #region Public API

        public void Begin(float radius, float delay, Color color, Action completed)
        {
            float diameter = radius * 2f;
            transform.localScale = new Vector3(diameter, 1f, diameter);
            fill.transform.localScale = new Vector3(0f, 0f, 1f);
            Tint(outline, color, outlineAlpha);
            Tint(fill, color, fillAlpha);
            duration = Mathf.Max(0.01f, delay);
            elapsed = 0f;
            onComplete = completed;
            isRunning = true;
        }

        #endregion

        #region Private Methods

        private void Tint(Renderer target, Color color, float alpha)
        {
            block ??= new MaterialPropertyBlock();
            color.a = alpha;
            target.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            target.SetPropertyBlock(block);
        }

        #endregion
    }
}
