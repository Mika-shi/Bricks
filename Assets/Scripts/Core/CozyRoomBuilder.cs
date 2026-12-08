using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BrickChill
{
    public class CozyRoomBuilder : MonoBehaviour
    {
        private GameObject _rainVisualRoot;
        private Transform[] _rainDrops;
        private readonly List<Transform> _billboardHalos = new List<Transform>();
        private readonly List<Transform> _fairyHalos = new List<Transform>();
        private readonly List<Transform> _swayingLanterns = new List<Transform>();
        private readonly List<Transform> _steamWisps = new List<Transform>();
        private Transform _fireFlameCore;
        private Transform _fireFlameGlow;
        private Light _fireplaceLight;

        private bool _rainActive = true;
        private bool _ecoMode;

        public void BuildRoom(Transform deskRoot)
        {
            var roomRoot = new GameObject("CozyAutumnCottage").transform;
            roomRoot.SetParent(transform, false);

            BuildSmoothDeskLegs(deskRoot);
            BuildWarmCottageShell(roomRoot);
            BuildSunsetCottageWindow(roomRoot);
            BuildStoneFireplace(roomRoot);
            BuildHangingLanternsAndVines(roomRoot);
            BuildWoodenShelvesAndDecor(roomRoot);
            BuildOrganicDeskProps(roomRoot);
        }

        public void SetRainVisualActive(bool active)
        {
            _rainActive = active;
            if (_rainVisualRoot != null)
                _rainVisualRoot.SetActive(active && !_ecoMode);
        }

        public void SetEcoMode(bool eco)
        {
            _ecoMode = eco;
            if (_fireplaceLight != null)
                _fireplaceLight.enabled = !eco;
            if (_rainVisualRoot != null)
                _rainVisualRoot.SetActive(_rainActive && !eco);
        }

        private void Update()
        {
            float t = Time.time;
            float dt = Time.deltaTime;
            Camera cam = Camera.main;

            // Keep soft glow halos facing camera smoothly
            if (cam != null)
            {
                Quaternion camRot = cam.transform.rotation;
                for (int i = 0; i < _billboardHalos.Count; i++)
                {
                    if (_billboardHalos[i] != null)
                        _billboardHalos[i].rotation = camRot;
                }
            }

            if (_ecoMode) return;

            // Gentle fireplace flicker
            float flicker = 0.88f + Mathf.Sin(t * 7.5f) * 0.06f + Mathf.Sin(t * 13.2f) * 0.05f;
            if (_fireplaceLight != null)
                _fireplaceLight.intensity = 1.45f * flicker;
            if (_fireFlameCore != null)
                _fireFlameCore.localScale = new Vector3(1.15f, 1.05f * flicker, 0.85f);
            if (_fireFlameGlow != null)
                _fireFlameGlow.localScale = Vector3.one * (4.4f * (0.94f + flicker * 0.08f));

            // Soft twinkling fairy lights
            for (int i = 0; i < _fairyHalos.Count; i++)
            {
                Transform fh = _fairyHalos[i];
                if (fh == null) continue;
                float pulse = 0.62f + 0.14f * Mathf.Sin(t * 2.2f + i * 1.15f);
                fh.localScale = Vector3.one * pulse;
            }

            // Very subtle lantern sway
            for (int i = 0; i < _swayingLanterns.Count; i++)
            {
                Transform l = _swayingLanterns[i];
                if (l == null) continue;
                float sway = Mathf.Sin(t * 0.85f + i * 2.1f) * 1.6f;
                l.localRotation = Quaternion.Euler(0f, 0f, sway);
            }

            // Soft coffee steam wisps
            for (int i = 0; i < _steamWisps.Count; i++)
            {
                Transform w = _steamWisps[i];
                if (w == null) continue;
                float cycle = (t * 0.35f + i * 0.33f) % 1f;
                w.localPosition = new Vector3(Mathf.Sin(t * 1.6f + i * 2f) * 0.14f, 1.35f + cycle * 1.25f, 0f);
                float s = Mathf.Sin(cycle * Mathf.PI) * 0.65f;
                w.localScale = Vector3.one * Mathf.Max(0.01f, s);
            }

            // Gentle golden-lit rain streaks outside the window
            if (_rainActive && _rainDrops != null)
            {
                for (int i = 0; i < _rainDrops.Length; i++)
                {
                    Transform d = _rainDrops[i];
                    if (d == null) continue;
                    Vector3 p = d.localPosition;
                    p.y -= (9.5f + (i % 4) * 1.2f) * dt;
                    p.x -= 0.9f * dt;
                    if (p.y < -5.2f)
                    {
                        p.y = 5.2f;
                        p.x = ((i * 1.91f) % 11.4f) - 5.7f;
                    }
                    d.localPosition = p;
                }
            }
        }

        private void BuildSmoothDeskLegs(Transform deskRoot)
        {
            Material darkOak = MaterialHelper.CreateLitMaterial(new Color(0.32f, 0.20f, 0.12f), 0.28f, 0.0f);
            Material brass = MaterialHelper.CreateLitMaterial(new Color(0.76f, 0.58f, 0.26f), 0.65f, 0.55f);

            float legH = 7.4f;
            float legY = -1.0f - legH * 0.5f;
            Vector3[] corners =
            {
                new Vector3(-10.1f, legY, -6.6f),
                new Vector3(10.1f, legY, -6.6f),
                new Vector3(-10.1f, legY, 6.6f),
                new Vector3(10.1f, legY, 6.6f)
            };

            for (int i = 0; i < corners.Length; i++)
            {
                CreateDecorPrim(deskRoot, PrimitiveType.Cylinder, $"DeskLeg_{i}", corners[i],
                    new Vector3(0.62f, legH * 0.5f, 0.62f), darkOak);
                CreateDecorPrim(deskRoot, PrimitiveType.Cylinder, $"LegBrassCap_{i}",
                    new Vector3(corners[i].x, -8.15f, corners[i].z),
                    new Vector3(0.68f, 0.22f, 0.68f), brass);
            }
        }

        private void BuildWarmCottageShell(Transform roomRoot)
        {
            Material floorMat = MaterialHelper.GetOakPlankMaterial(new Color(0.50f, 0.33f, 0.20f), 6f, 6f);
            Material wainscotMat = MaterialHelper.GetOakPlankMaterial(new Color(0.46f, 0.29f, 0.18f), 4f, 1.5f);
            Material beamMat = MaterialHelper.CreateLitMaterial(new Color(0.28f, 0.17f, 0.10f), 0.22f, 0.0f);
            Material plasterMat = MaterialHelper.GetWarmPlasterMaterial();
            Material rugMat = MaterialHelper.GetWovenRugMaterial();

            float wallZ = 14.5f;

            // Warm oak plank floor + patterned cottage rug
            CreateDecorBox(roomRoot, "OakFloor", new Vector3(0f, -8.6f, 1f), new Vector3(44f, 0.4f, 38f), floorMat);
            CreateDecorBox(roomRoot, "WovenRug", new Vector3(0f, -8.36f, 0.2f), new Vector3(24f, 0.06f, 17f), rugMat);

            // Back wall around tall golden window (window x: -4.8..+6.8, y: 0.4..10.4)
            CreateDecorBox(roomRoot, "BackWallLower", new Vector3(0f, -4.1f, wallZ), new Vector3(42f, 9.2f, 0.55f), wainscotMat);
            CreateDecorBox(roomRoot, "BackWallUpper", new Vector3(0f, 13.6f, wallZ), new Vector3(42f, 6.4f, 0.55f), plasterMat);
            CreateDecorBox(roomRoot, "BackWallLeftPlaster", new Vector3(-12.9f, 5.4f, wallZ), new Vector3(16.2f, 10.2f, 0.55f), plasterMat);
            CreateDecorBox(roomRoot, "BackWallRightPlaster", new Vector3(13.9f, 5.4f, wallZ), new Vector3(14.2f, 10.2f, 0.55f), plasterMat);

            // Lower timber wainscoting panels on side walls + warm cream plaster above
            CreateDecorBox(roomRoot, "RightWallLower", new Vector3(18.5f, -4.1f, 0f), new Vector3(0.55f, 9.2f, 32f), wainscotMat);
            CreateDecorBox(roomRoot, "RightWallUpper", new Vector3(18.5f, 6.8f, 0f), new Vector3(0.55f, 13.0f, 32f), plasterMat);

            CreateDecorBox(roomRoot, "LeftWallLower", new Vector3(-18.5f, -4.1f, 0f), new Vector3(0.55f, 9.2f, 32f), wainscotMat);
            CreateDecorBox(roomRoot, "LeftWallUpper", new Vector3(-18.5f, 6.8f, 0f), new Vector3(0.55f, 13.0f, 32f), plasterMat);

            // Warm oak timber beams (horizontal dado rail, ceiling beams & corner posts)
            CreateDecorBox(roomRoot, "DadoRailBack", new Vector3(0f, 0.45f, wallZ - 0.3f), new Vector3(40f, 0.35f, 0.35f), beamMat);
            CreateDecorBox(roomRoot, "DadoRailRight", new Vector3(18.15f, 0.45f, 0f), new Vector3(0.35f, 0.35f, 32f), beamMat);
            CreateDecorBox(roomRoot, "TopBeamBack", new Vector3(0f, 10.7f, wallZ - 0.5f), new Vector3(38f, 0.72f, 0.85f), beamMat);
            CreateDecorBox(roomRoot, "CeilingBeamFront", new Vector3(0f, 11.4f, 6.5f), new Vector3(38f, 0.65f, 0.75f), beamMat);
            CreateDecorBox(roomRoot, "CornerPostLeft", new Vector3(-18.0f, 2.5f, wallZ - 0.4f), new Vector3(0.85f, 22f, 0.85f), beamMat);
            CreateDecorBox(roomRoot, "CornerPostRight", new Vector3(18.0f, 2.5f, wallZ - 0.4f), new Vector3(0.85f, 22f, 0.85f), beamMat);

            // Warm timber ceiling planks
            Material ceilingMat = MaterialHelper.GetOakPlankMaterial(new Color(0.38f, 0.24f, 0.14f), 5f, 5f);
            CreateDecorBox(roomRoot, "OakCeiling", new Vector3(0f, 12.1f, 3f), new Vector3(40f, 0.4f, 30f), ceilingMat);
        }

        private void BuildSunsetCottageWindow(Transform roomRoot)
        {
            float wallZ = 14.5f;
            float winCenterX = 1.0f;
            float winW = 11.6f;
            float winH = 9.8f;
            float winCenterY = 5.4f;

            Material frameMat = MaterialHelper.CreateLitMaterial(new Color(0.30f, 0.18f, 0.10f), 0.26f, 0.0f);

            // Wide cozy wooden window sill & frame
            CreateDecorBox(roomRoot, "WindowSill", new Vector3(winCenterX, 0.35f, wallZ - 0.65f), new Vector3(winW + 1.4f, 0.45f, 1.7f), frameMat);
            CreateDecorBox(roomRoot, "WinTopFrame", new Vector3(winCenterX, winCenterY + winH * 0.5f, wallZ - 0.15f), new Vector3(winW + 0.8f, 0.45f, 0.8f), frameMat);
            CreateDecorBox(roomRoot, "WinLeftFrame", new Vector3(winCenterX - winW * 0.5f, winCenterY, wallZ - 0.15f), new Vector3(0.45f, winH + 0.4f, 0.8f), frameMat);
            CreateDecorBox(roomRoot, "WinRightFrame", new Vector3(winCenterX + winW * 0.5f, winCenterY, wallZ - 0.15f), new Vector3(0.45f, winH + 0.4f, 0.8f), frameMat);

            // Delicate cottage grid mullions (3 columns × 2 rows)
            CreateDecorBox(roomRoot, "WinMullionV1", new Vector3(winCenterX - 1.9f, winCenterY, wallZ - 0.08f), new Vector3(0.18f, winH, 0.24f), frameMat);
            CreateDecorBox(roomRoot, "WinMullionV2", new Vector3(winCenterX + 1.9f, winCenterY, wallZ - 0.08f), new Vector3(0.18f, winH, 0.24f), frameMat);
            CreateDecorBox(roomRoot, "WinMullionH1", new Vector3(winCenterX, winCenterY + 0.8f, wallZ - 0.08f), new Vector3(winW, 0.18f, 0.24f), frameMat);

            // Golden-hour autumn sunset sky backdrop outside window
            var sky = GameObject.CreatePrimitive(PrimitiveType.Quad);
            sky.name = "AutumnSunsetSky";
            Destroy(sky.GetComponent<Collider>());
            sky.transform.SetParent(roomRoot, false);
            sky.transform.localPosition = new Vector3(winCenterX, 5.8f, wallZ + 6.5f);
            sky.transform.localScale = new Vector3(24f, 15f, 1f);
            var skyMr = sky.GetComponent<MeshRenderer>();
            skyMr.sharedMaterial = CreateAutumnSunsetSkyMaterial();
            skyMr.shadowCastingMode = ShadowCastingMode.Off;
            skyMr.receiveShadows = false;

            // Soft low setting sun + warm atmospheric glow halo
            CreateDecorPrim(roomRoot, PrimitiveType.Sphere, "SettingSun",
                new Vector3(winCenterX + 1.8f, 3.8f, wallZ + 5.8f), Vector3.one * 2.1f,
                MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.88f, 0.58f)));
            CreateGlowHalo(roomRoot, "SunGlow", new Vector3(winCenterX + 1.8f, 3.8f, wallZ + 5.5f),
                9.5f, new Color(1.0f, 0.72f, 0.34f, 0.55f));

            // Soft organic autumn hills & rounded foliage tree silhouettes (not blocky!)
            Material farHillMat = MaterialHelper.CreateUnlitMaterial(new Color(0.28f, 0.18f, 0.22f));
            Material nearHillMat = MaterialHelper.CreateUnlitMaterial(new Color(0.18f, 0.14f, 0.15f));
            Material autumnOrange = MaterialHelper.CreateUnlitMaterial(new Color(0.56f, 0.26f, 0.13f));
            Material autumnGold = MaterialHelper.CreateUnlitMaterial(new Color(0.68f, 0.42f, 0.16f));
            Material autumnPine = MaterialHelper.CreateUnlitMaterial(new Color(0.16f, 0.22f, 0.15f));

            CreateDecorPrim(roomRoot, PrimitiveType.Sphere, "FarHillLeft",
                new Vector3(winCenterX - 5.5f, -0.8f, wallZ + 5.1f), new Vector3(14f, 6.5f, 1.5f), farHillMat);
            CreateDecorPrim(roomRoot, PrimitiveType.Sphere, "FarHillRight",
                new Vector3(winCenterX + 6.0f, -1.2f, wallZ + 5.2f), new Vector3(15f, 6.2f, 1.5f), farHillMat);
            CreateDecorPrim(roomRoot, PrimitiveType.Sphere, "NearHill",
                new Vector3(winCenterX - 0.5f, -2.2f, wallZ + 4.3f), new Vector3(18f, 5.5f, 1.5f), nearHillMat);

            // Organic rounded autumn trees outside the window
            BuildExteriorTree(roomRoot, new Vector3(winCenterX - 4.4f, 1.2f, wallZ + 3.6f), 2.3f, autumnOrange);
            BuildExteriorTree(roomRoot, new Vector3(winCenterX - 2.6f, 0.7f, wallZ + 4.0f), 1.9f, autumnGold);
            BuildExteriorTree(roomRoot, new Vector3(winCenterX + 4.8f, 1.1f, wallZ + 3.5f), 2.4f, autumnPine);
            BuildExteriorTree(roomRoot, new Vector3(winCenterX + 6.4f, 1.4f, wallZ + 3.9f), 2.1f, autumnOrange);

            // Terracotta potted plants on the wide window sill
            BuildPottedPlant(roomRoot, new Vector3(winCenterX - 4.3f, 0.58f, wallZ - 0.65f), 0.95f, false);
            BuildPottedPlant(roomRoot, new Vector3(winCenterX + 4.5f, 0.58f, wallZ - 0.65f), 1.1f, true);
            BuildCandle(roomRoot, new Vector3(winCenterX + 2.8f, 0.58f, wallZ - 0.65f), 0.85f);

            // Gentle golden-lit rain streaks right outside the glass
            _rainVisualRoot = new GameObject("WindowRain");
            _rainVisualRoot.transform.SetParent(roomRoot, false);
            _rainVisualRoot.transform.localPosition = new Vector3(winCenterX, 5.4f, wallZ + 0.75f);

            Material rainMat = MaterialHelper.CreateUnlitMaterial(new Color(0.98f, 0.88f, 0.72f, 0.55f));
            int dropCount = 24;
            _rainDrops = new Transform[dropCount];
            for (int i = 0; i < dropCount; i++)
            {
                var drop = CreateDecorBox(_rainVisualRoot.transform, $"Rain_{i}",
                    new Vector3(Random.Range(-5.4f, 5.4f), Random.Range(-4.8f, 4.8f), Random.Range(-0.15f, 0.5f)),
                    new Vector3(0.035f, 0.75f, 0.035f), rainMat);
                drop.localRotation = Quaternion.Euler(0f, 0f, -6f);
                _rainDrops[i] = drop;
            }
        }

        private void BuildExteriorTree(Transform parent, Vector3 basePos, float scale, Material canopyMat)
        {
            Material trunkMat = MaterialHelper.CreateUnlitMaterial(new Color(0.16f, 0.11f, 0.09f));
            CreateDecorPrim(parent, PrimitiveType.Cylinder, "TreeTrunk",
                basePos + new Vector3(0f, 0.8f * scale, 0f),
                new Vector3(0.24f * scale, 0.85f * scale, 0.24f * scale), trunkMat);

            CreateDecorPrim(parent, PrimitiveType.Sphere, "CanopyA",
                basePos + new Vector3(0f, 2.0f * scale, 0f),
                new Vector3(1.5f, 1.35f, 0.8f) * scale, canopyMat);
            CreateDecorPrim(parent, PrimitiveType.Sphere, "CanopyB",
                basePos + new Vector3(-0.6f * scale, 1.55f * scale, 0.05f),
                new Vector3(1.1f, 1.0f, 0.7f) * scale, canopyMat);
            CreateDecorPrim(parent, PrimitiveType.Sphere, "CanopyC",
                basePos + new Vector3(0.55f * scale, 1.6f * scale, -0.05f),
                new Vector3(1.15f, 1.05f, 0.7f) * scale, canopyMat);
        }

        private void BuildStoneFireplace(Transform roomRoot)
        {
            // Cozy cottage stone fireplace on the right-back wall so the left booklet never hides it!
            var fpRoot = new GameObject("CozyStoneFireplace").transform;
            fpRoot.SetParent(roomRoot, false);
            fpRoot.localPosition = new Vector3(16.6f, -8.4f, 7.6f);
            fpRoot.localRotation = Quaternion.Euler(0f, -90f, 0f);

            Material stoneMat = MaterialHelper.GetCobbleStoneMaterial();
            Material hearthMat = MaterialHelper.CreateLitMaterial(new Color(0.32f, 0.26f, 0.22f), 0.14f, 0.0f);
            Material darkInterior = MaterialHelper.CreateLitMaterial(new Color(0.08f, 0.06f, 0.05f), 0.05f, 0.0f);
            Material oakMantle = MaterialHelper.CreateLitMaterial(new Color(0.34f, 0.20f, 0.11f), 0.28f, 0.0f);
            Material logMat = MaterialHelper.CreateLitMaterial(new Color(0.24f, 0.13f, 0.07f), 0.12f, 0.0f);

            // Hearth slab & stone chimney body
            CreateDecorBox(fpRoot, "HearthSlab", new Vector3(0f, 0.35f, 0.5f), new Vector3(6.8f, 0.7f, 3.6f), hearthMat);
            CreateDecorBox(fpRoot, "LeftPillar", new Vector3(-2.15f, 3.4f, 0.1f), new Vector3(1.9f, 5.8f, 2.4f), stoneMat);
            CreateDecorBox(fpRoot, "RightPillar", new Vector3(2.15f, 3.4f, 0.1f), new Vector3(1.9f, 5.8f, 2.4f), stoneMat);
            CreateDecorBox(fpRoot, "ChimneyBreast", new Vector3(0f, 12.6f, -0.1f), new Vector3(5.6f, 13.0f, 2.2f), stoneMat);
            CreateDecorBox(fpRoot, "FireboxBack", new Vector3(0f, 3.2f, -0.7f), new Vector3(2.8f, 5.4f, 0.6f), darkInterior);

            // Warm oak mantle shelf above fireplace (y ~ 6.5 local -> y ~ -1.9 world, visible from desk!)
            // Also raise fireplacehearth slightly or add glowing upper ember shelf so firelight is right at desk horizon!
            fpRoot.localPosition = new Vector3(16.6f, -4.6f, 7.6f); // raised hearth cottage fireplace (like Minecraft/cottage hearth!)
            CreateDecorBox(fpRoot, "HearthPedestal", new Vector3(0f, -2.0f, 0.2f), new Vector3(6.6f, 4.0f, 3.2f), stoneMat);
            CreateDecorBox(fpRoot, "OakMantle", new Vector3(0f, 6.4f, 0.45f), new Vector3(7.0f, 0.55f, 2.9f), oakMantle);

            // Crossed firewood logs (cylinders)
            var log1 = CreateDecorPrim(fpRoot, PrimitiveType.Cylinder, "Log1",
                new Vector3(-0.35f, 1.15f, 0.1f), new Vector3(0.45f, 1.15f, 0.45f), logMat);
            log1.localRotation = Quaternion.Euler(15f, 22f, 78f);
            var log2 = CreateDecorPrim(fpRoot, PrimitiveType.Cylinder, "Log2",
                new Vector3(0.35f, 1.2f, 0.2f), new Vector3(0.42f, 1.1f, 0.42f), logMat);
            log2.localRotation = Quaternion.Euler(-18f, -30f, -72f);

            // Warm organic glowing flame spheres + soft amber glow halo
            _fireFlameCore = CreateDecorPrim(fpRoot, PrimitiveType.Sphere, "FlameCore",
                new Vector3(0f, 2.0f, 0.25f), new Vector3(1.15f, 1.05f, 0.85f),
                MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.72f, 0.22f)));
            CreateDecorPrim(fpRoot, PrimitiveType.Sphere, "FlameTip",
                new Vector3(0f, 2.55f, 0.25f), new Vector3(0.65f, 0.85f, 0.65f),
                MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.90f, 0.48f)));

            _fireFlameGlow = CreateGlowHalo(fpRoot, "FireplaceGlowHalo",
                new Vector3(0f, 2.3f, 0.8f), 4.5f, new Color(1.0f, 0.56f, 0.15f, 0.62f));

            // Lightweight non-shadow warm point light from fireplace
            var fireLightGo = new GameObject("FireplaceWarmLight");
            fireLightGo.transform.SetParent(fpRoot, false);
            fireLightGo.transform.localPosition = new Vector3(0f, 2.8f, 2.4f);
            _fireplaceLight = fireLightGo.AddComponent<Light>();
            _fireplaceLight.type = LightType.Point;
            _fireplaceLight.range = 24f;
            _fireplaceLight.intensity = 1.45f;
            _fireplaceLight.color = new Color(1.0f, 0.66f, 0.30f);
            _fireplaceLight.shadows = LightShadows.None;

            // Cozy decor on the mantle: candles + trailing plant
            BuildCandle(fpRoot, new Vector3(-2.0f, 6.7f, 0.8f), 1.1f);
            BuildCandle(fpRoot, new Vector3(-1.35f, 6.7f, 0.95f), 0.75f);
            BuildPottedPlant(fpRoot, new Vector3(2.0f, 6.7f, 0.75f), 1.05f, true);
        }

        private void BuildHangingLanternsAndVines(Transform roomRoot)
        {
            float beamY = 10.35f;
            float wallZ = 14.0f;

            // 3 warm hanging lanterns suspended from the wooden beams
            BuildHangingLantern(roomRoot, new Vector3(-5.8f, beamY, wallZ - 1.2f), 2.3f);
            BuildHangingLantern(roomRoot, new Vector3(7.8f, beamY, wallZ - 1.2f), 2.5f);
            BuildHangingLantern(roomRoot, new Vector3(1.2f, 11.1f, 6.5f), 2.1f);

            // Draped organic green ivy garland + twinkling warm fairy lights across window top
            Material vineMatA = MaterialHelper.CreateLitMaterial(new Color(0.24f, 0.42f, 0.19f), 0.20f, 0.0f);
            Material vineMatB = MaterialHelper.CreateLitMaterial(new Color(0.34f, 0.52f, 0.22f), 0.20f, 0.0f);
            Material vineMatC = MaterialHelper.CreateLitMaterial(new Color(0.48f, 0.56f, 0.20f), 0.22f, 0.0f);
            Material bulbMat = MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.92f, 0.64f));

            // Curved catenary arc across the back window beam (x: -5.4 to +7.4)
            int segments = 19;
            for (int i = 0; i < segments; i++)
            {
                float u = i / (float)(segments - 1);
                float x = Mathf.Lerp(-5.4f, 7.4f, u);
                float sag = Mathf.Sin(u * Mathf.PI) * 1.15f;
                float y = 10.35f - sag;
                float z = wallZ - 0.55f;

                // Soft overlapping leaf spheres (not cubes!)
                Material leafMat = (i % 3 == 0) ? vineMatA : (i % 3 == 1 ? vineMatB : vineMatC);
                CreateDecorPrim(roomRoot, PrimitiveType.Sphere, $"GarlandLeaf_{i}",
                    new Vector3(x, y, z),
                    new Vector3(0.75f, 0.52f, 0.55f), leafMat);

                if (i % 2 == 1)
                {
                    CreateDecorPrim(roomRoot, PrimitiveType.Sphere, $"FairyBulb_{i}",
                        new Vector3(x, y - 0.26f, z - 0.15f), Vector3.one * 0.14f, bulbMat);
                    Transform halo = CreateGlowHalo(roomRoot, $"FairyHalo_{i}",
                        new Vector3(x, y - 0.26f, z - 0.2f), 0.72f, new Color(1.0f, 0.82f, 0.40f, 0.68f));
                    _fairyHalos.Add(halo);
                }
            }

            // Cascading vertical trailing ivy vines flanking the window sides
            BuildTrailingVine(roomRoot, new Vector3(-5.0f, 10.1f, wallZ - 0.5f), 6.2f, vineMatA, vineMatB, bulbMat);
            BuildTrailingVine(roomRoot, new Vector3(7.0f, 10.1f, wallZ - 0.5f), 5.6f, vineMatB, vineMatC, bulbMat);
            BuildTrailingVine(roomRoot, new Vector3(13.8f, 10.1f, wallZ - 0.5f), 4.2f, vineMatA, vineMatC, bulbMat);
        }

        private void BuildTrailingVine(Transform parent, Vector3 topPos, float length,
            Material matA, Material matB, Material bulbMat)
        {
            int count = Mathf.Max(5, Mathf.RoundToInt(length * 1.9f));
            for (int i = 0; i < count; i++)
            {
                float u = i / (float)(count - 1);
                float xOff = Mathf.Sin(u * 5.5f + topPos.x) * 0.28f;
                float y = topPos.y - u * length;
                float size = Mathf.Lerp(0.58f, 0.30f, u);
                Material mat = (i % 2 == 0) ? matA : matB;
                CreateDecorPrim(parent, PrimitiveType.Sphere, $"VineDrop_{i}",
                    new Vector3(topPos.x + xOff, y, topPos.z),
                    new Vector3(size * 1.15f, size * 0.85f, size * 0.75f), mat);

                if (i % 3 == 1)
                {
                    CreateDecorPrim(parent, PrimitiveType.Sphere, $"VineBulb_{i}",
                        new Vector3(topPos.x + xOff, y, topPos.z - 0.18f), Vector3.one * 0.11f, bulbMat);
                    Transform halo = CreateGlowHalo(parent, $"VineHalo_{i}",
                        new Vector3(topPos.x + xOff, y, topPos.z - 0.22f), 0.60f, new Color(1.0f, 0.80f, 0.38f, 0.62f));
                    _fairyHalos.Add(halo);
                }
            }
        }

        private void BuildHangingLantern(Transform parent, Vector3 anchorPos, float chainLength)
        {
            var pivot = new GameObject("HangingLantern").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = anchorPos;

            Material ironMat = MaterialHelper.CreateLitMaterial(new Color(0.16f, 0.14f, 0.13f), 0.45f, 0.5f);
            Material warmGlass = MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.85f, 0.48f));

            // Slender chain
            CreateDecorPrim(pivot, PrimitiveType.Cylinder, "Chain",
                new Vector3(0f, -chainLength * 0.5f, 0f), new Vector3(0.06f, chainLength * 0.5f, 0.06f), ironMat);

            float ly = -chainLength - 0.55f;
            // Smooth cylindrical lantern cap, glowing warm amber body, base
            CreateDecorPrim(pivot, PrimitiveType.Cylinder, "LanternCap",
                new Vector3(0f, ly + 0.55f, 0f), new Vector3(0.75f, 0.12f, 0.75f), ironMat);
            CreateDecorPrim(pivot, PrimitiveType.Cylinder, "LanternGlass",
                new Vector3(0f, ly, 0f), new Vector3(0.58f, 0.48f, 0.58f), warmGlass);
            CreateDecorPrim(pivot, PrimitiveType.Cylinder, "LanternBase",
                new Vector3(0f, ly - 0.52f, 0f), new Vector3(0.72f, 0.10f, 0.72f), ironMat);

            CreateGlowHalo(pivot, "LanternHalo", new Vector3(0f, ly, 0f), 3.4f, new Color(1.0f, 0.74f, 0.28f, 0.55f));
            _swayingLanterns.Add(pivot);
        }

        private void BuildWoodenShelvesAndDecor(Transform roomRoot)
        {
            float wallZ = 14.0f;
            Material shelfMat = MaterialHelper.CreateLitMaterial(new Color(0.42f, 0.26f, 0.15f), 0.24f, 0.0f);

            // Two staggered warm oak shelves on back-right wall (between window and fireplace)
            CreateDecorBox(roomRoot, "ShelfTop", new Vector3(11.4f, 6.4f, wallZ - 0.5f), new Vector3(6.0f, 0.28f, 1.3f), shelfMat);
            CreateDecorBox(roomRoot, "ShelfMid", new Vector3(11.4f, 3.5f, wallZ - 0.5f), new Vector3(6.0f, 0.28f, 1.3f), shelfMat);

            // Warm autumn-palette books & ceramic jars on shelves
            Color[] bookCols =
            {
                new Color(0.68f, 0.24f, 0.18f),
                new Color(0.78f, 0.54f, 0.22f),
                new Color(0.28f, 0.44f, 0.30f),
                new Color(0.56f, 0.34f, 0.24f),
                new Color(0.84f, 0.76f, 0.62f)
            };
            for (int i = 0; i < bookCols.Length; i++)
            {
                float h = 1.35f + (i % 3) * 0.24f;
                var bMat = MaterialHelper.CreateLitMaterial(bookCols[i], 0.18f, 0.0f);
                CreateDecorBox(roomRoot, $"ShelfBook_{i}",
                    new Vector3(9.0f + i * 0.48f, 6.55f + h * 0.5f, wallZ - 0.5f),
                    new Vector3(0.36f, h, 0.95f), bMat);
            }

            BuildPottedPlant(roomRoot, new Vector3(12.8f, 6.55f, wallZ - 0.5f), 0.85f, true);
            BuildCeramicVase(roomRoot, new Vector3(9.8f, 3.65f, wallZ - 0.5f), new Color(0.78f, 0.48f, 0.32f));
            BuildCandle(roomRoot, new Vector3(11.6f, 3.65f, wallZ - 0.45f), 0.95f);
            BuildCeramicVase(roomRoot, new Vector3(13.1f, 3.65f, wallZ - 0.5f), new Color(0.42f, 0.54f, 0.44f));

            // Cozy framed autumn landscape painting on back-left wall
            Material frameMat = MaterialHelper.CreateLitMaterial(new Color(0.28f, 0.17f, 0.10f), 0.25f, 0.0f);
            Material canvasMat = MaterialHelper.CreateLitMaterial(new Color(0.86f, 0.66f, 0.42f), 0.12f, 0.0f);
            CreateDecorBox(roomRoot, "ArtFrame", new Vector3(-9.8f, 5.6f, wallZ + 0.05f), new Vector3(4.6f, 5.6f, 0.22f), frameMat);
            CreateDecorBox(roomRoot, "ArtCanvas", new Vector3(-9.8f, 5.6f, wallZ - 0.08f), new Vector3(4.0f, 5.0f, 0.06f), canvasMat);
        }

        private void BuildOrganicDeskProps(Transform roomRoot)
        {
            // 1. Vintage Brass & Warm Linen Desk Lamp at back-left corner
            var lampRoot = new GameObject("VintageDeskLamp").transform;
            lampRoot.SetParent(roomRoot, false);
            lampRoot.localPosition = new Vector3(-10.0f, 0.0f, 6.0f);
            lampRoot.localRotation = Quaternion.Euler(0f, 38f, 0f);

            Material brassMat = MaterialHelper.CreateLitMaterial(new Color(0.76f, 0.56f, 0.25f), 0.62f, 0.55f);
            Material linenShade = MaterialHelper.CreateUnlitMaterial(new Color(0.98f, 0.87f, 0.62f));

            CreateDecorPrim(lampRoot, PrimitiveType.Cylinder, "LampBase",
                new Vector3(0f, 0.12f, 0f), new Vector3(1.45f, 0.12f, 1.45f), brassMat);
            var stem = CreateDecorPrim(lampRoot, PrimitiveType.Cylinder, "LampStem",
                new Vector3(0f, 1.85f, 0.15f), new Vector3(0.14f, 1.85f, 0.14f), brassMat);
            stem.localRotation = Quaternion.Euler(10f, 0f, 0f);
            CreateDecorPrim(lampRoot, PrimitiveType.Sphere, "LampShade",
                new Vector3(0f, 3.45f, 0.55f), new Vector3(1.65f, 1.15f, 1.65f), linenShade);
            CreateGlowHalo(lampRoot, "DeskLampGlow", new Vector3(0f, 3.25f, 0.55f),
                3.6f, new Color(1.0f, 0.80f, 0.42f, 0.52f));

            // 2. Smooth Ceramic Coffee Mug + Coaster + Steam Wisps at back-right corner
            var mugRoot = new GameObject("CozyCoffeeMug").transform;
            mugRoot.SetParent(roomRoot, false);
            mugRoot.localPosition = new Vector3(9.8f, 0.0f, 5.9f);

            Material coasterMat = MaterialHelper.CreateLitMaterial(new Color(0.58f, 0.36f, 0.21f), 0.18f, 0.0f);
            Material mugMat = MaterialHelper.CreateLitMaterial(new Color(0.93f, 0.86f, 0.76f), 0.58f, 0.0f);
            Material coffeeMat = MaterialHelper.CreateLitMaterial(new Color(0.22f, 0.12f, 0.06f), 0.82f, 0.0f);

            CreateDecorPrim(mugRoot, PrimitiveType.Cylinder, "Coaster",
                new Vector3(0f, 0.04f, 0f), new Vector3(1.42f, 0.04f, 1.42f), coasterMat);
            CreateDecorPrim(mugRoot, PrimitiveType.Cylinder, "MugBody",
                new Vector3(0f, 0.62f, 0f), new Vector3(1.05f, 0.58f, 1.05f), mugMat);
            CreateDecorPrim(mugRoot, PrimitiveType.Cylinder, "Coffee",
                new Vector3(0f, 1.15f, 0f), new Vector3(0.88f, 0.04f, 0.88f), coffeeMat);
            var handle = CreateDecorPrim(mugRoot, PrimitiveType.Capsule, "MugHandle",
                new Vector3(0.56f, 0.64f, 0f), new Vector3(0.24f, 0.42f, 0.24f), mugMat);
            handle.localRotation = Quaternion.Euler(0f, 0f, 12f);

            // Soft rising steam wisps
            for (int i = 0; i < 3; i++)
            {
                Transform wisp = CreateGlowHalo(mugRoot, $"Steam_{i}",
                    new Vector3(0f, 1.5f + i * 0.35f, 0f), 0.55f, new Color(1f, 0.96f, 0.90f, 0.22f));
                _steamWisps.Add(wisp);
            }

            // 3. Small Cozy Wax Candle & Potted Succulent on back edge of desk
            BuildCandle(roomRoot, new Vector3(8.1f, 0.0f, 6.45f), 0.9f);
            BuildPottedPlant(roomRoot, new Vector3(-9.7f, 0.0f, 3.2f), 0.78f, false);
        }

        private void BuildPottedPlant(Transform parent, Vector3 basePos, float scale, bool trailing)
        {
            Material potMat = MaterialHelper.CreateLitMaterial(new Color(0.75f, 0.39f, 0.23f), 0.22f, 0.0f);
            Material soilMat = MaterialHelper.CreateLitMaterial(new Color(0.20f, 0.14f, 0.10f), 0.05f, 0.0f);
            Material leafDark = MaterialHelper.CreateLitMaterial(new Color(0.22f, 0.44f, 0.20f), 0.24f, 0.0f);
            Material leafLight = MaterialHelper.CreateLitMaterial(new Color(0.36f, 0.56f, 0.24f), 0.24f, 0.0f);

            CreateDecorPrim(parent, PrimitiveType.Cylinder, "TerracottaPot",
                basePos + new Vector3(0f, 0.48f * scale, 0f),
                new Vector3(0.95f, 0.48f, 0.95f) * scale, potMat);
            CreateDecorPrim(parent, PrimitiveType.Cylinder, "PotRim",
                basePos + new Vector3(0f, 0.92f * scale, 0f),
                new Vector3(1.06f, 0.11f, 1.06f) * scale, potMat);
            CreateDecorPrim(parent, PrimitiveType.Cylinder, "Soil",
                basePos + new Vector3(0f, 0.95f * scale, 0f),
                new Vector3(0.86f, 0.05f, 0.86f) * scale, soilMat);

            // Organic clustered spherical leaves
            Vector3[] offsets =
            {
                new Vector3(0f, 1.38f, 0f),
                new Vector3(-0.38f, 1.24f, 0.22f),
                new Vector3(0.40f, 1.22f, 0.15f),
                new Vector3(-0.18f, 1.28f, -0.35f),
                new Vector3(0.22f, 1.30f, -0.30f)
            };
            for (int i = 0; i < offsets.Length; i++)
            {
                CreateDecorPrim(parent, PrimitiveType.Sphere, $"PlantLeaf_{i}",
                    basePos + offsets[i] * scale,
                    new Vector3(0.68f, 0.54f, 0.68f) * scale, i % 2 == 0 ? leafDark : leafLight);
            }

            if (trailing)
            {
                for (int i = 0; i < 4; i++)
                {
                    CreateDecorPrim(parent, PrimitiveType.Sphere, $"TrailLeaf_{i}",
                        basePos + new Vector3(0.45f + i * 0.08f, 0.95f - i * 0.28f, -0.32f) * scale,
                        Vector3.one * (0.38f - i * 0.05f) * scale, i % 2 == 0 ? leafLight : leafDark);
                }
            }
        }

        private void BuildCeramicVase(Transform parent, Vector3 basePos, Color color)
        {
            Material mat = MaterialHelper.CreateLitMaterial(color, 0.48f, 0.05f);
            CreateDecorPrim(parent, PrimitiveType.Sphere, "VaseBody",
                basePos + new Vector3(0f, 0.52f, 0f), new Vector3(0.82f, 1.02f, 0.82f), mat);
            CreateDecorPrim(parent, PrimitiveType.Cylinder, "VaseNeck",
                basePos + new Vector3(0f, 1.05f, 0f), new Vector3(0.36f, 0.26f, 0.36f), mat);
        }

        private void BuildCandle(Transform parent, Vector3 basePos, float scale)
        {
            Material waxMat = MaterialHelper.CreateLitMaterial(new Color(0.95f, 0.89f, 0.76f), 0.32f, 0.0f);
            Material flameMat = MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.88f, 0.45f));

            CreateDecorPrim(parent, PrimitiveType.Cylinder, "CandleWax",
                basePos + new Vector3(0f, 0.45f * scale, 0f),
                new Vector3(0.46f, 0.45f, 0.46f) * scale, waxMat);
            CreateDecorPrim(parent, PrimitiveType.Sphere, "CandleFlame",
                basePos + new Vector3(0f, 1.02f * scale, 0f),
                new Vector3(0.14f, 0.26f, 0.14f) * scale, flameMat);
            CreateGlowHalo(parent, "CandleGlow",
                basePos + new Vector3(0f, 1.05f * scale, 0f),
                1.35f * scale, new Color(1.0f, 0.72f, 0.28f, 0.58f));
        }

        private Transform CreateGlowHalo(Transform parent, string name, Vector3 localPos, float size, Color color)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(parent, false);
            quad.transform.localPosition = localPos;
            quad.transform.localScale = Vector3.one * size;
            var mr = quad.GetComponent<MeshRenderer>();
            mr.sharedMaterial = MaterialHelper.CreateSoftGlowMaterial(color);
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            _billboardHalos.Add(quad.transform);
            return quad.transform;
        }

        private static Transform CreateDecorBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            return CreateDecorPrim(parent, PrimitiveType.Cube, name, pos, scale, mat);
        }

        private static Transform CreateDecorPrim(Transform parent, PrimitiveType type, string name,
            Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        private static Material CreateAutumnSunsetSkyMaterial()
        {
            int w = 64, h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;

            Color horizon = new Color(0.98f, 0.64f, 0.32f);   // warm golden amber sunset
            Color lowSky = new Color(0.84f, 0.45f, 0.34f);    // warm terracotta-peach
            Color midSky = new Color(0.38f, 0.26f, 0.38f);    // soft twilight mauve
            Color topSky = new Color(0.14f, 0.14f, 0.26f);    // calm dusk indigo

            var rng = new System.Random(2026);
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1);
                Color rowCol;
                if (t < 0.28f)
                    rowCol = Color.Lerp(horizon, lowSky, t / 0.28f);
                else if (t < 0.62f)
                    rowCol = Color.Lerp(lowSky, midSky, (t - 0.28f) / 0.34f);
                else
                    rowCol = Color.Lerp(midSky, topSky, (t - 0.62f) / 0.38f);

                for (int x = 0; x < w; x++)
                {
                    Color c = rowCol;
                    // Subtle warm sunset clouds
                    float cloud = Mathf.PerlinNoise(x * 0.08f, y * 0.14f);
                    if (t > 0.12f && t < 0.58f && cloud > 0.62f)
                    {
                        float k = (cloud - 0.62f) * 1.1f;
                        c = Color.Lerp(c, new Color(1.0f, 0.78f, 0.50f), Mathf.Clamp01(k * 0.45f));
                    }
                    else if (t > 0.68f && rng.NextDouble() > 0.993)
                    {
                        c = Color.Lerp(c, new Color(1f, 0.96f, 0.84f), 0.75f);
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();

            var mat = MaterialHelper.CreateUnlitMaterial(Color.white);
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            return mat;
        }
    }
}
