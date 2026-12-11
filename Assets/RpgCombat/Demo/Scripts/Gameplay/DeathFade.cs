using System.Collections;
using UnityEngine;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CombatEntity))]
    public sealed class DeathFade : MonoBehaviour
    {
        #region Inspector

        [Header("Timing")]
        [SerializeField, Min(0.05f), Tooltip("Seconds the body takes to shrink away after death.")]
        internal float duration = 0.45f;

        #endregion

        #region State

        private CombatEntity entity;

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            entity = GetComponent<CombatEntity>();
        }

        private void OnEnable()
        {
            entity.Died += OnDied;
        }

        private void OnDisable()
        {
            entity.Died -= OnDied;
        }

        #endregion

        #region Private Methods

        private void OnDied(CombatEntity dead, CombatEntity killer)
        {
            CharacterController controller = GetComponent<CharacterController>();

            if (controller != null)
            {
                controller.enabled = false;
            }

            StartCoroutine(Shrink());
        }

        private IEnumerator Shrink()
        {
            Vector3 startScale = transform.localScale;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, elapsed / duration);
                yield return null;
            }

            Destroy(gameObject);
        }

        #endregion
    }
}
