using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal sealed class MoldedMeshBuilder
    {
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<int> triangles = new List<int>();
        private readonly Dictionary<Vector3Int, int> welded = new Dictionary<Vector3Int, int>();

        internal int Vertex(Vector3 point)
        {
            var key = new Vector3Int(Mathf.RoundToInt(point.x * 100000f), Mathf.RoundToInt(point.y * 100000f), Mathf.RoundToInt(point.z * 100000f));
            if (welded.TryGetValue(key, out int index)) return index;
            index = vertices.Count;
            vertices.Add(point);
            welded.Add(key, index);
            return index;
        }

        internal void Triangle(int a, int b, int c)
        {
            if (a == b || b == c || c == a || Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]).sqrMagnitude < 1e-15f) return;
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
        }

        internal void Quad(int a, int b, int c, int d)
        {
            Triangle(a, b, c); Triangle(a, c, d);
        }

        internal void Loft(Vector3[] path, Vector2[] radii, bool flatFoot = false)
        {
            const int sides = 16;
            var rings = new int[path.Length, sides];
            for (int row = 0; row < path.Length; row++)
            {
                Vector3 tangent = (path[Math.Min(row + 1, path.Length - 1)] - path[Math.Max(0, row - 1)]).normalized;
                Vector3 across = Vector3.ProjectOnPlane(Vector3.right, tangent).normalized;
                Vector3 other = Vector3.Cross(tangent, across).normalized;
                for (int side = 0; side < sides; side++)
                {
                    float angle = side * Mathf.PI * 2f / sides;
                    float x = Rounded(Mathf.Cos(angle)) * radii[row].x;
                    float y = Rounded(Mathf.Sin(angle)) * radii[row].y;
                    Vector3 point = path[row] + across * x + other * y;
                    if (flatFoot && row == 0) point.y = 0f;
                    rings[row, side] = Vertex(point);
                }
            }
            for (int row = 0; row < path.Length - 1; row++)
            for (int side = 0; side < sides; side++)
            {
                int next = (side + 1) % sides;
                Quad(rings[row, side], rings[row, next], rings[row + 1, next], rings[row + 1, side]);
            }
            int start = Vertex(flatFoot ? new Vector3(path[0].x, 0f, path[0].z) : path[0]);
            int end = Vertex(path[path.Length - 1]);
            for (int side = 0; side < sides; side++)
            {
                int next = (side + 1) % sides;
                Triangle(start, rings[0, next], rings[0, side]);
                Triangle(end, rings[path.Length - 1, side], rings[path.Length - 1, next]);
            }
        }

        private static float Rounded(float value) => Mathf.Sign(value) * Mathf.Pow(Mathf.Abs(value), .65f);

        internal Mesh Finish()
        {
            var mesh = new Mesh { name = "Silla monobloque · plástico moldeado" };
            mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0);
            var uv = new Vector2[vertices.Count];
            for (int i = 0; i < vertices.Count; i++) uv[i] = new Vector2(vertices[i].x + .5f, vertices[i].y + vertices[i].z);
            mesh.uv = uv;
            mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
            return mesh;
        }
    }
}
