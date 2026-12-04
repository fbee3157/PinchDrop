using System.Collections.Generic;
using UnityEngine;

namespace PinchDrop.Rendering
{
    public interface ISplatRenderer
    {
        void LoadWorld(List<SplatPoint> worldPoints);
        void LoadProp(List<SplatPoint> propPoints);
        void Place(Matrix4x4 sceneMatrix);
        void SetRevealProgress(float progress);
        void Clear();
    }
}
