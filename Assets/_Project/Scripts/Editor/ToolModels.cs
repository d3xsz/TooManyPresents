using UnityEngine;

namespace Noel.Editor
{
    /// <summary>
    /// The tools in Santa's hand. They point along Z, their flat side looks along Y and the fist is around
    /// their origin. The lengths belong to the tips in HandsSetup.
    /// </summary>
    internal static class ToolModels
    {
        private const string Folder = "Assets/_Project/Art/Tools";
        private const int BladePoints = 17;

        // The X axis of a band goes along the tool, its Y axis to the side.
        private static readonly Quaternion Flat = Quaternion.LookRotation(Vector3.up, Vector3.right);

        // Turned parts stand on Y; this lays them along the tool.
        private static readonly Quaternion Along = Quaternion.Euler(90f, 0f, 0f);

        /// <summary>A leaf of steel in a candy handle, 11.2 cm from the fist to its tip.</summary>
        public static Transform AddLetterOpener(Transform tool, Material steel, Material red, Material white, Material gold)
        {
            const float Start = 0.034f;
            const float Length = 0.078f;
            var upper = new Vector2[BladePoints];
            var lower = new Vector2[BladePoints];
            for (int i = 0; i < BladePoints; i++)
            {
                float t = i / (BladePoints - 1f);

                // Wider in the first third, then a long point.
                float width = 0.0048f + 0.0028f * Mathf.Sin(Mathf.Min(1f, t * 1.5f) * Mathf.PI * 0.5f);
                width *= Mathf.Sqrt(Mathf.Max(0.006f, 1f - Mathf.Pow(t, 2.6f)));
                upper[i] = new Vector2(Start + Length * t, width);
                lower[i] = new Vector2(Start + Length * t, -width);
            }

            var b = new ModelBuilder();
            b.Band(steel, Vector3.zero, upper, lower, 0.0022f, 0.0005f, Flat);
            b.Box(steel, new Vector3(0f, 0f, 0.062f), new Vector3(0.0016f, 0.0034f, 0.05f), 0.0007f);
            b.CandyPole(red, white, new Vector3(0f, 0f, -0.034f), Along, 0.0058f, 0.064f, 18);
            b.Turned(gold, new Vector3(0f, 0f, 0.028f), Along, 20, new Vector2(0f, 0f), new Vector2(0.0075f, 0.0005f), new Vector2(0.009f, 0.003f),
                new Vector2(0.0075f, 0.0055f), new Vector2(0.0045f, 0.009f), new Vector2(0f, 0.009f));
            b.Turned(gold, new Vector3(0f, 0f, -0.038f), Along, 20, GrinderSetup.Ball(0.0082f));
            return Show(tool, b);
        }

        /// <summary>Two halves that turn around the screw, 10.2 cm times the size. A stripe makes candy rings.</summary>
        public static Transform AddScissors(Transform tool, float size, Material blade, Material ring, Material stripe, Material screw)
        {
            tool.localScale = Vector3.one * size;
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? 1f : -1f;
                var b = new ModelBuilder();
                var upper = new Vector2[BladePoints];
                var lower = new Vector2[BladePoints];
                for (int j = 0; j < BladePoints; j++)
                {
                    float t = j / (BladePoints - 1f);

                    // The cutting edge is straight, the back is round.
                    float back = side * Mathf.Lerp(0.0078f, 0.0008f, Mathf.Pow(t, 2.2f));
                    float edge = side * Mathf.Lerp(-0.0022f, -0.0004f, t);
                    upper[j] = new Vector2(Mathf.Lerp(-0.006f, 0.067f, t), Mathf.Max(back, edge));
                    lower[j] = new Vector2(upper[j].x, Mathf.Min(back, edge));
                }

                b.Band(blade, Vector3.zero, upper, lower, 0.0022f, 0.0004f, Flat);

                // The shank crosses to the other side and ends in the ring.
                b.Tube(blade, 0.0029f, false, MachineParts.Bend(0.006f, new Vector3(side * 0.002f, 0f, 0.004f), new Vector3(-side * 0.003f, 0f, -0.012f),
                    new Vector3(-side * 0.0075f, 0f, -0.024f)));
                b.Tube(ring, 0.0031f, true, Ring(new Vector3(-side * 0.0135f, 0f, -0.037f), 0.0105f, 0.0155f, side * 14f), stripe, 3);
                if (i == 0)
                {
                    b.Turned(screw, new Vector3(0f, -0.0042f, 0f), Quaternion.identity, 20, new Vector2(0f, 0f), new Vector2(0.003f, 0.0002f),
                        new Vector2(0.0042f, 0.0014f), new Vector2(0.0042f, 0.0046f), new Vector2(0.003f, 0.0058f), new Vector2(0f, 0.006f));
                }

                string name = i == 0 ? "BladeA" : "BladeB";
                ModelBuilder.AddTo(tool, name, new Vector3(0f, side * 0.0012f, 0.035f), PathOf(tool, "_" + name), b);
            }

            return tool;
        }

        /// <summary>Dark wood with a golden spiral and a glowing star, 13 cm long.</summary>
        public static Transform AddWand(Transform tool, Material wood, Material gold, Material glow)
        {
            var b = new ModelBuilder();
            b.Turned(wood, new Vector3(0f, 0f, -0.034f), Along, 16, new Vector2(0f, 0f), new Vector2(0.0052f, 0.001f), new Vector2(0.0056f, 0.02f),
                new Vector2(0.0044f, 0.07f), new Vector2(0.0032f, 0.14f));
            b.Turned(gold, new Vector3(0f, 0f, -0.037f), Along, 20, GrinderSetup.Ball(0.0078f));
            foreach (float z in new[] { 0.026f, 0.094f })
            {
                b.Turned(gold, new Vector3(0f, 0f, z), Along, 20, new Vector2(0.003f, 0f), new Vector2(0.0062f, 0.001f), new Vector2(0.0062f, 0.0035f),
                    new Vector2(0.003f, 0.0045f));
            }

            const int Points = 60;
            var spiral = new Vector3[Points];
            for (int i = 0; i < Points; i++)
            {
                float t = i / (Points - 1f);
                float angle = t * Mathf.PI * 8f;
                float radius = Mathf.Lerp(0.0052f, 0.0038f, t);
                spiral[i] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, Mathf.Lerp(0.03f, 0.094f, t));
            }

            b.Tube(gold, 0.0009f, false, spiral);
            MachineParts.AddStar(b, glow, new Vector3(0f, 0f, 0.111f), Along, 0.019f);
            return Show(tool, b);
        }

        private static Transform Show(Transform tool, ModelBuilder model)
        {
            ModelBuilder.AddTo(tool, "Model", Vector3.zero, PathOf(tool, string.Empty), model);
            return tool;
        }

        private static string PathOf(Transform tool, string part)
        {
            SetupUtility.CreateFolder(Folder);
            return $"{Folder}/{tool.name}{part}.asset";
        }

        private static Vector3[] Ring(Vector3 middle, float width, float length, float angle)
        {
            var points = new Vector3[30];
            for (int i = 0; i < points.Length; i++)
            {
                float turn = i * 2f * Mathf.PI / points.Length;
                points[i] = middle + Quaternion.Euler(0f, angle, 0f) * new Vector3(Mathf.Cos(turn) * width, 0f, Mathf.Sin(turn) * length);
            }

            return points;
        }
    }
}
