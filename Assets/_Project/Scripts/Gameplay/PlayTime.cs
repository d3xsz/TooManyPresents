using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>Counts how long this game has been played, over all sessions.</summary>
    public sealed class PlayTime : MonoBehaviour
    {
        public double Seconds { get; private set; }

        public void Initialize(SaveData save) => Seconds = save?.playSeconds ?? 0d;

        public void Capture(SaveData save) => save.playSeconds = Seconds;

        private void Update() => Seconds += Time.deltaTime;
    }
}
