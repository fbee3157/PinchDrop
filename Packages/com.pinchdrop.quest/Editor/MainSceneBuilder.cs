using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using PinchDrop.Choreography;
using PinchDrop.Core;
using PinchDrop.Rendering;
using PinchDrop.UI;
using PinchDrop.XR;

namespace PinchDrop.Editor
{
    /// <summary>
    /// Creates and wires the Main scene on the MacBook. This reduces Inspector drag-and-drop work;
    /// it still runs inside the Unity Editor, not in the offline Linux sandbox.
    /// </summary>
    public static class MainSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("PinchDrop/Create Main Scene")]
        public static void CreateMainScene()
        {
            EnsureSceneFolder();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var origin = new GameObject("XR Origin placeholder");
            var cameraGameObject = new GameObject("Main Camera");
            cameraGameObject.tag = "MainCamera";
            cameraGameObject.transform.SetParent(origin.transform);
            Camera camera = cameraGameObject.AddComponent<Camera>();
            cameraGameObject.AddComponent<AudioListener>();
            cameraGameObject.AddComponent<XrHeadDriver>();

            if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystemObject = new GameObject("EventSystem");
                eventSystemObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystemObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            var bootstrapGameObject = new GameObject("PinchDropBootstrap");
            var bootstrap = bootstrapGameObject.AddComponent<AppBootstrap>();
            var sceneController = bootstrapGameObject.AddComponent<SceneController>();
            var reveal = bootstrapGameObject.AddComponent<RevealController>();
            var menu = bootstrapGameObject.AddComponent<SceneMenuController>();
            var props = bootstrapGameObject.AddComponent<PropModelManager>();
            var bridge = bootstrapGameObject.AddComponent<SplatRendererBridge>();
            var glow = bootstrapGameObject.AddComponent<GlowPointRenderer>();
            var photoSurface = bootstrapGameObject.AddComponent<PhotoSurfaceRenderer>();
            var preview = bootstrapGameObject.AddComponent<DefaultSplatPreviewRenderer>();
            var splatBinding = bootstrapGameObject.AddComponent<SplatXRBindingAdapter>();
            bootstrapGameObject.AddComponent<TrackedImagePoller>();

            MeshFilter worldFilter = CreateFilterChild(bootstrapGameObject.transform, "World Splat Preview Filter");
            MeshFilter propFilter = CreateFilterChild(bootstrapGameObject.transform, "Prop Splat Preview Filter");
            MeshFilter glowFilter = CreateFilterChild(bootstrapGameObject.transform, "Glow Point Filter");

            Wire(bootstrap, "xrOrigin", origin.transform);
            Wire(bootstrap, "xrCamera", camera);

            Wire(sceneController, "bootstrap", bootstrap);
            Wire(sceneController, "props", props);
            Wire(sceneController, "reveal", reveal);
            Wire(sceneController, "splatRenderer", bridge);

            Wire(reveal, "bootstrap", bootstrap);
            Wire(reveal, "sceneController", sceneController);
            Wire(reveal, "splatRenderer", bridge);

            Wire(bridge, "previewRenderer", preview);
            Wire(preview, "worldFilter", worldFilter);
            Wire(preview, "propFilter", propFilter);
            Wire(splatBinding, "bridge", bridge);
            Wire(menu, "splatRenderer", bridge);

            Wire(glow, "reveal", reveal);
            Wire(glow, "glowFilter", glowFilter);

            Shader photoShader = Shader.Find("PinchDrop/PhotoSurface");
            if (photoShader != null)
            {
                var photoMaterial = new Material(photoShader) { name = "PinchDrop Photo Surface Material" };
                Wire(photoSurface, "photoMaterial", photoMaterial);
            }

            CreateGlassMenu(menu, bootstrap);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.Refresh();
        }

        private static void EnsureSceneFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        private static MeshFilter CreateFilterChild(Transform parent, string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent);
            return child.AddComponent<MeshFilter>();
        }

        private static void CreateGlassMenu(SceneMenuController menu, AppBootstrap bootstrap)
        {
            var canvasGameObject = new GameObject("PinchDrop Glass UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGameObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGameObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var canvasRect = canvasGameObject.GetComponent<RectTransform>();
            canvasRect.anchorMin = Vector2.zero;
            canvasRect.anchorMax = Vector2.one;
            canvasRect.offsetMin = Vector2.zero;
            canvasRect.offsetMax = Vector2.zero;

            var gazePointer = canvasGameObject.AddComponent<GazePointer>();
            Wire(gazePointer, "bootstrap", bootstrap);
            Wire(gazePointer, "raycaster", canvasGameObject.GetComponent<GraphicRaycaster>());

            var panelGameObject = new GameObject("Glass Menu Panel", typeof(RectTransform), typeof(Image));
            panelGameObject.transform.SetParent(canvasGameObject.transform);
            var panelRect = panelGameObject.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(1f, 0f);
            panelRect.anchorMax = new Vector2(1f, 0f);
            panelRect.pivot = new Vector2(1f, 0f);
            panelRect.sizeDelta = new Vector2(340f, 208f);
            panelRect.anchoredPosition = new Vector2(-24f, 24f);

            Shader glassShader = Shader.Find("PinchDrop/GlassUI");
            if (glassShader != null)
            {
                var glassMaterial = new Material(glassShader) { name = "PinchDrop Glass UI Material" };
                panelGameObject.GetComponent<Image>().material = glassMaterial;
            }

            Dropdown dropdown = CreateControl<Dropdown>(panelGameObject.transform, "Scene Dropdown", new Vector2(0f, 36f), new Vector2(0f, -16f));
            Button previousButton = CreateButton(panelGameObject.transform, "Previous Scene Button", new Vector2(150f, 32f), new Vector2(-82f, -64f), "‹ 上一张");
            Button nextButton = CreateButton(panelGameObject.transform, "Next Scene Button", new Vector2(150f, 32f), new Vector2(82f, -64f), "下一张 ›");
            Text previousLabel = previousButton.GetComponentInChildren<Text>();
            Text nextLabel = nextButton.GetComponentInChildren<Text>();
            Slider zoomSlider = CreateControl<Slider>(panelGameObject.transform, "Zoom Slider", new Vector2(0f, 32f), new Vector2(0f, -112f));
            Text zoomLabel = CreateLabel(panelGameObject.transform, "Zoom Label", new Vector2(120f, 22f), new Vector2(0f, -92f), "缩放");
            zoomSlider.minValue = SplatRendererBridge.MinimumUserScale;
            zoomSlider.maxValue = SplatRendererBridge.MaximumUserScale;
            zoomSlider.value = 1f;

            var labelGameObject = new GameObject("Language Label", typeof(RectTransform), typeof(Text));
            labelGameObject.transform.SetParent(panelGameObject.transform);
            RectTransform labelRect = labelGameObject.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0f, 0f);
            labelRect.anchorMax = new Vector2(1f, 0f);
            labelRect.pivot = new Vector2(0.5f, 0f);
            labelRect.sizeDelta = new Vector2(0f, 32f);
            labelRect.anchoredPosition = new Vector2(0f, 16f);

            Text languageLabel = labelGameObject.GetComponent<Text>();
            languageLabel.text = "Language";
            languageLabel.color = Color.white;
            languageLabel.alignment = TextAnchor.MiddleCenter;

            Wire(menu, "sceneDropdown", dropdown);
            Wire(menu, "previousButton", previousButton);
            Wire(menu, "nextButton", nextButton);
            Wire(menu, "previousLabel", previousLabel);
            Wire(menu, "nextLabel", nextLabel);
            Wire(menu, "zoomSlider", zoomSlider);
            Wire(menu, "zoomLabel", zoomLabel);
            Wire(menu, "languageLabel", languageLabel);
        }

        private static T CreateControl<T>(Transform parent, string name, Vector2 size, Vector2 position) where T : Component
        {
            var control = new GameObject(name, typeof(RectTransform), typeof(T));
            control.transform.SetParent(parent);
            RectTransform rect = control.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return control.GetComponent<T>();
        }

        private static Button CreateButton(Transform parent, string name, Vector2 size, Vector2 position, string label)
        {
            Button button = CreateControl<Button>(parent, name, size, position);
            var textObject = new GameObject("Button Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(button.transform);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            return button;
        }

        private static Text CreateLabel(Transform parent, string name, Vector2 size, Vector2 position, string label)
        {
            var labelObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(parent);
            RectTransform rect = labelObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;

            Text text = labelObject.GetComponent<Text>();
            text.text = label;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            return text;
        }

        private static void Wire(Object target, string propertyName, Object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
                property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
