using System.Collections.Generic;
using PinchDrop.Core;
using PinchDrop.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace PinchDrop.UI
{
    /// <summary>
    /// Minimal in-headset scene menu: auto-loads the first usable scene, previous/next scene
    /// buttons, zoom slider and optional advanced placement sliders. Bind buttons/sliders in the
    /// Unity scene through <c>MainSceneBuilder</c>.
    /// </summary>
    public class SceneMenuController : MonoBehaviour
    {
        [SerializeField] private AppBootstrap bootstrap;
        [SerializeField] private SceneController sceneController;
        [SerializeField] private SplatRendererBridge splatRenderer;
        [SerializeField] private Dropdown sceneDropdown;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Text previousLabel;
        [SerializeField] private Text nextLabel;
        [SerializeField] private Slider heightSlider;
        [SerializeField] private Slider depthSlider;
        [SerializeField] private Slider zoomSlider;
        [SerializeField] private Text zoomLabel;
        [SerializeField] private Text languageLabel;
        [SerializeField] private List<LocalizedText> localizedTexts = new List<LocalizedText>();

        private AppLanguage _language = AppLanguage.Chinese;
        private bool _suppressSelection;

        private void Awake()
        {
            bootstrap = bootstrap ?? GetComponent<AppBootstrap>();
            sceneController = sceneController ?? GetComponent<SceneController>();
            splatRenderer = splatRenderer ?? GetComponent<SplatRendererBridge>();
            bootstrap.LibraryReady += InitializeMenu;

            if (previousButton != null)
                previousButton.onClick.AddListener(SelectPreviousScene);
            if (nextButton != null)
                nextButton.onClick.AddListener(SelectNextScene);
            if (heightSlider != null)
                heightSlider.onValueChanged.AddListener(OnHeightChanged);
            if (depthSlider != null)
                depthSlider.onValueChanged.AddListener(OnDepthChanged);
            if (zoomSlider != null)
                zoomSlider.onValueChanged.AddListener(OnZoomChanged);
            RefreshLabels();
        }

        private void OnDestroy()
        {
            if (bootstrap != null)
                bootstrap.LibraryReady -= InitializeMenu;
            if (previousButton != null)
                previousButton.onClick.RemoveListener(SelectPreviousScene);
            if (nextButton != null)
                nextButton.onClick.RemoveListener(SelectNextScene);
            if (heightSlider != null)
                heightSlider.onValueChanged.RemoveListener(OnHeightChanged);
            if (depthSlider != null)
                depthSlider.onValueChanged.RemoveListener(OnDepthChanged);
            if (zoomSlider != null)
                zoomSlider.onValueChanged.RemoveListener(OnZoomChanged);
        }

        private void InitializeMenu()
        {
            if (bootstrap?.Library == null || sceneDropdown == null)
                return;

            _suppressSelection = true;
            sceneDropdown.ClearOptions();
            var options = new List<Dropdown.OptionData>();
            foreach (var scene in bootstrap.Library.Scenes)
                options.Add(new Dropdown.OptionData(scene.DisplayTitle(_language)));
            sceneDropdown.AddOptions(options);

            int activeIndex = FindActiveIndex();
            if (activeIndex >= 0)
                sceneDropdown.value = activeIndex;
            sceneDropdown.onValueChanged.AddListener(OnScenePicked);
            _suppressSelection = false;
        }

        private int FindActiveIndex()
        {
            SceneEntry active = sceneController?.SelectedEntry;
            if (active == null) return sceneDropdown != null ? sceneDropdown.value : 0;

            for (int index = 0; index < bootstrap.Library.Scenes.Count; index++)
            {
                if (bootstrap.Library.Scenes[index].id == active.id)
                    return index;
            }
            return 0;
        }

        private void OnScenePicked(int index)
        {
            if (_suppressSelection) return;
            if (index < 0 || index >= bootstrap.Library.Scenes.Count) return;
            bootstrap.Library.Select(bootstrap.Library.Scenes[index]);
        }

        private void SelectPreviousScene()
        {
            int count = bootstrap.Library.Scenes.Count;
            if (count == 0) return;
            int index = (CurrentIndex() - 1 + count) % count;
            SelectIndex(index);
        }

        private void SelectNextScene()
        {
            int count = bootstrap.Library.Scenes.Count;
            if (count == 0) return;
            int index = (CurrentIndex() + 1) % count;
            SelectIndex(index);
        }

        private int CurrentIndex()
        {
            SceneEntry active = sceneController?.SelectedEntry;
            if (active != null)
            {
                for (int index = 0; index < bootstrap.Library.Scenes.Count; index++)
                {
                    if (bootstrap.Library.Scenes[index].id == active.id)
                        return index;
                }
            }
            return sceneDropdown != null ? sceneDropdown.value : 0;
        }

        private void SelectIndex(int index)
        {
            if (bootstrap.Library == null || index < 0 || index >= bootstrap.Library.Scenes.Count)
                return;

            if (sceneDropdown != null)
                sceneDropdown.value = index;
            else
                bootstrap.Library.Select(bootstrap.Library.Scenes[index]);
        }

        private void OnHeightChanged(float cm)
        {
            if (sceneController?.ActiveScene != null) sceneController.ActiveScene.HeightCm = cm;
        }

        private void OnDepthChanged(float cm)
        {
            if (sceneController?.ActiveScene != null) sceneController.ActiveScene.DepthCm = cm;
        }

        private void OnZoomChanged(float scale)
        {
            if (splatRenderer != null)
                splatRenderer.SetUserScale(scale);
        }

        public void ToggleLanguage()
        {
            _language = _language == AppLanguage.Chinese ? AppLanguage.English : AppLanguage.Chinese;
            RefreshLabels();
            foreach (var label in localizedTexts)
            {
                if (label != null)
                    label.SetLanguage(_language);
            }
        }

        private void RefreshLabels()
        {
            if (previousLabel != null)
                previousLabel.text = _language.Text("‹ 上一张", "‹ Previous");
            if (nextLabel != null)
                nextLabel.text = _language.Text("下一张 ›", "Next ›");
            if (zoomLabel != null)
                zoomLabel.text = _language.Text("缩放", "Zoom");
            if (languageLabel != null)
                languageLabel.text = _language.Text("语言", "Language");
        }
    }
}
