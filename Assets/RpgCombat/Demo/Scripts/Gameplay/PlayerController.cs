using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterMotor), typeof(AbilityCaster))]
    public sealed class PlayerController : MonoBehaviour
    {
        #region Inspector

        [Header("Data")]
        [SerializeField, Tooltip("Keys and mouse buttons for movement and each ability slot.")]
        internal PlayerBindings bindings;

        [Header("Scene")]
        [SerializeField, Tooltip("Camera used to aim with the mouse. Falls back to the main camera.")]
        internal Camera aimCamera;

        #endregion

        #region State

        private CharacterMotor motor;
        private AbilityCaster caster;
        private CombatEntity entity;

        #endregion

        #region Properties

        public Vector3 AimPoint { get; private set; }

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            motor = GetComponent<CharacterMotor>();
            caster = GetComponent<AbilityCaster>();
            entity = GetComponent<CombatEntity>();
            AimPoint = transform.position + transform.forward;
        }

        private void Start()
        {
            if (aimCamera == null)
            {
                aimCamera = Camera.main;
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            if (!entity.IsAlive || aimCamera == null)
            {
                motor.SetMoveInput(Vector3.zero);
                return;
            }

            if (mouse != null)
            {
                UpdateAim(mouse);
            }

            motor.FaceTowards(AimPoint);
            motor.SetMoveInput(keyboard != null ? ReadMovement(keyboard) : Vector3.zero);
            IReadOnlyList<AbilityBinding> abilityBindings = bindings.Abilities;

            for (int i = 0; i < abilityBindings.Count; i++)
            {
                if (IsTriggered(abilityBindings[i], keyboard, mouse))
                {
                    caster.TryCast(i, AimPoint);
                }
            }
        }

        #endregion

        #region Private Methods

        private void UpdateAim(Mouse mouse)
        {
            Ray ray = aimCamera.ScreenPointToRay(mouse.position.ReadValue());
            Plane ground = new Plane(Vector3.up, transform.position);

            if (ground.Raycast(ray, out float distance))
            {
                AimPoint = ray.GetPoint(distance);
            }
        }

        private Vector3 ReadMovement(Keyboard keyboard)
        {
            float horizontal = Axis(keyboard[bindings.MoveRight], keyboard[bindings.MoveLeft]);
            float vertical = Axis(keyboard[bindings.MoveUp], keyboard[bindings.MoveDown]);
            Vector3 forward = aimCamera.transform.forward;
            Vector3 right = aimCamera.transform.right;
            forward.y = 0f;
            right.y = 0f;
            return forward.normalized * vertical + right.normalized * horizontal;
        }

        private static float Axis(KeyControl positive, KeyControl negative)
        {
            return (positive.isPressed ? 1f : 0f) - (negative.isPressed ? 1f : 0f);
        }

        private static bool IsTriggered(AbilityBinding binding, Keyboard keyboard, Mouse mouse)
        {
            if (keyboard != null && binding.key != Key.None && IsActive(keyboard[binding.key], binding.holdToRepeat))
            {
                return true;
            }

            if (mouse == null)
            {
                return false;
            }

            switch (binding.pointer)
            {
                case PointerBinding.LeftButton:
                    return IsActive(mouse.leftButton, binding.holdToRepeat);
                case PointerBinding.RightButton:
                    return IsActive(mouse.rightButton, binding.holdToRepeat);
                default:
                    return false;
            }
        }

        private static bool IsActive(ButtonControl control, bool holdToRepeat)
        {
            return holdToRepeat ? control.isPressed : control.wasPressedThisFrame;
        }

        #endregion
    }
}
