using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>One kind of toy that comes out of a gift. A new toy is a new asset in the list of a box type.</summary>
    [CreateAssetMenu(menuName = "Noel/Toy Type", fileName = "ToyType")]
    public sealed class ToyType : ScriptableObject
    {
        [SerializeField, Tooltip("Stable key for saves and for the text toy.<id>.")]
        private string _id;

        [SerializeField, Min(0f), Tooltip("Joy in the grinder before any multiplier.")]
        private double _value = 1d;

        [Header("Looks")]
        [SerializeField, Tooltip("Centred on its origin, with a longest side of one metre.")]
        private Mesh _mesh;
        [SerializeField, Tooltip("One per submesh.")]
        private Material[] _materials = new Material[0];
        [SerializeField, Tooltip("Picture in the collection book; made by Noel > Setup > Bake Toy Icons.")]
        private Sprite _icon;

        public string Id => _id;
        public string NameKey => "toy." + _id;
        public double Value => _value;
        public Mesh Mesh => _mesh;
        public Material[] Materials => _materials;
        public Sprite Icon => _icon;
    }
}
