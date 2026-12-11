using UnityEngine;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    public sealed class TopDownCamera : MonoBehaviour
    {
        #region Inspector

        [Header("Follow")]
        [SerializeField, Tooltip("Entity the camera follows.")]
        internal CombatEntity target;

        [SerializeField, Tooltip("Camera position relative to the target.")]
        internal Vector3 offset = new Vector3(0f, 22f, -14f);

        [SerializeField, Min(0f), Tooltip("Seconds the camera takes to catch up with the target.")]
        internal float smoothTime = 0.12f;

        [Header("Shake")]
        [SerializeField, Min(0f), Tooltip("Shake added when the followed entity takes damage.")]
        internal float damageShake = 0.35f;

        [SerializeField, Min(0f), Tooltip("Shake added by area impacts.")]
        internal float impactShake = 0.15f;

        [SerializeField, Min(0.1f), Tooltip("How quickly shake fades. Higher stops sooner.")]
        internal float shakeDamping = 6f;

        #endregion

        #region State

        private Vector3 followPosition;
        private Vector3 velocity;
        private float shake;

        #endregion

        #region Unity Callbacks

        private void OnEnable()
        {
            CombatEvents.DamageDealt += OnDamageDealt;
            CombatEvents.AreaImpact += OnAreaImpact;
        }

        private void OnDisable()
        {
            CombatEvents.DamageDealt -= OnDamageDealt;
            CombatEvents.AreaImpact -= OnAreaImpact;
        }

        private void Start()
        {
            if (target != null)
            {
                followPosition = target.Position + offset;
                transform.position = followPosition;
                transform.rotation = Quaternion.LookRotation(-offset, Vector3.up);
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            followPosition = Vector3.SmoothDamp(followPosition, target.Position + offset, ref velocity, smoothTime);
            shake = Mathf.Lerp(shake, 0f, shakeDamping * Time.deltaTime);
            Vector2 jitter = Random.insideUnitCircle * shake;
            transform.position = followPosition + transform.right * jitter.x + transform.up * jitter.y;
        }

        #endregion

        #region Private Methods

        private void OnDamageDealt(DamageEvent damageEvent)
        {
            if (damageEvent.Target == target)
            {
                shake = Mathf.Max(shake, damageShake);
            }
        }

        private void OnAreaImpact(AreaImpactEvent impact)
        {
            shake = Mathf.Max(shake, impactShake);
        }

        #endregion
    }
}
