using UnityEngine;
using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Meta
{
    /// <summary>OpenXR reference-image tracking skeleton for the paired photo.</summary>
    public class MetaImageTrackingAdapter : IImageTrackingAdapter
    {
        public bool IsTracked { get; private set; }
        public Pose TrackedPose { get; private set; }
        public float TrackedWidth { get; private set; }

        public void RegisterReference(Texture2D photo, float physicalWidthMeters, string sceneId)
        {
            TrackedWidth = physicalWidthMeters;
            // TODO(Quest): create OpenXR reference image from photo pixels and physical width.
        }

        public void Clear() => IsTracked = false;
        public void Tick() { }
    }
}
