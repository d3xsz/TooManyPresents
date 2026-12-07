using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>All floors, from the attic where the game starts down to the one with the way out.</summary>
    [CreateAssetMenu(menuName = "Noel/Factory Config", fileName = "FactoryConfig")]
    public sealed class FactoryConfig : ScriptableObject
    {
        [SerializeField] private FloorConfig[] _floors = new FloorConfig[0];

        public IReadOnlyList<FloorConfig> Floors => _floors;

        /// <summary>Toys travel in the bag, so they may come from any floor. Null for an unknown id.</summary>
        public ToyType FindToy(string id)
        {
            foreach (FloorConfig floor in _floors)
            {
                ToyType toy = floor.Pile.FindToy(id);
                if (toy != null)
                    return toy;
            }

            return null;
        }
    }
}
