using System;
using UnityEngine;
using PinchDrop.PlatformAdapters.Meta;
using PinchDrop.PlatformAdapters.Pico;
using PinchDrop.PlatformAdapters.Stub;

namespace PinchDrop.XR
{
    public static class PlatformProbe
    {
        public static void Probe(out IHandTrackingAdapter hand, out IImageTrackingAdapter image, out IPassthroughAdapter passthrough)
        {
            string device = SystemInfo.deviceModel;
            bool quest = device.Contains("Quest", StringComparison.OrdinalIgnoreCase);
            bool pico = device.Contains("PICO", StringComparison.OrdinalIgnoreCase);

            hand = quest ? new MetaHandTrackingAdapter()
                : pico ? (IHandTrackingAdapter)new PicoHandTrackingAdapter()
                : new StubHandTrackingAdapter();
            image = quest ? new MetaImageTrackingAdapter() : new StubImageTrackingAdapter();
            passthrough = quest ? new MetaPassthroughAdapter() : new StubPassthroughAdapter();

            Debug.Log($"[PinchDrop] Platform adapters initialized: {device}");
        }
    }
}
