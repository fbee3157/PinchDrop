namespace PinchDrop.Core
{
    /// <summary>Port of the original Swift pickup/reveal state machine.</summary>
    public enum RuntimeState
    {
        Idle,
        Tracking,
        Arming,
        Pinching,
        Transferring,
        Received,
        Revealed
    }
}
