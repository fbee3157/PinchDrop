using UnityEngine;

namespace PinchDrop.Choreography
{
    /// <summary>
    /// Pose and peel/settle/visibility parameters for the tracked phone photo surface.
    /// peel.x = peel phase, peel.y = peel-from-right flag, peel.z = settle, peel.w = visibility.
    /// The renderer component only copies this transform/scale binding; the production photo
    /// material should consume the peel and visibility channels.
    /// </summary>
    public struct PhotoSurface
    {
        public Vector3 Center;
        public Vector3 HalfRight;
        public Vector3 HalfUp;
        public Vector4 Peel;

        public static PhotoSurface FromPhone(PhonePose phone, float aspect, Vector4 peel)
        {
            float halfWidth = phone.Width * 0.5f;
            float halfHeight = halfWidth / Mathf.Max(0.001f, aspect);
            return new PhotoSurface
            {
                Center = phone.Center,
                HalfRight = phone.Right * halfWidth,
                HalfUp = phone.Up * halfHeight,
                Peel = peel
            };
        }
    }
}
