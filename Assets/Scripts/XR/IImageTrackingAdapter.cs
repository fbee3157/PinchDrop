using UnityEngine;

namespace PinchDrop.XR
{
    public interface IImageTrackingAdapter
    {
        bool IsTracked { get; }
        Pose TrackedPose { get; }
        float TrackedWidth { get; }
        void RegisterReference(Texture2D photo, float physicalWidthMeters, string sceneId);
        void Clear();
        void Tick();
    }
}
