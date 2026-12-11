using UnityEngine;

namespace RpgCombat.Demo
{
    public sealed class ImpactRing : MonoBehaviour
    {
        #region Inspector

        [Header("Visuals")]
        [SerializeField, Tooltip("Flat renderer that is scaled and faded.")]
        internal Renderer ring;

        [SerializeField, Range(0f, 1f), Tooltip("Share of the final size the ring starts at.")]
        internal float startScale = 0.25f;

        #endregion

        #region State

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock block;
        private Color color;
        private float diameter;
        private float duration;
        private float elapsed;
        private bool isPlaying;

        #endregion

        #region Unity Callbacks

        private void Update()
        {
            if (!isPlaying)
            {
                return;
            }

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            Apply(progress);

            if (progress >= 1f)
            {
                isPlaying = false;
                PrefabPool.Release(gameObject);
            }
        }

        #endregion

        #region Public API

        public void Play(float radius, Color tint, float seconds)
        {
            color = tint;
            diameter = radius * 2f;
            duration = Mathf.Max(0.01f, seconds);
            elapsed = 0f;
            isPlaying = true;
            Apply(0f);
        }

        #endregion

        #region Private Methods

        private void Apply(float progress)
        {
            float eased = 1f - (1f - progress) * (1f - progress);
            float size = diameter * Mathf.Lerp(startScale, 1f, eased);
            transform.localScale = new Vector3(size, 1f, size);
            block ??= new MaterialPropertyBlock();
            Color faded = color;
            faded.a = 1f - progress;
            ring.GetPropertyBlock(block);
            block.SetColor(BaseColorId, faded);
            ring.SetPropertyBlock(block);
        }

        #endregion
    }
}
