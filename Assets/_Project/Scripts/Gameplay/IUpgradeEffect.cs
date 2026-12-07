namespace Noel.Gameplay
{
    /// <summary>What an upgrade changes. Implemented by a ScriptableObject that holds its numbers.</summary>
    public interface IUpgradeEffect
    {
        /// <summary>
        /// Adds the effect of this level to fresh stats. After every purchase the stats are reset and
        /// all upgrades are applied again. Level 0 is "not bought".
        /// </summary>
        void Apply(GameStats stats, int level);

        /// <summary>The number the tree shows for a level.</summary>
        float ValueAt(int level);
    }
}
