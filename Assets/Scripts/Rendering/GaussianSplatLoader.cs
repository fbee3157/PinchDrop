using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PinchDrop.Rendering
{
    /// <summary>Loads Gaussian assets; legacy SPLAT parser implemented, other formats are decoder hooks.</summary>
    public static class GaussianSplatLoader
    {
        public static List<SplatPoint> Load(string path, int pointBudget)
        {
            if (!File.Exists(path))
            {
                Debug.LogError($"[PinchDrop] Missing splat asset: {path}");
                return new List<SplatPoint>();
            }

            byte[] bytes = File.ReadAllBytes(path);
            string ext = Path.GetExtension(path).ToLowerInvariant();
            List<SplatPoint> points;
            switch (ext)
            {
                case ".splat": points = ReadLegacySplat(bytes); break;
                case ".ply": points = ReadPlyHook(bytes); break;
                case ".spz": points = ReadSpzHook(bytes); break;
                case ".sog": points = ReadSogHook(bytes); break;
                default:
                    Debug.LogError($"[PinchDrop] Unsupported splat extension: {ext}");
                    return new List<SplatPoint>();
            }
            return ApplyBudget(points, Mathf.Max(1, pointBudget));
        }

        private static List<SplatPoint> ReadLegacySplat(byte[] bytes)
        {
            var points = new List<SplatPoint>();
            const int record = 32;
            int count = bytes.Length / record;
            if (count == 0) return points;
            int offset = 0;
            for (int i = 0; i < count; i++, offset += record)
            {
                float x = BitConverter.ToSingle(bytes, offset);
                float y = BitConverter.ToSingle(bytes, offset + 4);
                float z = BitConverter.ToSingle(bytes, offset + 8);
                byte r = bytes[offset + 12]; byte g = bytes[offset + 13]; byte b = bytes[offset + 14]; byte a = bytes[offset + 15];
                float sx = BitConverter.ToSingle(bytes, offset + 16);
                float sy = BitConverter.ToSingle(bytes, offset + 20);
                float sz = BitConverter.ToSingle(bytes, offset + 24);
                float qx = BitConverter.ToSingle(bytes, offset + 28);
                float qy = BitConverter.ToSingle(bytes, offset + 29);
                float qz = BitConverter.ToSingle(bytes, offset + 30);
                float qw = BitConverter.ToSingle(bytes, offset + 31);
                Vector3 position = new Vector3(x, -y, z);
                Quaternion rotation = NormalizeQuaternion(qx, qy, qz, qw);
                points.Add(new SplatPoint { Position = position, Color = new Color32(r, g, b, a), Opacity = a / 255f, Scale = new Vector3(sx, sy, sz), Rotation = rotation });
            }
            return points;
        }

        private static List<SplatPoint> ReadPlyHook(byte[] bytes) => new List<SplatPoint>();
        private static List<SplatPoint> ReadSpzHook(byte[] bytes) => new List<SplatPoint>();
        private static List<SplatPoint> ReadSogHook(byte[] bytes) => new List<SplatPoint>();

        private static List<SplatPoint> ApplyBudget(List<SplatPoint> points, int budget)
        {
            if (points.Count <= budget) return points;
            var kept = new List<SplatPoint>(budget);
            int stride = Mathf.Max(1, points.Count / budget);
            for (int i = 0; i < points.Count; i += stride) kept.Add(points[i]);
            return kept;
        }

        private static Quaternion NormalizeQuaternion(float x, float y, float z, float w)
        {
            float length = Mathf.Sqrt(x * x + y * y + z * z + w * w);
            if (length < 1e-6f) return Quaternion.identity;
            return new Quaternion(x / length, y / length, z / length, w / length);
        }
    }
}
