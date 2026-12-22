using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // GLB parts often split a vertex along a bevel. Share the softened version
    // across placements, previews and carries without changing the imported mesh.
    public sealed class FurnitureMeshes : System.IDisposable
    {
        readonly Dictionary<Mesh, Mesh> cache = new();

        public Mesh Smooth(Mesh source)
        {
            if (source == null || !source.isReadable || !source.HasVertexAttribute(VertexAttribute.Normal))
                return source;
            if (cache.TryGetValue(source, out var result)) return result;
            result = RoundBevels(source);
            cache.Add(source, result);
            return result;
        }

        static Mesh RoundBevels(Mesh source)
        {
            for (int i = 0; i < source.subMeshCount; i++)
                if (source.GetTopology(i) != MeshTopology.Triangles) return source;

            var points = source.vertices;
            var normals = source.normals;
            var colors = source.colors32;
            var indices = source.triangles;
            var area = new float[points.Length];
            for (int j = 0; j < indices.Length; j += 3)
            {
                int a = indices[j], b = indices[j+1], c = indices[j+2];
                float weight = Vector3.Cross(points[b]-points[a], points[c]-points[a]).magnitude;
                area[a] += weight;
                area[b] += weight;
                area[c] += weight;
            }

            var groups = new Dictionary<Vector3, int>(points.Length);
            var next = new int[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                next[i] = groups.TryGetValue(points[i], out int head) ? head : -1;
                groups[points[i]] = i;
                // Bias toward the big planar faces so the thin bevel rolls into them.
                area[i] = Mathf.Sqrt(area[i]);
            }

            Vector3[] smoothed = null;
            foreach (int head in groups.Values)
            {
                if (next[head] < 0) continue;
                for (int i = head; i >= 0; i = next[i])
                {
                    Vector3 sum = Vector3.zero;
                    for (int j = head; j >= 0; j = next[j])
                    {
                        // Keep square corners, upholstery seams and painted boundaries crisp.
                        if (Vector3.Dot(normals[i], normals[j]) < .56f) continue;
                        if (colors.Length > 0 && !colors[i].Equals(colors[j])) continue;
                        sum += normals[j] * area[j];
                    }
                    var normal = sum.normalized;
                    if (normal == Vector3.zero || Vector3.Dot(normals[i], normal) > .9999f) continue;
                    smoothed ??= (Vector3[])normals.Clone();
                    smoothed[i] = normal;
                }
            }

            if (smoothed == null) return source;
            var mesh = Object.Instantiate(source);
            mesh.name = source.name + " (soft bevels)";
            mesh.normals = smoothed;
            mesh.UploadMeshData(true);
            return mesh;
        }

        public void Dispose()
        {
            foreach (var pair in cache)
            {
                if (pair.Value == pair.Key) continue;
                if (Application.isPlaying) Object.Destroy(pair.Value);
                else Object.DestroyImmediate(pair.Value);
            }
            cache.Clear();
        }
    }
}
