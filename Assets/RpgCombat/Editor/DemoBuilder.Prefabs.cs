using System.Collections.Generic;
using RpgCombat.Demo;
using UnityEditor;
using UnityEngine;

namespace RpgCombat.EditorTools
{
    public static partial class DemoBuilder
    {
        #region Types

        private sealed class PrefabSet
        {
            public CombatEntity Player;
            public CombatEntity Grunt;
            public CombatEntity Archer;
            public CombatEntity Shaman;
            public CombatEntity Brute;
            public ImpactRing Shockwave;
            public ImpactRing Burst;
        }

        #endregion

        #region Constants

        private const string PrefabFolder = Root + "/Prefabs";

        #endregion

        #region Prefabs

        private static PrefabSet BuildPrefabs(ArtSet art, DataSet data)
        {
            EnsureFolder(PrefabFolder);
            Projectile projectile = BuildProjectile(art);
            AreaTelegraph telegraph = BuildTelegraph(art);
            data.FireballDelivery.projectilePrefab = projectile;
            data.ArrowDelivery.projectilePrefab = projectile;
            data.ThunderDelivery.telegraphPrefab = telegraph;
            data.SlamDelivery.telegraphPrefab = telegraph;
            EditorUtility.SetDirty(data.FireballDelivery);
            EditorUtility.SetDirty(data.ArrowDelivery);
            EditorUtility.SetDirty(data.ThunderDelivery);
            EditorUtility.SetDirty(data.SlamDelivery);

            return new PrefabSet
            {
                Player = BuildCharacter(art, "Player", "Hero", Faction.Player, 1f, art.PlayerBody, art.Visor, data, data.PlayerStats, data.PlayerAbilities, null),
                Grunt = BuildCharacter(art, "Grunt", "Grunt", Faction.Enemy, 0.9f, art.GruntBody, art.Visor, data, data.GruntStats, data.GruntAbilities, data.GruntArchetype),
                Archer = BuildCharacter(art, "Archer", "Archer", Faction.Enemy, 0.85f, art.ArcherBody, art.Visor, data, data.ArcherStats, data.ArcherAbilities, data.ArcherArchetype),
                Shaman = BuildCharacter(art, "Shaman", "Shaman", Faction.Enemy, 0.95f, art.ShamanBody, art.Visor, data, data.ShamanStats, data.ShamanAbilities, data.ShamanArchetype),
                Brute = BuildCharacter(art, "Brute", "Brute", Faction.Enemy, 1.6f, art.BruteBody, art.Ember, data, data.BruteStats, data.BruteAbilities, data.BruteArchetype),
                Shockwave = BuildRing("Shockwave", art.RingAdditive),
                Burst = BuildRing("Burst", art.BurstAdditive)
            };
        }

        private static CombatEntity BuildCharacter(ArtSet art, string file, string displayName, Faction faction, float scale, Material bodyMaterial, Material visorMaterial, DataSet data, StatBlock stats, List<AbilityDefinition> abilities, EnemyArchetype archetype)
        {
            GameObject root = new GameObject(file);
            root.transform.localScale = Vector3.one * scale;

            CharacterController controller = root.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, 1f, 0f);
            controller.height = 2f;
            controller.radius = 0.5f;

            CombatEntity entity = root.AddComponent<CombatEntity>();
            entity.displayName = displayName;
            entity.faction = faction;
            entity.bodyRadius = 0.5f * scale;
            entity.settings = data.Settings;
            entity.baseStats = stats;

            AbilityCaster caster = root.AddComponent<AbilityCaster>();
            caster.startingAbilities = new List<AbilityDefinition>(abilities);
            root.AddComponent<CharacterMotor>();

            if (archetype != null)
            {
                root.AddComponent<EnemyBrain>().archetype = archetype;
                root.AddComponent<DeathFade>();
            }
            else
            {
                root.AddComponent<PlayerController>().bindings = data.Bindings;
            }

            CreateVisual(root.transform, PrimitiveType.Capsule, "Body", new Vector3(0f, 1f, 0f), Vector3.one, bodyMaterial);
            CreateVisual(root.transform, PrimitiveType.Cube, "Visor", new Vector3(0f, 1.5f, 0.38f), new Vector3(0.5f, 0.14f, 0.3f), visorMaterial);
            CreateVisual(root.transform, PrimitiveType.Cube, "Weapon", new Vector3(0.6f, 1f, 0.35f), new Vector3(0.1f, 0.1f, 1.2f), art.Steel);
            root.AddComponent<HitFlash>();
            return SavePrefab(root, file).GetComponent<CombatEntity>();
        }

        private static Projectile BuildProjectile(ArtSet art)
        {
            GameObject root = new GameObject("Projectile");
            GameObject core = CreateVisual(root.transform, PrimitiveType.Sphere, "Core", Vector3.zero, Vector3.one * 0.38f, art.ProjectileCore);

            TrailRenderer trail = root.AddComponent<TrailRenderer>();
            trail.sharedMaterial = art.Trail;
            trail.time = 0.22f;
            trail.startWidth = 0.34f;
            trail.endWidth = 0f;
            trail.minVertexDistance = 0.05f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Projectile projectile = root.AddComponent<Projectile>();
            projectile.body = core.GetComponent<Renderer>();
            projectile.trail = trail;
            return SavePrefab(root, "Projectile").GetComponent<Projectile>();
        }

        private static AreaTelegraph BuildTelegraph(ArtSet art)
        {
            GameObject root = new GameObject("AreaTelegraph");
            GameObject outline = CreateFlatQuad(root.transform, "Outline", 0.03f, art.TelegraphOutline);
            GameObject fill = CreateFlatQuad(root.transform, "Fill", 0.04f, art.TelegraphFill);
            AreaTelegraph telegraph = root.AddComponent<AreaTelegraph>();
            telegraph.outline = outline.GetComponent<Renderer>();
            telegraph.fill = fill.GetComponent<Renderer>();
            telegraph.outlineAlpha = 0.75f;
            telegraph.fillAlpha = 0.35f;
            return SavePrefab(root, "AreaTelegraph").GetComponent<AreaTelegraph>();
        }

        private static ImpactRing BuildRing(string file, Material material)
        {
            GameObject root = new GameObject(file);
            GameObject quad = CreateFlatQuad(root.transform, "Quad", 0f, material);
            ImpactRing ring = root.AddComponent<ImpactRing>();
            ring.ring = quad.GetComponent<Renderer>();
            return SavePrefab(root, file).GetComponent<ImpactRing>();
        }

        private static GameObject CreateVisual(Transform parent, PrimitiveType type, string name, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject visual = GameObject.CreatePrimitive(type);
            visual.name = name;
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = localPosition;
            visual.transform.localScale = localScale;
            visual.GetComponent<Renderer>().sharedMaterial = material;
            return visual;
        }

        private static GameObject CreateFlatQuad(Transform parent, string name, float height, Material material)
        {
            GameObject quad = CreateVisual(parent, PrimitiveType.Quad, name, new Vector3(0f, height, 0f), Vector3.one, material);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Renderer renderer = quad.GetComponent<Renderer>();
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return quad;
        }

        private static GameObject SavePrefab(GameObject root, string file)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}/{file}.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        #endregion
    }
}
