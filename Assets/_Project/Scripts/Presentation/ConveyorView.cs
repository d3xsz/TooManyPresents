using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Shows the belt once it is bought, turns its rollers and draws the toys riding on it.</summary>
    public sealed class ConveyorView : MonoBehaviour
    {
        [SerializeField] private ToyConveyor _conveyor;
        [SerializeField] private GameObject _body;
        [SerializeField] private Transform _start;
        [SerializeField] private Transform _end;
        [SerializeField] private Transform[] _rollers;
        [SerializeField, Tooltip("Longest side of a riding toy in metres.")]
        private float _toySize = 0.3f;
        [SerializeField, Tooltip("Degrees a second the rollers turn while toys ride.")]
        private float _rollerSpeed = 300f;
        [SerializeField] private float _bob = 0.02f;

        private void Update()
        {
            bool isRunning = _conveyor.IsRunning;
            if (_body.activeSelf != isRunning)
                _body.SetActive(isRunning);
            if (!isRunning)
                return;

            if (_conveyor.RideCount > 0)
            {
                float turn = _rollerSpeed * Time.deltaTime;
                for (int i = 0; i < _rollers.Length; i++)
                    _rollers[i].Rotate(Vector3.right, turn, Space.Self);
            }

            Vector3 start = _start.position;
            Vector3 end = _end.position;
            Quaternion facing = _start.rotation;
            for (int i = 0; i < _conveyor.RideCount; i++)
            {
                ToyConveyor.Ride ride = _conveyor.GetRide(i);
                Vector3 position = Vector3.Lerp(start, end, ride.Time) + Vector3.up * (_bob * Mathf.Abs(Mathf.Sin(ride.Time * 40f)));
                float grow = Mathf.Min(1f, ride.Time * 8f);
                Matrix4x4 matrix = Matrix4x4.TRS(position, facing * Quaternion.Euler(0f, ride.Time * 120f, 0f), Vector3.one * (_toySize * grow));
                ToyType toy = ride.Toy;
                for (int m = 0; m < toy.Materials.Length; m++)
                    Graphics.RenderMesh(new RenderParams(toy.Materials[m]) { receiveShadows = false }, toy.Mesh, m, matrix);
            }
        }
    }
}
