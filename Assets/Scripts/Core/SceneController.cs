using System.Collections.Generic;
using System.IO;
using PinchDrop.Choreography;
using PinchDrop.Rendering;
using UnityEngine;

namespace PinchDrop.Core
{
    [RequireComponent(typeof(AppBootstrap))]
    public class SceneController : MonoBehaviour
    {
        [SerializeField] private AppBootstrap bootstrap;
        [SerializeField] private PropModelManager props;
        [SerializeField] private RevealController reveal;
        [SerializeField] private LeafLayout leafLayout = LeafLayout.Both;

        private PhotoColorSampler _sampler;

        public SplatScene ActiveScene { get; private set; }
        public Texture2D LoadedPhoto { get; private set; }

        private void Awake()
        {
            bootstrap = bootstrap ?? GetComponent<AppBootstrap>();
            bootstrap.Library.SceneSelected += OnSceneSelected;
        }

        private void OnSceneSelected(SceneEntry entry)
        {
            if (entry == null) return;
            LoadedPhoto = LoadPhoto(bootstrap.Library.PhotoPath(entry));
            _sampler = new PhotoColorSampler(LoadedPhoto);
            ActiveScene = SplatScene.Load(entry, LoadedPhoto, ChoreographyConfig.WorldPointBudget);
            ActiveScene.HeightCm = 0f;
            ActiveScene.DepthCm = 0f;

            if (entry.UsesLeafBed)
            {
                string preset = Path.Combine(Application.streamingAssetsPath, SceneLibrary.SceneFolder, "LeafPreset.json");
                string samples = Path.Combine(Application.streamingAssetsPath, SceneLibrary.SceneFolder, "LeafSamples.json");
                ActiveScene.SetLeafPoints(LeafBed.Build(preset, samples, _sampler, leafLayout, 1.0, 1.0));
            }

            if (props != null)
            {
                props.SetPropPoints(ActiveScene.PropPoints);
                props.IncludeProps = !string.IsNullOrEmpty(entry.prop) || entry.UsesLeafBed;
            }

            bootstrap.ImageAdapter.RegisterReference(LoadedPhoto,
                ChoreographyConfig.ScreenWidthMM / 1000f, entry.id);

            if (reveal != null)
                reveal.Prepare(LoadedPhoto, SeedPoints());
        }

        private static Texture2D LoadPhoto(string path)
        {
            if (!File.Exists(path))
            {
                Debug.LogError($"[PinchDrop] Missing photo: {path}");
                return null;
            }
            byte[] bytes = File.ReadAllBytes(path);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(texture, bytes, false))
                Debug.LogError("[PinchDrop] Failed to decode photo texture.");
            return texture;
        }

        public List<Vector3> SeedPoints()
        {
            var seeds = new List<Vector3>();
            if (ActiveScene == null) return seeds;
            foreach (var point in ActiveScene.WorldPoints)
                seeds.Add(point.Position);
            return seeds;
        }
    }
}
