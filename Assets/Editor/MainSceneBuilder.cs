using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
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

            var bootstrapGameObject = new GameObject("PinchDropBootstrap");
            var bootstrap = bootstrapGameObject.AddComponent<AppBootstrap>();
            var sceneController = bootstrapGameObject.AddComponent<SceneController>();
            var reveal = bootstrapGameObject.AddComponent<RevealController>();
            bootstrapGameObject.AddComponent<SceneMenuController>();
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

            Wire(glow, "reveal", reveal);
            Wire(glow, "glowFilter", glowFilter);

            Shader photoShader = Shader.Find("PinchDrop/PhotoSurface");
            if (photoShader != null)
            {
                var photoMaterial = new Material(photoShader) { name = "PinchDrop Photo Surface Material" };
                Wire(photoSurface, "photoMaterial", photoMaterial);
            }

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
