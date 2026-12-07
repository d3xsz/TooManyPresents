using System;

namespace Noel.Core
{
    /// <summary>Everything a save file holds. Content is stored by its stable id, never by asset name.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 3;

        public int version = CurrentVersion;
        public double playSeconds;
        public double joy;

        /// <summary>0 is the first floor.</summary>
        public int floor;

        /// <summary>Gifts opened on the floors above this one.</summary>
        public int openedBefore;

        /// <summary>The player has jumped down to this floor but not landed yet.</summary>
        public bool arriving;

        public int giftsLeft;

        /// <summary>
        /// Every box of the pile, one letter per box and a slash after every column. The letter is an
        /// index into pileTypes. Without it a fresh pile of giftsLeft boxes is made.
        /// </summary>
        public string pile = string.Empty;
        public string[] pileTypes = Array.Empty<string>();

        public ToySave[] bag = Array.Empty<ToySave>();

        /// <summary>Toys in the grinder and the Joy they are worth together, before its own multipliers.</summary>
        public int grinderToys;
        public double grinderValue;

        /// <summary>The chosen bet of the slot machine; -1 when nobody has chosen yet.</summary>
        public int slotBet = -1;

        public int keys;

        /// <summary>Gifts to open until the next key turns up; 0 when that is not decided yet.</summary>
        public int giftsUntilKey;

        public BoostSave[] boosts = Array.Empty<BoostSave>();
        public RequestSave[] requests = Array.Empty<RequestSave>();

        /// <summary>Ids of the toys on the shelf, and of those that are golden there.</summary>
        public string[] shelf = Array.Empty<string>();
        public string[] goldenShelf = Array.Empty<string>();

        /// <summary>Toys found that wait to be put onto the shelf, and golden ones that wait for their place.</summary>
        public string[] shelfWaiting = Array.Empty<string>();
        public string[] goldenWaiting = Array.Empty<string>();

        /// <summary>The heaps of paper on the floor and the paper in the sack.</summary>
        public TrashSave[] trash = Array.Empty<TrashSave>();
        public int sack;

        /// <summary>The giant gift of this floor is open.</summary>
        public bool giantOpened;

        public UpgradeSave[] upgrades = Array.Empty<UpgradeSave>();

        /// <summary>Decides everything about the Golden Gift of this game; 0 when there is none yet.</summary>
        public int goldenSeed;

        /// <summary>The ending has been seen.</summary>
        public bool finished;
    }

    [Serializable]
    public struct UpgradeSave
    {
        public string id;
        public int level;
    }

    [Serializable]
    public struct BoostSave
    {
        public string id;
        public float seconds;
        public int gifts;
    }

    [Serializable]
    public struct RequestSave
    {
        public string id;
        public string toy;
        public int amount;
        public int progress;
        public int keys;
        public double joy;
    }

    [Serializable]
    public struct TrashSave
    {
        public float x, y, z;
        public int paper;
    }

    [Serializable]
    public struct ToySave
    {
        public string id;
        public int count;

        /// <summary>What all of them are worth together.</summary>
        public double value;
    }
}
