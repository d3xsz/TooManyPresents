using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// The proportions of a box and how it is wrapped. All lengths are relative to a normal box, which
    /// is a cube of 1 that stands on its pivot.
    /// </summary>
    [CreateAssetMenu(menuName = "Noel/Gift Shape", fileName = "GiftShape")]
    public sealed class GiftShape : ScriptableObject
    {
        [SerializeField, Tooltip("Width, height and depth. Width and depth have to fit into a cell of the pile.")]
        private Vector3 _size = Vector3.one;

        [SerializeField, Tooltip("The closed box: submesh 0 is the wrapping, 1 the ribbon, 2 the bow.")]
        private Mesh _mesh;

        [SerializeField, Tooltip("What flies off first: submesh 0 has the colour of the ribbon, 1 that of the wrapping; it may be empty.")]
        private Mesh _ribbonMesh;

        public Vector3 Size => _size;
        public Mesh Mesh => _mesh;
        public Mesh RibbonMesh => _ribbonMesh;
    }
}
