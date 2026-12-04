using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Stub
{
    public class StubPassthroughAdapter : IPassthroughAdapter
    {
        public bool Supported { get; private set; }
        public void SetEnabled(bool enabled) { }
        public void Tick() { }
    }
}
