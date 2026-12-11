using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat
{
    public enum Faction
    {
        Player,
        Enemy,
        Neutral
    }

    public enum TargetFilter
    {
        Enemies,
        Allies
    }

    public static class CombatRegistry
    {
        #region State

        private static readonly List<CombatEntity> entities = new List<CombatEntity>();

        #endregion

        #region Properties

        public static IReadOnlyList<CombatEntity> All => entities;

        #endregion

        #region Public API

        public static void Register(CombatEntity entity)
        {
            if (entity != null && !entities.Contains(entity))
            {
                entities.Add(entity);
            }
        }

        public static void Unregister(CombatEntity entity)
        {
            entities.Remove(entity);
        }

        public static void Clear()
        {
            entities.Clear();
        }

        public static bool Matches(CombatEntity candidate, CombatEntity relativeTo, TargetFilter filter)
        {
            if (candidate == null || relativeTo == null || !candidate.IsAlive)
            {
                return false;
            }

            bool hostile = relativeTo.IsHostileTo(candidate);
            return filter == TargetFilter.Enemies ? hostile : !hostile;
        }

        public static int InCircle(Vector3 center, float radius, CombatEntity relativeTo, TargetFilter filter, List<CombatEntity> results)
        {
            results.Clear();

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity candidate = entities[i];

                if (!Matches(candidate, relativeTo, filter))
                {
                    continue;
                }

                if (PlanarDistance(center, candidate.Position) <= radius + candidate.BodyRadius)
                {
                    results.Add(candidate);
                }
            }

            return results.Count;
        }

        public static int InCone(Vector3 origin, Vector3 direction, float radius, float angle, CombatEntity relativeTo, TargetFilter filter, List<CombatEntity> results)
        {
            results.Clear();
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return 0;
            }

            direction.Normalize();
            float halfAngle = angle * 0.5f;

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity candidate = entities[i];

                if (!Matches(candidate, relativeTo, filter))
                {
                    continue;
                }

                Vector3 offset = candidate.Position - origin;
                offset.y = 0f;
                float distance = offset.magnitude;

                if (distance > radius + candidate.BodyRadius)
                {
                    continue;
                }

                if (distance <= candidate.BodyRadius || Vector3.Angle(direction, offset) <= halfAngle)
                {
                    results.Add(candidate);
                }
            }

            return results.Count;
        }

        public static CombatEntity Nearest(Vector3 point, float maxDistance, CombatEntity relativeTo, TargetFilter filter)
        {
            CombatEntity best = null;
            float bestDistance = maxDistance;

            for (int i = 0; i < entities.Count; i++)
            {
                CombatEntity candidate = entities[i];

                if (!Matches(candidate, relativeTo, filter))
                {
                    continue;
                }

                float distance = PlanarDistance(point, candidate.Position);

                if (distance <= bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }

        public static float PlanarDistance(Vector3 a, Vector3 b)
        {
            float x = a.x - b.x;
            float z = a.z - b.z;
            return Mathf.Sqrt(x * x + z * z);
        }

        #endregion

        #region Private Methods

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            entities.Clear();
        }

        #endregion
    }
}
