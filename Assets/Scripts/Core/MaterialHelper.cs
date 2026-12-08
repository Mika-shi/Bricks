using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BrickChill
{
    public static class MaterialHelper
    {
        private static readonly Dictionary<BrickColor, Material> BrickMaterials = new Dictionary<BrickColor, Material>();
        private static Material _baseplateMat;
        private static Material _woodMat;
        private static Material _bagMat;
        private static Material _eyeMat;

        private static Shader FindLitShader()
        {
            if (GraphicsSettings.currentRenderPipeline != null)
            {
                Shader urp = Shader.Find("Universal Render Pipeline/Lit");
                if (urp != null) return urp;
            }
            Shader std = Shader.Find("Standard");
            if (std != null) return std;
            return Shader.Find("Universal Render Pipeline/Lit");
        }

        public static Material CreateLitMaterial(Color color, float smoothness = 0.72f, float metallic = 0.02f)
        {
            Shader shader = FindLitShader();
            var mat = new Material(shader);
            mat.enableInstancing = true;
            SetColorAndSurface(mat, color, smoothness, metallic);
            return mat;
        }

        public static Material CreateUnlitMaterial(Color color)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = FindLitShader();
            var mat = new Material(shader);
            mat.enableInstancing = true;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            return mat;
        }

        private static void SetColorAndSurface(Material mat, Color color, float smoothness, float metallic)
        {
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        }

        public static Material GetBrickMaterial(BrickColor color)
        {
            if (BrickMaterials.TryGetValue(color, out var existing) && existing != null)
                return existing;

            var mat = CreateLitMaterial(BrickConstants.ToUnityColor(color), 0.76f, 0.02f);
            mat.name = $"ABS_{color}";
            BrickMaterials[color] = mat;
            return mat;
        }

        public static Material GetBaseplateMaterial()
        {
            if (_baseplateMat != null) return _baseplateMat;
            _baseplateMat = CreateLitMaterial(new Color(0.84f, 0.86f, 0.82f), 0.45f, 0.0f);
            _baseplateMat.name = "Baseplate_Mat";
            return _baseplateMat;
        }

        public static Material GetWoodDeskMaterial()
        {
            if (_woodMat != null) return _woodMat;

            var tex = GenerateWoodTexture(256, 256);
            _woodMat = CreateLitMaterial(new Color(0.68f, 0.51f, 0.36f), 0.25f, 0.0f);
            if (_woodMat.HasProperty("_BaseMap")) _woodMat.SetTexture("_BaseMap", tex);
            if (_woodMat.HasProperty("_MainTex")) _woodMat.SetTexture("_MainTex", tex);
            _woodMat.name = "WoodDesk_Mat";
            return _woodMat;
        }

        public static Material GetBagMaterial()
        {
            if (_bagMat != null) return _bagMat;

            Shader shader = FindLitShader();
            var mat = new Material(shader);
            Color bagCol = new Color(0.92f, 0.96f, 1.0f, 0.48f);
            SetColorAndSurface(mat, bagCol, 0.9f, 0.05f);

            // Configure transparency for both Built-in Standard and URP Lit
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat("_ZWrite", 0f);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = (int)RenderQueue.Transparent;
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            else
            {
                mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }

            _bagMat = mat;
            return _bagMat;
        }

        public static Material GetEyeDecalMaterial()
        {
            if (_eyeMat != null) return _eyeMat;
            var tex = GenerateEyeTexture(128);
            _eyeMat = CreateLitMaterial(Color.white, 0.7f, 0.0f);
            if (_eyeMat.HasProperty("_BaseMap")) _eyeMat.SetTexture("_BaseMap", tex);
            if (_eyeMat.HasProperty("_MainTex")) _eyeMat.SetTexture("_MainTex", tex);
            _eyeMat.name = "EyeDecal_Mat";
            return _eyeMat;
        }

        private static Texture2D GenerateWoodTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)w * 4f;
                    float ny = y / (float)h * 20f;
                    float grain = Mathf.PerlinNoise(nx, ny * 0.25f) * 0.6f +
                                  Mathf.Sin(ny + Mathf.PerlinNoise(nx * 2f, ny * 0.5f) * 5f) * 0.12f;
                    float shade = Mathf.Clamp01(0.75f + grain * 0.28f);
                    tex.SetPixel(x, y, new Color(shade, shade * 0.94f, shade * 0.87f, 1f));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateEyeTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            Vector2 pupil = new Vector2(size * 0.53f, size * 0.47f);
            Vector2 glint = new Vector2(size * 0.43f, size * 0.60f);

            float outerR = size * 0.38f;
            float pupilR = size * 0.22f;
            float glintR = size * 0.08f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float dOuter = Vector2.Distance(p, center);
                    float dPupil = Vector2.Distance(p, pupil);
                    float dGlint = Vector2.Distance(p, glint);

                    Color col = new Color(0.95f, 0.95f, 0.94f);
                    if (dOuter > outerR)
                        col = new Color(0.95f, 0.95f, 0.94f);
                    else if (dGlint < glintR)
                        col = Color.white;
                    else if (dPupil < pupilR)
                        col = new Color(0.08f, 0.08f, 0.1f);
                    else
                        col = Color.white;

                    if (Mathf.Abs(dOuter - outerR) < 2.2f)
                        col = new Color(0.15f, 0.15f, 0.15f);

                    tex.SetPixel(x, y, col);
                }
            }
            tex.Apply();
            return tex;
        }
    }
}
