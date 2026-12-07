using System.Collections.Generic;
using Noel.Gameplay;
using UnityEngine;
using UnityEngine.Rendering;

namespace Noel.Presentation
{
    /// <summary>
    /// Draws the thousands of boxes of the pile with GPU instancing and lets them fall and roll. Boxes
    /// deep inside are skipped, because nobody can see them.
    /// </summary>
    public sealed class PileView : MonoBehaviour
    {
        private const int MaxInstancesPerDraw = 1000;

        private struct Roll
        {
            public PileCell To;
            public Vector3 From;
            public float Time;
        }

        private sealed class Batch
        {
            public Mesh Mesh;
            public RenderParams Wrap;
            public RenderParams Ribbon;
            public Matrix4x4[] Matrices = new Matrix4x4[64];
            public int Count;

            /// <summary>Only boxes with nothing on top show their bow.</summary>
            public Matrix4x4[] Bows = new Matrix4x4[64];
            public int BowCount;
        }

        [SerializeField] private GiftPile _pile;
        [SerializeField, Tooltip("A plain box for the shadows, standing on its pivot.")]
        private Mesh _shadowMesh;
        [SerializeField] private Material _shadowMaterial;
        [SerializeField, Tooltip("Drawn around the box the player looks at.")]
        private Material _highlightMaterial;

        [Header("Looks")]
        [SerializeField] private float _highlightScale = 1.08f;
        [SerializeField, Min(0f), Tooltip("Metres one can look down through the gaps between the boxes.")]
        private float _gapDepth = 1.1f;

        [Header("Moving")]
        [SerializeField, Min(0.1f)] private float _gravity = 14f;
        [SerializeField, Min(0.01f)] private float _rollSeconds = 0.4f;
        [SerializeField] private float _rollHop = 0.25f;

        [Header("Sound")]
        [SerializeField] private AudioSource _audio;
        [SerializeField, Min(0f), Tooltip("Seconds between two thuds at the least.")]
        private float _thudSeconds = 0.07f;

        private readonly List<Roll> _rolls = new List<Roll>(64);
        private PileGrid _grid;
        private Batch[] _batches;
        private int[] _firstBatch;
        private Matrix4x4[] _shadows = new Matrix4x4[1024];
        private int _shadowCount;
        private RenderParams _shadowParams;
        private RenderParams _highlightParams;

        // How far the boxes from a certain layer on still have to fall, per column.
        private float[] _dropHeights;
        private float[] _dropSpeeds;
        private int[] _dropLayers;
        private int[] _rollsInto;
        private int _drops;
        private PileCell _focus = PileCell.None;
        private float _untilThud;
        private bool _isDirty = true;

        /// <summary>Boxes that are drawn right now.</summary>
        public int DrawnCount => _shadowCount;

        private void OnEnable()
        {
            GameEvents.PileBoxTaken += OnBoxTaken;
            GameEvents.PileBoxRolled += OnBoxRolled;
            GameEvents.PileFocused += OnFocused;
        }

        private void OnDisable()
        {
            GameEvents.PileBoxTaken -= OnBoxTaken;
            GameEvents.PileBoxRolled -= OnBoxRolled;
            GameEvents.PileFocused -= OnFocused;
        }

        // The grid is ready: GameBootstrap wakes up before everything else.
        private void Awake()
        {
            _grid = _pile.Grid;
            _dropHeights = new float[_grid.ColumnCount];
            _dropSpeeds = new float[_grid.ColumnCount];
            _dropLayers = new int[_grid.ColumnCount];
            _rollsInto = new int[_grid.ColumnCount];
            CreateBatches();
        }

        private void OnFocused(PileCell cell) => _focus = cell;

        private void OnBoxTaken(PileCell cell)
        {
            _isDirty = true;
            for (int i = _rolls.Count - 1; i >= 0; i--)
            {
                Roll roll = _rolls[i];
                if (roll.To.Column != cell.Column || roll.To.Layer < cell.Layer)
                    continue;

                if (roll.To.Layer == cell.Layer)
                {
                    EndRoll(i);
                    continue;
                }

                roll.To = new PileCell(cell.Column, roll.To.Layer - 1);
                _rolls[i] = roll;
            }

            if (cell.Layer >= _grid.HeightOf(cell.Column))
                return;

            if (_dropHeights[cell.Column] <= 0f)
            {
                _drops++;
                _dropSpeeds[cell.Column] = 0f;
                _dropLayers[cell.Column] = cell.Layer;
            }

            _dropHeights[cell.Column] += _grid.TakenHeight;
            _dropLayers[cell.Column] = Mathf.Min(_dropLayers[cell.Column], cell.Layer);
        }

        private void OnBoxRolled(PileCell from, PileCell to)
        {
            _isDirty = true;
            Vector3 start = _pile.PositionOf(from);

            // A box that is still rolling goes on from where it is.
            for (int i = _rolls.Count - 1; i >= 0; i--)
            {
                if (!_rolls[i].To.Equals(from))
                    continue;

                start = PositionOf(_rolls[i]);
                EndRoll(i);
            }

            _rolls.Add(new Roll { To = to, From = start });
            _rollsInto[to.Column]++;
        }

        private void EndRoll(int index)
        {
            _rollsInto[_rolls[index].To.Column]--;
            _rolls.RemoveAt(index);
        }

        private void LateUpdate()
        {
            _untilThud -= Time.deltaTime;
            MoveDrops(Time.deltaTime);
            MoveRolls(Time.deltaTime);
            if (_isDirty)
                Rebuild();
            _isDirty = false;
            Draw();
        }

        private void MoveDrops(float deltaTime)
        {
            if (_drops == 0)
                return;

            _isDirty = true;
            for (int column = 0; column < _dropHeights.Length; column++)
            {
                if (_dropHeights[column] <= 0f)
                    continue;

                _dropSpeeds[column] += _gravity * deltaTime;
                _dropHeights[column] -= _dropSpeeds[column] * deltaTime;
                if (_dropHeights[column] > 0f)
                    continue;

                _dropHeights[column] = 0f;
                _drops--;
                Thud(_grid.PositionOf(column));
            }
        }

        private void MoveRolls(float deltaTime)
        {
            for (int i = _rolls.Count - 1; i >= 0; i--)
            {
                _isDirty = true;
                Roll roll = _rolls[i];
                roll.Time += deltaTime / _rollSeconds;
                _rolls[i] = roll;
                if (roll.Time < 1f)
                    continue;

                Thud(_grid.PositionOf(roll.To));
                EndRoll(i);
            }
        }

        private void Thud(Vector3 position)
        {
            if (_untilThud > 0f)
                return;

            _untilThud = _thudSeconds;
            _audio.transform.position = transform.position + position;
            _audio.pitch = Random.Range(0.6f, 0.85f);
            _audio.PlayOneShot(_audio.clip);
        }

        private Vector3 PositionOf(in Roll roll)
        {
            Vector3 position = Vector3.Lerp(roll.From, _pile.PositionOf(roll.To), roll.Time);
            // Boxes that run away fly further than the ones that roll, so they fly higher too.
            Vector3 way = _pile.PositionOf(roll.To) - roll.From;
            float cells = new Vector2(way.x, way.z).magnitude / _pile.Config.CellSize;
            position.y += Mathf.Sin(roll.Time * Mathf.PI) * _rollHop * Mathf.Max(1f, cells * 0.5f);
            return position;
        }

        private void Rebuild()
        {
            for (int i = 0; i < _batches.Length; i++)
            {
                _batches[i].Count = 0;
                _batches[i].BowCount = 0;
            }

            _shadowCount = 0;

            Vector3 origin = transform.position;
            for (int column = 0; column < _grid.ColumnCount; column++)
            {
                int height = _grid.HeightOf(column);
                float drop = _dropHeights[column];
                Vector3 position = origin + _grid.PositionOf(column);
                float lowest = LowestVisible(column);
                float bottom = 0f;
                for (int layer = 0; layer < height; layer++)
                {
                    var cell = new PileCell(column, layer);
                    PileBox box = _grid.BoxAt(cell);
                    float y = bottom;
                    bottom += _grid.StandOf(box).Size.y;
                    if (bottom < lowest || _rollsInto[column] > 0 && IsRolling(cell))
                        continue;

                    if (drop > 0f && layer >= _dropLayers[column])
                        y += drop;
                    Add(box, position.x, position.y + y, position.z, layer == height - 1);
                }
            }

            for (int i = 0; i < _rolls.Count; i++)
            {
                Vector3 position = PositionOf(_rolls[i]);
                Add(_grid.BoxAt(_rolls[i].To), position.x, position.y, position.z, true);
            }
        }

        /// <summary>Boxes whose top is below this height are hidden by the columns around them.</summary>
        private float LowestVisible(int column)
        {
            float lowest = _grid.TopOf(column);
            for (int i = 0; i < PileGrid.NeighbourCount; i++)
            {
                int neighbour = _grid.Neighbour(column, i);
                lowest = Mathf.Min(lowest, neighbour < 0 ? 0f : SolidTop(neighbour));
            }

            return Mathf.Min(lowest, SolidTop(column)) - _gapDepth;
        }

        /// <summary>Top of the boxes that are not falling.</summary>
        private float SolidTop(int column) => _dropHeights[column] > 0f
            ? _grid.PositionOf(new PileCell(column, _dropLayers[column])).y
            : _grid.TopOf(column);

        private bool IsRolling(PileCell cell)
        {
            for (int i = 0; i < _rolls.Count; i++)
            {
                if (_rolls[i].To.Equals(cell))
                    return true;
            }

            return false;
        }

        private void Add(PileBox box, float x, float y, float z, bool hasBow)
        {
            ref readonly PileStand stand = ref _grid.StandOf(box);
            float size = stand.Scale;
            var matrix = new Matrix4x4
            {
                m00 = stand.Cos * size, m02 = stand.Sin * size, m03 = x + stand.X,
                m11 = size, m13 = y,
                m20 = -stand.Sin * size, m22 = stand.Cos * size, m23 = z + stand.Z,
                m33 = 1f
            };

            GiftBoxType type = _pile.Config.Types[box.Type];
            Batch batch = _batches[_firstBatch[box.Type] + box.Shape * type.Looks.Length + box.Look];
            Append(ref batch.Matrices, ref batch.Count, matrix);
            if (hasBow)
                Append(ref batch.Bows, ref batch.BowCount, matrix);

            Vector3 shape = stand.Size / size;
            matrix.m00 *= shape.x;
            matrix.m20 *= shape.x;
            matrix.m11 *= shape.y;
            matrix.m02 *= shape.z;
            matrix.m22 *= shape.z;
            Append(ref _shadows, ref _shadowCount, matrix);
        }

        private static void Append(ref Matrix4x4[] matrices, ref int count, in Matrix4x4 matrix)
        {
            if (count == matrices.Length)
                System.Array.Resize(ref matrices, count * 2);
            matrices[count++] = matrix;
        }

        private void Draw()
        {
            for (int i = 0; i < _batches.Length; i++)
            {
                Batch batch = _batches[i];
                DrawInstances(batch.Wrap, batch.Mesh, 0, batch.Matrices, batch.Count);
                DrawInstances(batch.Ribbon, batch.Mesh, 1, batch.Matrices, batch.Count);
                if (batch.Mesh.GetIndexCount(2) > 0)
                    DrawInstances(batch.Ribbon, batch.Mesh, 2, batch.Bows, batch.BowCount);
            }

            DrawInstances(_shadowParams, _shadowMesh, 0, _shadows, _shadowCount);
            if (_focus.IsValid && _focus.Layer < _grid.HeightOf(_focus.Column))
                DrawHighlight();
        }

        private void DrawHighlight()
        {
            ref readonly PileStand stand = ref _grid.StandOf(_grid.BoxAt(_focus));
            Vector3 grown = stand.Size + Vector3.one * ((_highlightScale - 1f) * stand.Scale);
            Vector3 position = _pile.PositionOf(_focus) + stand.Offset + Vector3.up * ((stand.Size.y - grown.y) * 0.5f);
            Graphics.RenderMesh(_highlightParams, _shadowMesh, 0, Matrix4x4.TRS(position, stand.Rotation, grown));
        }

        private static void DrawInstances(in RenderParams parameters, Mesh mesh, int submesh, Matrix4x4[] matrices, int count)
        {
            for (int start = 0; start < count; start += MaxInstancesPerDraw)
                Graphics.RenderMeshInstanced(parameters, mesh, submesh, matrices, Mathf.Min(MaxInstancesPerDraw, count - start), start);
        }

        private void CreateBatches()
        {
            PileConfig config = _pile.Config;
            var bounds = new Bounds(transform.position + Vector3.up * 8f,
                new Vector3(config.Radius.x * 2f + 2f, 24f, config.Radius.y * 2f + 2f));

            RenderParams Create(Material material, ShadowCastingMode shadows) => new RenderParams(material)
            {
                worldBounds = bounds,
                shadowCastingMode = shadows,
                receiveShadows = true,
                layer = gameObject.layer
            };

            var batches = new List<Batch>();
            _firstBatch = new int[config.Types.Count];
            for (int i = 0; i < config.Types.Count; i++)
            {
                _firstBatch[i] = batches.Count;
                foreach (GiftShape shape in config.Types[i].Shapes)
                {
                    foreach (GiftLook look in config.Types[i].Looks)
                    {
                        batches.Add(new Batch
                        {
                            Mesh = shape.Mesh,
                            Wrap = Create(look.Wrap, ShadowCastingMode.Off),
                            Ribbon = Create(look.Ribbon, ShadowCastingMode.Off)
                        });
                    }
                }
            }

            _batches = batches.ToArray();
            _shadowParams = Create(_shadowMaterial, ShadowCastingMode.ShadowsOnly);
            _highlightParams = Create(_highlightMaterial, ShadowCastingMode.Off);
        }
    }
}
