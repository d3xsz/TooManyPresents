using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>One floor of the factory. A new floor is a new asset in the list of the FactoryConfig.</summary>
    [CreateAssetMenu(menuName = "Noel/Floor", fileName = "Floor")]
    public sealed class FloorConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Key of the name in the TextTable.")]
        private string _nameKey;
        [SerializeField] private PileConfig _pile;

        [SerializeField, Min(1f), Tooltip("Every toy of this floor is worth this many times more.")]
        private double _toyValue = 1d;

        [SerializeField, Min(0.1f), Tooltip("The paper is this many times tougher than on the first floor.")]
        private float _toughness = 1f;

        [SerializeField, Tooltip("What happens here every few minutes; optional.")]
        private FloorEventDefinition _event;

        public string NameKey => _nameKey;
        public PileConfig Pile => _pile;
        public double ToyValue => _toyValue;
        public float Toughness => _toughness;
        public FloorEventDefinition Event => _event;
    }
}
