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
        private static Material _plankFloorMat;
        private static Material _plasterWallMat;
        private static Material _stoneMat;
        private static Material _rugMat;
        private static Material _bagMat;
        private static Material _eyeMat;
        private static Texture2D _glowHaloTex;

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

        public static Material CreateSoftGlowMaterial(Color color)
        {
            if (_glowHaloTex == null)
                _glowHaloTex = GenerateRadialGlowTexture(64);

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = FindLitShader();
            var mat = new Material(shader);
            mat.enableInstancing = true;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", _glowHaloTex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", _glowHaloTex);
            mat.renderQueue = (int)RenderQueue.Transparent + 10;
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

        private static void SetTexture(Material mat, Texture2D tex, Vector2 tiling)
        {
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", tiling);
            }
            if (mat.HasProperty("_MainTex"))
            {
                mat.SetTexture("_MainTex", tex);
                mat.SetTextureScale("_MainTex", tiling);
            }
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
            _baseplateMat = CreateLitMaterial(new Color(0.90f, 0.89f, 0.84f), 0.45f, 0.0f);
            _baseplateMat.name = "Baseplate_Mat";
            return _baseplateMat;
        }

        public static Material GetWoodDeskMaterial()
        {
            if (_woodMat != null) return _woodMat;

            var tex = GenerateWarmWoodPlankTexture(256, 256, 4);
            _woodMat = CreateLitMaterial(new Color(0.74f, 0.52f, 0.33f), 0.28f, 0.0f);
            SetTexture(_woodMat, tex, new Vector2(2f, 2f));
            _woodMat.name = "WoodDesk_Mat";
            return _woodMat;
        }

        public static Material GetOakPlankMaterial(Color tint, float tilingX = 3f, float tilingY = 3f)
        {
            if (_plankFloorMat == null)
            {
                var tex = GenerateWarmWoodPlankTexture(256, 256, 6);
                _plankFloorMat = CreateLitMaterial(tint, 0.22f, 0.0f);
                SetTexture(_plankFloorMat, tex, new Vector2(tilingX, tilingY));
                return _plankFloorMat;
            }
            var mat = new Material(_plankFloorMat);
            SetColorAndSurface(mat, tint, 0.22f, 0.0f);
            if (mat.HasProperty("_BaseMap")) mat.SetTextureScale("_BaseMap", new Vector2(tilingX, tilingY));
            if (mat.HasProperty("_MainTex")) mat.SetTextureScale("_MainTex", new Vector2(tilingX, tilingY));
            return mat;
        }

        public static Material GetWarmPlasterMaterial()
        {
            if (_plasterWallMat != null) return _plasterWallMat;
            var tex = GenerateWarmPlasterTexture(128, 128);
            _plasterWallMat = CreateLitMaterial(new Color(0.84f, 0.75f, 0.63f), 0.08f, 0.0f);
            SetTexture(_plasterWallMat, tex, new Vector2(4f, 3f));
            return _plasterWallMat;
        }

        public static Material GetCobbleStoneMaterial()
        {
            if (_stoneMat != null) return _stoneMat;
            var tex = GenerateStoneTexture(256, 256);
            _stoneMat = CreateLitMaterial(new Color(0.68f, 0.61f, 0.54f), 0.12f, 0.0f);
            SetTexture(_stoneMat, tex, new Vector2(2f, 2.5f));
            return _stoneMat;
        }

        public static Material GetWovenRugMaterial()
        {
            if (_rugMat != null) return _rugMat;
            var tex = GenerateWovenRugTexture(256, 256);
            _rugMat = CreateLitMaterial(Color.white, 0.06f, 0.0f);
            SetTexture(_rugMat, tex, Vector2.one);
            return _rugMat;
        }

        public static Material GetBagMaterial()
        {
            if (_bagMat != null) return _bagMat;

            Shader shader = FindLitShader();
            var mat = new Material(shader);
            mat.enableInstancing = true;
            Color bagCol = new Color(0.95f, 0.96f, 0.98f, 0.46f);
            SetColorAndSurface(mat, bagCol, 0.9f, 0.05f);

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
            SetTexture(_eyeMat, tex, Vector2.one);
            _eyeMat.name = "EyeDecal_Mat";
            return _eyeMat;
        }

        private static Texture2D GenerateWarmWoodPlankTexture(int w, int h, int planks)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            float plankH = h / (float)planks;

            for (int y = 0; y < h; y++)
            {
                int plankIdx = Mathf.FloorToInt(y / plankH);
                float localY = (y % plankH) / plankH;
                float seam = (localY < 0.035f || localY > 0.965f) ? 0.62f : 1.0f;
                float plankTone = 0.88f + ((plankIdx * 37) % 10) * 0.022f;

                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)w * 3.5f + plankIdx * 1.7f;
                    float ny = y / (float)h * 18f;
                    float grain = Mathf.PerlinNoise(nx, ny * 0.22f) * 0.55f +
                                  Mathf.Sin(ny * 0.9f + Mathf.PerlinNoise(nx * 2f, ny * 0.4f) * 4.5f) * 0.11f;
                    float shade = Mathf.Clamp01((0.72f + grain * 0.30f) * plankTone * seam);
                    tex.SetPixel(x, y, new Color(shade, shade * 0.91f, shade * 0.82f, 1f));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateWarmPlasterTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.6f +
                              Mathf.PerlinNoise(x * 0.22f + 11f, y * 0.22f + 7f) * 0.4f;
                    float v = Mathf.Lerp(0.88f, 1.0f, n);
                    tex.SetPixel(x, y, new Color(v, v * 0.97f, v * 0.92f, 1f));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateStoneTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            int rows = 6;
            int cols = 4;
            float rowH = h / (float)rows;
            float colW = w / (float)cols;

            for (int y = 0; y < h; y++)
            {
                int r = Mathf.FloorToInt(y / rowH);
                float ry = (y % rowH) / rowH;
                float xOff = (r % 2 == 1) ? colW * 0.5f : 0f;

                for (int x = 0; x < w; x++)
                {
                    float sx = (x + xOff) % w;
                    int c = Mathf.FloorToInt(sx / colW);
                    float rx = (sx % colW) / colW;

                    // Soft rounded stone corners
                    float dx = Mathf.Abs(rx - 0.5f) * 2f;
                    float dy = Mathf.Abs(ry - 0.5f) * 2f;
                    float edge = Mathf.Pow(dx, 5f) + Mathf.Pow(dy, 5f);

                    float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f);
                    float stoneTint = 0.72f + ((r * 13 + c * 29) % 11) * 0.025f;

                    if (edge > 0.78f)
                    {
                        float m = 0.46f + n * 0.08f;
                        tex.SetPixel(x, y, new Color(m, m * 0.94f, m * 0.88f, 1f));
                    }
                    else
                    {
                        float v = Mathf.Clamp01((stoneTint + (n - 0.5f) * 0.18f));
                        tex.SetPixel(x, y, new Color(v, v * 0.95f, v * 0.89f, 1f));
                    }
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateWovenRugTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;

            Color cream = new Color(0.86f, 0.77f, 0.64f);
            Color terracotta = new Color(0.68f, 0.31f, 0.20f);
            Color olive = new Color(0.36f, 0.44f, 0.28f);
            Color ochre = new Color(0.82f, 0.58f, 0.24f);

            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)w;
                    float border = Mathf.Min(Mathf.Min(nx, 1f - nx), Mathf.Min(ny, 1f - ny));
                    float weave = ((x + y) % 2 == 0) ? 0.96f : 1.03f;

                    Color col = cream;
                    if (border < 0.07f) col = terracotta;
                    else if (border < 0.11f) col = ochre;
                    else if (border < 0.14f) col = olive;
                    else
                    {
                        float dx = Mathf.Abs(nx - 0.5f);
                        float dy = Mathf.Abs(ny - 0.5f);
                        float diamond = dx + dy;
                        if (diamond < 0.16f) col = terracotta;
                        else if (diamond < 0.22f) col = ochre;
                        else if (Mathf.Abs(Mathf.Sin(nx * Mathf.PI * 10f)) < 0.15f &&
                                 Mathf.Abs(Mathf.Sin(ny * Mathf.PI * 10f)) < 0.15f)
                            col = olive;
                    }

                    tex.SetPixel(x, y, col * weave);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D GenerateRadialGlowTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half + 0.5f) / half;
                    float dy = (y - half + 0.5f) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * a; // smooth Gaussian-like warm halo
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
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
