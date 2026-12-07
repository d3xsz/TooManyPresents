using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>A row of the shelf; when all its toys are there it brings something lasting.</summary>
    [System.Serializable]
    public struct ShelfSet
    {
        [Tooltip("Stable key for the texts shelf.set.<id>.name and shelf.set.<id>.text.")]
        public string Id;
        public BoostChange[] Changes;

        public string NameKey => $"shelf.set.{Id}.name";
        public string TextKey => $"shelf.set.{Id}.text";
    }

    /// <summary>The toys that belong on the shelf and what they bring there.</summary>
    [CreateAssetMenu(menuName = "Noel/Shelf Config", fileName = "ShelfConfig")]
    public sealed class ShelfConfig : ScriptableObject
    {
        [SerializeField, Tooltip("From the top left to the bottom right, set after set.")]
        private ToyType[] _toys = new ToyType[0];

        [SerializeField, Min(1), Tooltip("Toys in every set: one row of the shelf.")]
        private int _setSize = 5;

        [SerializeField] private ShelfSet[] _sets = new ShelfSet[0];

        [SerializeField, Min(0f), Tooltip("Every toy on the shelf makes all toys worth this much more.")]
        private float _toyBonus = 0.01f;

        [SerializeField, Min(0f), Tooltip("On top of that when the toy on the shelf is golden.")]
        private float _goldenBonus = 0.02f;

        public IReadOnlyList<ToyType> Toys => _toys;
        public float ToyBonus => _toyBonus;
        public float GoldenBonus => _goldenBonus;
        public int SetSize => _setSize;
        public IReadOnlyList<ShelfSet> Sets => _sets;

        public int SetOf(int place) => place / _setSize;

        public int IndexOf(ToyType toy)
        {
            for (int i = 0; i < _toys.Length; i++)
            {
                if (_toys[i] == toy)
                    return i;
            }

            return -1;
        }
    }
}
