using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// Lets boxes that run away jump to another place when the player looks at them for a moment. After
    /// a few jumps such a box is tired and stays. One with other boxes on top of it cannot jump at all.
    /// </summary>
    public sealed class RunawayGifts : MonoBehaviour
    {
        [SerializeField] private SpecialGiftsConfig _config;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private Transform _eye;

        private PileCell _watched = PileCell.None;
        private PileCell _runner = PileCell.None;
        private int _hopsLeft;
        private float _untilHop;

        private void OnEnable() => GameEvents.PileFocused += OnPileFocused;

        private void OnDisable() => GameEvents.PileFocused -= OnPileFocused;

        private void OnPileFocused(PileCell cell)
        {
            _watched = cell.IsValid && _pile.TypeAt(cell).Hops > 0 ? cell : PileCell.None;
            if (!_watched.IsValid)
                return;

            _untilHop = _config.ReactionSeconds;
            if (_watched.Equals(_runner))
                return;

            _runner = _watched;
            _hopsLeft = _pile.TypeAt(_watched).Hops;
        }

        private void Update()
        {
            if (!_watched.IsValid || _hopsLeft == 0)
                return;

            _untilHop -= Time.deltaTime;
            if (_untilHop > 0f || !IsFree(_watched))
                return;

            _untilHop = _config.ReactionSeconds;
            int target = FindTarget();
            if (target < 0)
                return;

            PileCell from = _watched;
            _watched = PileCell.None;
            _hopsLeft--;
            _runner = _pile.Hop(from.Column, target);
            GameEvents.RaiseGiftRanAway(from, _runner);
        }

        // The pile may have moved since the player began to look.
        private bool IsFree(PileCell cell) =>
            _pile.Grid.HeightOf(cell.Column) == cell.Layer + 1 && _pile.TypeAt(cell).Hops > 0;

        /// <summary>Somewhere the player can see it; -1 when there is no good place.</summary>
        private int FindTarget()
        {
            Vector3 start = _pile.PositionOf(_watched);
            for (int i = 0; i < _config.Tries; i++)
            {
                int column = Random.Range(0, _pile.Grid.ColumnCount);
                Vector3 target = _pile.transform.position + _pile.Grid.PositionOf(column);
                float distance = Flat(target - start).magnitude;
                Vector3 fromPlayer = Flat(target - _eye.position);
                if (distance >= _config.HopDistance.x && distance <= _config.HopDistance.y &&
                    fromPlayer.magnitude >= _config.PlayerSpace && Vector3.Dot(fromPlayer, _eye.forward) > 0f &&
                    _pile.Grid.HeightOf(column) < PileGrid.MaxLayers)
                    return column;
            }

            return -1;
        }

        private static Vector3 Flat(Vector3 vector) => new Vector3(vector.x, 0f, vector.z);
    }
}
