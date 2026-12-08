using System.Collections.Generic;
using UnityEngine;

namespace BrickChill
{
    public class GameBootstrap : MonoBehaviour
    {
        private List<LegoSetDefinition> _sets;
        private int _activeSetIndex;

        private Transform _deskRoot;
        private Transform _looseRoot;
        private Light _deskDirectionalLight;
        private CozyRoomBuilder _roomBuilder;
        private BuildGrid _buildGrid;
        private BagSpawner _bagSpawner;
        private CameraOrbitController _orbit;
        private DeskInteractionController _interaction;
        private InstructionStudioRenderer _studio;
        private BookletUIController _ui;
        private bool _completedNotified;

        private void Start()
        {
            ApplyDefaultPerformanceSettings();
            LoFiAudioEngine.EnsureExists();
            _sets = StarterSets.CreateAllSets();

            SetupEnvironment();
            SetupControllers();
            LoadSet(0);
        }

        private void ApplyDefaultPerformanceSettings()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
            QualitySettings.antiAliasing = 2;
            QualitySettings.pixelLightCount = 2;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.shadowDistance = 35f;
        }

        private void ApplyEcoMode(bool ecoEnabled)
        {
            if (ecoEnabled)
            {
                Application.targetFrameRate = 45;
                QualitySettings.antiAliasing = 0;
                QualitySettings.shadowDistance = 0f;
                RenderSettings.fog = false;
                if (_deskDirectionalLight != null)
                    _deskDirectionalLight.shadows = LightShadows.None;
                _roomBuilder?.SetEcoMode(true);
            }
            else
            {
                ApplyDefaultPerformanceSettings();
                RenderSettings.fog = true;
                if (_deskDirectionalLight != null)
                    _deskDirectionalLight.shadows = LightShadows.Soft;
                _roomBuilder?.SetEcoMode(false);
            }
        }

        private void SetupEnvironment()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.18f, 0.12f, 0.09f);
            mainCam.farClipPlane = 85f;

            // Warm golden-hour sunlight & cottage glow
            Light existingDir = FindAnyObjectByType<Light>();
            if (existingDir == null || existingDir.type != LightType.Directional)
            {
                var lightGo = new GameObject("DeskLampLight");
                existingDir = lightGo.AddComponent<Light>();
                existingDir.type = LightType.Directional;
            }
            existingDir.color = new Color(1.0f, 0.88f, 0.72f);
            existingDir.intensity = 1.25f;
            existingDir.shadows = LightShadows.Soft;
            existingDir.shadowStrength = 0.62f;
            existingDir.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
            _deskDirectionalLight = existingDir;

            RenderSettings.ambientLight = new Color(0.38f, 0.29f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.24f, 0.16f, 0.11f);
            RenderSettings.fogStartDistance = 24f;
            RenderSettings.fogEndDistance = 64f;

            // Wooden Workbench
            _deskRoot = new GameObject("WoodenDesk").transform;
            var tableTop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tableTop.name = "DeskSurface";
            tableTop.transform.SetParent(_deskRoot, false);
            tableTop.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            tableTop.transform.localScale = new Vector3(22f, 1f, 15f);
            tableTop.GetComponent<MeshRenderer>().sharedMaterial = MaterialHelper.GetWoodDeskMaterial();

            // Subtle raised wooden tray rims + invisible containment walls so pieces never fly off
            CreateRim("RimNorth", new Vector3(0f, 0.25f, 7.65f), new Vector3(22.6f, 0.7f, 0.35f));
            CreateRim("RimSouth", new Vector3(0f, 0.25f, -7.65f), new Vector3(22.6f, 0.7f, 0.35f));
            CreateRim("RimEast", new Vector3(11.15f, 0.25f, 0f), new Vector3(0.35f, 0.7f, 15.0f));
            CreateRim("RimWest", new Vector3(-11.15f, 0.25f, 0f), new Vector3(0.35f, 0.7f, 15.0f));

            CreateInvisibleWall("WallNorth", new Vector3(0f, 3.0f, 7.65f), new Vector3(23f, 6f, 0.5f));
            CreateInvisibleWall("WallSouth", new Vector3(0f, 3.0f, -7.65f), new Vector3(23f, 6f, 0.5f));
            CreateInvisibleWall("WallEast", new Vector3(11.15f, 3.0f, 0f), new Vector3(0.5f, 6f, 15.5f));
            CreateInvisibleWall("WallWest", new Vector3(-11.15f, 3.0f, 0f), new Vector3(0.5f, 6f, 15.5f));

            _roomBuilder = gameObject.AddComponent<CozyRoomBuilder>();
            _roomBuilder.BuildRoom(_deskRoot);

            _looseRoot = new GameObject("LooseBricksRoot").transform;
        }

        private void CreateInvisibleWall(string name, Vector3 pos, Vector3 size)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(_deskRoot, false);
            wall.transform.localPosition = pos;
            var col = wall.AddComponent<BoxCollider>();
            col.size = size;
        }

        private void CreateRim(string name, Vector3 pos, Vector3 scale)
        {
            var rim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rim.name = name;
            rim.transform.SetParent(_deskRoot, false);
            rim.transform.localPosition = pos;
            rim.transform.localScale = scale;
            rim.GetComponent<MeshRenderer>().sharedMaterial = MaterialHelper.CreateLitMaterial(
                new Color(0.42f, 0.29f, 0.19f), 0.25f, 0.0f);
        }

        private void SetupControllers()
        {
            _buildGrid = gameObject.AddComponent<BuildGrid>();
            _buildGrid.Initialize(_deskRoot);

            _bagSpawner = gameObject.AddComponent<BagSpawner>();
            _bagSpawner.Initialize(_deskRoot, _looseRoot);

            _orbit = Camera.main.gameObject.AddComponent<CameraOrbitController>();
            _orbit.Initialize(_buildGrid.GetBuildCenterWorld() + new Vector3(1.8f, 0f, 0f));

            _interaction = gameObject.AddComponent<DeskInteractionController>();
            _interaction.Initialize(Camera.main, _orbit, _buildGrid, _bagSpawner);
            _interaction.OnAssemblyChanged += HandleAssemblyChanged;

            _studio = gameObject.AddComponent<InstructionStudioRenderer>();
            _studio.Initialize(_deskDirectionalLight);

            _ui = gameObject.AddComponent<BookletUIController>();
            _ui.Initialize(_studio, _sets);
            _ui.OnSelectSetRequested += LoadSet;
            _ui.OnResetSetRequested += () => LoadSet(_activeSetIndex);
            _ui.OnNextSetRequested += () => LoadSet((_activeSetIndex + 1) % _sets.Count);
            _ui.OnRainToggled += on => _roomBuilder?.SetRainVisualActive(on);
            _ui.OnEcoModeToggled += ApplyEcoMode;

            _bagSpawner.OnBagStateChanged += opened => _ui.SetBagOpenedState(opened);
        }

        private void LoadSet(int index)
        {
            if (index < 0 || index >= _sets.Count) return;
            _activeSetIndex = index;
            _completedNotified = false;

            LegoSetDefinition set = _sets[index];
            _buildGrid.ClearAll();
            _bagSpawner.PrepareBagForSet();
            _interaction.SetActiveSet(set);
            _ui.LoadSet(set, index);
        }

        private void HandleAssemblyChanged()
        {
            LegoSetDefinition set = _sets[_activeSetIndex];
            bool done = _buildGrid.MatchesSet(set);
            bool allPlaced = _buildGrid.PlacedBricks.Count == set.TotalBrickCount;
            _ui.SetCompletedState(done, allPlaced && !done);

            if (done && !_completedNotified)
            {
                _completedNotified = true;
                LoFiAudioEngine.Instance?.PlayCompleteChime();
            }
        }
    }
}
