using UnityEngine;

namespace PinchDrop.Choreography
{
    /// <summary>One visible particle/glow sample produced by the reveal choreography.</summary>
    public struct Glow
    {
        public Vector4 Center;
        public float Radius;
        public Color32 Color;
        public float Softness;
        public float Lift;
    }
}
