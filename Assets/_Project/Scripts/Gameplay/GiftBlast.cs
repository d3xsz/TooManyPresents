using System.Collections.Generic;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// Lets a box that blows up open its neighbours in the pile. Their toys fly straight into the
    /// grinder. Blasting boxes among them go on with the chain.
    /// </summary>
    public sealed class GiftBlast : MonoBehaviour
    {
        private struct Blast
        {
            public Vector3 Origin;
            public int Left;
            public float UntilNext;
        }

        [SerializeField] private BlastConfig _config;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private ToyGrinder _grinder;

        private readonly List<Blast> _blasts = new List<Blast>(16);
        private GameStats _stats;

        public bool IsActive => _blasts.Count > 0;

        /// <summary>Called by GameBootstrap.</summary>
        public void Initialize(GameStats stats) => _stats = stats;

        private void OnEnable() => GameEvents.GiftOpened += OnGiftOpened;

        private void OnDisable() => GameEvents.GiftOpened -= OnGiftOpened;

        /// <summary>Blows the pile open where something struck it, as many gifts as given.</summary>
        public void Strike(Vector3 origin, int count)
        {
            if (count <= 0 || _pile.Grid.BoxCount == 0)
                return;

            _blasts.Add(new Blast { Origin = origin, Left = count });
            GameEvents.RaiseGiftBlasted(origin, count);
        }

        private void OnGiftOpened(GiftBox box, ToyType toy, double value)
        {
            if (box.IsBlasted)
                _grinder.Throw(toy, value, box.Center);

            int extra = _stats.GetInt(StatId.BlastSize);
            int count = box.Type.BlastCount > 0 ? box.Type.BlastCount + extra : 0;
            if (box.IsHeld && Random.value * 100f < _stats.Get(StatId.BlastChance))
                count += _config.BaseCount + extra;

            // Twin hands quietly open the nearest box as well.
            if (count == 0 && box.IsHeld && _pile.Grid.BoxCount > 0 && Random.value * 100f < _stats.Get(StatId.TwinChance))
            {
                _blasts.Add(new Blast { Origin = box.Origin, Left = 1 });
                return;
            }

            if (count == 0 || _pile.Grid.BoxCount == 0)
                return;

            _blasts.Add(new Blast { Origin = box.Origin, Left = count });
            GameEvents.RaiseGiftBlasted(box.Origin, count);
        }

        private void Update()
        {
            // Boxes opened here can add blasts at the end of the list; they start in the next frame.
            for (int i = _blasts.Count - 1; i >= 0; i--)
            {
                Blast blast = _blasts[i];
                blast.UntilNext -= Time.deltaTime;
                while (blast.UntilNext <= 0f && blast.Left > 0 && _pile.OutCount < _config.MaxOut)
                {
                    blast.UntilNext += _config.SecondsPerBox;
                    blast.Left = OpenNearest(blast.Origin) ? blast.Left - 1 : 0;
                }

                // Waiting for room must not add up to a burst.
                blast.UntilNext = Mathf.Max(blast.UntilNext, 0f);
                if (blast.Left > 0)
                    _blasts[i] = blast;
                else
                    _blasts.RemoveAt(i);
            }
        }

        private bool OpenNearest(Vector3 origin)
        {
            PileCell cell = _pile.FindNearestTop(origin);
            if (!cell.IsValid)
                return false;

            GiftBox box = _pile.Take(cell);
            box.Blast();
            return true;
        }
    }
}
