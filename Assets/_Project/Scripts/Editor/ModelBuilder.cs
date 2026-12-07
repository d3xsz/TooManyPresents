using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Noel.Editor
{
    /// <summary>
    /// Puts a model together out of soft shapes: boxes with round edges, turned parts and bent bands.
    /// Everything ends up in one mesh with a submesh per material.
    /// </summary>
    internal sealed class ModelBuilder
    {
        private const float HardEdge = 0.6f;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Material> _materials = new List<Material>();
        private readonly List<List<int>> _triangles = new List<List<int>>();

        public const string MachineFolder = "Assets/_Project/Art/Machines";

        public Material[] Materials => _materials.ToArray();

        public Mesh ToMesh()
        {
            var mesh = new Mesh { indexFormat = _vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.subMeshCount = _triangles.Count;
            for (int i = 0; i < _triangles.Count; i++)
                mesh.SetTriangles(_triangles[i], i);
            mesh.RecalculateBounds();
            return mesh;
        }

        public ModelBuilder Box(Material material, Vector3 center, Vector3 size, float radius, Quaternion? turn = null, int steps = 3)
        {
            Quaternion rotation = turn ?? Quaternion.identity;
            Vector3 inner = size * 0.5f - Vector3.one * radius;
            int side = steps * 2 + 2;
            for (int axis = 0; axis < 3; axis++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int first = _vertices.Count;
                    for (int i = 0; i < side; i++)
                    {
                        for (int j = 0; j < side; j++)
                        {
                            (float u, float uTan) = Sample(i, steps);
                            (float v, float vTan) = Sample(j, steps);
                            var direction = Vector3.zero;
                            direction[axis] = sign;
                            direction[(axis + 1) % 3] = uTan;
                            direction[(axis + 2) % 3] = vTan;
                            direction.Normalize();
                            var corner = Vector3.zero;
                            corner[axis] = sign;
                            corner[(axis + 1) % 3] = u;
                            corner[(axis + 2) % 3] = v;
                            AddVertex(center + rotation * (Vector3.Scale(corner, inner) + direction * radius), rotation * direction);
                        }
                    }

                    for (int i = 0; i < side - 1; i++)
                    {
                        for (int j = 0; j < side - 1; j++)
                            AddQuad(material, first + i * side + j, first + (i + 1) * side + j, first + (i + 1) * side + j + 1, first + i * side + j + 1);
                    }
                }
            }

            return this;
        }

        /// <summary>Turns a profile of (radius, height) from bottom to top around the Y axis of the place.</summary>
        public ModelBuilder Turned(Material material, Vector3 place, Quaternion turn, int segments, params Vector2[] profile) =>
            Turned((i, j) => material, place, turn, segments, 0f, profile);

        /// <summary>A pole with a spiral of two colours, standing on its place.</summary>
        public ModelBuilder CandyPole(Material a, Material b, Vector3 place, Quaternion turn, float radius, float height, int rows)
        {
            const int Segments = 16;
            var profile = new Vector2[rows + 1];
            for (int i = 0; i <= rows; i++)
                profile[i] = new Vector2(radius, height * i / rows);

            // Every row is turned a little, so the edges of the stripes follow the spiral.
            return Turned((row, segment) => segment / 4 % 2 == 0 ? a : b, place, turn, Segments, 360f / Segments * 0.5f, profile);
        }

        /// <summary>
        /// A flat piece between an upper and a lower line from left to right, with round edges. It stands in
        /// the XY plane of its turn.
        /// </summary>
        public ModelBuilder Band(Material material, Vector3 place, Vector2[] upper, Vector2[] lower, float depth, float bevel, Quaternion? turn = null)
        {
            Quaternion rotation = turn ?? Quaternion.identity;
            const int Steps = 3;
            int count = upper.Length;
            var outline = new Vector2[count * 2];
            for (int i = 0; i < count; i++)
            {
                outline[i] = upper[i];
                outline[count * 2 - 1 - i] = lower[i];
            }

            var outward = new Vector2[outline.Length];
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 before = outline[(i + outline.Length - 1) % outline.Length];
                Vector2 after = outline[(i + 1) % outline.Length];
                Vector2 a = (outline[i] - before).normalized;
                Vector2 b = (after - outline[i]).normalized;
                Vector2 along = a + b;
                outward[i] = new Vector2(-along.y, along.x).normalized;
            }

            for (int side = -1; side <= 1; side += 2)
            {
                int first = _vertices.Count;
                for (int s = 0; s <= Steps; s++)
                {
                    float angle = Mathf.PI * 0.5f * s / Steps;
                    for (int i = 0; i < outline.Length; i++)
                    {
                        Vector2 point = outline[i] - outward[i] * (bevel * (1f - Mathf.Cos(angle)));
                        float z = side * (depth * 0.5f - bevel * (1f - Mathf.Sin(angle)));
                        Vector3 normal = (Vector3)outward[i] * Mathf.Cos(angle) + Vector3.forward * (side * Mathf.Sin(angle));
                        AddVertex(place + rotation * new Vector3(point.x, point.y, z), rotation * normal);
                    }
                }

                for (int s = 0; s < Steps; s++)
                    AddRing(material, first + s * outline.Length, first + (s + 1) * outline.Length, outline.Length);

                int cap = _vertices.Count;
                for (int i = 0; i < outline.Length; i++)
                    AddVertex(_vertices[first + Steps * outline.Length + i], rotation * Vector3.forward * side);
                for (int i = 0; i < count - 1; i++)
                    AddQuad(material, cap + i, cap + i + 1, cap + outline.Length - 2 - i, cap + outline.Length - 1 - i);

                if (side < 0)
                    continue;

                // The straight part between the two bevels.
                int back = first - (Steps + 2) * outline.Length;
                AddRing(material, back, first, outline.Length);
            }

            return this;
        }

        /// <summary>A round bar along a path. With a second material it has stripes of this many path points.</summary>
        public ModelBuilder Tube(Material material, float radius, bool isClosed, Vector3[] path, Material stripe = null, int stripeLength = 2)
        {
            const int Sides = 12;
            int count = path.Length;
            int first = _vertices.Count;
            Vector3 normal = Vector3.zero;
            for (int i = 0; i < count; i++)
            {
                Vector3 before = path[isClosed ? (i + count - 1) % count : Mathf.Max(0, i - 1)];
                Vector3 after = path[isClosed ? (i + 1) % count : Mathf.Min(count - 1, i + 1)];
                Vector3 along = (after - before).normalized;
                if (i == 0)
                    normal = Vector3.Cross(along, Mathf.Abs(along.y) < 0.9f ? Vector3.up : Vector3.right);
                normal = Vector3.ProjectOnPlane(normal, along).normalized;
                Vector3 side = Vector3.Cross(along, normal);
                for (int j = 0; j < Sides; j++)
                {
                    float angle = j * 2f * Mathf.PI / Sides;
                    Vector3 outward = normal * Mathf.Cos(angle) + side * Mathf.Sin(angle);
                    AddVertex(path[i] + outward * radius, outward);
                }
            }

            for (int i = 0; i < (isClosed ? count : count - 1); i++)
            {
                Material part = stripe != null && i / stripeLength % 2 == 1 ? stripe : material;
                AddRing(part, first + i * Sides, first + (i + 1) % count * Sides, Sides);
            }

            if (!isClosed)
            {
                AddTubeEnd(material, path[0], path[0] - path[1], first, Sides);
                AddTubeEnd(material, path[count - 1], path[count - 1] - path[count - 2], first + (count - 1) * Sides, Sides);
            }

            return this;
        }

        /// <summary>Saves the mesh and adds an object that shows it; without a model it stays empty for a shared mesh.</summary>
        public static Renderer AddTo(Transform parent, string name, Vector3 position, string path, ModelBuilder model)
        {
            GameObject part = GiftSetup.AddGroup(parent, name, position).gameObject;
            var filter = part.AddComponent<MeshFilter>();
            var renderer = part.AddComponent<MeshRenderer>();
            if (model == null)
                return renderer;

            filter.sharedMesh = SetupUtility.OverwriteMesh(path, model.ToMesh());
            renderer.sharedMaterials = model.Materials;
            return renderer;
        }

        private void AddTubeEnd(Material material, Vector3 middle, Vector3 outward, int ring, int sides)
        {
            outward.Normalize();
            int first = _vertices.Count;
            AddVertex(middle, outward);
            for (int i = 0; i < sides; i++)
                AddVertex(_vertices[ring + i], outward);
            for (int i = 0; i < sides; i++)
                AddTriangle(material, first, first + 1 + i, first + 1 + (i + 1) % sides);
        }

        private ModelBuilder Turned(System.Func<int, int, Material> materialOf, Vector3 place, Quaternion turn, int segments, float twist, Vector2[] profile)
        {
            for (int row = 0; row < profile.Length - 1; row++)
            {
                Vector2 slope = Slope(profile, row);
                Vector2 bottom = Join(slope, row > 0 ? Slope(profile, row - 1) : slope);
                Vector2 top = Join(slope, row < profile.Length - 2 ? Slope(profile, row + 1) : slope);
                int first = _vertices.Count;
                for (int i = 0; i <= segments; i++)
                {
                    AddTurned(place, turn, profile[row], bottom, i * 360f / segments + row * twist);
                    AddTurned(place, turn, profile[row + 1], top, i * 360f / segments + (row + 1) * twist);
                }

                for (int i = 0; i < segments; i++)
                {
                    int at = first + i * 2;
                    AddQuad(materialOf(row, i), at, at + 1, at + 3, at + 2);
                }
            }

            return this;
        }

        private void AddTurned(Vector3 place, Quaternion turn, Vector2 point, Vector2 normal, float angle)
        {
            Quaternion around = turn * Quaternion.Euler(0f, angle, 0f);
            AddVertex(place + around * new Vector3(0f, point.y, point.x), around * new Vector3(0f, normal.y, normal.x));
        }

        // Points away from the axis for a profile that goes up.
        private static Vector2 Slope(Vector2[] profile, int row)
        {
            Vector2 along = profile[row + 1] - profile[row];
            return new Vector2(along.y, -along.x).normalized;
        }

        private static Vector2 Join(Vector2 a, Vector2 b) => Vector2.Dot(a, b) > HardEdge ? (a + b).normalized : a;

        private static (float Sign, float Tangent) Sample(int index, int steps) => index <= steps
            ? (-1f, -Mathf.Tan(Mathf.PI * 0.25f * (1f - index / (float)steps)))
            : (1f, Mathf.Tan(Mathf.PI * 0.25f * ((index - steps - 1) / (float)steps)));

        private void AddVertex(Vector3 position, Vector3 normal)
        {
            _vertices.Add(position);
            _normals.Add(normal);
        }

        private void AddRing(Material material, int from, int to, int count)
        {
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                AddQuad(material, from + i, from + next, to + next, to + i);
            }
        }

        /// <summary>Turns the triangles to the side of the normals, so no shape has to care about the order.</summary>
        private void AddQuad(Material material, int a, int b, int c, int d)
        {
            AddTriangle(material, a, b, c);
            AddTriangle(material, a, c, d);
        }

        private void AddTriangle(Material material, int a, int b, int c)
        {
            Vector3 face = Vector3.Cross(_vertices[b] - _vertices[a], _vertices[c] - _vertices[a]);
            if (face.sqrMagnitude < 1e-24f)
                return;

            int index = _materials.IndexOf(material);
            if (index < 0)
            {
                index = _materials.Count;
                _materials.Add(material);
                _triangles.Add(new List<int>());
            }

            bool isRight = Vector3.Dot(face, _normals[a] + _normals[b] + _normals[c]) > 0f;
            _triangles[index].Add(a);
            _triangles[index].Add(isRight ? b : c);
            _triangles[index].Add(isRight ? c : b);
        }
    }
}
