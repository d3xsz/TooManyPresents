using System;

namespace Noel.Gameplay
{
    /// <summary>The formulas for what a toy and a load of toys are worth.</summary>
    public static class RewardCalculator
    {
        public static double Toy(double baseValue, float comboMultiplier, float snowstormMultiplier) =>
            baseValue * comboMultiplier * snowstormMultiplier;

        /// <summary>Whole Joy for one load of the grinder, but always at least one.</summary>
        public static double Grind(double toyValue, float power, float loadBonus) =>
            Math.Max(1d, Math.Round(toyValue * power * loadBonus));
    }
}
