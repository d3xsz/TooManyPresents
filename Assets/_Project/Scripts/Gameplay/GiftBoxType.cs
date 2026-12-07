using System;
using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>One way to wrap a box.</summary>
    [Serializable]
    public struct GiftLook
    {
        public Material Wrap;
        public Material Ribbon;
    }

    [Serializable]
    public struct ToyDrop
    {
        public ToyType Toy;

        [Min(0f), Tooltip("Chance relative to the other toys of this box.")]
        public float Weight;
    }

    /// <summary>All data of one kind of gift box. A new kind of box is a new asset.</summary>
    [CreateAssetMenu(menuName = "Noel/Gift Box Type", fileName = "GiftBoxType")]
    public sealed class GiftBoxType : ScriptableObject
    {
        [SerializeField, Tooltip("Stable key for saves; never shown to the player.")]
        private string _id;

        [SerializeField, Min(0f), Tooltip("Chance in the pile relative to the other types.")]
        private float _weight = 1f;

        [Header("Opening")]
        [SerializeField, Min(1), Tooltip("Strokes of bare hands it takes to open the box.")]
        private int _strokeCount = 6;

        [SerializeField, Tooltip("Opening this box starts a snowstorm.")]
        private bool _startsSnowstorm;

        [SerializeField, Min(0), Tooltip("Boxes of the pile that this one opens when it blows up; 0 = it does not.")]
        private int _blastCount;

        [SerializeField, Min(0), Tooltip("Smaller boxes inside this one, each in the other. The toy is in the last.")]
        private int _innerBoxes;

        [SerializeField, Range(0.1f, 1f), Tooltip("Size of every inner box compared to the one around it.")]
        private float _innerScale = 0.78f;

        [SerializeField, Tooltip("The player can only take it with a key. A blast breaks the lock.")]
        private bool _needsKey;

        [SerializeField, Min(0), Tooltip("Times it jumps away before it is tired; 0 = it lies still.")]
        private int _hops;

        [SerializeField] private ToyDrop[] _toys = new ToyDrop[0];

        [Header("Looks")]
        [SerializeField] private GiftBox _prefab;
        [SerializeField, Tooltip("Picked at random for every box; one that is in the list twice comes twice as often.")]
        private GiftShape[] _shapes = new GiftShape[0];
        [SerializeField, Tooltip("Picked at random for every box.")]
        private GiftLook[] _looks = new GiftLook[0];

        [SerializeField, Min(0.1f), Tooltip("Edge length of a normal box in the pile in metres.")]
        private float _size = 0.4f;

        [SerializeField, Min(0.5f), Tooltip("Size in the hands compared to a normal box.")]
        private float _heldScale = 1f;

        [SerializeField, Tooltip("Optional extra sound when the box opens.")]
        private AudioClip _openJingle;

        public string Id => _id;
        public float Weight => _weight;
        public int StrokeCount => _strokeCount;
        public bool StartsSnowstorm => _startsSnowstorm;
        public int BlastCount => _blastCount;
        public int InnerBoxes => _innerBoxes;
        public bool NeedsKey => _needsKey;
        public int Hops => _hops;

        /// <summary>Helpers leave these alone: their moments belong to the player.</summary>
        public bool IsForPlayer => _startsSnowstorm || _needsKey || _hops > 0;

        public IReadOnlyList<ToyDrop> Toys => _toys;
        public GiftBox Prefab => _prefab;
        public GiftShape[] Shapes => _shapes;
        public GiftLook[] Looks => _looks;
        public float Size => _size;
        public float HeldScale => _heldScale;
        public AudioClip OpenJingle => _openJingle;

        /// <summary>Size of a held box compared to a normal one; layer 0 is the outer box.</summary>
        public float HeldScaleOf(int layer) => _heldScale * Mathf.Pow(_innerScale, layer);

        public float ChanceOf(ToyType toy)
        {
            float total = 0f;
            float weight = 0f;
            foreach (ToyDrop drop in _toys)
            {
                total += drop.Weight;
                weight += drop.Toy == toy ? drop.Weight : 0f;
            }

            return total > 0f ? weight / total : 0f;
        }

        /// <summary>Picks a toy by weight; roll is a random number from 0 to 1.</summary>
        public ToyType PickToy(float roll)
        {
            float total = 0f;
            for (int i = 0; i < _toys.Length; i++)
                total += _toys[i].Weight;

            float left = roll * total;
            for (int i = 0; i < _toys.Length; i++)
            {
                left -= _toys[i].Weight;
                if (left < 0f)
                    return _toys[i].Toy;
            }

            return _toys[_toys.Length - 1].Toy;
        }
    }
}
