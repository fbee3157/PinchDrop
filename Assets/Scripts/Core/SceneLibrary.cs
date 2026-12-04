using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PinchDrop.Core
{
    /// <summary>Loads Scenes.json from StreamingAssets and resolves photo/model paths.</summary>
    public class SceneLibrary
    {
        public const string SceneFolder = "SceneAssets";
        public const string PhoneFolder = "Phone";

        private readonly List<SceneEntry> _scenes = new List<SceneEntry>();
        public IReadOnlyList<SceneEntry> Scenes => _scenes;

        public event Action<SceneEntry> SceneSelected;

        public void Load()
        {
            _scenes.Clear();
            string manifestPath = Path.Combine(Application.streamingAssetsPath, SceneFolder, "Scenes.json");
            if (!File.Exists(manifestPath))
            {
                Debug.LogError($"[PinchDrop] Missing manifest: {manifestPath}");
                return;
            }

            string json = File.ReadAllText(manifestPath);
            var wrapper = JsonUtility.FromJson<SceneListWrapper>(WrapArray(json));
            if (wrapper?.scenes == null) return;

            foreach (var entry in wrapper.scenes)
            {
                if (entry != null && !string.IsNullOrEmpty(entry.id))
                    _scenes.Add(entry);
            }
        }

        public SceneEntry Find(string id) => _scenes.Find(s => s.id == id);

        public string PhotoPath(SceneEntry entry) =>
            Path.Combine(Application.streamingAssetsPath, SceneFolder, entry.photo);

        public string ModelPath(SceneEntry entry) =>
            Path.Combine(Application.streamingAssetsPath, SceneFolder, entry.model);

        public string PropPath(SceneEntry entry) =>
            string.IsNullOrEmpty(entry.prop) ? null : Path.Combine(Application.streamingAssetsPath, SceneFolder, entry.prop);

        public void Select(SceneEntry entry) => SceneSelected?.Invoke(entry);

        private static string WrapArray(string json) => "{\"scenes\":" + json + "}";

        [Serializable]
        private class SceneListWrapper
        {
            public List<SceneEntry> scenes;
        }
    }
}
