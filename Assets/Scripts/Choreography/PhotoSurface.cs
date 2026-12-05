using UnityEngine;

namespace PinchDrop.Choreography
{
    /// <summary>
    /// Peel-progress parameters for the tracked photo plane. Port of upstream PhotoSurface.
    /// peel.x = peel phase, peel.y = peel-from-right flag, peel.z = settle, peel.w = visibility.
    /// </summary>
    public struct PhotoSurface
    {
        public Vector4 Center;
        public Vector4 HalfRight;
        public Vector4 HalfUp;
        public Vector4 Peel;
    }
}
