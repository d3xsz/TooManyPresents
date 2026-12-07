using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// A ball of crumpled paper: one of a few looks, a little bigger with more paper. It falls from the hands
    /// when it is new and bounces when more paper lands on it.
    /// </summary>
    public sealed class TrashHeapView : MonoBehaviour
    {
        [SerializeField] private TrashHeap _heap;
        [SerializeField, Tooltip("Looks; one of them is shown.")]
        private GameObject[] _pieces;
        [SerializeField] private Transform _model;
        [SerializeField] private float _fallHeight = 1f;
        [SerializeField] private float _fallSeconds = 0.4f;
        [SerializeField] private float _bounceSeconds = 0.25f;
        [SerializeField] private float _bounce = 0.25f;
        [SerializeField, Tooltip("Bigger by this for every paper beyond the first.")]
        private float _growth = 0.3f;

        private float _fall = 1f;
        private float _time = 1f;
        private float _size = 1f;
        private int _paper;

        // The ball is switched off while it is empty, so this listens from its making to its end.
        private void Awake()
        {
            GameEvents.TrashHeapChanged += OnTrashHeapChanged;
            enabled = false;
        }

        private void OnDestroy() => GameEvents.TrashHeapChanged -= OnTrashHeapChanged;

        private void OnTrashHeapChanged(TrashHeap heap)
        {
            if (heap != _heap)
                return;

            bool isNew = _paper == 0;
            _paper = heap.Paper;
            if (_paper <= 0)
                return;

            if (isNew)
            {
                int look = Random.Range(0, _pieces.Length);
                for (int i = 0; i < _pieces.Length; i++)
                    _pieces[i].SetActive(i == look);
                _fall = 0f;
            }

            _size = 1f + (_paper - 1) * _growth;
            _time = isNew ? 1f : 0f;
            enabled = true;
            Update();
        }

        private void Update()
        {
            if (_fall < 1f)
            {
                _fall = Mathf.Min(1f, _fall + Time.deltaTime / _fallSeconds);

                // A squash when it lands.
                if (_fall >= 1f)
                    _time = 0f;
            }
            else
            {
                _time = Mathf.Min(1f, _time + Time.deltaTime / _bounceSeconds);
            }

            float bounce = _fall < 1f ? 0f : Mathf.Sin(_time * Mathf.PI) * _bounce;
            _model.localPosition = Vector3.up * ((1f - _fall * _fall) * _fallHeight);
            _model.localScale = new Vector3(1f + bounce * 0.5f, 1f - bounce * 0.4f, 1f + bounce * 0.5f) * _size;
            if (_fall >= 1f && _time >= 1f)
                enabled = false;
        }
    }
}
