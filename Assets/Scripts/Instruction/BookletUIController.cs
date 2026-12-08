using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BrickChill
{
    public class BookletUIController : MonoBehaviour
    {
        public event Action<int> OnSelectSetRequested;
        public event Action OnResetSetRequested;
        public event Action OnNextSetRequested;
        public event Action<bool> OnRainToggled;
        public event Action<bool> OnEcoModeToggled;

        private InstructionStudioRenderer _studio;
        private List<LegoSetDefinition> _sets;
        private LegoSetDefinition _currentSet;
        private int _currentSetIndex;
        private int _currentStepIndex;
        private readonly HashSet<string> _completedSetIds = new HashSet<string>();

        private RectTransform _bookletPanel;
        private RawImage _stepRenderImage;
        private Text _stepTitleText;
        private Text _setTitleText;
        private Transform _partsListRoot;
        private GameObject _bagPromptPanel;
        private GameObject _completedBanner;
        private GameObject _mismatchBanner;
        private Text _musicStatusText;
        private Text _rainButtonText;
        private Text _ecoButtonText;
        private bool _ecoMode;
        private bool _bookletVisible = true;
        private Font _uiFont;

        public void Initialize(InstructionStudioRenderer studio, List<LegoSetDefinition> sets)
        {
            _studio = studio;
            _sets = sets;
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_uiFont == null)
                _uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);

            EnsureEventSystem();
            BuildCanvas();
        }

        private void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif
        }

        public void LoadSet(LegoSetDefinition set, int setIndex)
        {
            _currentSet = set;
            _currentSetIndex = setIndex;
            _currentStepIndex = 0;
            UpdateSetTitleText();
            SetCompletedState(false);
            SetBagOpenedState(false);
            RefreshBookletStep();
        }

        private void UpdateSetTitleText()
        {
            if (_setTitleText == null || _currentSet == null) return;
            string check = _completedSetIds.Contains(_currentSet.id) ? " ✓" : "";
            _setTitleText.text = $"Набор {_currentSetIndex + 1}/{_sets.Count}: {_currentSet.titleRu} ({_currentSet.TotalBrickCount} дет.){check}";
        }

        public void SetBagOpenedState(bool opened)
        {
            if (_bagPromptPanel != null)
                _bagPromptPanel.SetActive(!opened);
        }

        public void SetCompletedState(bool completed, bool allPlacedMismatch = false)
        {
            if (completed && _currentSet != null)
            {
                _completedSetIds.Add(_currentSet.id);
                UpdateSetTitleText();
            }
            if (_completedBanner != null)
                _completedBanner.SetActive(completed);
            if (_mismatchBanner != null)
                _mismatchBanner.SetActive(!completed && allPlacedMismatch);
        }

        private void Update()
        {
            if (_currentSet == null) return;

            if (InputHelper.GetNextPageDown())
                GoToStep(_currentStepIndex + 1);
            else if (InputHelper.GetPrevPageDown())
                GoToStep(_currentStepIndex - 1);
        }

        private void GoToStep(int newIndex)
        {
            if (_currentSet == null || _currentSet.steps.Count == 0) return;
            int clamped = Mathf.Clamp(newIndex, 0, _currentSet.steps.Count - 1);
            if (clamped == _currentStepIndex) return;

            _currentStepIndex = clamped;
            LoFiAudioEngine.Instance?.PlayPageFlip();
            RefreshBookletStep();
        }

        private void RefreshBookletStep()
        {
            if (_currentSet == null || _studio == null) return;

            _studio.RenderStep(_currentSet, _currentStepIndex);
            if (_stepTitleText != null)
                _stepTitleText.text = $"Шаг {_currentStepIndex + 1} / {_currentSet.steps.Count}";

            if (_partsListRoot != null)
            {
                for (int i = _partsListRoot.childCount - 1; i >= 0; i--)
                    Destroy(_partsListRoot.GetChild(i).gameObject);

                var counts = _currentSet.GetPartCountsForStep(_currentStepIndex);
                int badgeCount = Mathf.Max(1, counts.Count);
                float badgeW = Mathf.Clamp((372f - (badgeCount - 1) * 6f) / badgeCount, 54f, 82f);
                foreach (var kv in counts)
                {
                    CreatePartBadge(kv.Key, kv.Value, badgeW);
                }
            }
        }

        private void CreatePartBadge(BrickSpec spec, int count, float badgeWidth)
        {
            var badge = new GameObject("PartBadge");
            badge.transform.SetParent(_partsListRoot, false);
            var img = badge.AddComponent<Image>();
            img.color = Color.white;

            var le = badge.AddComponent<LayoutElement>();
            le.preferredWidth = badgeWidth;
            le.minWidth = badgeWidth;
            le.preferredHeight = 80;

            var iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(badge.transform, false);
            var raw = iconGo.AddComponent<RawImage>();
            raw.texture = _studio.GetOrRenderPartIcon(spec);
            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.08f, 0.26f);
            iconRt.anchorMax = new Vector2(0.92f, 0.96f);
            iconRt.offsetMin = Vector2.zero;
            iconRt.offsetMax = Vector2.zero;
            var iconFitter = iconGo.AddComponent<AspectRatioFitter>();
            iconFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            iconFitter.aspectRatio = 1f;

            var countText = CreateText(badge.transform, $"{spec.sizeX}×{spec.sizeZ}  ×{count}", 13, TextAnchor.MiddleCenter, new Color(0.16f, 0.16f, 0.18f));
            countText.fontStyle = FontStyle.Bold;
            var ctRt = countText.GetComponent<RectTransform>();
            ctRt.anchorMin = new Vector2(0f, 0f);
            ctRt.anchorMax = new Vector2(1f, 0.28f);
            ctRt.offsetMin = Vector2.zero;
            ctRt.offsetMax = Vector2.zero;
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("GameUI_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            BuildTopBar(canvasGo.transform);
            BuildBookletPanel(canvasGo.transform);
            BuildControlsHint(canvasGo.transform);
            BuildBagAndCompleteOverlays(canvasGo.transform);
        }

        private void BuildTopBar(Transform parent)
        {
            var bar = CreatePanel(parent, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -64f), new Vector2(0f, 0f), new Color(0.14f, 0.12f, 0.11f, 0.84f));

            var hlg = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(14, 14, 10, 10);
            hlg.spacing = 8;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childAlignment = TextAnchor.MiddleLeft;

            CreateButton(bar, "◀", 42, new Color(0.28f, 0.25f, 0.23f), () =>
            {
                int prev = (_currentSetIndex - 1 + _sets.Count) % _sets.Count;
                OnSelectSetRequested?.Invoke(prev);
            });

            _setTitleText = CreateText(bar, "Набор", 18, TextAnchor.MiddleLeft, new Color(0.96f, 0.94f, 0.90f));
            _setTitleText.fontStyle = FontStyle.Bold;
            _setTitleText.horizontalOverflow = HorizontalWrapMode.Overflow;
            AddLayoutWidth(_setTitleText.gameObject, 320);

            CreateButton(bar, "▶", 42, new Color(0.28f, 0.25f, 0.23f), () =>
            {
                int next = (_currentSetIndex + 1) % _sets.Count;
                OnSelectSetRequested?.Invoke(next);
            });

            CreateButton(bar, "Заново", 96, new Color(0.55f, 0.26f, 0.22f), () =>
            {
                OnResetSetRequested?.Invoke();
            });

            var spacer = new GameObject("Spacer");
            spacer.transform.SetParent(bar, false);
            spacer.AddComponent<LayoutElement>().flexibleWidth = 1f;

            // Lo-Fi Audio Controls
            _musicStatusText = CreateText(bar, "Lo-Fi: Играет", 15, TextAnchor.MiddleRight, new Color(0.88f, 0.84f, 0.78f));
            _musicStatusText.horizontalOverflow = HorizontalWrapMode.Overflow;
            AddLayoutWidth(_musicStatusText.gameObject, 120);

            CreateButton(bar, "Пауза / Плей", 130, new Color(0.25f, 0.34f, 0.31f), () =>
            {
                if (LoFiAudioEngine.Instance != null)
                {
                    LoFiAudioEngine.Instance.ToggleMusic();
                    _musicStatusText.text = LoFiAudioEngine.Instance.IsMusicPlaying ? "Lo-Fi: Играет" : "Lo-Fi: Пауза";
                }
            });

            var rainBtn = CreateButton(bar, "Дождь: Вкл", 112, new Color(0.24f, 0.30f, 0.38f), () =>
            {
                if (LoFiAudioEngine.Instance != null)
                {
                    LoFiAudioEngine.Instance.ToggleRain();
                    bool on = LoFiAudioEngine.Instance.IsRainEnabled;
                    _rainButtonText.text = on ? "Дождь: Вкл" : "Дождь: Выкл";
                    OnRainToggled?.Invoke(on);
                }
            });
            _rainButtonText = rainBtn.GetComponentInChildren<Text>();

            var ecoBtn = CreateButton(bar, "Эко-режим: Выкл", 138, new Color(0.29f, 0.31f, 0.25f), () =>
            {
                _ecoMode = !_ecoMode;
                _ecoButtonText.text = _ecoMode ? "Эко-режим: Вкл" : "Эко-режим: Выкл";
                OnEcoModeToggled?.Invoke(_ecoMode);
            });
            _ecoButtonText = ecoBtn.GetComponentInChildren<Text>();

            CreateButton(bar, "Инструкция", 118, new Color(0.75f, 0.56f, 0.24f), () =>
            {
                _bookletVisible = !_bookletVisible;
                if (_bookletPanel != null)
                    _bookletPanel.gameObject.SetActive(_bookletVisible);
            });
        }

        private void BuildBookletPanel(Transform parent)
        {
            _bookletPanel = CreatePanel(parent, "BookletPanel", new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(20f, 20f), new Vector2(440f, -84f), new Color(0.95f, 0.93f, 0.89f, 0.98f));

            // Paper border accent
            var outline = _bookletPanel.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.75f, 0.70f, 0.63f, 1f);
            outline.effectDistance = new Vector2(3, -3);

            // Header bar inside booklet
            var header = CreatePanel(_bookletPanel, "Header", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(12f, -54f), new Vector2(-12f, -10f), new Color(0.87f, 0.83f, 0.77f));
            _stepTitleText = CreateText(header, "Шаг 1 / 1", 22, TextAnchor.MiddleCenter, new Color(0.16f, 0.15f, 0.14f));
            _stepTitleText.fontStyle = FontStyle.Bold;
            StretchFill(_stepTitleText.rectTransform);

            // Parts callout box (like real Lego manual)
            var partsBox = CreatePanel(_bookletPanel, "PartsBox", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(14f, -158f), new Vector2(-14f, -64f), new Color(0.99f, 0.98f, 0.96f));
            var partsOutline = partsBox.gameObject.AddComponent<Outline>();
            partsOutline.effectColor = new Color(0.78f, 0.75f, 0.70f);
            partsOutline.effectDistance = new Vector2(2, -2);

            var hlg = partsBox.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(6, 6, 6, 6);
            hlg.spacing = 6;
            hlg.childControlWidth = true;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            _partsListRoot = partsBox;

            // 3D Step Render Image (with AspectRatioFitter so proportions never stretch)
            var renderContainer = new GameObject("StepRenderContainer");
            renderContainer.transform.SetParent(_bookletPanel, false);
            var rcRt = renderContainer.AddComponent<RectTransform>();
            rcRt.anchorMin = new Vector2(0f, 0f);
            rcRt.anchorMax = new Vector2(1f, 1f);
            rcRt.offsetMin = new Vector2(14f, 76f);
            rcRt.offsetMax = new Vector2(-14f, -168f);

            var renderGo = new GameObject("StepRenderImage");
            renderGo.transform.SetParent(renderContainer.transform, false);
            _stepRenderImage = renderGo.AddComponent<RawImage>();
            _stepRenderImage.texture = _studio.StepTexture;
            StretchFill(_stepRenderImage.rectTransform);
            var stepFitter = renderGo.AddComponent<AspectRatioFitter>();
            stepFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            stepFitter.aspectRatio = _studio.StepTexture.width / (float)_studio.StepTexture.height;

            // Bottom page-turn + preview rotate buttons
            var footer = CreatePanel(_bookletPanel, "Footer", new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(12f, 12f), new Vector2(-12f, 64f), Color.clear);
            var fhlg = footer.gameObject.AddComponent<HorizontalLayoutGroup>();
            fhlg.spacing = 8;
            fhlg.childControlWidth = true;
            fhlg.childControlHeight = true;
            fhlg.childForceExpandWidth = true;

            CreateButton(footer, "← Назад", 0, new Color(0.24f, 0.23f, 0.22f), () => GoToStep(_currentStepIndex - 1));
            CreateButton(footer, "⟲ Повернуть", 0, new Color(0.45f, 0.43f, 0.40f), () =>
            {
                _studio.RotatePreview(-45f);
                RefreshBookletStep();
            });
            CreateButton(footer, "⟳ Повернуть", 0, new Color(0.45f, 0.43f, 0.40f), () =>
            {
                _studio.RotatePreview(45f);
                RefreshBookletStep();
            });
            CreateButton(footer, "Вперёд →", 0, new Color(0.20f, 0.45f, 0.65f), () => GoToStep(_currentStepIndex + 1));
        }

        private void BuildControlsHint(Transform parent)
        {
            var panel = CreatePanel(parent, "ControlsHelp", new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-430f, 18f), new Vector2(-18f, 128f), new Color(0.12f, 0.11f, 0.10f, 0.74f));

            string msg =
                "ЛКМ — взять / поставить деталь (без подсказок)\n" +
                "Колёсико или Q / E — повернуть деталь на 90°\n" +
                "ПКМ (удерж.) — вращать камеру | Пробел — сброс\n" +
                "Shift+ЛКМ или короткий ПКМ по детали — снять её";
            var txt = CreateText(panel, msg, 14, TextAnchor.MiddleLeft, new Color(0.93f, 0.91f, 0.87f));
            txt.rectTransform.offsetMin = new Vector2(14f, 8f);
            txt.rectTransform.offsetMax = new Vector2(-12f, -8f);
        }

        private void BuildBagAndCompleteOverlays(Transform parent)
        {
            var bagPanel = CreatePanel(parent, "BagPrompt", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-120f, 26f), new Vector2(360f, 74f), new Color(0.15f, 0.13f, 0.12f, 0.85f));
            var bagTxt = CreateText(bagPanel, "Нажми ЛКМ на пакетик на столе, чтобы высыпать детали!",
                17, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.65f));
            StretchFill(bagTxt.rectTransform);
            _bagPromptPanel = bagPanel.gameObject;

            var completePanel = CreatePanel(parent, "CompleteBanner", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-180f, -142f), new Vector2(360f, -76f), new Color(0.16f, 0.50f, 0.27f, 0.96f));
            var chlg = completePanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            chlg.padding = new RectOffset(16, 12, 8, 8);
            chlg.spacing = 12;
            chlg.childControlWidth = true;
            chlg.childControlHeight = true;
            chlg.childForceExpandWidth = false;

            var txt = CreateText(completePanel, "Фигурка собрана!",
                20, TextAnchor.MiddleLeft, Color.white);
            txt.fontStyle = FontStyle.Bold;
            txt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CreateButton(completePanel, "Следующий набор →", 190, new Color(0.90f, 0.62f, 0.14f), () =>
            {
                OnNextSetRequested?.Invoke();
            });

            _completedBanner = completePanel.gameObject;
            _completedBanner.SetActive(false);

            var mismatchPanel = CreatePanel(parent, "MismatchBanner", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-210f, -132f), new Vector2(390f, -76f), new Color(0.58f, 0.36f, 0.14f, 0.94f));
            var mTxt = CreateText(mismatchPanel,
                "Все детали на месте, но сборка чуть отличается от инструкции — проверь ракурс!",
                15, TextAnchor.MiddleCenter, new Color(1f, 0.96f, 0.88f));
            mTxt.fontStyle = FontStyle.Bold;
            mTxt.rectTransform.offsetMin = new Vector2(12f, 4f);
            mTxt.rectTransform.offsetMax = new Vector2(-12f, -4f);
            _mismatchBanner = mismatchPanel.gameObject;
            _mismatchBanner.SetActive(false);
        }

        private RectTransform CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        private Text CreateText(Transform parent, string content, int fontSize, TextAnchor align, Color color)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = _uiFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = align;
            txt.color = color;
            StretchFill(txt.rectTransform);
            return txt;
        }

        private Button CreateButton(Transform parent, string label, float width, Color bgColor, Action onClick)
        {
            var go = new GameObject($"Btn_{label}");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());

            if (width > 0f)
                AddLayoutWidth(go, width);

            var txt = CreateText(go.transform, label, 15, TextAnchor.MiddleCenter, Color.white);
            txt.fontStyle = FontStyle.Bold;
            return btn;
        }

        private static void AddLayoutWidth(GameObject go, float width)
        {
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.minWidth = width;
            le.flexibleWidth = 0f;
        }

        private static void StretchFill(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
