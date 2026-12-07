namespace Noel.Gameplay
{
    /// <summary>Everything an upgrade can change. Assets store the number, so only add at the end.</summary>
    public enum StatId
    {
        /// <summary>Strokes one Open command is worth.</summary>
        StrokePower = 0,

        /// <summary>Strokes per second while Open is held; 0 means holding does nothing.</summary>
        HoldRate = 1,

        /// <summary>Seconds a box takes from the pile into the hands.</summary>
        FetchSeconds = 2,

        /// <summary>Above 0 the toys jump into the bag by themselves.</summary>
        AutoCollect = 3,
        BagCapacity = 4,

        /// <summary>Toys the grinder takes in one load.</summary>
        GrinderCapacity = 5,

        /// <summary>The Joy of every load is multiplied by this.</summary>
        GrinderPower = 6,

        /// <summary>Seconds one load takes.</summary>
        GrinderSeconds = 7,

        /// <summary>Seconds an elf needs per box; 0 means there are no elves.</summary>
        ElfSeconds = 8,
        ElfCount = 9,

        /// <summary>Factor for the value of every toy.</summary>
        ToyValue = 10,

        /// <summary>Seconds added to the time before a combo fades.</summary>
        ComboSeconds = 11,

        /// <summary>Factor for what a combo adds to a toy.</summary>
        ComboPower = 12,

        /// <summary>Seconds added to every snowstorm.</summary>
        StormSeconds = 13,

        /// <summary>Factor for the multiplier of a snowstorm.</summary>
        StormPower = 14,

        /// <summary>Percent of the boxes opened by hand that start a snowstorm.</summary>
        StormChance = 15,

        /// <summary>Percent of the boxes opened by hand that open their neighbours too.</summary>
        BlastChance = 16,

        /// <summary>Boxes added to every blast.</summary>
        BlastSize = 17,

        /// <summary>Percent of the boxes opened by hand with a golden toy.</summary>
        GoldenToyChance = 18,

        /// <summary>Factor for the value of golden toys.</summary>
        GoldenToyPower = 19,

        /// <summary>Factor for the bonus of big loads.</summary>
        LoadBonus = 20,

        /// <summary>Factor for toys out of boxes the elves opened.</summary>
        ElfValue = 21,
        WalkSpeed = 22,

        /// <summary>Factor for how far away the player can take a gift.</summary>
        Reach = 23,

        /// <summary>Factor for the prizes of the slot machine; 0 means there is none.</summary>
        SlotPower = 24,

        /// <summary>Paper the sack holds.</summary>
        SackCapacity = 25,

        /// <summary>Metres around a picked ball of paper from which the other balls come too.</summary>
        TrashSweep = 26,

        /// <summary>Factor for how long the stove burns.</summary>
        StoveSeconds = 27,

        /// <summary>Factor for the scaled changes of the stove's heat.</summary>
        StovePower = 28,

        /// <summary>Percent of the boxes opened by hand with a second toy, which flies into the grinder.</summary>
        LuckyChance = 29,

        /// <summary>Percent of the boxes opened by hand that open the nearest box of the pile too.</summary>
        TwinChance = 30,

        /// <summary>Factor for the strokes on the giant gift.</summary>
        GiantPower = 31,

        /// <summary>Above 0 the bag empties into the grinder by itself when the player comes close.</summary>
        AutoFeed = 32,

        /// <summary>Toys a second the conveyor belt carries from the bag to the grinder; 0 when there is none.</summary>
        ConveyorRate = 33,

        /// <summary>Speed factor of the sweeper elf, who carries the paper to the fireplace; 0 when not hired.</summary>
        SweeperSpeed = 34
    }
}
