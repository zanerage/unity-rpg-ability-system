using UnityEngine;

namespace RpgCombat
{
    [CreateAssetMenu(menuName = "RPG Combat/Core/Gameplay Tag", fileName = "Tag")]
    public sealed class GameplayTag : ScriptableObject
    {
        #region Inspector

        [Header("Identity")]
        [SerializeField, Tooltip("Name shown in UI and debug tools.")]
        internal string displayName = "Tag";

        #endregion

        #region Properties

        public string DisplayName => displayName;

        #endregion
    }
}
