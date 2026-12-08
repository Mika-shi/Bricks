using UnityEngine;
using UnityEngine.Rendering;

namespace BrickChill
{
    public class CozyRoomBuilder : MonoBehaviour
    {
        private GameObject _rainVisualRoot;
        private Transform[] _rainDrops;
        private bool _rainActive = true;

        public void BuildRoom(Transform deskRoot)
        {
            var roomRoot = new GameObject("CozyLoFiRoom").transform;
            roomRoot.SetParent(transform, false);

            BuildDeskLegs(deskRoot);
            BuildFloorAndWalls(roomRoot);
            BuildLoFiWindowAndSkyline(roomRoot);
            BuildWallShelfAndArt(roomRoot);
            BuildDeskProps(roomRoot);
        }

        public void SetRainVisualActive(bool active)
        {
            _rainActive = active;
            if (_rainVisualRoot != null)
                _rainVisualRoot.SetActive(active);
        }

        private void Update()
        {
            if (!_rainActive || _rainDrops == null) return;
            float dt = Time.deltaTime;
            for (int i = 0; i < _rainDrops.Length; i++)
            {
                Transform d = _rainDrops[i];
                if (d == null) continue;
                Vector3 p = d.localPosition;
                p.y -= (11f + (i % 5) * 1.4f) * dt;
                p.x -= 1.2f * dt;
                if (p.y < -5.5f)
                {
                    p.y = 5.5f;
                    p.x = ((i * 1.73f) % 13f) - 6.5f;
                }
                d.localPosition = p;
            }
        }

        private void BuildDeskLegs(Transform deskRoot)
        {
            Material legMat = MaterialHelper.CreateLitMaterial(new Color(0.32f, 0.21f, 0.14f), 0.22f, 0.0f);
            float legH = 7.5f;
            float legY = -1.0f - legH * 0.5f;
            Vector3[] corners =
            {
                new Vector3(-10.2f, legY, -6.7f),
                new Vector3(10.2f, legY, -6.7f),
                new Vector3(-10.2f, legY, 6.7f),
                new Vector3(10.2f, legY, 6.7f)
            };

            for (int i = 0; i < corners.Length; i++)
            {
                CreateDecorBox(deskRoot, $"DeskLeg_{i}", corners[i], new Vector3(0.75f, legH, 0.75f), legMat, false);
            }
        }

        private void BuildFloorAndWalls(Transform roomRoot)
        {
            Material floorMat = MaterialHelper.CreateLitMaterial(new Color(0.29f, 0.22f, 0.17f), 0.18f, 0.0f);
            Material rugMat = MaterialHelper.CreateLitMaterial(new Color(0.56f, 0.42f, 0.34f), 0.08f, 0.0f);
            Material wallMat = MaterialHelper.CreateLitMaterial(new Color(0.34f, 0.31f, 0.37f), 0.10f, 0.0f);
            Material trimMat = MaterialHelper.CreateLitMaterial(new Color(0.24f, 0.18f, 0.14f), 0.20f, 0.0f);

            // Floor & rug
            CreateDecorBox(roomRoot, "RoomFloor", new Vector3(0f, -8.7f, 2f), new Vector3(56f, 0.4f, 48f), floorMat, false);
            CreateDecorBox(roomRoot, "CozyRug", new Vector3(0f, -8.46f, 0f), new Vector3(26f, 0.08f, 19f), rugMat, false);

            // Back wall split around the window opening (window x: -6.5..6.5, y: 0.5..10.5)
            float wallZ = 18.5f;
            CreateDecorBox(roomRoot, "BackWallBottom", new Vector3(0f, -4.0f, wallZ), new Vector3(56f, 9.2f, 0.6f), wallMat, false);
            CreateDecorBox(roomRoot, "BackWallTop", new Vector3(0f, 14.2f, wallZ), new Vector3(56f, 7.6f, 0.6f), wallMat, false);
            CreateDecorBox(roomRoot, "BackWallLeft", new Vector3(-17.25f, 5.5f, wallZ), new Vector3(21.5f, 10.2f, 0.6f), wallMat, false);
            CreateDecorBox(roomRoot, "BackWallRight", new Vector3(17.25f, 5.5f, wallZ), new Vector3(21.5f, 10.2f, 0.6f), wallMat, false);

            // Side wall (left) for cozy room corner feel
            CreateDecorBox(roomRoot, "LeftWall", new Vector3(-24f, 4.5f, 1f), new Vector3(0.6f, 27f, 40f), wallMat, false);
            CreateDecorBox(roomRoot, "RightWall", new Vector3(26f, 4.5f, 1f), new Vector3(0.6f, 27f, 40f), wallMat, false);

            // Baseboard trim
            CreateDecorBox(roomRoot, "BaseboardBack", new Vector3(0f, -8.1f, wallZ - 0.35f), new Vector3(56f, 0.8f, 0.2f), trimMat, false);
        }

        private void BuildLoFiWindowAndSkyline(Transform roomRoot)
        {
            float wallZ = 18.5f;
            Material frameMat = MaterialHelper.CreateLitMaterial(new Color(0.28f, 0.19f, 0.13f), 0.25f, 0.0f);

            // Window wooden frame & sill
            CreateDecorBox(roomRoot, "WindowSill", new Vector3(0f, 0.35f, wallZ - 0.55f), new Vector3(14.4f, 0.45f, 1.4f), frameMat, false);
            CreateDecorBox(roomRoot, "WindowTopFrame", new Vector3(0f, 10.55f, wallZ - 0.15f), new Vector3(13.8f, 0.45f, 0.8f), frameMat, false);
            CreateDecorBox(roomRoot, "WindowLeftFrame", new Vector3(-6.7f, 5.45f, wallZ - 0.15f), new Vector3(0.45f, 10.4f, 0.8f), frameMat, false);
            CreateDecorBox(roomRoot, "WindowRightFrame", new Vector3(6.7f, 5.45f, wallZ - 0.15f), new Vector3(0.45f, 10.4f, 0.8f), frameMat, false);

            // Cross mullions
            CreateDecorBox(roomRoot, "MullionV", new Vector3(0f, 5.45f, wallZ - 0.1f), new Vector3(0.24f, 10.0f, 0.3f), frameMat, false);
            CreateDecorBox(roomRoot, "MullionH", new Vector3(0f, 5.45f, wallZ - 0.1f), new Vector3(13.2f, 0.24f, 0.3f), frameMat, false);

            // Twilight sky backdrop outside the window
            var sky = GameObject.CreatePrimitive(PrimitiveType.Quad);
            sky.name = "TwilightSky";
            Destroy(sky.GetComponent<Collider>());
            sky.transform.SetParent(roomRoot, false);
            sky.transform.localPosition = new Vector3(0f, 6.2f, wallZ + 6.5f);
            sky.transform.localScale = new Vector3(26f, 16f, 1f);
            var skyRenderer = sky.GetComponent<MeshRenderer>();
            skyRenderer.sharedMaterial = CreateSkyBackdropMaterial();
            skyRenderer.shadowCastingMode = ShadowCastingMode.Off;
            skyRenderer.receiveShadows = false;

            // Warm glowing moon
            var moon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            moon.name = "Moon";
            Destroy(moon.GetComponent<Collider>());
            moon.transform.SetParent(roomRoot, false);
            moon.transform.localPosition = new Vector3(-4.2f, 8.8f, wallZ + 5.5f);
            moon.transform.localScale = Vector3.one * 1.45f;
            var moonMr = moon.GetComponent<MeshRenderer>();
            moonMr.sharedMaterial = MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.94f, 0.78f));
            moonMr.shadowCastingMode = ShadowCastingMode.Off;
            moonMr.receiveShadows = false;

            // Stylized city skyline silhouettes + warm lit windows
            Material buildingMat = MaterialHelper.CreateUnlitMaterial(new Color(0.11f, 0.10f, 0.19f));
            Material warmWinMat = MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.82f, 0.45f));

            float[] bx = { -7.5f, -4.5f, -1.6f, 1.4f, 4.4f, 7.2f };
            float[] bw = { 2.8f, 2.5f, 3.0f, 2.6f, 3.1f, 2.6f };
            float[] bh = { 5.2f, 7.0f, 4.6f, 6.4f, 5.5f, 6.8f };

            for (int i = 0; i < bx.Length; i++)
            {
                float h = bh[i];
                CreateDecorBox(roomRoot, $"Skyline_{i}",
                    new Vector3(bx[i], 0.0f + h * 0.5f, wallZ + 4.4f),
                    new Vector3(bw[i], h, 0.4f), buildingMat, false);

                // A few cozy warm apartment windows
                for (int wy = 0; wy < 3; wy++)
                {
                    float yPos = 1.6f + wy * 1.35f;
                    if (yPos > h - 0.6f) continue;
                    float xOff = ((i + wy) % 2 == 0) ? -0.45f : 0.45f;
                    CreateDecorBox(roomRoot, $"CityWin_{i}_{wy}",
                        new Vector3(bx[i] + xOff, yPos, wallZ + 4.15f),
                        new Vector3(0.42f, 0.55f, 0.08f), warmWinMat, false);
                }
            }

            // Subtle animated rain streaks right outside the glass
            _rainVisualRoot = new GameObject("WindowRain");
            _rainVisualRoot.transform.SetParent(roomRoot, false);
            _rainVisualRoot.transform.localPosition = new Vector3(0f, 5.5f, wallZ + 0.8f);

            Material rainMat = MaterialHelper.CreateUnlitMaterial(new Color(0.75f, 0.84f, 0.96f));
            int dropCount = 26;
            _rainDrops = new Transform[dropCount];
            for (int i = 0; i < dropCount; i++)
            {
                var drop = CreateDecorBox(_rainVisualRoot.transform, $"Rain_{i}",
                    new Vector3(Random.Range(-6.2f, 6.2f), Random.Range(-5.0f, 5.0f), Random.Range(-0.2f, 0.8f)),
                    new Vector3(0.045f, 0.85f, 0.045f), rainMat, false);
                drop.localRotation = Quaternion.Euler(0f, 0f, -7f);
                _rainDrops[i] = drop;
            }

            // Cozy little plant pot sitting on the window sill
            Material potMat = MaterialHelper.CreateLitMaterial(new Color(0.76f, 0.41f, 0.25f), 0.2f, 0.0f);
            Material leafMat = MaterialHelper.CreateLitMaterial(new Color(0.25f, 0.56f, 0.30f), 0.25f, 0.0f);
            CreateDecorBox(roomRoot, "SillPot", new Vector3(4.6f, 1.15f, wallZ - 0.55f), new Vector3(0.95f, 1.1f, 0.95f), potMat, false);
            CreateDecorBox(roomRoot, "SillPlant1", new Vector3(4.6f, 2.0f, wallZ - 0.55f), new Vector3(1.25f, 0.95f, 1.1f), leafMat, false);
        }

        private void BuildWallShelfAndArt(Transform roomRoot)
        {
            float wallZ = 18.0f;
            Material shelfMat = MaterialHelper.CreateLitMaterial(new Color(0.45f, 0.30f, 0.19f), 0.24f, 0.0f);

            // Floating wooden shelf to the right of the window
            CreateDecorBox(roomRoot, "WallShelf", new Vector3(12.2f, 5.2f, wallZ - 0.55f), new Vector3(6.4f, 0.32f, 1.5f), shelfMat, false);

            // Colorful little books on the shelf
            Color[] bookCols =
            {
                new Color(0.74f, 0.24f, 0.22f),
                new Color(0.24f, 0.45f, 0.64f),
                new Color(0.84f, 0.67f, 0.24f),
                new Color(0.32f, 0.56f, 0.38f),
                new Color(0.55f, 0.36f, 0.58f)
            };
            for (int i = 0; i < bookCols.Length; i++)
            {
                float h = 1.6f + (i % 3) * 0.28f;
                var bMat = MaterialHelper.CreateLitMaterial(bookCols[i], 0.18f, 0.0f);
                CreateDecorBox(roomRoot, $"Book_{i}",
                    new Vector3(9.8f + i * 0.55f, 5.36f + h * 0.5f, wallZ - 0.55f),
                    new Vector3(0.42f, h, 1.1f), bMat, false);
            }

            // Cozy framed poster on the left side of the back wall
            Material frameMat = MaterialHelper.CreateLitMaterial(new Color(0.22f, 0.16f, 0.12f), 0.25f, 0.0f);
            Material artMat = MaterialHelper.CreateLitMaterial(new Color(0.92f, 0.78f, 0.56f), 0.15f, 0.0f);
            CreateDecorBox(roomRoot, "PosterFrame", new Vector3(-12.2f, 6.4f, wallZ - 0.05f), new Vector3(4.2f, 5.2f, 0.22f), frameMat, false);
            CreateDecorBox(roomRoot, "PosterCanvas", new Vector3(-12.2f, 6.4f, wallZ - 0.18f), new Vector3(3.6f, 4.6f, 0.08f), artMat, false);
        }

        private void BuildDeskProps(Transform roomRoot)
        {
            // Warm Desk Lamp sitting outside the back-left corner of the tray
            var lampRoot = new GameObject("CozyDeskLamp").transform;
            lampRoot.SetParent(roomRoot, false);
            lampRoot.localPosition = new Vector3(-10.1f, 0.0f, 6.2f);
            lampRoot.localRotation = Quaternion.Euler(0f, 38f, 0f);

            Material metalMat = MaterialHelper.CreateLitMaterial(new Color(0.22f, 0.24f, 0.27f), 0.55f, 0.4f);
            Material shadeMat = MaterialHelper.CreateLitMaterial(new Color(0.84f, 0.58f, 0.22f), 0.35f, 0.1f);
            Material bulbMat = MaterialHelper.CreateUnlitMaterial(new Color(1.0f, 0.93f, 0.72f));

            CreateDecorBox(lampRoot, "LampBase", new Vector3(0f, 0.14f, 0f), new Vector3(1.5f, 0.28f, 1.5f), metalMat, false);
            var arm1 = CreateDecorBox(lampRoot, "LampArm1", new Vector3(0f, 1.65f, -0.15f), new Vector3(0.2f, 3.1f, 0.2f), metalMat, false);
            arm1.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            var arm2 = CreateDecorBox(lampRoot, "LampArm2", new Vector3(0f, 3.1f, 0.65f), new Vector3(0.18f, 2.2f, 0.18f), metalMat, false);
            arm2.localRotation = Quaternion.Euler(58f, 0f, 0f);
            var shade = CreateDecorBox(lampRoot, "LampShade", new Vector3(0f, 3.35f, 1.45f), new Vector3(1.3f, 0.9f, 1.3f), shadeMat, false);
            shade.localRotation = Quaternion.Euler(28f, 0f, 0f);
            CreateDecorBox(lampRoot, "LampBulb", new Vector3(0f, 3.05f, 1.55f), new Vector3(0.65f, 0.45f, 0.65f), bulbMat, false);

            // Cozy Ceramic Coffee Mug near back-right corner (outside play area)
            var mugRoot = new GameObject("CoffeeMug").transform;
            mugRoot.SetParent(roomRoot, false);
            mugRoot.localPosition = new Vector3(9.8f, 0.0f, 6.2f);

            Material mugMat = MaterialHelper.CreateLitMaterial(new Color(0.92f, 0.89f, 0.83f), 0.6f, 0.0f);
            Material coffeeMat = MaterialHelper.CreateLitMaterial(new Color(0.20f, 0.12f, 0.07f), 0.8f, 0.0f);

            var mugBody = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mugBody.name = "MugBody";
            Destroy(mugBody.GetComponent<Collider>());
            mugBody.transform.SetParent(mugRoot, false);
            mugBody.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            mugBody.transform.localScale = new Vector3(1.05f, 0.6f, 1.05f);
            var mugMr = mugBody.GetComponent<MeshRenderer>();
            mugMr.sharedMaterial = mugMat;
            mugMr.shadowCastingMode = ShadowCastingMode.Off;

            var coffee = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coffee.name = "Coffee";
            Destroy(coffee.GetComponent<Collider>());
            coffee.transform.SetParent(mugRoot, false);
            coffee.transform.localPosition = new Vector3(0f, 1.16f, 0f);
            coffee.transform.localScale = new Vector3(0.88f, 0.05f, 0.88f);
            var coffeeMr = coffee.GetComponent<MeshRenderer>();
            coffeeMr.sharedMaterial = coffeeMat;
            coffeeMr.shadowCastingMode = ShadowCastingMode.Off;

            CreateDecorBox(mugRoot, "MugHandle", new Vector3(0.62f, 0.62f, 0f), new Vector3(0.32f, 0.68f, 0.18f), mugMat, false);
        }

        private static Transform CreateDecorBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool castShadows)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return go.transform;
        }

        private static Material CreateSkyBackdropMaterial()
        {
            int w = 64, h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;

            Color bottomCol = new Color(0.45f, 0.29f, 0.42f); // warm dusk mauve-rose
            Color midCol = new Color(0.18f, 0.17f, 0.34f);    // twilight indigo
            Color topCol = new Color(0.08f, 0.09f, 0.20f);    // deep lo-fi night

            var rng = new System.Random(2026);
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1);
                Color rowCol = t < 0.45f
                    ? Color.Lerp(bottomCol, midCol, t / 0.45f)
                    : Color.Lerp(midCol, topCol, (t - 0.45f) / 0.55f);

                for (int x = 0; x < w; x++)
                {
                    Color c = rowCol;
                    if (t > 0.45f && rng.NextDouble() > 0.992)
                    {
                        float star = (float)(0.6 + rng.NextDouble() * 0.4);
                        c = Color.Lerp(c, new Color(1f, 0.97f, 0.88f), star);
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
