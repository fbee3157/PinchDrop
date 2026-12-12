using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine;

namespace PinchDrop.Editor
{
    /// <summary>
    /// Command-line / CI entry point:
    ///
    ///   Unity -batchmode -projectPath . -executeMethod PinchDrop.Editor.HeadlessBuilder.BuildQuestApk -quit
    ///
    /// It prepares the Main scene, adds it to Build Settings, configures the Android player and the
    /// OpenXR loader/features through reflection (the Editor assembly does not reference the XR
    /// Management or OpenXR editor assemblies), then builds Builds/Quest/PinchDropQuest.apk.
    /// Every configuration step is best-effort: a failure is logged and the build still proceeds.
    /// </summary>
    public static class HeadlessBuilder
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";
        public const string OutputPath = "Builds/Quest/PinchDropQuest.apk";

        [MenuItem("PinchDrop/Prepare Project (scene + player)")]
        public static void PrepareProject()
        {
            ConfigurePlayer();
            ConfigureIcons();
            EnsureMainScene();
            ConfigureXrLoader();
            AssetDatabase.SaveAssets();
            Debug.Log("[PinchDrop] Project preparation finished.");
        }

        [MenuItem("PinchDrop/Headless Build Quest APK")]
        public static void BuildQuestApk()
        {
            try
            {
                PrepareProject();
                SwitchToAndroid();

                string directory = Path.GetDirectoryName(OutputPath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = OutputPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;
                Debug.Log($"[PinchDrop] Build result={summary.result} errors={summary.totalErrors} " +
                          $"warnings={summary.totalWarnings} size={summary.totalSize} output={summary.outputPath}");

                if (summary.result != BuildResult.Succeeded)
                {
                    Debug.LogError("[PinchDrop] APK build failed.");
                    EditorApplication.Exit(1);
                    return;
                }

                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[PinchDrop] Build threw: {exception}");
                EditorApplication.Exit(2);
            }
        }

        private static void SwitchToAndroid()
        {
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
                return;

            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android);
            if (!switched)
                Debug.LogError("[PinchDrop] Could not switch the active build target to Android. " +
                               "Install Android Build Support, SDK/NDK and OpenJDK in Unity Hub.");
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "PinchDrop";
            PlayerSettings.productName = "PinchDrop Quest";
            PlayerSettings.applicationIdentifier = "com.pinchdrop.quest";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gpuSkinning = true;

            // Quest apps are immersive; keep the splash short and skip the Unity logo requirement.
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.Android.forceInternetPermission = true;
            PlayerSettings.Android.forceSDCardPermission = false;

            PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Standard);

            // Quest is a fully immersive VR app: no flat 2D splash window, VR intent filter enabled.
            PlayerSettings.Android.androidIsGame = true;
            PlayerSettings.Android.androidTVCompatibility = false;
            PlayerSettings.Android.minifyRelease = false;
            PlayerSettings.Android.useCustomKeystore = false;
            PlayerSettings.SetPropertyBool("androidVr", true, BuildTargetGroup.Android);
            PlayerSettings.SetPropertyBool("androidVrHandTracking", true, BuildTargetGroup.Android);
            PlayerSettings.SetPropertyBool("androidVrEyeTracking", true, BuildTargetGroup.Android);
        }

        private static void ConfigureIcons()
        {
            const string iconPath = "Assets/Artwork/app-icon.png";
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            if (icon == null)
            {
                Debug.LogWarning($"[PinchDrop] Launcher icon {iconPath} not found; " +
                                 "run Tools/import_launcher_icon.py then reimport.");
                return;
            }

            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, new[] { icon }, IconKind.Application);
            Debug.Log("[PinchDrop] Android launcher icon assigned from " + iconPath);
        }

        private static void EnsureMainScene()
        {
            if (!File.Exists(ScenePath))
            {
                Debug.Log("[PinchDrop] Main scene missing; creating it with MainSceneBuilder.");
                MainSceneBuilder.CreateMainScene();
            }

            if (!File.Exists(ScenePath))
            {
                Debug.LogError("[PinchDrop] Main scene could not be created.");
                return;
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            EditorSceneManager.OpenScene(ScenePath);
        }

        private static void ConfigureXrLoader()
        {
            try
            {
                XRGeneralSettingsPerBuildTarget perTarget = EnsureXrSettingsAsset();
                if (perTarget == null)
                {
                    Debug.LogWarning("[PinchDrop] Could not create XR General Settings asset.");
                    return;
                }

                if (!perTarget.HasSettingsForBuildTarget(BuildTargetGroup.Android))
                    perTarget.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
                if (!perTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))
                    perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);

                XRManagerSettings manager = perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android);
                if (manager == null)
                {
                    Debug.LogWarning("[PinchDrop] No XR manager settings for Android.");
                    return;
                }

                bool assigned = XRPackageMetadataStore.AssignLoader(
                    manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android);
                Debug.Log($"[PinchDrop] OpenXR loader assigned: {assigned}");
                EditorUtility.SetDirty(manager);
                AssetDatabase.SaveAssets();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[PinchDrop] OpenXR loader assignment failed: {exception}");
            }

            ConfigureOpenXrSettings();
        }

        /// <summary>Finds the XR General Settings asset, creating it (with per-target entries) if absent.</summary>
        private static XRGeneralSettingsPerBuildTarget EnsureXrSettingsAsset()
        {
            MethodInfo tryFind = typeof(XRGeneralSettingsPerBuildTarget).GetMethod(
                "TryFindSettingsAsset", BindingFlags.NonPublic | BindingFlags.Static);
            if (tryFind != null)
            {
                object[] arguments = { null };
                if ((bool)tryFind.Invoke(null, arguments) && arguments[0] is XRGeneralSettingsPerBuildTarget found)
                    return found;
            }

            var perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            const string directory = "Assets/XR";
            if (!AssetDatabase.IsValidFolder(directory))
                AssetDatabase.CreateFolder("Assets", "XR");
            string path = $"{directory}/XRGeneralSettingsPerBuildTarget.asset";
            AssetDatabase.CreateAsset(perTarget, path);

            foreach (BuildTargetGroup group in new[]
                     {
                         BuildTargetGroup.Android, BuildTargetGroup.Standalone
                     })
            {
                perTarget.CreateDefaultSettingsForBuildTarget(group);
                perTarget.CreateDefaultManagerSettingsForBuildTarget(group);
            }

            AssetDatabase.SaveAssets();
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey, perTarget, true);
            Debug.Log($"[PinchDrop] Created XR settings asset at {path}.");
            return perTarget;
        }

        private static void ConfigureOpenXrSettings()
        {
            try
            {
                OpenXRSettings settings = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
                if (settings == null)
                {
                    Debug.LogWarning("[PinchDrop] OpenXR Android settings unavailable.");
                    return;
                }

                // Features the Quest build needs: Meta Quest support, hand tracking, passthrough camera.
                string[] wanted =
                {
                    "com.unity.openxr.feature.input.metaquestplus",
                    "com.unity.openxr.feature.input.handtracking",
                    "com.unity.openxr.feature.input.handinteraction",
                    "com.unity.openxr.feature.input.palmpose",
                    "com.unity.openxr.feature.input.oculustouch",
                    "com.unity.openxr.feature.meta-boundary-visibility"
                };

                foreach (OpenXRFeature feature in settings.GetFeatures<OpenXRFeature>())
                {
                    if (feature == null) continue;
                    string typeName = feature.GetType().FullName ?? string.Empty;
                    bool enable = false;
                    foreach (string id in wanted)
                    {
                        // Feature ids live in per-type const fields; compare through reflection.
                        FieldInfo idField = feature.GetType().GetField(
                            "featureId", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
                        string candidate = idField?.GetValue(null) as string;
                        if (candidate == id) { enable = true; break; }
                    }
                    if (!enable) continue;

                    feature.enabled = true;
                    EditorUtility.SetDirty(feature);
                    Debug.Log($"[PinchDrop] Enabled OpenXR feature {typeName}.");
                }

                EditorUtility.SetDirty(settings);
                AssetDatabase.SaveAssets();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[PinchDrop] OpenXR settings configuration skipped: {exception}");
            }
        }

        private static Type FindType(string fullName)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType(fullName, false);
                if (type != null) return type;
            }
            return null;
        }
    }
}
