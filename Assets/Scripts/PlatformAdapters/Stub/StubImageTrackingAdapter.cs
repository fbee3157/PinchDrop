using UnityEngine;
using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Stub
{
    public class StubImageTrackingAdapter : IImageTrackingAdapter
    {
        public bool IsTracked { get; private set; }
        public Pose TrackedPose { get; private set; }
        public float TrackedWidth { get; private set; }

        public void RegisterReference(Texture2D photo, float physicalWidthMeters, string sceneId)
        {
            TrackedWidth = physicalWidthMeters;
        }

        public void Clear() => IsTracked = false;
        public void Tick() { }
    }
}
