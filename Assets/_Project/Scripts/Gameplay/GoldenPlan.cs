using System;

namespace Noel.Gameplay
{
    /// <summary>
    /// Every secret of one game: when the Golden Gift appears, where it hides and which openings
    /// hold a piece of golden ribbon. All of it follows from one number, so only that is saved.
    /// </summary>
    public sealed class GoldenPlan
    {
        private readonly int[] _ribbonOpenings;

        public GoldenPlan(GoldenGiftConfig config, int totalGifts, int seed)
        {
            var random = new Random(seed);

            double share = config.LatestShare + (config.EarliestShare - config.LatestShare) * random.NextDouble();
            AppearsAtRemaining = Math.Max(1, (int)(totalGifts * share));
            Angle = (float)(random.NextDouble() * 2d * Math.PI);
            // The root spreads the places evenly over the area instead of crowding the middle.
            Distance = (float)Math.Sqrt(random.NextDouble()) * config.SpotRadius;

            // One piece in each equal part of the way, so they neither bunch up nor come too late.
            _ribbonOpenings = new int[config.RibbonCount];
            double part = (totalGifts - AppearsAtRemaining) / (double)Math.Max(1, config.RibbonCount);
            for (int i = 0; i < _ribbonOpenings.Length; i++)
                _ribbonOpenings[i] = Math.Max(1, (int)Math.Ceiling(part * (i + random.NextDouble())));
        }

        /// <summary>The Golden Gift shows itself once no more gifts than this are left.</summary>
        public int AppearsAtRemaining { get; }

        /// <summary>Direction of the hiding place from the middle of the pile, in radians.</summary>
        public float Angle { get; }

        /// <summary>Distance from the middle as a part of the radius of the pile.</summary>
        public float Distance { get; }

        public int RibbonCount => _ribbonOpenings.Length;

        /// <summary>Pieces that came out of the first so many gifts.</summary>
        public int RibbonsAfter(int openedGifts)
        {
            int count = 0;
            for (int i = 0; i < _ribbonOpenings.Length; i++)
            {
                if (openedGifts >= _ribbonOpenings[i])
                    count++;
            }

            return count;
        }
    }
}
