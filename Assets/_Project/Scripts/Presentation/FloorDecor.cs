using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Shows the things that belong to the floor the player is on and hides those of the others.</summary>
    public sealed class FloorDecor : MonoBehaviour
    {
        [SerializeField, Tooltip("In the order of the floors.")]
        private GameObject[] _sets;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private FloorSystem _floors;

        private void Awake()
        {
            int shown = Mathf.Min(_floors.Index, _sets.Length - 1);
            for (int i = 0; i < _sets.Length; i++)
                _sets[i].SetActive(i == shown);
        }
    }
}
