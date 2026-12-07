namespace Noel.Gameplay
{
    /// <summary>One pull of the slot machine. The result is fixed from the start; the same object is used again and again.</summary>
    public sealed class SlotSpin
    {
        public SlotSpin(int reels)
        {
            Stops = new int[reels];
            Seconds = new float[reels];
        }

        public double Bet { get; internal set; }

        /// <summary>null when nothing is won.</summary>
        public SlotPrize Prize { get; internal set; }

        public double Win { get; internal set; }

        /// <summary>The toy of every reel that ends up in the middle.</summary>
        public int[] Stops { get; }

        /// <summary>How long every reel turns.</summary>
        public float[] Seconds { get; }
    }
}
