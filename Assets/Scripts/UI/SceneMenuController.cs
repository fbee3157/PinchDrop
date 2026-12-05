using System.Collections.Generic;
using PinchDrop.Core;
using PinchDrop.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace PinchDrop.UI
{
    /// <summary>
    /// In-headset scene menu: scene picker, reveal height/depth, zoom and language toggle.
    /// Replaces upstream SwiftUI Controls panel. Bind buttons/sliders in the Unity scene.
    /// </summary>
    public class SceneMenuController : MonoBehaviour
    {
        [SerializeField] private AppBootstrap bootstrap;
        [SerializeField] private SceneController sceneController;
        [SerializeField] private SplatRendererBridge splatRenderer;
        [SerializeField] private Dropdown sceneDropdown;
        [SerializeField] private Slider heightSlider;
        [SerializeField] private Slider depthSlider;
        [SerializeField] private Slider zoomSlider;
        [SerializeField] private Text languageLabel;
        [SerializeField] private List<LocalizedText> localizedTexts = new List<LocalizedText>();

        private AppLanguage _language = AppLanguage.Chinese;

        private void Awake()
        {
            bootstrap = bootstrap ?? GetComponent<AppBootstrap>();
            sceneController = sceneController ?? GetComponent<SceneController>();
            splatRenderer = splatRenderer ?? GetComponent<SplatRendererBridge>();
            bootstrap.LibraryReady += InitializeMenu;

            if (heightSlider != null)
                heightSlider.onValueChanged.AddListener(OnHeightChanged);
            if (depthSlider != null)
                depthSlider.onValueChanged.AddListener(OnDepthChanged);
            if (zoomSlider != null)
                zoomSlider.onValueChanged.AddListener(OnZoomChanged);
        }

        private void OnDestroy()
        {
            if (bootstrap != null)
                bootstrap.LibraryReady -= InitializeMenu;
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

            sceneDropdown.ClearOptions();
            var options = new List<Dropdown.OptionData>();
            foreach (var scene in bootstrap.Library.Scenes)
                options.Add(new Dropdown.OptionData(scene.DisplayTitle(_language)));
            sceneDropdown.AddOptions(options);
            sceneDropdown.onValueChanged.AddListener(OnScenePicked);
        }

        private void OnScenePicked(int index)
        {
            if (index < 0 || index >= bootstrap.Library.Scenes.Count) return;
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
            if (languageLabel != null)
                languageLabel.text = _language.Text("语言", "Language");
            foreach (var label in localizedTexts)
            {
                if (label != null)
                    label.SetLanguage(_language);
            }
        }
    }
}
