using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    [CreateAssetMenu(menuName = "Noel/Pile Config", fileName = "PileConfig")]
    public sealed class PileConfig : ScriptableObject
    {
        [Header("Gifts")]
        [SerializeField, Min(1)] private int _totalGifts = 10000;

        [SerializeField, Tooltip("Kinds of boxes in this pile; each type brings its own weight.")]
        private GiftBoxType[] _types = new GiftBoxType[0];

        [Header("Shape")]
        [SerializeField, Min(0.1f), Tooltip("Every box lies in a cell of this size in metres.")]
        private float _cellSize = 0.42f;

        [SerializeField, Tooltip("Half width and half length in metres.")]
        private Vector2 _radius = new Vector2(7f, 7.5f);

        [SerializeField, Min(0.1f), Tooltip("Lower is a flat block with steep sides, higher a pointed mountain.")]
        private float _profile = 0.75f;

        [SerializeField, Min(0f), Tooltip("Degrees even a box that fills its cell may be turned away from the grid.")]
        private float _twist = 5f;

        [SerializeField, Min(0f), Tooltip("Metres even such a box may be off the middle of its cell.")]
        private float _shift = 0.012f;

        [Header("Sliding")]
        [SerializeField, Min(1), Tooltip("A box rolls down when its neighbour is lower by more cells than this.")]
        private int _maxStep = 3;

        [SerializeField, Min(1f)] private float _rollsPerSecond = 30f;

        [SerializeField, Min(0f), Tooltip("No box rolls closer to the player than this.")]
        private float _playerSpace = 0.9f;

        [Header("Boxes in hands")]
        [SerializeField, Min(1), Tooltip("Enough for the player and all elves.")]
        private int _boxPool = 16;

        [SerializeField, Min(0f), Tooltip("Seconds an opened box stays for its animation.")]
        private float _lingerSeconds = 0.6f;

        public int TotalGifts => _totalGifts;
        public IReadOnlyList<GiftBoxType> Types => _types;
        public float CellSize => _cellSize;
        public Vector2 Radius => _radius;
        public float Profile => _profile;
        public float Twist => _twist;
        public float Shift => _shift;
        public int MaxStep => _maxStep;
        public float RollsPerSecond => _rollsPerSecond;
        public float PlayerSpace => _playerSpace;
        public int BoxPool => _boxPool;
        public float LingerSeconds => _lingerSeconds;

        /// <summary>Returns -1 for an unknown id.</summary>
        public int IndexOfType(string id)
        {
            for (int i = 0; i < _types.Length; i++)
            {
                if (_types[i].Id == id)
                    return i;
            }

            return -1;
        }

        public ToyType FindToy(string id)
        {
            foreach (GiftBoxType type in _types)
            {
                foreach (ToyDrop drop in type.Toys)
                {
                    if (drop.Toy.Id == id)
                        return drop.Toy;
                }
            }

            return null;
        }

        /// <summary>What the toy of a gift is worth on average, on the first floor.</summary>
        public double MeanToyValue()
        {
            double value = 0d;
            float weights = 0f;
            foreach (GiftBoxType type in _types)
            {
                foreach (ToyDrop drop in type.Toys)
                    value += type.Weight * type.ChanceOf(drop.Toy) * drop.Toy.Value;
                weights += type.Weight;
            }

            return value / weights;
        }

        /// <summary>The share of all gifts with this toy.</summary>
        public float ChanceOf(ToyType toy)
        {
            float chance = 0f;
            float weights = 0f;
            foreach (GiftBoxType type in _types)
            {
                chance += type.Weight * type.ChanceOf(toy);
                weights += type.Weight;
            }

            return chance / weights;
        }

        /// <summary>Picks the index of a type by weight; roll is a random number from 0 to 1.</summary>
        public int PickType(float roll)
        {
            float total = 0f;
            for (int i = 0; i < _types.Length; i++)
                total += _types[i].Weight;

            float left = roll * total;
            for (int i = 0; i < _types.Length; i++)
            {
                left -= _types[i].Weight;
                if (left < 0f)
                    return i;
            }

            return _types.Length - 1;
        }
    }
}
