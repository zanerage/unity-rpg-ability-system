using UnityEngine;

namespace RpgCombat
{
    public interface IRandomSource
    {
        float NextFloat();
    }

    public sealed class UnityRandomSource : IRandomSource
    {
        #region Public API

        public float NextFloat()
        {
            return Random.value;
        }

        #endregion
    }

    public sealed class SeededRandomSource : IRandomSource
    {
        #region State

        private readonly System.Random random;

        #endregion

        #region Public API

        public SeededRandomSource(int seed)
        {
            random = new System.Random(seed);
        }

        public float NextFloat()
        {
            return (float)random.NextDouble();
        }

        #endregion
    }

    public static class CombatRandom
    {
        #region State

        private static IRandomSource source = new UnityRandomSource();

        #endregion

        #region Properties

        public static IRandomSource Source
        {
            get => source;
            set => source = value ?? new UnityRandomSource();
        }

        #endregion

        #region Private Methods

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            source = new UnityRandomSource();
        }

        #endregion
    }
}
