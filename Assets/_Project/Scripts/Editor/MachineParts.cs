using System.Collections.Generic;
using UnityEngine;

namespace Noel.Editor
{
    /// <summary>What the machines of the factory have in common: the snowy sign with its bulbs, icicles, cogs and pipes.</summary>
    internal static class MachineParts
    {
        /// <summary>A green sign in a golden arch, 0.94 m wide. The place is the middle of its lower edge; texts go 0.1 m in front of it.</summary>
        public static void AddSign(ModelBuilder b, Vector3 place, Material frame, Material face, Material snow)
        {
            b.Band(frame, place, Arch(0.47f, 0.44f), Line(0.47f), 0.14f, 0.03f)
                .Band(face, place + Vector3.forward * 0.04f, Arch(0.4f, 0.37f), Line(0.4f), 0.1f, 0.02f)
                .Band(snow, place, Arch(0.49f, 0.49f, 0.12f), Arch(0.468f, 0.455f, 0.12f, 0.02f), 0.2f, 0.028f);
            AddStar(b, frame, place + Vector3.up * 0.56f, Quaternion.identity, 0.13f);
        }

        /// <summary>The bulbs around such a sign. Returns how many there are, so a row can go on after them.</summary>
        public static int AddSignBulbs(ModelBuilder b, Vector3 place, Material material, int group, int groups)
        {
            const int Count = 15;
            for (int i = 0; i < Count; i++)
            {
                float angle = Mathf.PI * Mathf.Lerp(0.97f, 0.03f, i / (Count - 1f));
                if (i % groups == group)
                    AddBulb(b, material, place + new Vector3(Mathf.Cos(angle) * 0.435f, Mathf.Sin(angle) * 0.405f + 0.02f, 0.068f));
            }

            return Count;
        }

        /// <summary>Looks along Z.</summary>
        public static void AddBulb(ModelBuilder b, Material material, Vector3 place) =>
            b.Turned(material, place, Quaternion.Euler(90f, 0f, 0f), 12, new Vector2(0.018f, 0f), new Vector2(0.021f, 0.008f),
                new Vector2(0.018f, 0.02f), new Vector2(0.01f, 0.028f), new Vector2(0f, 0.031f));

        /// <summary>Five arms in the XY plane of the turn, one of them along Y.</summary>
        public static void AddStar(ModelBuilder b, Material material, Vector3 place, Quaternion turn, float radius)
        {
            for (int arm = 0; arm < 5; arm++)
            {
                b.Turned(material, place, turn * Quaternion.Euler(0f, 0f, arm * 72f), 4, new Vector2(0f, 0f),
                    new Vector2(radius * 0.224f, radius * 0.31f), new Vector2(0f, radius));
            }
        }

        /// <summary>Snow that hangs over an edge of this half width in drops.</summary>
        public static void AddSnowEdge(ModelBuilder b, Material snow, Vector3 place, float halfWidth)
        {
            const int Count = 61;
            var upper = new Vector2[Count];
            var lower = new Vector2[Count];
            for (int i = 0; i < Count; i++)
            {
                float x = Mathf.Lerp(-halfWidth, halfWidth, i / (Count - 1f));
                upper[i] = new Vector2(x, 0.035f);
                lower[i] = new Vector2(x, -0.015f - 0.07f * Mathf.Abs(Mathf.Sin(i * 0.47f)) * (0.6f + 0.4f * Mathf.Sin(i * 0.8f)));
            }

            b.Band(snow, place, upper, lower, 0.06f, 0.02f);
        }

        /// <summary>A pole with a golden foot and head; the place is its foot.</summary>
        public static void AddCandyPost(ModelBuilder b, Material red, Material white, Material brass, Vector3 place, float radius, float height)
        {
            float cap = radius * 1.8f;
            b.CandyPole(red, white, place + Vector3.up * (cap * 0.6f), Quaternion.identity, radius, height - cap * 1.2f, Mathf.RoundToInt(height / radius));
            foreach (float y in new[] { 0f, height - cap })
            {
                b.Turned(brass, place + Vector3.up * y, Quaternion.identity, 20, new Vector2(0f, 0f), new Vector2(radius * 1.25f, 0f),
                    new Vector2(radius * 1.5f, cap * 0.23f), new Vector2(radius * 1.5f, cap * 0.77f), new Vector2(radius * 1.25f, cap), new Vector2(0f, cap));
            }
        }

        /// <summary>Turns around Z and looks along it.</summary>
        public static ModelBuilder CreateCog(Material body, Material hub, float radius, int teeth)
        {
            float thickness = radius * 0.3f;
            Quaternion lying = Quaternion.Euler(90f, 0f, 0f);
            var b = new ModelBuilder();
            b.Turned(body, Vector3.zero, lying, 36, new Vector2(0f, 0f), new Vector2(radius * 0.82f, 0f), new Vector2(radius * 0.84f, thickness * 0.15f),
                new Vector2(radius * 0.84f, thickness * 0.85f), new Vector2(radius * 0.82f, thickness), new Vector2(radius * 0.64f, thickness),
                new Vector2(radius * 0.6f, thickness * 0.55f), new Vector2(radius * 0.3f, thickness * 0.55f));
            b.Turned(hub, Vector3.zero, lying, 24, new Vector2(radius * 0.3f, thickness * 0.4f), new Vector2(radius * 0.3f, thickness * 1.1f),
                new Vector2(radius * 0.24f, thickness * 1.3f), new Vector2(radius * 0.1f, thickness * 1.4f), new Vector2(0f, thickness * 1.4f));
            for (int i = 0; i < teeth; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, 0f, i * 360f / teeth);
                b.Box(body, turn * new Vector3(0f, radius * 0.9f, thickness * 0.5f), new Vector3(radius * 0.26f, radius * 0.2f, thickness * 0.9f),
                    radius * 0.04f, turn, 1);
            }

            // Spokes, so one can see that it turns.
            for (int i = 0; i < 5; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, 0f, i * 72f);
                b.Box(hub, turn * new Vector3(0f, radius * 0.45f, thickness * 0.65f), new Vector3(radius * 0.1f, radius * 0.4f, thickness * 0.4f), radius * 0.04f, turn, 1);
            }

            return b;
        }

        /// <summary>A path with round corners for a pipe.</summary>
        public static Vector3[] Bend(float radius, params Vector3[] corners)
        {
            const int Steps = 6;
            var path = new List<Vector3> { corners[0] };
            for (int i = 1; i < corners.Length - 1; i++)
            {
                Vector3 from = corners[i] + (corners[i - 1] - corners[i]).normalized * radius;
                Vector3 to = corners[i] + (corners[i + 1] - corners[i]).normalized * radius;
                for (int s = 0; s <= Steps; s++)
                {
                    float t = s / (float)Steps;
                    path.Add(Vector3.Lerp(Vector3.Lerp(from, corners[i], t), Vector3.Lerp(corners[i], to, t), t));
                }
            }

            path.Add(corners[corners.Length - 1]);
            return path.ToArray();
        }

        /// <summary>From left to right over the sign; part is cut off at both ends and the edge hangs down in drops.</summary>
        private static Vector2[] Arch(float width, float height, float part = 0f, float drops = 0f)
        {
            const int Count = 49;
            var points = new Vector2[Count];
            for (int i = 0; i < Count; i++)
            {
                float angle = Mathf.PI * Mathf.Lerp(1f - part, part, i / (Count - 1f));
                float drop = drops * Mathf.Abs(Mathf.Sin(i * 0.55f)) * (0.6f + 0.4f * Mathf.Sin(i * 0.9f));
                points[i] = new Vector2(Mathf.Cos(angle) * (width - drop), Mathf.Sin(angle) * (height - drop));
            }

            return points;
        }

        /// <summary>The lower edge of such an arch.</summary>
        private static Vector2[] Line(float width)
        {
            Vector2[] points = Arch(width, 0f);
            for (int i = 0; i < points.Length; i++)
                points[i].y = -0.02f;
            return points;
        }
    }
}
