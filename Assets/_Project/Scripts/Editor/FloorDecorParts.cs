using UnityEngine;
using static Noel.Editor.FloorDecorSetup;

namespace Noel.Editor
{
    /// <summary>The things that stand around on the floors. Places are on the ground unless they say otherwise.</summary>
    internal static class FloorDecorParts
    {
        public static void AddTrunk(ModelBuilder b, Vector3 place, Vector3 size, float yaw, Material color)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            float lid = size.y * 0.22f;
            b.Box(color, place + Vector3.up * (size.y / 2f), size, 0.04f, turn);
            b.Box(color, place + Vector3.up * (size.y + lid / 2f), new Vector3(size.x * 1.03f, lid, size.z * 1.03f), lid * 0.45f, turn);
            foreach (float x in new[] { -0.32f, 0.32f })
            {
                b.Box(Brass, place + turn * new Vector3(x * size.x, (size.y + lid) / 2f, 0f),
                    new Vector3(0.08f, size.y + lid + 0.02f, size.z * 1.06f), 0.02f, turn);
            }

            b.Box(Brass, place + turn * new Vector3(0f, size.y * 0.92f, size.z * 0.53f), new Vector3(0.16f, 0.2f, 0.05f), 0.02f, turn);
        }

        public static void AddBarrel(ModelBuilder b, Vector3 place)
        {
            b.Turned(LightWood, place, Quaternion.identity, 24, new Vector2(0f, 0f), new Vector2(0.31f, 0f), new Vector2(0.37f, 0.25f), new Vector2(0.39f, 0.52f),
                new Vector2(0.37f, 0.8f), new Vector2(0.31f, 1.05f), new Vector2(0.28f, 1.05f), new Vector2(0.28f, 1.02f), new Vector2(0f, 1.02f));
            foreach (float y in new[] { 0.12f, 0.36f, 0.63f, 0.87f })
            {
                float radius = 0.41f - Mathf.Abs(y + 0.03f - 0.52f) * 0.13f;
                b.Turned(Iron, place + Vector3.up * y, Quaternion.identity, 24, new Vector2(radius - 0.05f, 0f), new Vector2(radius, 0f),
                    new Vector2(radius, 0.06f), new Vector2(radius - 0.05f, 0.06f));
            }
        }

        /// <summary>Hangs upside down at a wall that looks along Z.</summary>
        public static void AddHammer(ModelBuilder b, Vector3 place, float scale)
        {
            b.Turned(Wood, place, Quaternion.identity, 12, new Vector2(0f, 0f), new Vector2(0.026f, 0f), new Vector2(0.02f, 0.3f * scale),
                new Vector2(0.02f, 0.6f * scale), new Vector2(0f, 0.6f * scale));
            b.Box(Steel, place + Vector3.up * (0.6f * scale), new Vector3(0.28f, 0.1f, 0.09f) * scale, 0.015f);
        }

        public static void AddSaw(ModelBuilder b, Vector3 place)
        {
            Vector2[] upper = { new Vector2(-0.35f, 0.16f), new Vector2(0.4f, 0.08f) };
            Vector2[] lower = { new Vector2(-0.35f, -0.12f), new Vector2(0.4f, -0.02f) };
            b.Band(Steel, place, upper, lower, 0.016f, 0.004f);
            b.Box(Red, place + new Vector3(-0.42f, 0.02f, 0f), new Vector3(0.2f, 0.3f, 0.05f), 0.022f);
        }

        public static void AddPaintPot(ModelBuilder b, Vector3 place, Material color)
        {
            b.Turned(Steel, place, Quaternion.identity, 20, new Vector2(0f, 0f), new Vector2(0.08f, 0f), new Vector2(0.08f, 0.15f),
                new Vector2(0.072f, 0.15f), new Vector2(0.072f, 0.13f));
            b.Turned(color, place + Vector3.up * 0.13f, Quaternion.identity, 20, new Vector2(0.075f, 0f), new Vector2(0f, 0.004f));
        }

        public static void AddCrystals(ModelBuilder b, Material ice, Vector3 place, float scale)
        {
            (float X, float Z, float Height, float Lean, float Yaw)[] crystals =
            {
                (0f, 0f, 2.1f, 4f, 0f), (-0.32f, 0.08f, 1.4f, 16f, 270f), (0.34f, 0.05f, 1.55f, 15f, 90f),
                (0.1f, 0.22f, 0.95f, 14f, 10f), (-0.2f, -0.2f, 1.2f, 8f, 170f)
            };
            foreach (var crystal in crystals)
            {
                float height = crystal.Height * scale;
                float radius = height * 0.12f;
                Quaternion turn = Quaternion.Euler(0f, crystal.Yaw, 0f) * Quaternion.Euler(crystal.Lean, 0f, 0f);
                b.Turned(ice, place + new Vector3(crystal.X, 0f, crystal.Z) * scale, turn, 6,
                    new Vector2(radius * 0.8f, 0f), new Vector2(radius, height * 0.7f), new Vector2(0f, height));
            }
        }

        public static void AddSnowHeap(ModelBuilder b, Vector3 place, float radius, float height)
        {
            var profile = new Vector2[8];
            for (int i = 0; i < profile.Length; i++)
            {
                float angle = i / (profile.Length - 1f) * Mathf.PI / 2f;
                profile[i] = new Vector2(radius * Mathf.Cos(angle), height * Mathf.Sin(angle));
            }

            b.Turned(Snow, place, Quaternion.identity, 24, profile);
        }

        /// <summary>The door of its furnace looks along Z.</summary>
        public static void AddBoiler(ModelBuilder b, Material body, Material fire, Vector3 place, float height)
        {
            const float R = 0.6f;
            b.Turned(body, place, Quaternion.identity, 32, new Vector2(0f, 0.1f), new Vector2(R, 0.1f), new Vector2(R, height - 0.4f),
                new Vector2(R * 0.92f, height - 0.2f), new Vector2(R * 0.65f, height - 0.05f), new Vector2(0.12f, height), new Vector2(0f, height));
            b.Turned(Dark, place, Quaternion.identity, 32, new Vector2(0f, 0f), new Vector2(R + 0.05f, 0f), new Vector2(R + 0.05f, 0.14f), new Vector2(R, 0.14f));
            foreach (float y in new[] { 1.25f, height - 0.45f })
            {
                b.Turned(Brass, place + Vector3.up * y, Quaternion.identity, 32, new Vector2(R - 0.01f, 0f), new Vector2(R + 0.03f, 0.01f),
                    new Vector2(R + 0.03f, 0.08f), new Vector2(R - 0.01f, 0.09f));
            }

            b.Box(Dark, place + new Vector3(0f, 0.68f, R - 0.02f), new Vector3(0.72f, 0.62f, 0.12f), 0.04f)
                .Box(fire, place + new Vector3(0f, 0.68f, R + 0.02f), new Vector3(0.54f, 0.42f, 0.06f), 0.02f);
            for (int i = -2; i <= 2; i++)
                b.Box(Dark, place + new Vector3(i * 0.11f, 0.68f, R + 0.055f), new Vector3(0.035f, 0.46f, 0.03f), 0.01f, null, 1);
            AddGauge(b, place + new Vector3(0f, 1.75f, R - 0.04f));
        }

        public static void AddPipe(ModelBuilder b, Material material, params Vector3[] corners)
        {
            b.Tube(material, 0.1f, false, MachineParts.Bend(0.22f, corners));
            for (int i = 0; i < corners.Length - 1; i++)
            {
                Vector3 along = corners[i + 1] - corners[i];
                if (along.magnitude < 1.5f)
                    continue;

                b.Turned(Iron, (corners[i] + corners[i + 1]) / 2f, Quaternion.FromToRotation(Vector3.up, along), 20, new Vector2(0.09f, 0f),
                    new Vector2(0.15f, 0f), new Vector2(0.15f, 0.08f), new Vector2(0.09f, 0.08f));
            }
        }

        /// <summary>At a wall that looks along Z.</summary>
        public static void AddGauge(ModelBuilder b, Vector3 place)
        {
            Quaternion turn = Quaternion.Euler(90f, 0f, 0f);
            b.Turned(Brass, place, turn, 28, new Vector2(0.17f, 0f), new Vector2(0.19f, 0.03f), new Vector2(0.17f, 0.07f),
                new Vector2(0.15f, 0.07f), new Vector2(0.15f, 0.045f));
            b.Turned(Snow, place, turn, 28, new Vector2(0.16f, 0.045f), new Vector2(0f, 0.046f));
            b.Box(Red, place + new Vector3(-0.03f, 0.035f, 0.055f), new Vector3(0.016f, 0.13f, 0.01f), 0.004f, Quaternion.Euler(0f, 0f, 40f), 1);
        }

        /// <summary>In front of a pipe, looks along Z.</summary>
        public static void AddValve(ModelBuilder b, Vector3 place)
        {
            const int Count = 24;
            var ring = new Vector3[Count];
            for (int i = 0; i < Count; i++)
                ring[i] = place + Quaternion.Euler(0f, 0f, i * 360f / Count) * new Vector3(0.17f, 0f, 0f);
            b.Tube(Red, 0.024f, true, ring);
            for (int i = 0; i < 2; i++)
                b.Box(Red, place, new Vector3(0.34f, 0.035f, 0.03f), 0.01f, Quaternion.Euler(0f, 0f, i * 90f), 1);
            b.Turned(Iron, place + Vector3.back * 0.15f, Quaternion.Euler(90f, 0f, 0f), 12, new Vector2(0.035f, 0f), new Vector2(0.035f, 0.17f), new Vector2(0f, 0.17f));
        }

        public static void AddCoalBox(ModelBuilder b, Vector3 place)
        {
            b.Box(Wood, place + new Vector3(0f, 0.4f, 0.46f), new Vector3(1.9f, 0.8f, 0.07f), 0.02f)
                .Box(Wood, place + new Vector3(0f, 0.4f, -0.46f), new Vector3(1.9f, 0.8f, 0.07f), 0.02f)
                .Box(Wood, place + new Vector3(-0.93f, 0.4f, 0f), new Vector3(0.07f, 0.8f, 0.95f), 0.02f)
                .Box(Wood, place + new Vector3(0.93f, 0.4f, 0f), new Vector3(0.07f, 0.8f, 0.95f), 0.02f)
                .Box(Dark, place + new Vector3(0f, 0.36f, 0f), new Vector3(1.84f, 0.6f, 0.88f), 0.02f);
            for (int i = 0; i < 40; i++)
            {
                float x = -0.76f + i % 8 * 0.217f;
                float z = -0.32f + i / 8 * 0.16f;
                float y = 0.68f + 0.2f * (1f - Mathf.Abs(x)) * (1f - Mathf.Abs(z) * 2f);
                b.Box(Dark, place + new Vector3(x, y, z), Vector3.one * (0.19f + i * 5 % 4 * 0.025f), 0.035f, Quaternion.Euler(i * 47f, i * 83f, i * 29f), 1);
            }
        }
    }
}
