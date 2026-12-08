using System.Collections.Generic;
using UnityEngine;

namespace BrickChill
{
    public class InstructionStudioRenderer : MonoBehaviour
    {
        public RenderTexture StepTexture { get; private set; }

        private Transform _studioRoot;
        private Transform _modelHolder;
        private Transform _iconHolder;
        private Camera _stepCamera;
        private Camera _iconCamera;
        private Light _deskDirectionalLight;
        private Light _studioDirLight;
        private Light _studioFillLight;
        private float _previewYaw = 35f;

        private readonly Dictionary<BrickSpec, Texture2D> _iconCache = new Dictionary<BrickSpec, Texture2D>();

        public void Initialize(Light deskDirectionalLight)
        {
            _deskDirectionalLight = deskDirectionalLight;

            _studioRoot = new GameObject("InstructionStudio").transform;
            _studioRoot.position = new Vector3(0f, -400f, 0f);

            _modelHolder = new GameObject("StepModelHolder").transform;
            _modelHolder.SetParent(_studioRoot, false);

            _iconHolder = new GameObject("IconHolder").transform;
            _iconHolder.SetParent(_studioRoot, false);
            _iconHolder.localPosition = new Vector3(24f, 0f, 0f);

            StepTexture = new RenderTexture(512, 640, 24, RenderTextureFormat.ARGB32);
            StepTexture.antiAliasing = 2;
            StepTexture.Create();

            var stepCamGo = new GameObject("StepStudioCamera");
            stepCamGo.transform.SetParent(_studioRoot, false);
            _stepCamera = stepCamGo.AddComponent<Camera>();
            _stepCamera.clearFlags = CameraClearFlags.SolidColor;
            _stepCamera.backgroundColor = new Color(0.95f, 0.93f, 0.89f, 1f);
            _stepCamera.targetTexture = StepTexture;
            _stepCamera.nearClipPlane = 0.1f;
            _stepCamera.farClipPlane = 45f;
            _stepCamera.fieldOfView = 30f;
            _stepCamera.enabled = false;

            var iconCamGo = new GameObject("IconStudioCamera");
            iconCamGo.transform.SetParent(_studioRoot, false);
            _iconCamera = iconCamGo.AddComponent<Camera>();
            _iconCamera.clearFlags = CameraClearFlags.SolidColor;
            _iconCamera.backgroundColor = new Color(1f, 1f, 1f, 1f);
            _iconCamera.nearClipPlane = 0.1f;
            _iconCamera.farClipPlane = 30f;
            _iconCamera.fieldOfView = 28f;
            _iconCamera.enabled = false;

            var keyGo = new GameObject("StudioKeyDirLight");
            keyGo.transform.SetParent(_studioRoot, false);
            keyGo.transform.rotation = Quaternion.Euler(42f, -32f, 0f);
            _studioDirLight = keyGo.AddComponent<Light>();
            _studioDirLight.type = LightType.Directional;
            _studioDirLight.color = Color.white;
            _studioDirLight.intensity = 0.92f;
            _studioDirLight.shadows = LightShadows.None;
            _studioDirLight.enabled = false;

            var fillGo = new GameObject("StudioFillDirLight");
            fillGo.transform.SetParent(_studioRoot, false);
            fillGo.transform.rotation = Quaternion.Euler(20f, 145f, 0f);
            _studioFillLight = fillGo.AddComponent<Light>();
            _studioFillLight.type = LightType.Directional;
            _studioFillLight.color = new Color(0.95f, 0.97f, 1f);
            _studioFillLight.intensity = 0.34f;
            _studioFillLight.shadows = LightShadows.None;
            _studioFillLight.enabled = false;
        }

        public void RotatePreview(float deltaYaw)
        {
            _previewYaw += deltaYaw;
        }

        private static void ClearChildrenImmediate(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                GameObject child = parent.GetChild(i).gameObject;
                child.SetActive(false);
                DestroyImmediate(child);
            }
        }

        public void RenderStep(LegoSetDefinition set, int maxStepIndex)
        {
            if (set == null || _modelHolder == null) return;

            ClearChildrenImmediate(_modelHolder);

            var bounds = new Bounds();
            bool hasBounds = false;

            for (int s = 0; s <= maxStepIndex && s < set.steps.Count; s++)
            {
                foreach (var pl in set.steps[s].placements)
                {
                    BrickPiece piece = BrickPiece.Create(pl.spec, _modelHolder, false);
                    piece.SetPlacedState(_modelHolder, pl.gridPos, pl.rotationSteps);

                    var mr = piece.GetComponent<MeshRenderer>();
                    if (mr != null)
                    {
                        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        mr.receiveShadows = false;
                        if (!hasBounds)
                        {
                            bounds = mr.bounds;
                            hasBounds = true;
                        }
                        else
                        {
                            bounds.Encapsulate(mr.bounds);
                        }
                    }
                }
            }

            Vector3 center = hasBounds ? bounds.center : _modelHolder.position;
            float radius = hasBounds ? Mathf.Max(1.5f, bounds.extents.magnitude) : 2.0f;
            float dist = radius * 3.25f;

            Quaternion camRot = Quaternion.Euler(28f, _previewYaw, 0f);
            _stepCamera.transform.position = center + camRot * new Vector3(0f, 0f, -dist);
            _stepCamera.transform.LookAt(center);

            RenderWithStudioLights(_stepCamera);
        }

        public Texture2D GetOrRenderPartIcon(BrickSpec spec)
        {
            if (_iconCache.TryGetValue(spec, out Texture2D cached) && cached != null)
                return cached;

            ClearChildrenImmediate(_iconHolder);

            BrickPiece piece = BrickPiece.Create(spec, _iconHolder, false);
            piece.transform.localPosition = Vector3.zero;
            piece.transform.localRotation = Quaternion.identity;

            var mr = piece.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }

            Bounds b = mr != null ? mr.bounds : new Bounds(_iconHolder.position, Vector3.one);
            float dist = Mathf.Max(1.15f, b.extents.magnitude) * 3.85f;

            Quaternion camRot = Quaternion.Euler(30f, 38f, 0f);
            _iconCamera.transform.position = b.center + camRot * new Vector3(0f, 0f, -dist);
            _iconCamera.transform.LookAt(b.center);

            RenderTexture rt = RenderTexture.GetTemporary(128, 128, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 2;
            _iconCamera.targetTexture = rt;

            RenderWithStudioLights(_iconCamera);

            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, 128, 128), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;

            _iconCamera.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);

            ClearChildrenImmediate(_iconHolder);
            _iconCache[spec] = tex;
            return tex;
        }

        private void RenderWithStudioLights(Camera cam)
        {
            bool deskWasEnabled = _deskDirectionalLight != null && _deskDirectionalLight.enabled;
            bool fogWasEnabled = RenderSettings.fog;
            if (deskWasEnabled) _deskDirectionalLight.enabled = false;
            RenderSettings.fog = false;

            _studioDirLight.enabled = true;
            _studioFillLight.enabled = true;
            cam.Render();
            _studioDirLight.enabled = false;
            _studioFillLight.enabled = false;

            RenderSettings.fog = fogWasEnabled;
            if (deskWasEnabled) _deskDirectionalLight.enabled = true;
        }

        private void OnDestroy()
        {
            if (StepTexture != null)
            {
                StepTexture.Release();
                Destroy(StepTexture);
            }
            foreach (var kv in _iconCache)
            {
                if (kv.Value != null) Destroy(kv.Value);
            }
            _iconCache.Clear();
        }
    }
}
