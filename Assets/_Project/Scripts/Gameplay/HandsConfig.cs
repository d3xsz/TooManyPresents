using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>How the player opens boxes. What upgrades change is in their own assets.</summary>
    [CreateAssetMenu(menuName = "Noel/Hands Config", fileName = "HandsConfig")]
    public sealed class HandsConfig : ScriptableObject
    {
        [SerializeField, Min(0.01f), Tooltip("Edge length of a held box in metres. It is small because it is very close to the eye.")]
        private float _heldSize = 0.12f;

        [SerializeField, Tooltip("How a held box is turned, so the player sees three sides of it.")]
        private Vector3 _heldAngles = new Vector3(-18f, 24f, 0f);

        [SerializeField, Min(0f), Tooltip("Seconds between two strokes by clicking; faster clicks wait for their turn.")]
        private float _strokeSeconds = 0.09f;

        [SerializeField, Min(0f), Tooltip("Seconds a toy is at least shown before a click takes it.")]
        private float _toySeconds = 0.2f;

        [SerializeField, Min(0f), Tooltip("Seconds a toy is shown while the hands work by themselves.")]
        private float _autoToySeconds = 0.25f;

        [SerializeField, Min(0), Tooltip("Clicks that are remembered while a stroke is running.")]
        private int _queuedStrokes = 2;

        public float HeldSize => _heldSize;
        public Quaternion HeldRotation => Quaternion.Euler(_heldAngles);
        public float StrokeSeconds => _strokeSeconds;
        public float ToySeconds => _toySeconds;
        public float AutoToySeconds => _autoToySeconds;
        public int QueuedStrokes => _queuedStrokes;
    }
}
