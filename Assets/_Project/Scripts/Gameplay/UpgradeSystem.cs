using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>Holds the list of upgrades that are for sale and the service that sells them.</summary>
    public sealed class UpgradeSystem : MonoBehaviour
    {
        [SerializeField, Tooltip("The root of the tree first.")]
        private UpgradeDefinition[] _definitions;

        public UpgradeService Service { get; private set; }

        /// <summary>Called by GameBootstrap once the economy is ready; save is null for a new game.</summary>
        public void Initialize(SaveData save, Wallet wallet, GameStats stats, int floor) =>
            Service = new UpgradeService(_definitions, wallet, stats, save, floor);
    }
}
