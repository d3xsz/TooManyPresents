using System.Collections.Generic;
using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The pile in the hall. Holds the boxes as data with one collider per column, lets loose boxes
    /// slide down, and hands out a real GiftBox for every box that is taken. Nothing ever refills it.
    /// </summary>
    public sealed class GiftPile : MonoBehaviour
    {
        private struct OutBox
        {
            public GiftBox Box;
            public int Type;
            public float ReleaseIn;
        }

        // How deep a helper looks below boxes that belong to the player.
        private const int HelperReach = 4;

        [SerializeField, Tooltip("Gets one collider per column.")]
        private GameObject _colliderRoot;
        [SerializeField] private Transform _boxRoot;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private Transform _player;

        private readonly Dictionary<GiftBox, ObjectPool<GiftBox>> _pools = new Dictionary<GiftBox, ObjectPool<GiftBox>>();
        private readonly Dictionary<Collider, int> _columns = new Dictionary<Collider, int>();
        private readonly List<OutBox> _out = new List<OutBox>();
        private PileConfig _config;
        private BoxCollider[] _colliders;
        private Queue<int> _loose;
        private bool[] _isLoose;
        private float _rollsDue;

        public PileConfig Config => _config;
        public PileGrid Grid { get; private set; }

        /// <summary>Unopened gifts, including the ones somebody holds.</summary>
        public int Remaining { get; private set; }
        public int Total => _config.TotalGifts;

        /// <summary>Boxes that are out of the pile, in hands or falling apart.</summary>
        public int OutCount => _out.Count;

        /// <summary>Called by GameBootstrap; save is null for a new game.</summary>
        public void Initialize(SaveData save, PileConfig config)
        {
            _config = config;
            int seed = Random.Range(0, int.MaxValue);
            Grid = new PileGrid(_config);
            if (save == null)
                Grid.Fill(Total, seed);
            else if (string.IsNullOrEmpty(save.pile))
                Grid.Fill(Mathf.Clamp(save.giftsLeft, 0, Total), seed);
            else
                Grid.Decode(save.pile, save.pileTypes, seed);

            Remaining = Grid.BoxCount;
            _loose = new Queue<int>(Grid.ColumnCount);
            _isLoose = new bool[Grid.ColumnCount];
            CreateColliders();
            CreatePools();
        }

        public void Capture(SaveData save)
        {
            var typeIds = new string[_config.Types.Count];
            for (int i = 0; i < typeIds.Length; i++)
                typeIds[i] = _config.Types[i].Id;

            save.pile = Grid.Encode();
            save.pileTypes = typeIds;
            save.giftsLeft = Remaining;
            if (Remaining == Grid.BoxCount)
                return;

            // Boxes in somebody's hands are saved as part of the pile.
            var grid = new PileGrid(_config);
            grid.Decode(save.pile, typeIds, 0);
            foreach (OutBox box in _out)
            {
                if (!box.Box.IsOpened)
                    grid.PutBack(box.Type);
            }

            save.pile = grid.Encode();
        }

        public void Publish() => GameEvents.RaisePileProgressChanged(Remaining, Total);

        /// <summary>Which box a ray has hit.</summary>
        public bool TryGetCell(RaycastHit hit, out PileCell cell)
        {
            cell = PileCell.None;
            if (!_columns.TryGetValue(hit.collider, out int column) || Grid.HeightOf(column) == 0)
                return false;

            float height = hit.point.y - transform.position.y - hit.normal.y * 0.01f;
            cell = new PileCell(column, Grid.LayerAt(column, height));
            return true;
        }

        public GiftBoxType TypeAt(PileCell cell) => _config.Types[Grid.BoxAt(cell).Type];

        /// <summary>Middle of the bottom of a cell in the world.</summary>
        public Vector3 PositionOf(PileCell cell) => transform.position + Grid.PositionOf(cell);

        /// <summary>Takes a box out. It stands where it was until the new owner moves it.</summary>
        public GiftBox Take(PileCell cell)
        {
            PileBox data = Grid.Take(cell);
            PileStand stand = Grid.StandOf(data);
            Vector3 origin = PositionOf(cell);
            GiftBox box = Create(data.Type, data.Look, data.Shape, 0, origin, origin + stand.Offset, stand.Rotation, stand.Scale);

            UpdateCollider(cell.Column);
            LoosenAround(cell.Column);
            GameEvents.RaisePileBoxTaken(cell);
            return box;
        }

        /// <summary>The smaller box inside an open one. It stands in the open one, in other paper.</summary>
        public GiftBox TakeInner(GiftBox outer)
        {
            Transform place = outer.transform;
            int look = (outer.LookIndex + 1) % outer.Type.Looks.Length;
            return Create(_config.IndexOfType(outer.Type.Id), look, outer.ShapeIndex, outer.Layer + 1, outer.Origin,
                place.position, place.rotation, place.lossyScale.x * 0.5f);
        }

        /// <summary>Lets the top box of a column jump onto another column.</summary>
        public PileCell Hop(int column, int target)
        {
            var from = new PileCell(column, Grid.HeightOf(column) - 1);
            PileCell to = Grid.Roll(column, target);
            UpdateCollider(column);
            UpdateCollider(target);
            LoosenAround(column);
            Loosen(target);
            GameEvents.RaisePileBoxRolled(from, to);
            return to;
        }

        /// <summary>Whether a key is the only way on. Looks at every box, so do not call it all the time.</summary>
        public bool HasOnlyLockedBoxes()
        {
            for (int column = 0; column < Grid.ColumnCount; column++)
            {
                for (int layer = 0; layer < Grid.HeightOf(column); layer++)
                {
                    if (!TypeAt(new PileCell(column, layer)).NeedsKey)
                        return false;
                }
            }

            return true;
        }

        /// <summary>The highest box of a column a helper may take. It can be below a few that belong to the player.</summary>
        public PileCell HelperCell(int column)
        {
            int top = Grid.HeightOf(column) - 1;
            for (int layer = top; layer >= 0 && layer > top - HelperReach; layer--)
            {
                var cell = new PileCell(column, layer);
                if (!TypeAt(cell).IsForPlayer)
                    return cell;
            }

            return PileCell.None;
        }

        /// <summary>Height of the pile at a world position; the floor beside it.</summary>
        public float GroundAt(Vector3 position)
        {
            int column = Grid.ColumnAt(position - transform.position);
            return transform.position.y + (column >= 0 ? Grid.TopOf(column) : 0f);
        }

        /// <summary>A point on the surface; distance 0 is the middle, 1 the rim. The angle is in radians.</summary>
        public Vector3 SpotAt(float angle, float distance)
        {
            Vector3 position = transform.position + new Vector3(
                Mathf.Sin(angle) * distance * _config.Radius.x, 0f, -Mathf.Cos(angle) * distance * _config.Radius.y);
            position.y = GroundAt(position);
            return position;
        }

        /// <summary>
        /// A box a helper may take, close to it but not to the player.
        /// </summary>
        public PileCell FindCellForHelper(Vector3 helper, float playerDistance, int tries)
        {
            PileCell best = PileCell.None;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < tries; i++)
            {
                // Near the end most columns are empty, so go on to the next one that is not.
                int column = Random.Range(0, Grid.ColumnCount);
                for (int step = 0; step < Grid.ColumnCount && !IsForHelper(column, playerDistance); step++)
                    column = (column + 1) % Grid.ColumnCount;
                if (!IsForHelper(column, playerDistance))
                    return PileCell.None;

                PileCell cell = HelperCell(column);
                float distance = (PositionOf(cell) - helper).sqrMagnitude;
                if (distance >= bestDistance)
                    continue;

                best = cell;
                bestDistance = distance;
            }

            return best;
        }

        /// <summary>The top box closest to a place; None when the pile is empty.</summary>
        public PileCell FindNearestTop(Vector3 position)
        {
            PileCell best = PileCell.None;
            float bestDistance = float.MaxValue;
            for (int column = 0; column < Grid.ColumnCount; column++)
            {
                int height = Grid.HeightOf(column);
                if (height == 0)
                    continue;

                var cell = new PileCell(column, height - 1);
                float distance = (PositionOf(cell) - position).sqrMagnitude;
                if (distance >= bestDistance)
                    continue;

                best = cell;
                bestDistance = distance;
            }

            return best;
        }

        private bool IsForHelper(int column, float playerDistance) =>
            HelperCell(column).IsValid && !IsNearPlayer(column, playerDistance);

        private GiftBox Create(int typeIndex, int look, int shape, int layer, Vector3 origin, Vector3 position, Quaternion rotation,
            float size)
        {
            GiftBoxType type = _config.Types[typeIndex];
            GiftBox box = _pools[type.Prefab].Get();
            box.SetType(type, look, shape, layer);
            box.transform.SetPositionAndRotation(position, rotation);
            box.transform.localScale = Vector3.one * size;
            box.Origin = origin;
            box.gameObject.SetActive(true);
            _out.Add(new OutBox { Box = box, Type = typeIndex, ReleaseIn = _config.LingerSeconds });
            return box;
        }

        private void OnEnable() => GameEvents.GiftUnwrapped += OnGiftUnwrapped;

        private void OnDisable() => GameEvents.GiftUnwrapped -= OnGiftUnwrapped;

        private void Update()
        {
            ReleaseOpened();
            Slide();
        }

        private void OnGiftUnwrapped(GiftBox box)
        {
            Remaining--;
            Publish();
        }

        private void ReleaseOpened()
        {
            for (int i = _out.Count - 1; i >= 0; i--)
            {
                OutBox box = _out[i];
                if (!box.Box.IsOpened || box.Box.IsKept)
                    continue;

                box.ReleaseIn -= Time.deltaTime;
                _out[i] = box;
                if (box.ReleaseIn > 0f)
                    continue;

                _out.RemoveAt(i);
                _pools[box.Box.Type.Prefab].Release(box.Box);
            }
        }

        private void Slide()
        {
            if (_loose.Count == 0)
                return;

            _rollsDue = Mathf.Min(_rollsDue + _config.RollsPerSecond * Time.deltaTime, 4f);
            for (int checks = _loose.Count; checks > 0 && _rollsDue >= 1f; checks--)
            {
                int column = _loose.Dequeue();
                _isLoose[column] = false;
                int target = Grid.FindRollTarget(column);
                if (target < 0)
                    continue;

                // Wait until the player has stepped aside.
                if (IsNearPlayer(target, _config.PlayerSpace))
                {
                    Loosen(column);
                    continue;
                }

                _rollsDue--;
                Hop(column, target);
            }
        }

        private bool IsNearPlayer(int column, float distance)
        {
            Vector3 offset = transform.position + Grid.PositionOf(column) - _player.position;
            return offset.x * offset.x + offset.z * offset.z < distance * distance;
        }

        private void LoosenAround(int column)
        {
            Loosen(column);
            for (int i = 0; i < PileGrid.NeighbourCount; i++)
            {
                int neighbour = Grid.Neighbour(column, i);
                if (neighbour >= 0)
                    Loosen(neighbour);
            }
        }

        private void Loosen(int column)
        {
            if (_isLoose[column])
                return;

            _isLoose[column] = true;
            _loose.Enqueue(column);
        }

        private void CreateColliders()
        {
            _colliders = new BoxCollider[Grid.ColumnCount];
            for (int i = 0; i < _colliders.Length; i++)
            {
                _colliders[i] = _colliderRoot.AddComponent<BoxCollider>();
                _columns.Add(_colliders[i], i);
                UpdateCollider(i);
            }
        }

        private void UpdateCollider(int column)
        {
            BoxCollider box = _colliders[column];
            float height = Grid.TopOf(column);
            box.enabled = height > 0f;
            if (height <= 0f)
                return;

            box.center = Grid.PositionOf(column) + Vector3.up * (height * 0.5f);
            box.size = new Vector3(_config.CellSize, height, _config.CellSize);
        }

        /// <summary>Enough boxes for everybody, so playing never creates one.</summary>
        private void CreatePools()
        {
            // Under an inactive parent the new boxes stay asleep until they get their type.
            _boxRoot.gameObject.SetActive(false);
            foreach (GiftBoxType type in _config.Types)
            {
                GiftBox prefab = type.Prefab;
                if (_pools.ContainsKey(prefab))
                    continue;

                _pools.Add(prefab, new ObjectPool<GiftBox>(
                    () => Instantiate(prefab, _boxRoot),
                    onRelease: box =>
                    {
                        box.gameObject.SetActive(false);
                        box.transform.SetParent(_boxRoot, false);
                    },
                    prewarm: _config.BoxPool));
            }

            _boxRoot.gameObject.SetActive(true);
        }
    }
}
