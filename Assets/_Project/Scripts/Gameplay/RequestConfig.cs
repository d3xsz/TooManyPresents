using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    [CreateAssetMenu(menuName = "Noel/Request Config", fileName = "RequestConfig")]
    public sealed class RequestConfig : ScriptableObject
    {
        [SerializeField] private RequestDefinition[] _requests = new RequestDefinition[0];
        [SerializeField, Min(0f), Tooltip("Seconds until a new wish takes the place of one that has been paid.")]
        private float _pauseSeconds = 90f;
        [SerializeField, Range(0f, 1f), Tooltip("The rest of the wishes pays with Joy.")]
        private float _keyShare;

        public IReadOnlyList<RequestDefinition> Requests => _requests;
        public float PauseSeconds => _pauseSeconds;
        public float KeyShare => _keyShare;
    }
}
