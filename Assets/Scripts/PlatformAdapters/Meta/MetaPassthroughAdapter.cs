using PinchDrop.XR;

namespace PinchDrop.PlatformAdapters.Meta
{
    /// <summary>Quest passthrough skeleton over XR_FB_passthrough.</summary>
    public class MetaPassthroughAdapter : IPassthroughAdapter
    {
        public bool Supported { get; private set; } = true;

        public void SetEnabled(bool enabled)
        {
            // TODO(Quest): create/release the passthrough layer and toggle composition visibility.
        }

        public void Tick() { }
    }
}
