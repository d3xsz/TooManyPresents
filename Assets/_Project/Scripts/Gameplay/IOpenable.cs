namespace Noel.Gameplay
{
    /// <summary>Anything that reacts to the Open command when the player looks at it.</summary>
    public interface IOpenable
    {
        bool CanOpen { get; }

        /// <summary>Whether holding the command goes on by itself.</summary>
        bool CanHold => false;

        /// <summary>Performs one opening step.</summary>
        void Open();
    }
}
