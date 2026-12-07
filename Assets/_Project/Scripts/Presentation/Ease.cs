using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Easing curves for small code driven animations. Input and rest value are 0..1.</summary>
    public static class Ease
    {
        public static float OutCubic(float t)
        {
            float inverse = 1f - t;
            return 1f - inverse * inverse * inverse;
        }

        /// <summary>Shoots a little past 1 before settling.</summary>
        public static float OutBack(float t)
        {
            const float overshoot = 1.70158f;
            float shifted = t - 1f;
            return 1f + (overshoot + 1f) * shifted * shifted * shifted + overshoot * shifted * shifted;
        }

        /// <summary>A swing around 0 that dies out; used for squashes and wobbles.</summary>
        public static float Wobble(float t, float swings) =>
            Mathf.Sin(t * swings * 2f * Mathf.PI) * (1f - t);
    }
}
