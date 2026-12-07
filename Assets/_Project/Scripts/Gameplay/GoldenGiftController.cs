using Noel.Core;
using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// Follows the pile: hands out the pieces of golden ribbon and lets the Golden Gift appear when
    /// its layer is reached. This object itself always stands on the hiding place.
    /// </summary>
    public sealed class GoldenGiftController : MonoBehaviour
    {
        [SerializeField] private GoldenGiftConfig _config;
        [SerializeField, Tooltip("Inactive until it appears.")]
        private GoldenGift _gift;
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;

        // Metres per second it sinks when the boxes below it are taken.
        private const float SinkSpeed = 3f;

        private GoldenPlan _plan;
        private int _seed;

        public int RibbonsFound { get; private set; }
        public int RibbonCount => HasSecret ? _plan.RibbonCount : 0;
        public GiftPile Pile => _pile;
        public bool HasAppeared => _gift.gameObject.activeSelf;

        /// <summary>Only the last floor hides the Golden Gift.</summary>
        public bool HasSecret { get; private set; }

        /// <summary>The ending has been seen; from now on this is a pile without a secret.</summary>
        public bool IsFinished { get; private set; }

        /// <summary>Called by GameBootstrap once the pile is ready; save is null for a new game.</summary>
        public void Initialize(SaveData save, bool isLastFloor)
        {
            HasSecret = isLastFloor;
            // Zero is what saves from before the Golden Gift have.
            _seed = save != null && save.goldenSeed != 0 ? save.goldenSeed : Random.Range(1, int.MaxValue);
            _plan = new GoldenPlan(_config, _pile.Total, _seed);
            IsFinished = save != null && save.finished;
            RibbonsFound = !HasSecret ? 0 : _plan.RibbonsAfter(_pile.Total - _pile.Remaining);
            _gift.gameObject.SetActive(false);

            transform.position = _pile.SpotAt(_plan.Angle, _plan.Distance);
        }

        public void Capture(SaveData save)
        {
            save.goldenSeed = _seed;
            save.finished = IsFinished;
        }

        /// <summary>Repeats the current state for listeners that have just appeared.</summary>
        public void Publish()
        {
            GameEvents.RaiseGoldenRibbonCollected(RibbonsFound, RibbonCount);
            AppearIfReached();
        }

        /// <summary>Called when the ending is over, so quitting in the middle of it plays it again.</summary>
        public void Finish()
        {
            IsFinished = true;
            _gift.gameObject.SetActive(false);
        }

        private void OnEnable() => GameEvents.PileProgressChanged += OnPileProgressChanged;

        private void OnDisable() => GameEvents.PileProgressChanged -= OnPileProgressChanged;

        private void Update()
        {
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, _pile.GroundAt(position), SinkSpeed * Time.deltaTime);
            transform.position = position;
        }

        private void OnPileProgressChanged(int remaining, int total)
        {
            if (!HasSecret)
                return;

            int found = _plan.RibbonsAfter(total - remaining);
            while (RibbonsFound < found)
            {
                RibbonsFound++;
                GameEvents.RaiseGoldenRibbonCollected(RibbonsFound, RibbonCount);
            }

            AppearIfReached();
        }

        private void AppearIfReached()
        {
            if (!HasSecret || IsFinished || HasAppeared || _pile.Remaining > _plan.AppearsAtRemaining)
                return;

            _gift.gameObject.SetActive(true);
            GameEvents.RaiseGoldenGiftAppeared();
        }
    }
}
