using System.Collections;
using NUnit.Framework;
using RpgCombat.Demo;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RpgCombat.Tests
{
    public sealed class ArenaSmokeTests
    {
        #region Constants

        private const string SceneName = "Arena";
        private const float WaveTimeout = 6f;

        #endregion

        #region Tests

        [UnityTest]
        public IEnumerator Arena_SpawnsTheFirstWave()
        {
            yield return LoadArena();
            yield return WaitForWave();

            Assert.GreaterOrEqual(ArenaDirector.Instance.WaveNumber, 1);
            Assert.Greater(ArenaDirector.Instance.AliveEnemies, 0);
        }

        [UnityTest]
        public IEnumerator Fireball_DamagesAnEnemyAndAppliesBurning()
        {
            yield return LoadArena();
            yield return WaitForWave();

            PlayerController player = Object.FindFirstObjectByType<PlayerController>();
            AbilityCaster caster = player.GetComponent<AbilityCaster>();
            CombatEntity hero = player.GetComponent<CombatEntity>();
            CombatEntity enemy = CombatRegistry.Nearest(hero.Position, 100f, hero, TargetFilter.Enemies);
            Assert.IsNotNull(enemy);

            float healthBefore = enemy.Health.Current;
            CastResult result = caster.TryCast(1, enemy.Position);
            Assert.AreEqual(CastResult.Success, result);

            float elapsed = 0f;

            while (elapsed < 3f && enemy != null && enemy.IsAlive && Mathf.Approximately(enemy.Health.Current, healthBefore))
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(enemy == null || !enemy.IsAlive || enemy.Health.Current < healthBefore);
            Assert.IsTrue(enemy == null || !enemy.IsAlive || enemy.StatusEffects.Active.Count > 0);
        }

        [UnityTest]
        public IEnumerator Enemies_DamageAStationaryPlayer()
        {
            yield return LoadArena();
            yield return WaitForWave();

            CombatEntity hero = Object.FindFirstObjectByType<PlayerController>().GetComponent<CombatEntity>();
            float elapsed = 0f;

            while (elapsed < 20f && hero.Health.IsFull)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsFalse(hero.Health.IsFull);
        }

        [UnityTest]
        public IEnumerator PlayerDeath_RestartsTheRun()
        {
            yield return LoadArena();
            yield return WaitForWave();

            CombatEntity hero = Object.FindFirstObjectByType<PlayerController>().GetComponent<CombatEntity>();
            hero.Kill();
            Assert.IsFalse(hero.IsAlive);

            float elapsed = 0f;

            while (elapsed < 8f && !hero.IsAlive)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(hero.IsAlive);
            Assert.IsTrue(hero.Health.IsFull);
        }

        #endregion

        #region Private Methods

        private static IEnumerator LoadArena()
        {
            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            yield return null;
        }

        private static IEnumerator WaitForWave()
        {
            float elapsed = 0f;

            while (elapsed < WaveTimeout && (ArenaDirector.Instance == null || ArenaDirector.Instance.AliveEnemies == 0))
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        #endregion
    }
}
