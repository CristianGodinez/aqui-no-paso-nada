using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class MonoblocChairMesh
    {
        private readonly struct Section
        {
            internal readonly float Y, Z, Width, Crown, Slot;
            internal readonly bool Hole;
            internal Section(float y, float z, float width, float crown, float slot = 1f, bool hole = false)
            { Y = y; Z = z; Width = width; Crown = crown; Slot = slot; Hole = hole; }
        }

        private readonly struct Edge
        {
            internal readonly int A, B;
            internal Edge(int a, int b) { A = a; B = b; }
        }

        internal static Mesh Create()
        {
            var model = new MoldedMeshBuilder();
            Shell(model);
            foreach (float side in new[] { -1f, 1f })
            {
                Leg(model, side, -1f);
                FrontLegAndArm(model, side);
            }
            return model.Finish();
        }

        private static void Shell(MoldedMeshBuilder model)
        {
            List<Section> rows = Rows();
            List<float> columns = Columns(1f);
            int width = columns.Count;
            var points = new Vector3[rows.Count * width];
            var normals = new Vector3[points.Length];
            var front = new int[points.Length]; var back = new int[points.Length];
            for (int row = 0; row < rows.Count; row++)
            {
                Section section = rows[row];
                List<float> xs = Columns(section.Slot);
                for (int column = 0; column < width; column++)
                {
                    float u = xs[column];
                    points[row * width + column] = new Vector3(u * section.Width,
                        section.Y + section.Crown * (1f - u * u), section.Z + Mathf.Max(0f, section.Y - .47f) * .065f * u * u);
                }
            }
            for (int row = 0; row < rows.Count; row++)
            for (int column = 0; column < width; column++)
            {
                int index = row * width + column;
                Vector3 along = points[Math.Min(row + 1, rows.Count - 1) * width + column] - points[Math.Max(0, row - 1) * width + column];
                Vector3 normal = Vector3.Cross(Vector3.right, along).normalized;
                normals[index] = normal;
                front[index] = model.Vertex(points[index] + normal * .012f);
                back[index] = model.Vertex(points[index] - normal * .012f);
            }
            var edges = new Dictionary<(int, int), Edge>();
            for (int row = 0; row < rows.Count - 1; row++)
            for (int column = 0; column < width - 1; column++)
            {
                bool slot = column >= 4 && (column - 4) % 5 == 0 && column <= 24;
                if (slot && rows[row].Hole && rows[row + 1].Hole) continue;
                int a = row * width + column, b = a + 1, d = a + width, c = d + 1;
                model.Quad(front[a], front[b], front[c], front[d]);
                model.Quad(back[d], back[c], back[b], back[a]);
                Boundary(edges, a, b); Boundary(edges, b, c); Boundary(edges, c, d); Boundary(edges, d, a);
            }
            var outward = new Vector3[points.Length];
            foreach (Edge edge in edges.Values)
            {
                Vector3 direction = (points[edge.B] - points[edge.A]).normalized;
                outward[edge.A] += Vector3.Cross(direction, normals[edge.A]).normalized;
                outward[edge.B] += Vector3.Cross(direction, normals[edge.B]).normalized;
            }
            foreach (Edge edge in edges.Values)
                Rim(model, points[edge.A], points[edge.B], normals[edge.A], normals[edge.B], outward[edge.A].normalized, outward[edge.B].normalized);
        }

        private static List<Section> Rows()
        {
            var rows = new List<Section>();
            for (int i = 0; i <= 16; i++)
            {
                float t = i / 16f;
                rows.Add(new Section(.427f - .015f * Mathf.Sin(t * Mathf.PI * .5f), Mathf.Lerp(.247f, -.15f, t),
                    .249f - .013f * t, -.012f));
            }
            for (int i = 1; i <= 10; i++)
            {
                float angle = i / 10f * Mathf.PI * .5f;
                rows.Add(new Section(.472f - .06f * Mathf.Cos(angle), -.15f - .06f * Mathf.Sin(angle), .236f, -.012f * Mathf.Cos(angle)));
            }
            float[] heights = { .49f, .51f, .52f, .521f, .523f, .526f, .528f, .55f, .575f, .60f, .625f, .65f, .675f, .70f,
                .714f, .716f, .719f, .721f, .722f, .74f, .76f, .78f, .798f };
            foreach (float y in heights)
            {
                float t = Mathf.InverseLerp(.472f, .798f, y);
                float cap = Mathf.Min(y - .52f, .722f - y);
                float slot = cap >= 0f && cap < .008f ? Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(1f - cap / .008f, 2f))) : 1f;
                rows.Add(new Section(y - .024f * t * t, -.21f - .055f * t, .236f + .008f * Mathf.Sin(t * Mathf.PI), .024f * t * t, slot, y >= .52f && y <= .722f));
            }
            return rows;
        }

        private static List<float> Columns(float slotWidth)
        {
            var nodes = new List<float> { -1f };
            float previous = -1f;
            for (int slot = 0; slot < 5; slot++)
            {
                float center = -.58f + slot * .29f;
                float left = center - .032f * slotWidth, right = center + .032f * slotWidth;
                for (int i = 1; i <= 4; i++) nodes.Add(Mathf.Lerp(previous, left, i / 4f));
                nodes.Add(right); previous = right;
            }
            for (int i = 1; i <= 4; i++) nodes.Add(Mathf.Lerp(previous, 1f, i / 4f));
            return nodes;
        }

        private static void Boundary(Dictionary<(int, int), Edge> edges, int a, int b)
        {
            var key = (Math.Min(a, b), Math.Max(a, b));
            if (!edges.Remove(key)) edges.Add(key, new Edge(a, b));
        }

        private static void Rim(MoldedMeshBuilder model, Vector3 a, Vector3 b, Vector3 na, Vector3 nb, Vector3 oa, Vector3 ob)
        {
            int previousA = model.Vertex(a + na * .012f), previousB = model.Vertex(b + nb * .012f);
            for (int i = 1; i <= 6; i++)
            {
                float angle = i * Mathf.PI / 6f;
                int nextA = model.Vertex(a + na * Mathf.Cos(angle) * .012f + oa * Mathf.Sin(angle) * .0035f);
                int nextB = model.Vertex(b + nb * Mathf.Cos(angle) * .012f + ob * Mathf.Sin(angle) * .0035f);
                model.Quad(previousB, previousA, nextA, nextB);
                previousA = nextA; previousB = nextB;
            }
        }

        private static void Leg(MoldedMeshBuilder model, float side, float depth)
        {
            var path = new[] {
                new Vector3(side * .244f, .004f, depth * .228f), new Vector3(side * .244f, .013f, depth * .227f),
                new Vector3(side * .24f, .04f, depth * .222f), new Vector3(side * .229f, .20f, depth * .203f),
                new Vector3(side * .222f, .36f, depth * .179f), new Vector3(side * .224f, .43f, depth * .173f),
                new Vector3(side * .211f, .635f, -.236f) };
            var radii = new[] { new Vector2(.021f, .023f), new Vector2(.022f, .024f), new Vector2(.021f, .023f),
                new Vector2(.023f, .025f), new Vector2(.029f, .027f), new Vector2(.030f, .028f), new Vector2(.016f, .008f) };
            SmoothLoft(model, path, radii, true);
        }

        private static void FrontLegAndArm(MoldedMeshBuilder model, float side)
        {
            var path = new[] {
                new Vector3(side * .244f, .004f, .228f), new Vector3(side * .244f, .013f, .227f),
                new Vector3(side * .24f, .04f, .222f), new Vector3(side * .229f, .20f, .203f),
                new Vector3(side * .222f, .36f, .179f), new Vector3(side * .224f, .43f, .173f),
                new Vector3(side * .23f, .54f, .18f), new Vector3(side * .24f, .589f, .178f),
                new Vector3(side * .25f, .604f, .13f), new Vector3(side * .254f, .608f, .04f),
                new Vector3(side * .254f, .61f, -.06f), new Vector3(side * .251f, .613f, -.14f),
                new Vector3(side * .246f, .628f, -.186f), new Vector3(side * .235f, .663f, -.218f),
                new Vector3(side * .210f, .682f, -.245f) };
            var radii = new Vector2[path.Length];
            for (int i = 0; i < radii.Length; i++)
                radii[i] = i < 4 ? new Vector2(.022f, .024f) : i < 6 ? new Vector2(.03f, .027f) : new Vector2(.025f, .016f);
            radii[radii.Length - 1] = new Vector2(.010f, .006f);
            SmoothLoft(model, path, radii, true);
        }

        private static void SmoothLoft(MoldedMeshBuilder model, Vector3[] path, Vector2[] radii, bool foot)
        {
            const int steps = 4;
            var positions = new List<Vector3>(); var sizes = new List<Vector2>();
            for (int i = 0; i < path.Length - 1; i++)
            for (int sample = 0; sample < steps; sample++)
            {
                float t = sample / (float)steps;
                Vector3 a = path[Math.Max(0, i - 1)], b = path[i], c = path[i + 1], d = path[Math.Min(path.Length - 1, i + 2)];
                positions.Add(.5f * ((2f * b) + (-a + c) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (-a + 3f * b - 3f * c + d) * t * t * t));
                sizes.Add(Vector2.Lerp(radii[i], radii[i + 1], t));
            }
            positions.Add(path[path.Length - 1]); sizes.Add(radii[radii.Length - 1]);
            model.Loft(positions.ToArray(), sizes.ToArray(), foot);
        }
    }
}
