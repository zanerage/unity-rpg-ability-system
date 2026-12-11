using UnityEngine;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CombatEntity))]
    public sealed class HitFlash : MonoBehaviour
    {
        #region Inspector

        [Header("Flash")]
        [SerializeField, Tooltip("Color the body flashes to when it takes damage.")]
        internal Color flashColor = Color.white;

        [SerializeField, Min(0.01f), Tooltip("Seconds the flash takes to fade out.")]
        internal float duration = 0.12f;

        #endregion

        #region State

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private CombatEntity entity;
        private Renderer[] renderers;
        private Color[] baseColors;
        private MaterialPropertyBlock block;
        private float timer;

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            entity = GetComponent<CombatEntity>();
            renderers = GetComponentsInChildren<Renderer>();
            baseColors = new Color[renderers.Length];
            block = new MaterialPropertyBlock();

            for (int i = 0; i < renderers.Length; i++)
            {
                Material material = renderers[i].sharedMaterial;
                baseColors[i] = material != null && material.HasProperty(BaseColorId) ? material.GetColor(BaseColorId) : Color.white;
            }
        }

        private void OnEnable()
        {
            entity.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            entity.Damaged -= OnDamaged;
        }

        private void Update()
        {
            if (timer <= 0f)
            {
                return;
            }

            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    renderers[i].SetPropertyBlock(null);
                }

                return;
            }

            float strength = timer / duration;

            for (int i = 0; i < renderers.Length; i++)
            {
                block.SetColor(BaseColorId, Color.Lerp(baseColors[i], flashColor, strength));
                renderers[i].SetPropertyBlock(block);
            }
        }

        #endregion

        #region Private Methods

        private void OnDamaged(DamageEvent damageEvent)
        {
            timer = duration;
        }

        #endregion
    }
}
