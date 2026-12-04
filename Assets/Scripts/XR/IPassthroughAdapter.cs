namespace PinchDrop.XR
{
    public interface IPassthroughAdapter
    {
        bool Supported { get; }
        void SetEnabled(bool enabled);
        void Tick();
    }
}
