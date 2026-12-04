using System;
using UnityEngine;
using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Pico
{
    /// <summary>PICO hand adapter skeleton; same interface as the Meta implementation.</summary>
    public class PicoHandTrackingAdapter : IHandTrackingAdapter
    {
        public bool IsTracked { get; private set; }
        public Vector3 PalmCenter { get; private set; }
        public Vector3 PalmNormal { get; private set; } = Vector3.up;
        public float? PinchGap { get; private set; }
        public event Action OnPinch;
        public event Action OnRelease;
        public void Tick() { }
    }
}
