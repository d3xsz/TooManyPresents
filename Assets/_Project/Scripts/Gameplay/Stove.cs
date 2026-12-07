using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>The stove of the hall: the paper of the sack burns in it, and while it is hot the grinder works better.</summary>
    public sealed class Stove : MonoBehaviour, IOpenable
    {
        private PaperTrash _trash;
        private BoostSystem _boosts;
        private GameStats _stats;

        public bool CanOpen => _trash != null;
        public bool HasPaper => _trash.InSack > 0;

        /// <summary>From 0 when cold to 1 at the most heat.</summary>
        public float Heat
        {
            get
            {
                BoostDefinition heat = _trash.Config.Heat;
                foreach (ActiveBoost boost in _boosts.Active)
                {
                    if (boost.Definition == heat)
                        return boost.Left;
                }

                return 0f;
            }
        }

        /// <summary>Called by GameBootstrap once the trash is ready.</summary>
        public void Initialize(PaperTrash trash, BoostSystem boosts, GameStats stats)
        {
            _stats = stats;
            _trash = trash;
            _boosts = boosts;
        }

        public void Open()
        {
            int paper = _trash.EmptySack();
            if (paper == 0)
            {
                GameEvents.RaiseStoveRefused();
                return;
            }

            Feed(paper, true, Vector3.zero);
        }

        /// <summary>The sweeper elf throws its paper in from where it stands.</summary>
        public void Burn(int paper, Vector3 from) => Feed(paper, false, from);

        private void Feed(int paper, bool byPlayer, Vector3 from)
        {
            // Upgrades make every paper burn longer and the fire last longer.
            float longer = _stats.Get(StatId.StoveSeconds);
            BoostDefinition heat = _trash.Config.Heat;
            _boosts.Extend(heat, paper * _trash.Config.SecondsPerPaper * longer, heat.Seconds * longer);
            GameEvents.RaiseStoveFed(paper, byPlayer, from);
        }
    }
}
