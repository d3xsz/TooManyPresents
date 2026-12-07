namespace Noel.Gameplay
{
    /// <summary>One box in the pile. The pose is a random number that gives every box its own small twist.</summary>
    public readonly struct PileBox
    {
        public readonly byte Type;
        public readonly byte Look;
        public readonly byte Shape;
        public readonly byte Pose;

        public PileBox(int type, int look, int shape, int pose)
        {
            Type = (byte)type;
            Look = (byte)look;
            Shape = (byte)shape;
            Pose = (byte)pose;
        }
    }
}
