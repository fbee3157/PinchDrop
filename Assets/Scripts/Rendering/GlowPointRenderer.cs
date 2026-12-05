using System.Collections.Generic;
using PinchDrop.Choreography;
using UnityEngine;

namespace PinchDrop.Rendering
{
    /// <summary>
    /// Diagnostic point-mesh renderer for the reveal choreography's <see cref="Glow"/> samples.
    /// The pure state machine produces glow positions/colors; this component copies them into a
    /// Unity mesh so the pickup/peel/reveal sequence can be verified in PlayMode and on Quest.
    /// This remains a fallback preview; a particle or Gaussian blend renderer can replace it
    /// behind the same scene wiring.
    /// </summary>
    [DisallowMultipleComponent]
    public class GlowPointRenderer : MonoBehaviour
    {
        [SerializeField] private RevealController reveal;
        [SerializeField] private MeshFilter glowFilter;

        private Mesh _mesh;
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Color32> _colors = new List<Color32>();

        private void Awake()
        {
            reveal = reveal ?? GetComponent<RevealController>();
            _mesh = new Mesh { name = "PinchDrop glow preview" };
        }

        private void Update()
        {
            if (glowFilter == null || reveal == null)
                return;

            _vertices.Clear();
            _colors.Clear();
            AppendGlows(reveal.Glows, _vertices, _colors);

            _mesh.Clear();
            _mesh.SetVertices(_vertices);
            _mesh.SetColors(_colors);
            _mesh.SetIndices(BuildIndices(_vertices.Count), MeshTopology.Points, 0);
            glowFilter.mesh = _mesh;
        }

        public static void AppendGlows(IReadOnlyList<Glow> glows, List<Vector3> vertices, List<Color32> colors)
        {
            if (glows == null || vertices == null || colors == null)
                return;

            foreach (var glow in glows)
            {
                if (!float.IsFinite(glow.Center.x) || !float.IsFinite(glow.Center.y) || !float.IsFinite(glow.Center.z))
                    continue;

                vertices.Add(new Vector3(glow.Center.x, glow.Center.y, glow.Center.z));
                Color32 color = glow.Color;
                color.a = (byte)Mathf.Clamp(Mathf.RoundToInt(glow.Center.w * 255f), 0, 255);
                colors.Add(color);
            }
        }

        private static int[] BuildIndices(int count)
        {
            var indices = new int[count];
            for (int i = 0; i < count; i++)
                indices[i] = i;
            return indices;
        }

        public void Clear()
        {
            _vertices.Clear();
            _colors.Clear();
            _mesh?.Clear();
            if (glowFilter != null)
                glowFilter.mesh = null;
        }
    }
}
