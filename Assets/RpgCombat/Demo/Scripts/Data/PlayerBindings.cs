using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RpgCombat.Demo
{
    public enum PointerBinding
    {
        None,
        LeftButton,
        RightButton
    }

    [Serializable]
    public struct AbilityBinding
    {
        [Tooltip("Text shown on the ability button.")]
        public string label;

        [Tooltip("Keyboard key that triggers the slot. None disables the key.")]
        public Key key;

        [Tooltip("Mouse button that triggers the slot.")]
        public PointerBinding pointer;

        [Tooltip("Keep casting while the input is held.")]
        public bool holdToRepeat;
    }

    [CreateAssetMenu(menuName = "RPG Combat/Demo/Player Bindings", fileName = "PlayerBindings")]
    public sealed class PlayerBindings : ScriptableObject
    {
        #region Inspector

        [Header("Movement")]
        [SerializeField, Tooltip("Key that moves the player up the screen.")]
        internal Key moveUp = Key.W;

        [SerializeField, Tooltip("Key that moves the player down the screen.")]
        internal Key moveDown = Key.S;

        [SerializeField, Tooltip("Key that moves the player left.")]
        internal Key moveLeft = Key.A;

        [SerializeField, Tooltip("Key that moves the player right.")]
        internal Key moveRight = Key.D;

        [Header("Abilities")]
        [SerializeField, Tooltip("Input for each ability slot, in slot order.")]
        internal List<AbilityBinding> abilities = new List<AbilityBinding>();

        #endregion

        #region Properties

        public Key MoveUp => moveUp;
        public Key MoveDown => moveDown;
        public Key MoveLeft => moveLeft;
        public Key MoveRight => moveRight;
        public IReadOnlyList<AbilityBinding> Abilities => abilities;

        #endregion
    }
}
