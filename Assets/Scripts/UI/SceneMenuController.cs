using System.Collections.Generic;
using PinchDrop.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PinchDrop.UI
{
    /// <summary>Dropdown and placement sliders. Replaces upstream SwiftUI scene picker.</summary>
    [RequireComponent(typeof(AppBootstrap))]
    public class SceneMenuController : MonoBehaviour
    {
        [SerializeField] private Dropdown sceneDropdown;
        [SerializeField] private Slider heightSlider;
        [SerializeField] private Slider depthSlider;

        private AppBootstrap _bootstrap;
        private AppLanguage _language = AppLanguage.Chinese;

        private AppBootstrap bootstrap
        {
            get
            {
                if (_bootstrap == null)
                    _bootstrap = GetComponent<AppBootstrap>();
                return _bootstrap;
            }
        }

        private void Awake()
        {
            _bootstrap = _bootstrap ?? GetComponent<AppBootstrap>();
            bootstrap.LibraryReady += InitializeMenu;

            if (heightSlider != null)
                heightSlider.onValueChanged.AddListener(OnHeightChanged);
            if (depthSlider != null)
                depthSlider.onValueChanged.AddListener(OnDepthChanged);
        }

        private void OnDestroy()
        {
            if (bootstrap != null)
                bootstrap.LibraryReady -= InitializeMenu;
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
            var scene = bootstrap.Library.Scenes[index];
            bootstrap.Library.Select(scene.id);
        }

        private void OnHeightChanged(float value)
        {
            if (bootstrap?.Library == null) return;
            var active = bootstrap.Library.Active;
            if (active != null) active.HeightCm = value;
        }

        private void OnDepthChanged(float value)
        {
            if (bootstrap?.Library == null) return;
            var active = bootstrap.Library.Active;
            if (active != null) active.DepthCm = value;
        }

        public void SetLanguage(AppLanguage language)
        {
            _language = language;
            InitializeMenu();
        }
    }
}
