using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>The paper of one wish on the board. It can be taken down once the wish has come true.</summary>
    public sealed class RequestNote : MonoBehaviour, IOpenable
    {
        [SerializeField] private RequestBoard _board;
        [SerializeField, Min(0)] private int _place;

        public bool CanOpen => _board[_place].IsDone;

        public void Open() => _board.Claim(_place);
    }
}
