using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Noel.Editor
{
    internal enum GiftPart
    {
        Paper,

        /// <summary>Parts on the box that have the colour of its paper.</summary>
        Detail,
        Ribbon,
        Bow
    }

    internal enum GiftBlock
    {
        Cube,
        Ball,
        Ring,
        Star
    }

    /// <summary>
    /// Makes boxes of any proportions out of the gift boxes of the Poly Christmas pack. The width of the
    /// ribbon and the size of the bow stay as they are, only the sides of the box become longer.
    /// </summary>
    internal sealed class GiftMeshBuilder
    {
        // Edge length of the cube boxes of the pack, which becomes 1.
        private const float PackSize = 0.318f;

        // Half of the width in the middle that is never stretched; the ribbon is inside of it.
        private const float Core = 0.034f;

        private static readonly int PartCount = Enum.GetValues(typeof(GiftPart)).Length;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<int>[] _triangles = new List<int>[PartCount];

        public GiftMeshBuilder()
        {
            for (int i = 0; i < PartCount; i++)
                _triangles[i] = new List<int>();
        }

        /// <summary>Adds paper, ribbon and bow of a box of the pack, stretched to a size.</summary>
        public void AddGift(string model, Vector3 size, bool hasBand)
        {
            Mesh mesh = ChristmasPack.LoadMesh(model);
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int[] triangles = mesh.triangles;
            int[] pieceOf = FindPieces(vertices, triangles, out List<Bounds> pieces);

            // The ribbon goes below the box, the paper stands on the floor and the bow lies on top.
            int band = pieces.FindIndex(piece => piece.min.y < -0.004f);
            int body = pieces.FindIndex(piece => Mathf.Abs(piece.min.y) < 0.002f);
            Bounds box = pieces[body];
            var bow = new Bounds();
            for (int i = 0; i < pieces.Count; i++)
            {
                if (!IsBow(pieces[i], box))
                    continue;

                if (bow.size == Vector3.zero)
                    bow = pieces[i];
                bow.Encapsulate(pieces[i]);
            }

            // The middle of the ribbon may be off the middle of the box.
            float middle = Mathf.Abs(bow.center.x) < 0.02f ? 0f : bow.center.x;
            float scale = Mathf.Clamp(Mathf.Min(size.x, size.z), 0.62f, 1f) / PackSize;
            var stretchX = new Stretch(box.extents.x, size.x * 0.5f, middle, scale);
            var stretchZ = new Stretch(box.extents.z, size.z * 0.5f, 0f, scale);
            float top = box.max.y;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                int piece = pieceOf[triangles[i]];
                bool isBow = IsBow(pieces[piece], box);
                if (piece != body && !isBow && (piece != band || !hasBand))
                    continue;

                var points = new Vector3[3];
                var directions = new Vector3[3];
                for (int j = 0; j < 3; j++)
                {
                    Vector3 point = vertices[triangles[i + j]];
                    Vector3 normal = normals[triangles[i + j]];
                    if (isBow)
                    {
                        points[j] = new Vector3(stretchX.NewMiddle, size.y, 0f) + (point - new Vector3(middle, top, 0f)) * scale;
                        directions[j] = normal;
                        continue;
                    }

                    float y = point.y <= 0f ? point.y * scale
                        : point.y <= top ? point.y * size.y / top
                        : size.y + (point.y - top) * scale;
                    points[j] = new Vector3(stretchX.Map(point.x, out float slopeX), y, stretchZ.Map(point.z, out float slopeZ));
                    directions[j] = new Vector3(normal.x / slopeX, normal.y * top / size.y, normal.z / slopeZ).normalized;
                }

                AddTriangle(piece == body ? GiftPart.Paper : isBow ? GiftPart.Bow : GiftPart.Ribbon, points, directions);
            }
        }

        /// <summary>Adds the same part to all four sides of a box of size 1. The center is that on the front.</summary>
        public void AddToSides(GiftPart part, GiftBlock block, Vector3 center, Vector3 size, float tilt = 0f)
        {
            Mesh mesh = CreateBlock(block);
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int[] triangles = mesh.triangles;
            UnityEngine.Object.DestroyImmediate(mesh);
            Matrix4x4 place = Matrix4x4.TRS(center, Quaternion.Euler(tilt, 0f, 0f), size);
            for (int side = 0; side < 4; side++)
            {
                Matrix4x4 matrix = Matrix4x4.Rotate(Quaternion.Euler(0f, side * 90f, 0f)) * place;
                Matrix4x4 normalMatrix = matrix.inverse.transpose;
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    var points = new Vector3[3];
                    var directions = new Vector3[3];
                    for (int j = 0; j < 3; j++)
                    {
                        points[j] = matrix.MultiplyPoint3x4(vertices[triangles[i + j]]);
                        directions[j] = normalMatrix.MultiplyVector(normals[triangles[i + j]]).normalized;
                    }

                    AddTriangle(part, points, directions);
                }
            }
        }

        /// <summary>One submesh for every list of parts.</summary>
        public Mesh Build(params GiftPart[][] submeshes)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var indices = new List<List<int>>();
            var known = new Dictionary<(Vector3, Vector3, Vector2), int>();
            foreach (GiftPart[] parts in submeshes)
            {
                var list = new List<int>();
                known.Clear();
                foreach (GiftPart part in parts)
                {
                    foreach (int i in _triangles[(int)part])
                    {
                        var key = (_vertices[i], _normals[i], _uvs[i]);
                        if (!known.TryGetValue(key, out int index))
                        {
                            index = vertices.Count;
                            known.Add(key, index);
                            vertices.Add(key.Item1);
                            normals.Add(key.Item2);
                            uvs.Add(key.Item3);
                        }

                        list.Add(index);
                    }
                }

                indices.Add(list);
            }

            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.subMeshCount = indices.Count;
            for (int i = 0; i < indices.Count; i++)
                mesh.SetTriangles(indices[i], i);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>The pattern of the paper is as large on every side: once per length 1.</summary>
        private void AddTriangle(GiftPart part, Vector3[] points, Vector3[] directions)
        {
            Vector3 face = Vector3.Cross(points[1] - points[0], points[2] - points[0]);
            var size = new Vector3(Mathf.Abs(face.x), Mathf.Abs(face.y), Mathf.Abs(face.z));
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = points[i];
                Vector2 uv = size.y >= size.x && size.y >= size.z ? new Vector2(p.x, p.z)
                    : size.x >= size.z ? new Vector2(p.z, p.y)
                    : new Vector2(p.x, p.y);
                _triangles[(int)part].Add(_vertices.Count);
                _vertices.Add(p);
                _normals.Add(directions[i]);
                _uvs.Add(uv + new Vector2(0.5f, 0f));
            }
        }

        // The long ends some ribbons have would hang over the edge into the next box.
        private static bool IsBow(Bounds piece, Bounds box) => piece.min.y > box.max.y - 0.006f;

        /// <summary>Which of the parts that are not connected every vertex belongs to.</summary>
        private static int[] FindPieces(Vector3[] vertices, int[] triangles, out List<Bounds> pieces)
        {
            var welded = new Dictionary<Vector3Int, int>();
            var ids = new int[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3Int key = Vector3Int.RoundToInt(vertices[i] * 20000f);
                if (!welded.TryGetValue(key, out ids[i]))
                {
                    ids[i] = welded.Count;
                    welded.Add(key, ids[i]);
                }
            }

            var parents = new int[welded.Count];
            for (int i = 0; i < parents.Length; i++)
                parents[i] = i;

            int Find(int id)
            {
                while (parents[id] != id)
                    id = parents[id];
                return id;
            }

            for (int i = 0; i < triangles.Length; i += 3)
            {
                parents[Find(ids[triangles[i]])] = Find(ids[triangles[i + 1]]);
                parents[Find(ids[triangles[i + 2]])] = Find(ids[triangles[i + 1]]);
            }

            pieces = new List<Bounds>();
            var slots = new Dictionary<int, int>();
            var pieceOf = new int[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                int root = Find(ids[i]);
                if (!slots.TryGetValue(root, out int slot))
                {
                    slot = pieces.Count;
                    slots.Add(root, slot);
                    pieces.Add(new Bounds(vertices[i], Vector3.zero));
                }

                Bounds bounds = pieces[slot];
                bounds.Encapsulate(vertices[i]);
                pieces[slot] = bounds;
                pieceOf[i] = slot;
            }

            return pieceOf;
        }

        /// <summary>Moves the edge of a box along one axis without changing the part around the ribbon.</summary>
        private readonly struct Stretch
        {
            public readonly float NewMiddle;
            private readonly float _edge;
            private readonly float _newEdge;
            private readonly float _middle;
            private readonly float _scale;

            public Stretch(float edge, float newEdge, float middle, float scale)
            {
                _edge = edge;
                _newEdge = newEdge;
                _middle = middle;
                _scale = scale;
                NewMiddle = middle / edge * newEdge;
            }

            public float Map(float value, out float slope)
            {
                float side = value < _middle ? -1f : 1f;
                float distance = Mathf.Abs(value - _middle);
                float edge = _edge - side * _middle;
                float newEdge = _newEdge - side * NewMiddle;
                slope = _scale;
                float result;
                if (distance <= Core)
                {
                    result = distance * _scale;
                }
                else if (distance <= edge)
                {
                    slope = (newEdge - Core * _scale) / (edge - Core);
                    result = Core * _scale + (distance - Core) * slope;
                }
                else
                {
                    result = newEdge + (distance - edge) * _scale;
                }

                return NewMiddle + side * result;
            }
        }

        private static Mesh CreateBlock(GiftBlock block)
        {
            switch (block)
            {
                case GiftBlock.Ball:
                    return CreateRevolved(10, 6, (u, v) =>
                        new Vector3(Mathf.Cos(u) * Mathf.Sin(v * 0.5f), Mathf.Cos(v * 0.5f), Mathf.Sin(u) * Mathf.Sin(v * 0.5f)) * 0.5f);
                case GiftBlock.Ring:
                    return CreateRevolved(10, 5, (u, v) =>
                        new Vector3(Mathf.Cos(u) * (0.39f + 0.11f * Mathf.Cos(v)), Mathf.Sin(u) * (0.39f + 0.11f * Mathf.Cos(v)),
                            0.5f * Mathf.Sin(v)));
                case GiftBlock.Star:
                    return CreateStar();
                default:
                    var copy = UnityEngine.Object.Instantiate(Resources.GetBuiltinResource<Mesh>("Cube.fbx"));
                    return copy;
            }
        }

        /// <summary>A closed surface; both angles go once around.</summary>
        private static Mesh CreateRevolved(int around, int across, Func<float, float, Vector3> point)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i <= around; i++)
            {
                for (int j = 0; j <= across; j++)
                    vertices.Add(point(i * 2f * Mathf.PI / around, j * 2f * Mathf.PI / across));
            }

            for (int i = 0; i < around; i++)
            {
                for (int j = 0; j < across; j++)
                {
                    int a = i * (across + 1) + j;
                    int b = a + across + 1;
                    triangles.AddRange(new[] { a, b, b + 1, a, b + 1, a + 1 });
                }
            }

            return Finish(vertices, triangles);
        }

        /// <summary>A star with five points, highest in the middle.</summary>
        private static Mesh CreateStar()
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < 10; i++)
            {
                for (int face = -1; face <= 1; face += 2)
                {
                    triangles.AddRange(face < 0
                        ? new[] { vertices.Count, vertices.Count + 2, vertices.Count + 1 }
                        : new[] { vertices.Count, vertices.Count + 1, vertices.Count + 2 });
                    vertices.Add(new Vector3(0f, 0f, face * 0.5f));
                    vertices.Add(Corner(i));
                    vertices.Add(Corner(i + 1));
                }
            }

            return Finish(vertices, triangles);

            Vector3 Corner(int index)
            {
                float angle = index * Mathf.PI / 5f;
                float radius = index % 2 == 0 ? 0.5f : 0.22f;
                return new Vector3(Mathf.Sin(angle) * radius, Mathf.Cos(angle) * radius, 0f);
            }
        }

        /// <summary>Turns every triangle outwards, because the shapes above do not care.</summary>
        private static Mesh Finish(List<Vector3> vertices, List<int> triangles)
        {
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            float volume = 0f;
            for (int i = 0; i < triangles.Count; i += 3)
            {
                volume += Vector3.Dot(vertices[triangles[i]],
                    Vector3.Cross(vertices[triangles[i + 1]], vertices[triangles[i + 2]]));
            }

            if (volume < 0f)
            {
                triangles.Reverse();
                mesh.SetTriangles(triangles, 0);
            }

            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
