namespace Noel.Gameplay
{
    public enum HandsState
    {
        Empty,

        /// <summary>A box is flying from the pile into the hands.</summary>
        Fetching,
        Opening,

        /// <summary>The box is open and its toy waits to be taken.</summary>
        ShowingToy
    }
}
