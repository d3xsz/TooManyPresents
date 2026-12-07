using System;

namespace Noel.Gameplay
{
    /// <summary>A place in the pile: a column and how many boxes lie below it.</summary>
    public readonly struct PileCell : IEquatable<PileCell>
    {
        public static readonly PileCell None = new PileCell(-1, -1);

        public readonly int Column;
        public readonly int Layer;

        public PileCell(int column, int layer)
        {
            Column = column;
            Layer = layer;
        }

        public bool IsValid => Column >= 0;

        public bool Equals(PileCell other) => Column == other.Column && Layer == other.Layer;

        public override bool Equals(object other) => other is PileCell cell && Equals(cell);

        public override int GetHashCode() => Column * PileGrid.MaxLayers + Layer;
    }
}
