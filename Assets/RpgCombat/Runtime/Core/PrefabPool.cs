using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    public static class PrefabPool
    {
        #region State

        private static readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>();
        private static readonly Dictionary<GameObject, GameObject> prefabByInstance = new Dictionary<GameObject, GameObject>();

        #endregion

        #region Public API

        public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            GameObject source = prefab.gameObject;
            GameObject instance = null;

            if (pools.TryGetValue(source, out Stack<GameObject> pool))
            {
                while (pool.Count > 0 && instance == null)
                {
                    instance = pool.Pop();
                }
            }

            if (instance == null)
            {
                instance = Object.Instantiate(source, position, rotation);
                prefabByInstance[instance] = source;
            }
            else
            {
                instance.transform.SetPositionAndRotation(position, rotation);
                instance.SetActive(true);
            }

            return instance.GetComponent<T>();
        }

        public static void Release(GameObject instance)
        {
            if (instance == null)
            {
                return;
            }

            if (!prefabByInstance.TryGetValue(instance, out GameObject source))
            {
                Object.Destroy(instance);
                return;
            }

            if (!pools.TryGetValue(source, out Stack<GameObject> pool))
            {
                pool = new Stack<GameObject>();
                pools.Add(source, pool);
            }

            instance.SetActive(false);
            pool.Push(instance);
        }

        #endregion

        #region Private Methods

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            pools.Clear();
            prefabByInstance.Clear();
        }

        #endregion
    }
}
