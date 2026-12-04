using System.Collections.Generic;
using PinchDrop.Core;
using UnityEngine;

namespace PinchDrop.Rendering
{
    public class SplatScene
    {
        public SceneEntry Entry { get; private set; }
        public List<SplatPoint> WorldPoints { get; private set; }
        public List<SplatPoint> PropPoints { get; private set; }
        public List<SplatPoint> LeafPoints { get; private set; }
        public Texture2D Photo { get; private set; }
        public float HeightCm { get; set; }
        public float DepthCm { get; set; }

        public static SplatScene Load(SceneEntry entry, Texture2D photo, int pointBudget)
        {
            var library = new SceneLibrary();
            var scene = new SplatScene
            {
                Entry = entry,
                Photo = photo,
                WorldPoints = GaussianSplatLoader.Load(library.ModelPath(entry), pointBudget),
                PropPoints = string.IsNullOrEmpty(entry.prop)
                    ? new List<SplatPoint>()
                    : GaussianSplatLoader.Load(library.PropPath(entry), pointBudget),
                LeafPoints = new List<SplatPoint>()
            };
            return scene;
        }

        public void SetLeafPoints(List<SplatPoint> leaves) { LeafPoints = leaves ?? new List<SplatPoint>(); }
    }
}
