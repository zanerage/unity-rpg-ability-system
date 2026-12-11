using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RpgCombat.Demo
{
    [DisallowMultipleComponent]
    public sealed class ArenaDirector : MonoBehaviour
    {
        #region Inspector

        [Header("Scene")]
        [SerializeField, Tooltip("Player entity the waves fight against.")]
        internal CombatEntity player;

        [SerializeField, Tooltip("Point where the player starts and respawns.")]
        internal Transform playerSpawn;

        [Header("Waves")]
        [SerializeField, Tooltip("Waves played in order. The list loops with stronger enemies.")]
        internal List<WaveDefinition> waves = new List<WaveDefinition>();

        [SerializeField, Min(1f), Tooltip("Distance from the arena center at which enemies appear.")]
        internal float spawnRadius = 14f;

        [SerializeField, Min(0f), Tooltip("Seconds before the first wave.")]
        internal float firstWaveDelay = 1.5f;

        [SerializeField, Min(0f), Tooltip("Seconds of rest after a wave is cleared.")]
        internal float timeBetweenWaves = 3f;

        [Header("Scaling")]
        [SerializeField, Min(0f), Tooltip("Extra enemy health for each completed loop of the wave list, as a fraction.")]
        internal float healthGrowthPerLoop = 0.4f;

        [SerializeField, Range(0f, 1f), Tooltip("Share of maximum health the player gets back when a wave is cleared.")]
        internal float waveClearHeal = 0.25f;

        [Header("Defeat")]
        [SerializeField, Min(0f), Tooltip("Seconds between the player's death and the restart.")]
        internal float respawnDelay = 3f;

        #endregion

        #region State

        private readonly List<CombatEntity> alive = new List<CombatEntity>();
        private CharacterMotor playerMotor;

        #endregion

        #region Events

        public event Action<int, WaveDefinition> WaveStarted;
        public event Action<int> WaveCleared;
        public event Action PlayerDefeated;
        public event Action RunRestarted;

        #endregion

        #region Properties

        public static ArenaDirector Instance { get; private set; }
        public int WaveNumber { get; private set; }
        public int AliveEnemies => alive.Count;

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            playerMotor = player.GetComponent<CharacterMotor>();
            StartCoroutine(Run());
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        #endregion

        #region Private Methods

        private IEnumerator Run()
        {
            while (true)
            {
                WaveNumber = 0;
                yield return new WaitForSeconds(firstWaveDelay);

                while (player.IsAlive)
                {
                    WaveDefinition wave = waves[WaveNumber % waves.Count];
                    int loop = WaveNumber / waves.Count;
                    WaveNumber++;
                    Spawn(wave, loop);
                    WaveStarted?.Invoke(WaveNumber, wave);
                    yield return new WaitUntil(() => alive.Count == 0 || !player.IsAlive);

                    if (!player.IsAlive)
                    {
                        break;
                    }

                    player.Heal(player.Health.Max * waveClearHeal, player);
                    WaveCleared?.Invoke(WaveNumber);
                    yield return new WaitForSeconds(timeBetweenWaves);
                }

                PlayerDefeated?.Invoke();
                yield return new WaitForSeconds(respawnDelay);
                Restart();
            }
        }

        private void Spawn(WaveDefinition wave, int loop)
        {
            IReadOnlyList<WaveDefinition.Entry> entries = wave.Entries;
            Vector3 center = transform.position;

            for (int i = 0; i < entries.Count; i++)
            {
                for (int n = 0; n < entries[i].count; n++)
                {
                    float angle = UnityEngine.Random.value * Mathf.PI * 2f;
                    Vector3 position = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spawnRadius;
                    Quaternion rotation = Quaternion.LookRotation(center - position, Vector3.up);
                    CombatEntity enemy = Instantiate(entries[i].prefab, position, rotation);

                    if (loop > 0)
                    {
                        StatModifier growth = new StatModifier(enemy.Settings.MaxHealth, ModifierType.PercentMult, healthGrowthPerLoop * loop);
                        enemy.Stats.AddModifier(growth, this);
                        enemy.Health.Fill();
                    }

                    enemy.Died += OnEnemyDied;
                    alive.Add(enemy);
                }
            }
        }

        private void Restart()
        {
            for (int i = alive.Count - 1; i >= 0; i--)
            {
                if (alive[i] != null)
                {
                    alive[i].Died -= OnEnemyDied;
                    Destroy(alive[i].gameObject);
                }
            }

            alive.Clear();
            Vector3 spawn = playerSpawn != null ? playerSpawn.position : transform.position;

            if (playerMotor != null)
            {
                playerMotor.Teleport(spawn);
            }

            player.Revive();
            RunRestarted?.Invoke();
        }

        private void OnEnemyDied(CombatEntity enemy, CombatEntity killer)
        {
            enemy.Died -= OnEnemyDied;
            alive.Remove(enemy);
        }

        #endregion
    }
}
