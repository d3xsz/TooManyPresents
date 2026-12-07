using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>Chooses one of the bets of the slot machine.</summary>
    public sealed class SlotBetButton : MonoBehaviour, IOpenable
    {
        [SerializeField] private SlotMachine _slot;
        [SerializeField, Min(0), Tooltip("Place in the bet shares of the config.")]
        private int _choice;

        public bool CanOpen => _slot.CanOpen;

        public void Open() => _slot.ChooseBet(_choice);
    }
}
