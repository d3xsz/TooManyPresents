using System;
using System.Text;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// Every box of the pile, standing in columns on a grid. Boxes of any height stand on each other, so
    /// a column is as high as its boxes together. Taking a box lets the ones above it fall;
    /// boxes next to a deep hole roll into it. Positions are relative to the middle of the pile.
    /// </summary>
    public sealed class PileGrid
    {
        public const int MaxLayers = 48;

        /// <summary>The first four share a side with the column, the others only a corner.</summary>
        public const int NeighbourCount = 8;
        public const int PoseCount = 256;
        private const int SideCount = 4;
        private const char ColumnEnd = '/';

        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, 0), new Vector2Int(0, 1),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        private readonly PileConfig _config;
        private readonly Vector2Int _half;
        private readonly int[,] _columnAt;
        private readonly Vector3[] _positions;
        private readonly int[] _neighbours;
        private readonly int[] _heights;
        private readonly PileBox[] _boxes;
        private readonly float[] _tops;
        private readonly PileStand[][] _stands;

        public PileGrid(PileConfig config)
        {
            _config = config;
            float cell = config.CellSize;
            _half = new Vector2Int(Mathf.CeilToInt(config.Radius.x / cell), Mathf.CeilToInt(config.Radius.y / cell));
            _columnAt = new int[_half.x * 2, _half.y * 2];

            int count = 0;
            var positions = new Vector3[_columnAt.Length];
            for (int x = 0; x < _half.x * 2; x++)
            {
                for (int z = 0; z < _half.y * 2; z++)
                {
                    var position = new Vector3((x - _half.x + 0.5f) * cell, 0f, (z - _half.y + 0.5f) * cell);
                    bool isInside = DistanceSquared(position) < 1f;
                    _columnAt[x, z] = isInside ? count : -1;
                    if (isInside)
                        positions[count++] = position;
                }
            }

            Array.Resize(ref positions, count);
            _positions = positions;
            _heights = new int[count];
            _tops = new float[count];
            _boxes = new PileBox[count * MaxLayers];
            _neighbours = new int[count * NeighbourCount];
            for (int x = 0; x < _half.x * 2; x++)
            {
                for (int z = 0; z < _half.y * 2; z++)
                {
                    for (int i = 0; i < NeighbourCount && _columnAt[x, z] >= 0; i++)
                        _neighbours[_columnAt[x, z] * NeighbourCount + i] = ColumnAt(x + Directions[i].x, z + Directions[i].y);
                }
            }

            _stands = CreateStands(config);
        }

        public int ColumnCount => _positions.Length;

        /// <summary>Boxes in the grid right now.</summary>
        public int BoxCount { get; private set; }

        /// <summary>Boxes in a column.</summary>
        public int HeightOf(int column) => _heights[column];

        /// <summary>Metres from the floor to the top of a column.</summary>
        public float TopOf(int column) => _tops[column];

        /// <summary>Height in metres of the box that was taken last.</summary>
        public float TakenHeight { get; private set; }

        public ref readonly PileStand StandOf(PileBox box) => ref _stands[box.Type][box.Shape * PoseCount + box.Pose];

        public PileBox BoxAt(PileCell cell) => _boxes[cell.Column * MaxLayers + cell.Layer];

        /// <summary>The middle of a column on the floor.</summary>
        public Vector3 PositionOf(int column) => _positions[column];

        /// <summary>The middle of the bottom of a cell; the one above the last box is the top of the column.</summary>
        public Vector3 PositionOf(PileCell cell)
        {
            Vector3 position = _positions[cell.Column];
            int first = cell.Column * MaxLayers;
            for (int i = 0; i < cell.Layer; i++)
                position.y += StandOf(_boxes[first + i]).Size.y;
            return position;
        }

        /// <summary>Which box of a column is at a height above the floor. The column must not be empty.</summary>
        public int LayerAt(int column, float height)
        {
            int layer = 0;
            for (int last = _heights[column] - 1; layer < last; layer++)
            {
                height -= StandOf(_boxes[column * MaxLayers + layer]).Size.y;
                if (height < 0f)
                    break;
            }

            return layer;
        }

        /// <summary>-1 where the pile ends.</summary>
        public int Neighbour(int column, int index) => _neighbours[column * NeighbourCount + index];

        /// <summary>-1 next to the pile.</summary>
        public int ColumnAt(Vector3 position) => ColumnAt(
            Mathf.FloorToInt(position.x / _config.CellSize) + _half.x,
            Mathf.FloorToInt(position.z / _config.CellSize) + _half.y);

        /// <summary>Piles up so many new boxes.</summary>
        public void Fill(int count, int seed)
        {
            var random = new System.Random(seed);
            Clear();

            var shares = new double[ColumnCount];
            double total = 0d;
            for (int i = 0; i < ColumnCount; i++)
            {
                double ideal = Math.Pow(1d - DistanceSquared(_positions[i]), _config.Profile);
                shares[i] = ideal * (0.85d + 0.3d * random.NextDouble());
                total += shares[i];
            }

            // Whole boxes first; what is left goes to the columns that lost most by rounding.
            var order = new int[ColumnCount];
            var losses = new double[ColumnCount];
            int left = count;
            for (int i = 0; i < ColumnCount; i++)
            {
                double exact = shares[i] / total * count;
                _heights[i] = Math.Min((int)exact, MaxLayers);
                left -= _heights[i];
                order[i] = i;
                losses[i] = _heights[i] - exact;
            }

            Array.Sort(losses, order);
            for (int i = 0; left > 0; i = (i + 1) % ColumnCount)
            {
                if (_heights[order[i]] >= MaxLayers)
                    continue;

                _heights[order[i]]++;
                left--;
            }

            for (int column = 0; column < ColumnCount; column++)
            {
                for (int layer = 0; layer < _heights[column]; layer++)
                    _boxes[column * MaxLayers + layer] = CreateBox(_config.PickType((float)random.NextDouble()), random);
                UpdateTop(column);
            }

            BoxCount = count;
            Settle();
        }

        /// <summary>The boxes above fall one place down.</summary>
        public PileBox Take(PileCell cell)
        {
            int index = cell.Column * MaxLayers + cell.Layer;
            PileBox box = _boxes[index];
            int above = _heights[cell.Column] - cell.Layer - 1;
            Array.Copy(_boxes, index + 1, _boxes, index, above);
            _heights[cell.Column]--;
            UpdateTop(cell.Column);
            TakenHeight = StandOf(box).Size.y;
            BoxCount--;
            return box;
        }

        /// <summary>Where the top box of this column would roll to; -1 when it lies safely.</summary>
        public int FindRollTarget(int column)
        {
            int lowest = -1;

            // Half a cell more, so a box of normal height decides just as it would by counting.
            float lowestTop = _tops[column] - (_config.MaxStep + 0.5f) * _config.CellSize;
            for (int i = 0; i < SideCount; i++)
            {
                int neighbour = Neighbour(column, i);
                if (neighbour < 0 || _tops[neighbour] >= lowestTop || _heights[neighbour] >= MaxLayers)
                    continue;

                lowest = neighbour;
                lowestTop = _tops[neighbour];
            }

            return lowest;
        }

        /// <summary>Moves the top box of one column onto another and returns its new place.</summary>
        public PileCell Roll(int from, int to)
        {
            PileBox box = Take(new PileCell(from, _heights[from] - 1));
            return Drop(to, box);
        }

        /// <summary>The pile as text: one letter per box from the floor upwards, for a list of type ids.</summary>
        public string Encode()
        {
            var text = new StringBuilder(BoxCount + ColumnCount);
            for (int column = 0; column < ColumnCount; column++)
            {
                for (int layer = 0; layer < _heights[column]; layer++)
                    text.Append((char)('a' + _boxes[column * MaxLayers + layer].Type));
                text.Append(ColumnEnd);
            }

            return text.ToString();
        }

        /// <summary>Boxes of types that no longer exist become boxes of the first type.</summary>
        public void Decode(string text, string[] typeIds, int seed)
        {
            var random = new System.Random(seed);
            Clear();

            int column = 0;
            foreach (char letter in text)
            {
                if (letter == ColumnEnd)
                {
                    column++;
                    continue;
                }

                // A changed grid may have fewer columns; their boxes go on top of the others.
                int target = column % ColumnCount;
                while (_heights[target] >= MaxLayers)
                    target = (target + 1) % ColumnCount;

                int saved = letter - 'a';
                int type = saved >= 0 && saved < typeIds.Length ? _config.IndexOfType(typeIds[saved]) : 0;
                Drop(target, CreateBox(Math.Max(0, type), random));
            }
        }

        /// <summary>Puts a box that was on its way to somebody back onto the lowest column.</summary>
        public void PutBack(int type)
        {
            int lowest = 0;
            for (int i = 1; i < ColumnCount; i++)
            {
                if (_heights[i] < _heights[lowest])
                    lowest = i;
            }

            Drop(lowest, new PileBox(type, 0, 0, 0));
        }

        private void Settle()
        {
            bool moved = true;
            while (moved)
            {
                moved = false;
                for (int column = 0; column < ColumnCount; column++)
                {
                    for (int target = FindRollTarget(column); target >= 0; target = FindRollTarget(column))
                    {
                        Roll(column, target);
                        moved = true;
                    }
                }
            }
        }

        private PileCell Drop(int column, PileBox box)
        {
            var cell = new PileCell(column, _heights[column]);
            _boxes[column * MaxLayers + cell.Layer] = box;
            _heights[column]++;
            UpdateTop(column);
            BoxCount++;
            return cell;
        }

        private PileBox CreateBox(int type, System.Random random)
        {
            GiftBoxType boxType = _config.Types[type];
            return new PileBox(type, random.Next(boxType.Looks.Length), random.Next(boxType.Shapes.Length), random.Next(PoseCount));
        }

        // Added up again every time, so no rounding error can grow.
        private void UpdateTop(int column) => _tops[column] = PositionOf(new PileCell(column, _heights[column])).y;

        private static PileStand[][] CreateStands(PileConfig config)
        {
            var random = new System.Random(1);
            var stands = new PileStand[config.Types.Count][];
            for (int i = 0; i < stands.Length; i++)
            {
                GiftBoxType type = config.Types[i];
                stands[i] = new PileStand[type.Shapes.Length * PoseCount];
                for (int j = 0; j < stands[i].Length; j++)
                    stands[i][j] = new PileStand(config, type, type.Shapes[j / PoseCount], j % 4, random);
            }

            return stands;
        }

        private void Clear()
        {
            Array.Clear(_heights, 0, _heights.Length);
            Array.Clear(_tops, 0, _tops.Length);
            BoxCount = 0;
        }

        private int ColumnAt(int x, int z) =>
            x >= 0 && z >= 0 && x < _half.x * 2 && z < _half.y * 2 ? _columnAt[x, z] : -1;

        /// <summary>0 in the middle, 1 at the rim.</summary>
        private float DistanceSquared(Vector3 position)
        {
            float x = position.x / _config.Radius.x;
            float z = position.z / _config.Radius.y;
            return x * x + z * z;
        }
    }
}
