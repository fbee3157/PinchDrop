using System.Collections.Generic;
using UnityEngine;

namespace PinchDrop.Rendering
{
    /// <summary>
    /// Built-in point-cloud preview renderer. It draws the loaded splat positions as Unity Mesh
    /// points so the scene can be verified without a third-party Gaussian splat package.
    ///
    /// This is a diagnostic fallback, not the final blended Gaussian renderer. For Quest-quality
    /// Gaussian splatting, replace this component's mesh-building/draw path with a package that
    /// supports OpenXR/Vulkan point sorting and alpha blending; the <see cref="ISplatRenderer"/>
    /// interface keeps that swap isolated from choreography code.
    /// </summary>
    public class DefaultSplatPreviewRenderer : MonoBehaviour, ISplatRenderer
    {
        [SerializeField] private MeshFilter worldFilter;
        [SerializeField] private MeshFilter propFilter;
        [SerializeField] private Material pointMaterial;

        private List<SplatPoint> _world = new List<SplatPoint>();
        private List<SplatPoint> _prop = new List<SplatPoint>();
        private Matrix4x4 _sceneMatrix = Matrix4x4.identity;

        public void LoadWorld(List<SplatPoint> worldPoints)
        {
            _world = worldPoints ?? new List<SplatPoint>();
            Rebuild(worldFilter, _world);
        }

        public void LoadProp(List<SplatPoint> propPoints)
        {
            _prop = propPoints ?? new List<SplatPoint>();
            Rebuild(propFilter, _prop);
        }

        public void Place(Matrix4x4 sceneMatrix)
        {
            _sceneMatrix = sceneMatrix;
            SplatRendererBridge.DecomposeMatrix(sceneMatrix, out Vector3 position, out Quaternion rotation, out Vector3 scale);
            transform.SetLocalPositionAndRotation(position, rotation);
            transform.localScale = scale;
        }

        public void SetRevealProgress(float progress)
        {
            if (pointMaterial != null)
                pointMaterial.SetFloat("_RevealProgress", Mathf.Clamp01(progress));
        }

        public void SetWorldVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void Clear()
        {
            _world.Clear();
            _prop.Clear();
            if (worldFilter != null) worldFilter.mesh = null;
            if (propFilter != null) propFilter.mesh = null;
        }

        private static void Rebuild(MeshFilter filter, List<SplatPoint> points)
        {
            if (filter == null) return;
            var mesh = new Mesh { name = "PinchDrop splat preview" };
            var vertices = new Vector3[points.Count];
            var colors = new Color32[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                vertices[i] = points[i].Position;
                colors[i] = points[i].Color;
            }
            mesh.vertices = vertices;
            mesh.colors32 = colors;
            mesh.SetIndices(BuildIndices(points.Count), MeshTopology.Points, 0);
            filter.mesh = mesh;
        }

        private static int[] BuildIndices(int count)
        {
            var indices = new int[count];
            for (int i = 0; i < count; i++) indices[i] = i;
            return indices;
        }
    }
}
