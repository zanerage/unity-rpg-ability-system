using UnityEngine;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(CombatEntity))]
    public sealed class CharacterMotor : MonoBehaviour
    {
        #region Inspector

        [Header("Movement")]
        [SerializeField, Min(0f), Tooltip("Turn speed in degrees per second.")]
        internal float turnSpeed = 900f;

        [SerializeField, Tooltip("Downward acceleration while airborne.")]
        internal float gravity = -25f;

        [Header("Knockback")]
        [SerializeField, Min(0f), Tooltip("How quickly a knockback fades. Higher stops sooner.")]
        internal float knockbackDamping = 8f;

        #endregion

        #region State

        private CharacterController controller;
        private CombatEntity entity;
        private AbilityCaster caster;
        private Vector3 moveInput;
        private Vector3 facing;
        private Vector3 knockback;
        private float verticalVelocity;

        #endregion

        #region Properties

        public bool IsStunned => entity.Tags.Has(entity.Settings.Stunned);

        public bool CanMove
        {
            get
            {
                if (IsStunned || entity.Tags.Has(entity.Settings.Rooted))
                {
                    return false;
                }

                return caster == null || !caster.IsCasting || caster.CurrentAbility.CanMoveWhileCasting;
            }
        }

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            entity = GetComponent<CombatEntity>();
            caster = GetComponent<AbilityCaster>();
            facing = transform.forward;
        }

        private void OnEnable()
        {
            entity.Pushed += OnPushed;
        }

        private void OnDisable()
        {
            entity.Pushed -= OnPushed;
        }

        private void Update()
        {
            if (!entity.IsAlive || !controller.enabled)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            Vector3 velocity = CanMove ? moveInput * entity.Stats.GetValue(entity.Settings.MoveSpeed) : Vector3.zero;
            velocity += knockback;
            verticalVelocity = controller.isGrounded ? -1f : verticalVelocity + gravity * deltaTime;
            velocity.y = verticalVelocity;
            controller.Move(velocity * deltaTime);
            knockback = Vector3.Lerp(knockback, Vector3.zero, knockbackDamping * deltaTime);

            if (!IsStunned && facing.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(facing, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * deltaTime);
            }
        }

        #endregion

        #region Public API

        public void SetMoveInput(Vector3 direction)
        {
            direction.y = 0f;
            moveInput = Vector3.ClampMagnitude(direction, 1f);
        }

        public void FaceTowards(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                facing = direction.normalized;
            }
        }

        public void Teleport(Vector3 position)
        {
            bool wasEnabled = controller.enabled;
            controller.enabled = false;
            transform.position = position;
            controller.enabled = wasEnabled;
            knockback = Vector3.zero;
            moveInput = Vector3.zero;
        }

        #endregion

        #region Private Methods

        private void OnPushed(Vector3 impulse)
        {
            impulse.y = 0f;
            knockback += impulse;
        }

        #endregion
    }
}
