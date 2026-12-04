using System.Collections.Generic;
using UnityEngine;

namespace PinchDrop.Rendering
{
    public class PropModelManager : MonoBehaviour
    {
        public List<SplatPoint> PropPoints { get; private set; } = new List<SplatPoint>();
        public bool IncludeProps { get; set; } = true;

        public void SetPropPoints(List<SplatPoint> points) { PropPoints = points ?? new List<SplatPoint>(); }
    }
}
