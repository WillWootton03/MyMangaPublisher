using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // One cached insert per arch model. The visible wall and both paint layers
    // follow the same contour, including while the opening is only a preview.
    internal sealed class ArchProfile
    {
        const float FrameWidth = .99f;
        const float FrameHeight = 2.29f;
        const float HalfDepth = WallView.Thickness * .5f;
        // Sample from a point below the spring of every arch, above its base trim.
        const float Spring = 1.35f;

        public readonly Vector3 Scale, Offset;
        public readonly Mesh Wall, Frame;
        public readonly Vector2[] Inner, Outer;
        public float PostWidth => .5f + Inner[0].x;

        public ArchProfile(Mesh frame)
        {
            var bounds = frame.bounds;
            // Bring the frame's central lining just beyond the painted wall, on both sides.
            Scale = new Vector3(FrameWidth / bounds.size.x, FrameHeight / bounds.size.y, 1.2f);
            Offset = Vector3.Scale(new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z), Scale);

            // Only the solid lining crosses the mid-plane. Ignore projecting decoration.
            var segments = new List<(Vector2 a, Vector2 b)>();
            var points = frame.vertices;
            var indices = frame.triangles;
            var palette = frame.colors32;
            var trim = new List<int>(indices.Length);
            for (int i = 0; i < points.Length; i++) points[i] = Vector3.Scale(points[i], Scale) + Offset;
            for (int i = 0; i < indices.Length; i += 3)
            {
                // All current models include a cream dummy wall. Keep the actual
                // trim and let the room's wall material fill the space above it.
                if (palette.Length > 0 && IsBacking(palette[indices[i]]) &&
                    IsBacking(palette[indices[i + 1]]) && IsBacking(palette[indices[i + 2]])) continue;
                trim.Add(indices[i]);
                trim.Add(indices[i + 1]);
                trim.Add(indices[i + 2]);
                var a = points[indices[i]];
                var b = points[indices[i + 1]];
                var c = points[indices[i + 2]];
                bool x = a.z >= 0, y = b.z >= 0, z = c.z >= 0;
                if (x == y && y == z) continue;
                // Put the lone vertex on one side of the plane first.
                if (x == y) (a, c) = (c, a);
                else if (x == z) (a, b) = (b, a);
                segments.Add((Slice(a, b), Slice(a, c)));
            }

            Frame = Object.Instantiate(frame);
            Frame.SetTriangles(trim, 0);

            // Trace one half of the symmetric opening. Stop inside the frame's
            // thickness so neither a gap nor a sliver of exposed wall remains.
            const int sideSteps = 24, topSteps = 12;
            int middle = 1 + sideSteps + topSteps;
            Inner = new Vector2[2 * middle + 1];
            Outer = new Vector2[Inner.Length];
            var eye = new Vector2(0, Spring);
            for (int i = 1; i <= middle; i++)
            {
                var outer = i <= sideSteps + 1
                    ? new Vector2(-.5f, Mathf.Lerp(Spring, WallView.Height, (i - 1f) / sideSteps))
                    : new Vector2(-.5f * (middle - i) / topSteps, WallView.Height);
                var ray = outer - eye;
                float first = 1, last = 0;
                foreach (var (a, b) in segments)
                {
                    var edge = b - a;
                    float det = Cross(ray, edge);
                    if (Mathf.Abs(det) < 1e-8f) continue;
                    float u = Cross(a - eye, ray) / det;
                    float t = Cross(a - eye, edge) / det;
                    if (u < -.0001f || u > 1.0001f || t <= 0 || t >= 1) continue;
                    first = Mathf.Min(first, t);
                    last = Mathf.Max(last, t);
                }
                var inner = eye + ray * ((first + last) * .5f);
                Store(i, outer, inner);
            }
            Store(0, new Vector2(-.5f, 0), new Vector2(Inner[1].x, 0));
            Wall = MakeWall();

            void Store(int i, Vector2 outside, Vector2 inside)
            {
                outside.y /= WallView.Height;
                inside.y /= WallView.Height;
                Outer[i] = outside;
                Inner[i] = inside;
                Outer[2 * middle - i] = new Vector2(-outside.x, outside.y);
                Inner[2 * middle - i] = new Vector2(-inside.x, inside.y);
            }
        }

        static bool IsBacking(Color32 c) =>
            c.r >= 235 && c.r <= 236 && c.g >= 209 && c.g <= 210 && c.b >= 166 && c.b <= 167;

        static Vector2 Slice(Vector3 a, Vector3 b) => Vector3.Lerp(a, b, a.z / (a.z - b.z));
        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        Mesh MakeWall()
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int i = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
                triangles.Add(i); triangles.Add(i+1); triangles.Add(i+2);
                triangles.Add(i); triangles.Add(i+2); triangles.Add(i+3);
            }

            var depth = Vector3.forward * HalfDepth;
            for (int i = 1; i < Inner.Length; i++)
            {
                Vector3 a = Outer[i-1], b = Inner[i-1], c = Inner[i], d = Outer[i];
                Quad(a + depth, b + depth, c + depth, d + depth);
                Quad(d - depth, c - depth, b - depth, a - depth);
            }
            var left = new Vector3(-.5f, 1, 0);
            var right = new Vector3(.5f, 1, 0);
            Quad(left - depth, left + depth, right + depth, right - depth);
            var mesh = new Mesh { name = "Arch wall" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
