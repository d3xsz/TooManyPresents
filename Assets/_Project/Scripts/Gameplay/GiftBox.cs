using UnityEngine;

namespace Noel.Gameplay
{
    /// <summary>
    /// One box that has been taken out of the pile. Whoever holds it opens it stroke by stroke: first
    /// the ribbon goes, then the paper, then the flaps.
    /// </summary>
    public sealed class GiftBox : MonoBehaviour
    {
        // Metres in front of the eye where big effects of a held box play, so they do not cover the view.
        private const float HeldBurstDistance = 0.9f;

        private float _power = 1f;

        public GiftBoxType Type { get; private set; }
        public int LookIndex { get; private set; }
        public GiftLook Look => Type.Looks[LookIndex];
        public int ShapeIndex { get; private set; }
        public GiftShape Shape => Type.Shapes[ShapeIndex];

        /// <summary>0 is the box out of the pile, 1 the first one inside it.</summary>
        public int Layer { get; private set; }

        /// <summary>Only the player unpacks box after box; for everybody else the toy falls out at once.</summary>
        public bool HasInnerBox => IsHeld && Layer < Type.InnerBoxes;

        public GiftBoxState State { get; private set; }
        public int Step { get; private set; }

        /// <summary>In the player's hands; only these openings count for the combo.</summary>
        public bool IsHeld { get; private set; }

        /// <summary>Still in the player's hands. An open box stays until it is let go.</summary>
        public bool IsKept { get; private set; }

        /// <summary>Opened by a blast of another box.</summary>
        public bool IsBlasted { get; private set; }

        /// <summary>Where it lay in the pile.</summary>
        public Vector3 Origin { get; set; }

        /// <summary>Strokes the whole box takes with the tool it was started with.</summary>
        public int TotalSteps => StepsFor(Type, _power);

        public bool IsOpened => State == GiftBoxState.Opened;

        public Vector3 Center => transform.position + transform.up * (transform.lossyScale.y * Shape.Size.y * 0.5f);

        /// <summary>Where big effects start.</summary>
        public Vector3 BurstPoint =>
            IsHeld ? transform.parent.position + transform.parent.forward * HeldBurstDistance : Center;

        /// <summary>Call while the box is inactive; enabling it makes it a fresh, closed one.</summary>
        public void SetType(GiftBoxType type, int look, int shape, int layer)
        {
            Type = type;
            LookIndex = look;
            ShapeIndex = shape;
            Layer = layer;
        }

        /// <summary>Decides how hard every stroke hits. A tool bought in the middle of a box is for the next one.</summary>
        public void Prepare(float power, bool isHeld)
        {
            _power = power;
            IsHeld = isHeld;
            IsKept = isHeld;
        }

        /// <summary>The toy is taken, so the empty box may fall away.</summary>
        public void LetGo() => IsKept = false;

        private void OnEnable()
        {
            State = GiftBoxState.Closed;
            Step = 0;
            IsHeld = false;
            IsKept = false;
            IsBlasted = false;
        }

        /// <summary>Opens the whole box in one go.</summary>
        public void Blast()
        {
            Prepare(Type.StrokeCount, false);
            IsBlasted = true;
            Stroke();
        }

        public void Stroke()
        {
            if (IsOpened)
                return;

            int totalSteps = TotalSteps;
            Step++;
            State = StateAfter(Step, totalSteps);
            GameEvents.RaiseGiftOpenStepped(this, Step, totalSteps);
            if (IsOpened && HasInnerBox)
                GameEvents.RaiseInnerBoxFound(this);
            else if (IsOpened)
                GameEvents.RaiseGiftUnwrapped(this);
        }

        public static int StepsFor(GiftBoxType type, float power) =>
            Mathf.Max(1, Mathf.CeilToInt(type.StrokeCount / power - 0.001f));

        public static GiftBoxState StateAfter(int step, int totalSteps)
        {
            if (step <= 0)
                return GiftBoxState.Closed;
            if (step >= totalSteps)
                return GiftBoxState.Opened;

            return step == 1 ? GiftBoxState.RibbonCut : GiftBoxState.Torn;
        }
    }
}
