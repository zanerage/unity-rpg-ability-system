using UnityEngine;

namespace RpgCombat
{
    public abstract class AbilityDelivery : ScriptableObject
    {
        #region Public API

        public abstract void Deliver(in AbilityCastContext context);

        #endregion
    }
}
