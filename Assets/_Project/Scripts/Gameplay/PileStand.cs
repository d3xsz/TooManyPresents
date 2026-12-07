using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>How a box stands in its cell. Small boxes have more room, so they stand less tidily.</summary>
    public readonly struct PileStand
    {
        private const float MaxTwist = 0.55f;
        private const float ScaleRange = 0.05f;

        public readonly float Degrees;
        public readonly float Cos;
        public readonly float Sin;
        public readonly float X;
        public readonly float Z;

        /// <summary>Metres per length 1 of the shape.</summary>
        public readonly float Scale;

        /// <summary>Width, height and depth in metres.</summary>
        public readonly Vector3 Size;

        public PileStand(PileConfig config, GiftBoxType type, GiftShape shape, int quarter, System.Random random)
        {
            float Range() => (float)random.NextDouble() * 2f - 1f;

            Scale = type.Size * (1f - (float)random.NextDouble() * ScaleRange);
            Size = shape.Size * Scale;
            float longSide = Mathf.Max(Size.x, Size.z);
            float shortSide = Mathf.Min(Size.x, Size.z);

            // Twisted boxes need more room; what is left decides how far they are off the middle.
            float leastTwist = config.Twist * Mathf.Deg2Rad;
            float twist = Range() * Mathf.Clamp(leastTwist + (config.CellSize - longSide) / shortSide, leastTwist, MaxTwist);
            float room = (config.CellSize - longSide - shortSide * Mathf.Sin(Mathf.Abs(twist))) * 0.5f;
            float shift = Mathf.Max(config.Shift, room);

            float angle = quarter * Mathf.PI * 0.5f + twist;
            Degrees = angle * Mathf.Rad2Deg;
            Cos = Mathf.Cos(angle);
            Sin = Mathf.Sin(angle);
            X = Range() * shift;
            Z = Range() * shift;
        }

        public Vector3 Offset => new Vector3(X, 0f, Z);
        public Quaternion Rotation => Quaternion.Euler(0f, Degrees, 0f);
    }
}
