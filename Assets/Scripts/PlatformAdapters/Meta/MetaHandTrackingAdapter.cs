using System;
using UnityEngine;
using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Meta
{
    /// <summary>Quest hand adapter skeleton. Bind XR Hands joints and compute the pinch gap here.</summary>
    public class MetaHandTrackingAdapter : IHandTrackingAdapter
    {
        public bool IsTracked { get; private set; }
        public Vector3 PalmCenter { get; private set; }
        public Vector3 PalmNormal { get; private set; } = Vector3.up;
        public float? PinchGap { get; private set; }

        public event Action OnPinch;
        public event Action OnRelease;

        // TODO(Quest): bind XR Hand joint positions; compute gap and raise pinch/release against ChoreographyConfig.
        public void Tick() { }
    }
}
