# PinchDrop Quest — Unity / C# OpenXR Port

> Upstream: [xibihe/PinchDrop](https://github.com/xibihe/PinchDrop) (visionOS / Swift / Metal).
> This repository ports the interaction and scene-loading logic to Unity C# for Meta Quest 3 and other OpenXR headsets. It does **not** reuse the upstream Metal renderer.

## 1. Status and target devices

Primary target: **Meta Quest 3**.

Compatibility-first design:

| Priority | Device / runtime | Status in this port |
| --- | --- | --- |
| 1 | Quest 3, Quest 3S, Quest 2, Quest Pro | OpenXR + XR Hands joint polling; Meta passthrough camera bridge; image observation seam retained |
| 2 | PICO Android headsets | Same hand-tracking interface; PICO adapter skeleton |
| 3 | Other OpenXR Android / Android XR devices | Core state machine and scene loading run through stub fallback |
| 4 | PC OpenXR / SteamVR preview | Supported only as editor preview where OpenXR runtime exposes the input |

The MacBook builds the Android APK; the Quest headset runs the installed app. Rust/C++ was not used, per the selected Route A: Unity + C#.

## 2. What was ported

- Scene manifest and Android/Editor-compatible StreamingAssets async photo/model loading.
- Bilingual Chinese/English scene metadata.
- Upstream pinch → palm → open-hand reveal state machine.
- Photo color sampling, particle glow choreography, reveal placement matrix and damping growth curve.
- Legacy binary SPLAT reader plus common ASCII/binary Gaussian PLY reader with RDF-to-Unity coordinate conversion.
- Standard Gaussian PLY writer, SplatXR-compatible CSV writer and backend-neutral renderer bridge for an external Quest splat renderer.
- Prop points and autumn ginkgo leaf bed generation.
- XR adapter interfaces for hand tracking, reference-image tracking and passthrough; Meta XR Hands polling and camera bindings.
- Android VR manifest, hand-tracking permission and placeholder passthrough permission metadata.
- Editor-side pure-logic tests and an offline validation script.

## 3. Repository layout

```text
Assets/
  Plugins/Android/AndroidManifest.xml
  Scripts/
    Core/            App bootstrap, scene library, scene entry, runtime state, streaming asset loader
    XR/              Hand, image and passthrough interfaces; platform probe and optional vendor bindings
    PlatformAdapters/Stub/    No-op fallback adapters
    PlatformAdapters/Meta/    Quest adapter implementations
    PlatformAdapters/Manual/  Camera-forward phone-pose fallback adapter
    PlatformAdapters/Pico/    PICO hand adapter skeleton
    Choreography/    Pure pickup/reveal state machine, poses, reveal and glow
    Rendering/       Splat point model, loader, PLY/CSV writers, renderer bridge, leaf bed, prop manager, preview renderer
    UI/              Scene menu, placement sliders and localized labels
  StreamingAssets/
    SceneAssets/     Scenes.json, photos, leaf data, fetched Gaussian binaries
    Phone/           Static phone photo gallery
  Tests/             NUnit editor tests run from Unity Test Runner
Packages/manifest.json
ProjectSettings/    Unity 6000.0 project and build scene reference
Tools/
  add_scene.py       Pair a photo and Gaussian model for a new scene
  fetch_assets.sh    Download upstream large Gaussian binaries excluded from Git
  validate_project.py  Offline JSON/path/C# balance/config validation
```

## 4. Milestone map

| Milestone | Scope | Files |
| --- | --- | --- |
| M0 Foundation | Unity package manifest, runtime state, scene library, app bootstrap | `Core/AppBootstrap.cs`, `Core/SceneLibrary.cs`, `Packages/manifest.json` |
| M1 XR abstraction | Vendor-neutral interfaces and stub/Meta/PICO probe wiring | `XR/IHandTrackingAdapter.cs`, `XR/IImageTrackingAdapter.cs`, `XR/IPassthroughAdapter.cs`, `XR/PlatformProbe.cs` |
| M2 Choreography | Config thresholds, phone pose, photo sampler, pure controller, reveal curve and glow output | `Choreography/ChoreographyConfig.cs`, `Choreography/ChoreographyController.cs`, `Choreography/Reveal.cs`, `Choreography/PhotoColorSampler.cs` |
| M3 Scene and splat loading | Splat point model, scene loader, prop manager, leaf bed, PLY/CSV writers, renderer bridge, optional SplatXR binding adapter, splat preview mesh, glow point renderer and diagnostic photo-surface quad | `Rendering/GaussianSplatLoader.cs`, `Rendering/SplatPlyWriter.cs`, `Rendering/SplatCsvWriter.cs`, `Rendering/SplatRendererBridge.cs`, `Rendering/SplatXRBindingAdapter.cs`, `Rendering/SplatScene.cs`, `Rendering/LeafBed.cs`, `Rendering/DefaultSplatPreviewRenderer.cs`, `Rendering/GlowPointRenderer.cs`, `Rendering/PhotoSurfaceRenderer.cs` |
| M4 UI | Scene picker, placement height/depth controls, language label | `UI/SceneMenuController.cs`, `UI/LocalizedText.cs` |
| M5 Platform hooks | Meta XR Hands joint polling, image pose observation bridge, passthrough camera toggle; Android VR manifest | `PlatformAdapters/Meta/*`, `XR/AdapterBindings.cs`, `Plugins/Android/AndroidManifest.xml` |
| M6 Validation and packaging source | Offline validator, NUnit test assembly, asset fetch script, build and device-test checklist in this README | `Tools/validate_project.py`, `Tools/fetch_assets.sh`, `Assets/Tests/*` |

## 5. MacBook setup

### 5.1 Required Unity and Android tools

1. Install Unity Hub and **Unity 6000.0.x**.
2. Add the Android Build Support module, including Android SDK, NDK and OpenJDK components used by Unity.
3. Clone this repository on the MacBook.
4. Download the excluded Gaussian binaries:

```sh
cd PinchDropQuest
bash Tools/fetch_assets.sh
```

The Git repository excludes large `.splat` and `.sog` binaries; `fetch_assets.sh` keeps an existing local file and downloads any missing upstream asset.

### 5.2 Create the Main scene

Unity generates `Assets/Scenes/Main.unity` when saved; it is not committed as a hand-written text file.

1. Open the project in Unity 6000.0 and let package resolution finish.
2. Create a new scene: **File → New Scene**.
3. Save it as `Assets/Scenes/Main.unity`.
4. Add an XR Origin (or XR Rig) with its Main Camera, then add one empty GameObject named `PinchDropBootstrap`.
5. Attach these components:
   - `AppBootstrap`
   - `SceneController`
   - `RevealController`
   - `SceneMenuController`
   - `PropModelManager`
   - `SplatRendererBridge` with an optional `DefaultSplatPreviewRenderer`
   - `GlowPointRenderer` connected to the `RevealController` for the peel/reveal particle preview
   - `PhotoSurfaceRenderer` for the tracked photo plane's peel/settle/visibility diagnostic quad; create a material from `Assets/Shaders/PhotoSurface.shader` and assign it here
   - Optional `SplatXRBindingAdapter` when the SplatXR package is installed; assign separate world and prop SplatXR renderer GameObjects
6. Wire serialized references in the Inspector: bootstrap, XR Origin transform, Main Camera, prop manager, reveal controller, menu, scene controller and renderer bridge.
7. In **Project Settings → XR Plug-in Management → OpenXR**, enable the OpenXR loader and the Meta Quest feature group; enable Hand Tracking and Camera (Passthrough).
8. Verify **Build Profiles → Scenes** lists `Assets/Scenes/Main.unity`.

### 5.3 SplatXR renderer wiring

SplatXR is not vendored into this repository. After installing its Unity package from its GitHub release or `package.json`:

1. Add one SplatXR `BaseRendererSplatXR` GameObject for the world splat and another for the prop splat.
2. Connect the world renderer to `SplatRendererBridge.externalRenderer`; connect both world and prop renderers to `SplatXRBindingAdapter`.
3. Keep the preview renderer assigned as fallback. The bridge converts loaded points to SplatXR CSV bytes and forwards the reveal placement matrix and world visibility state.
4. Keep a visible scene around roughly 200k splats; larger scenes should be budgeted before Quest release.

## 6. Build the Quest APK

1. Switch the active platform to **Android**.
2. Set target architecture to **ARM64**.
3. Select Quest-compatible OpenXR/XR Plug-in settings.
4. Open **File → Build Profiles → Build**.
5. Install from Unity or with ADB:

```sh
adb devices
adb install -r PinchDrop.apk
```

Enable Quest developer mode and connect the headset over USB or WiFi ADB before installation.

## 7. Device test checklist

Run these on Quest 3 after installation:

- Cold start loads all four scenes without a missing-manifest error.
- Headset scene name and phone photo match for the selected scene.
- Hand tracking appears; thumb-index gap follows the pinch thresholds in `ChoreographyConfig`.
- Phone/reference pose replacement or tracking fallback loads without crashing.
- Photo particles move from the tracked photo to the palm.
- Opening the hand starts the reveal placement and damping scale growth.
- Height and distance sliders move the reveal scene.
- Language switch updates Chinese/English labels.
- Prop splats and autumn leaves are visible when the scene includes them.
- Reset returns the experience to Idle; a new open-to-pinch gesture starts the next experience.

## 8. Offline validation

This sandbox does not contain Unity Editor, Android SDK/NDK, C# compiler or ADB, so APK compilation and real-headset verification must be run on the MacBook. Before that, the source tree can be checked with:

```sh
python3 Tools/validate_project.py
```

The script validates:

- `Scenes.json` schema, unique IDs and referenced local photos.
- Supported model/prop extensions; missing binaries are warnings because they are fetched separately.
- C# file brace/parenthesis/bracket balance and `PinchDrop` namespace coverage.
- Unity package manifest and runtime asmdef JSON.
- Android XML manifest parse.
- `add_scene.py` Python syntax and compilation.

Run NUnit checks in Unity through **Window → General → Test Runner → EditMode**.

## 9. Known implementation seams

These areas are isolated interfaces or explicit TODOs for Unity Editor integration:

- **SOG v2 and SPZ decoding**: legacy 32-byte SPLAT and common Gaussian PLY parsing are implemented; SOG/SPZ still need a Unity-compatible decompressor or decoder package.
- **Final Gaussian renderer**: `DefaultSplatPreviewRenderer` draws a Unity point-cloud mesh for verification only. It does not perform depth-sorted alpha-blended Gaussian splatting. `SplatRendererBridge` keeps this preview as the fallback while exposing converted PLY paths, placement matrix and reveal progress to an installed external renderer.

### Recommended Quest splat renderer: SplatXR

| Option | Fit for this Quest 3 port | Key constraints |
| --- | --- | --- |
| [SplatXR](https://github.com/splatxr/splatxr) | Recommended: MIT Unity toolkit, Quest 3 fully supported in its project README, on-headset rendering and passthrough blending; its BaseRenderer consumes a CSV TextAsset after PLY-to-CSV conversion | Keep a visible scene around roughly 200k splats; install the package from its release/disk `package.json` rather than vendoring it here |
| Gracia 3DGS/4DGS SDK | Alternative only if native `.sog` decoding is required and the project can accept its URP pipeline | Unity 6+, URP 17+, Render Graph; Android ARM64 renders Vulkan only; loads local `.mint`, `.ply` and `.sog` |
| Aras UnityGaussianSplatting | Desktop/editor fallback candidate; not the primary Quest renderer | MIT, PLY/SPZ; supported desktop graphics APIs are D3D12/Vulkan/Metal/Linux Vulkan, while Android/Quest support remains untested in its package notes |

Runtime asset path: legacy 32-byte `.splat` files are parsed in `GaussianSplatLoader`; `SplatPlyWriter` exports standard Gaussian PLY for interchange, and `SplatCsvWriter` exports the SplatXR BaseRenderer CSV format through `SplatRendererBridge`. `.sog` and `.spz` still need a Unity-compatible decoder or an offline conversion step before SplatXR can load them.
- **Photo plane overlay**: `PhotoSurfaceRenderer` follows the tracked phone pose and receives peel phase, settle and visibility from the pure choreography. `Assets/Shaders/PhotoSurface.shader` supplies a transparent peel material; the final production photo material can replace it while keeping the same transform/peel/visibility binding.
- **Reference-image tracking**: `MetaImageTrackingAdapter` keeps the upstream confirmation delay and smoothing as a future polling seam. When no tracked reference-image provider is available, `ManualForwardImageTrackingAdapter` keeps a phone pose in front of the Main Camera so the state machine can run; replace it with a scene-side AR Foundation/OpenXR polling bridge when tracked poses are available.
- **Passthrough composition layers**: `MetaPassthroughAdapter` keeps the camera background transparent and toggles the AR camera manager; custom Meta composition-layer blending can be added through the same adapter seam.

Do not replace these adapter interfaces with vendor-specific code in the `Core` or `Choreography` namespaces.

## 10. Add a custom scene

From the repository root:

```sh
python3 Tools/add_scene.py "my-photo.jpg" "World.sog" --id my-trip --title "我的旅行" --title-en "My Trip"
```

The script writes under `Assets/StreamingAssets/SceneAssets` and `Assets/StreamingAssets/Phone`, matching Unity StreamingAssets loading. Use a unique scene ID and keep the phone image pixel-identical to the registered reference.

## 11. Licensing and assets

- Original code and documentation: PolyForm Noncommercial 1.0.0; see `LICENSE`.
- The four included photographic works, paired models and props are for noncommercial demonstration with PinchDrop; separate reuse or commercial use requires agreement with the upstream author.
- Third-party notices remain in `NOTICE` and `Assets/StreamingAssets/SceneAssets/SPZ-LICENSE.txt`.
- This port does not include Apple ML-SHARP code or pretrained weights.
