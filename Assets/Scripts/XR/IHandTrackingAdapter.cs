using System;
using UnityEngine;

namespace PinchDrop.XR
{
    public interface IHandTrackingAdapter
    {
        bool IsTracked { get; }
        Vector3 PalmCenter { get; }
        Vector3 PalmNormal { get; }
        float? PinchGap { get; }
        event Action OnPinch;
        event Action OnRelease;
        void Tick();
    }
}
