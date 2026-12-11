using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace RpgCombat.EditorTools
{
    public static partial class DemoBuilder
    {
        #region Types

        private sealed class ArtSet
        {
            public Material Ground;
            public Material Stone;
            public Material Ember;
            public Material Visor;
            public Material Steel;
            public Material ProjectileCore;
            public Material Trail;
            public Material RingAdditive;
            public Material BurstAdditive;
            public Material TelegraphOutline;
            public Material TelegraphFill;
            public Material PlayerBody;
            public Material GruntBody;
            public Material ArcherBody;
            public Material ShamanBody;
            public Material BruteBody;
        }

        #endregion

        #region Constants

        private const string TextureFolder = Root + "/Art/Textures";
        private const string MaterialFolder = Root + "/Art/Materials";
        private const int TextureSize = 256;

        #endregion

        #region Art

        private static ArtSet BuildArt()
        {
            EnsureFolder(TextureFolder);
            EnsureFolder(MaterialFolder);

            Texture2D grid = CreateTexture("Grid", GridPixel, false);
            Texture2D ring = CreateTexture("Ring", RingPixel, true);
            Texture2D softDisc = CreateTexture("SoftDisc", SoftDiscPixel, true);
            Texture2D solidDisc = CreateTexture("SolidDisc", SolidDiscPixel, true);

            ArtSet art = new ArtSet
            {
                Ground = Lit("Ground", Color.white, 0.15f, Color.black),
                Stone = Lit("Stone", new Color(0.3f, 0.3f, 0.34f), 0.2f, Color.black),
                Ember = Lit("Ember", new Color(1f, 0.55f, 0.2f), 0.2f, new Color(1f, 0.45f, 0.12f) * 3.5f),
                Visor = Lit("Visor", new Color(0.95f, 0.95f, 1f), 0.6f, new Color(0.85f, 0.9f, 1f) * 1.6f),
                Steel = Lit("Steel", new Color(0.62f, 0.64f, 0.7f), 0.75f, Color.black),
                ProjectileCore = Lit("ProjectileCore", Color.white, 0.4f, Color.white * 3f),
                Trail = Transparent("Trail", "Universal Render Pipeline/Particles/Unlit", softDisc, true),
                RingAdditive = Transparent("RingAdditive", "Universal Render Pipeline/Unlit", ring, true),
                BurstAdditive = Transparent("BurstAdditive", "Universal Render Pipeline/Unlit", softDisc, true),
                TelegraphOutline = Transparent("TelegraphOutline", "Universal Render Pipeline/Unlit", ring, false),
                TelegraphFill = Transparent("TelegraphFill", "Universal Render Pipeline/Unlit", solidDisc, false),
                PlayerBody = Lit("PlayerBody", new Color(0.22f, 0.42f, 0.85f), 0.45f, Color.black),
                GruntBody = Lit("GruntBody", new Color(0.68f, 0.24f, 0.2f), 0.3f, Color.black),
                ArcherBody = Lit("ArcherBody", new Color(0.32f, 0.58f, 0.3f), 0.3f, Color.black),
                ShamanBody = Lit("ShamanBody", new Color(0.52f, 0.3f, 0.7f), 0.3f, Color.black),
                BruteBody = Lit("BruteBody", new Color(0.78f, 0.44f, 0.14f), 0.3f, Color.black)
            };

            art.Ground.SetTexture("_BaseMap", grid);
            art.Ground.SetTextureScale("_BaseMap", new Vector2(30f, 30f));
            EditorUtility.SetDirty(art.Ground);
            return art;
        }

        private static Material Lit(string name, Color color, float smoothness, Color emission)
        {
            Material material = LoadOrCreateMaterial(name, "Universal Render Pipeline/Lit");
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", smoothness);

            if (emission.maxColorComponent > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                material.SetColor("_EmissionColor", emission);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material Transparent(string name, string shaderName, Texture2D texture, bool additive)
        {
            Material material = LoadOrCreateMaterial(name, shaderName);
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", additive ? 2f : 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", (float)CullMode.Off);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material LoadOrCreateMaterial(string name, string shaderName)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = Shader.Find(shaderName);

            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            return material;
        }

        #endregion

        #region Textures

        private static Texture2D CreateTexture(string name, Func<float, float, Color> pixel, bool isSprite)
        {
            string path = $"{TextureFolder}/{name}.png";
            Texture2D texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[TextureSize * TextureSize];

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    float u = (x + 0.5f) / TextureSize;
                    float v = (y + 0.5f) / TextureSize;
                    pixels[y * TextureSize + x] = pixel(u, v);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.alphaIsTransparency = isSprite;
            importer.wrapMode = isSprite ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.anisoLevel = isSprite ? 1 : 8;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Color GridPixel(float u, float v)
        {
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
            float line = 1f - Smooth(0.012f, 0.03f, edge);
            float noise = Mathf.PerlinNoise(u * 9f, v * 9f) * 0.035f;
            Color tile = new Color(0.23f + noise, 0.235f + noise, 0.27f + noise, 1f);
            Color seam = new Color(0.12f, 0.12f, 0.15f, 1f);
            return Color.Lerp(tile, seam, line);
        }

        private static Color RingPixel(float u, float v)
        {
            float radius = RadiusFromCenter(u, v);
            float band = Smooth(0.87f, 0.93f, radius) * (1f - Smooth(0.96f, 1f, radius));
            float haze = (1f - Smooth(0.9f, 1f, radius)) * 0.12f;
            return new Color(1f, 1f, 1f, Mathf.Clamp01(band + haze));
        }

        private static Color SoftDiscPixel(float u, float v)
        {
            float radius = RadiusFromCenter(u, v);
            float alpha = Mathf.Pow(Mathf.Clamp01(1f - radius), 1.6f);
            return new Color(1f, 1f, 1f, alpha);
        }

        private static Color SolidDiscPixel(float u, float v)
        {
            float radius = RadiusFromCenter(u, v);
            return new Color(1f, 1f, 1f, 1f - Smooth(0.94f, 1f, radius));
        }

        private static float Smooth(float edgeMin, float edgeMax, float value)
        {
            float t = Mathf.Clamp01((value - edgeMin) / (edgeMax - edgeMin));
            return t * t * (3f - 2f * t);
        }

        private static float RadiusFromCenter(float u, float v)
        {
            float x = u * 2f - 1f;
            float y = v * 2f - 1f;
            return Mathf.Sqrt(x * x + y * y);
        }

        #endregion
    }
}
