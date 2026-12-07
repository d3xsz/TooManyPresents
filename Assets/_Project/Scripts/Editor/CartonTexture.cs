using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Noel.Editor
{
    /// <summary>Paints the one texture all parts of the carton share, its normal map and the light.</summary>
    internal static class CartonTexture
    {
        internal const int AtlasSize = 1024;

        // Parts of the atlas.
        internal static readonly Rect Side = new Rect(0f, 0.5f, 0.5f, 0.5f);
        internal static readonly Rect Flap = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
        internal static readonly Rect Lining = new Rect(0f, 0f, 0.5f, 0.5f);
        internal static readonly Rect Crumple = new Rect(0.5f, 0f, 0.5f, 0.25f);
        internal static readonly Rect Tape = new Rect(0.5f, 0.25f, 0.5f, 0.125f);
        internal static readonly Rect Edge = new Rect(0.5f, 0.375f, 0.5f, 0.125f);

        private const string AtlasPath = CartonSetup.Folder + "/Carton.png";
        private const string NormalPath = CartonSetup.Folder + "/Carton_Normal.png";
        private const string LightPath = CartonSetup.Folder + "/CartonLight.png";
        private const float NormalStrength = 3f;

        private static readonly Color Card = new Color(0.80f, 0.59f, 0.38f);
        private static readonly Color WornCard = new Color(0.90f, 0.76f, 0.58f);
        private static readonly Color Ink = new Color(0.66f, 0.13f, 0.10f);

        public static (Texture2D Color, Texture2D Normal) CreateAtlas()
        {
            var color = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGB24, false);
            var normal = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGB24, false);
            var heights = new float[AtlasSize, AtlasSize];
            for (int y = 0; y < AtlasSize; y++)
            {
                for (int x = 0; x < AtlasSize; x++)
                {
                    color.SetPixel(x, y, Paint(new Vector2((x + 0.5f) / AtlasSize, (y + 0.5f) / AtlasSize), out float height));
                    heights[x, y] = height;
                }
            }

            for (int y = 0; y < AtlasSize; y++)
            {
                for (int x = 0; x < AtlasSize; x++)
                {
                    float slopeX = heights[Mathf.Min(x + 1, AtlasSize - 1), y] - heights[Mathf.Max(x - 1, 0), y];
                    float slopeY = heights[x, Mathf.Min(y + 1, AtlasSize - 1)] - heights[x, Mathf.Max(y - 1, 0)];
                    Vector3 direction = new Vector3(-slopeX * NormalStrength, -slopeY * NormalStrength, 1f).normalized;
                    normal.SetPixel(x, y, new Color(direction.x * 0.5f + 0.5f, direction.y * 0.5f + 0.5f, direction.z * 0.5f + 0.5f));
                }
            }

            return (Save(color, AtlasPath, importer => importer.anisoLevel = 4),
                Save(normal, NormalPath, importer => importer.textureType = TextureImporterType.NormalMap));
        }

        /// <summary>Bright just above the lower end, gone at the top and at the sides.</summary>
        public static Texture2D CreateLight()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float up = y / (size - 1f);
                    float across = Mathf.Abs(x / (size - 1f) - 0.5f) * 2f;
                    float alpha = (1f - up) * (1f - up) * Mathf.SmoothStep(1f, 0f, across) * Mathf.SmoothStep(0f, 1f, up * 5f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            return Save(texture, LightPath, importer => importer.wrapMode = TextureWrapMode.Clamp);
        }

        private static Texture2D Save(Texture2D texture, string path, Action<TextureImporter> setUp)
        {
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            setUp(importer);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Color Paint(Vector2 point, out float height)
        {
            if (Side.Contains(point))
                return PaintSide(Local(Side, point), out height);
            if (Flap.Contains(point))
                return PaintFlap(Local(Flap, point), out height);
            if (Lining.Contains(point))
                return PaintLining(Local(Lining, point), out height);
            if (Crumple.Contains(point))
                return PaintCrumple(Local(Crumple, point), out height);

            return Tape.Contains(point)
                ? PaintTape(Local(Tape, point), out height)
                : PaintEdge(Local(Edge, point), out height);
        }

        private static Vector2 Local(Rect part, Vector2 point) => Rect.PointToNormalized(part, point);

        private static float Noise(float x, float y) => Mathf.PerlinNoise(x + 31.7f, y + 12.3f);

        /// <summary>Brown paper with fibres, over the soft ridges of the corrugated inside.</summary>
        private static Color Kraft(float x, float y, out float height)
        {
            float ridge = Mathf.Sin(x * 2f * Mathf.PI * 34f) * 0.5f + 0.5f;
            float fibre = Noise(x * 34f, y * 210f) * 0.6f + Noise(x * 190f, y * 28f) * 0.4f;
            float stain = Noise(x * 3.1f, y * 3.1f);
            float speck = Noise(x * 130f, y * 130f) > 0.82f ? 0.8f : 1f;
            height = ridge * 0.16f + fibre * 0.22f;
            return Card * ((0.84f + 0.16f * fibre) * (0.88f + 0.2f * stain) * (0.96f + 0.04f * ridge) * speck);
        }

        private static Color PaintSide(Vector2 p, out float height)
        {
            Color color = Kraft(p.x, p.y, out height);

            // Old red ink: a band at the bottom, a frame and a big snowflake.
            float frame = Mathf.Max(Mathf.Abs(p.x - 0.5f), Mathf.Abs(p.y - 0.55f));
            float ink = Mathf.Max(Band(p.y, 0.09f, 0.014f), Band(p.y, 0.055f, 0.006f));
            ink = Mathf.Max(ink, Mathf.Max(Band(frame, 0.33f, 0.006f), Snowflake(p.x - 0.5f, p.y - 0.55f, 0.25f)));
            ink *= 0.55f + 0.45f * Mathf.Clamp01(Noise(p.x * 22f, p.y * 22f) * 2.4f - 0.3f);
            color = Color.Lerp(color, Ink, ink * 0.88f);

            // Worn, lighter edges and a little dirt towards the bottom.
            float edge = Mathf.Min(Mathf.Min(p.x, 1f - p.x), Mathf.Min(p.y, 1f - p.y));
            float wear = Mathf.Clamp01(1f - edge / (0.008f + 0.018f * Noise(p.x * 14f, p.y * 14f)));
            return Color.Lerp(color, WornCard, wear * 0.7f) * Mathf.Lerp(0.78f, 1f, p.y * 4f);
        }

        private static Color PaintFlap(Vector2 p, out float height)
        {
            Color color = Kraft(p.y, p.x, out height);

            // The fold beside the hinge.
            float fold = Band(p.y, 0.035f, 0.012f);
            height -= fold * 0.5f;
            float edge = Mathf.Min(Mathf.Min(p.x, 1f - p.x), p.y);
            return Color.Lerp(color * (1f - fold * 0.25f), WornCard, Mathf.Clamp01(1f - edge / 0.012f) * 0.6f);
        }

        /// <summary>Red paper with snow dots. It gets dark towards the bottom of the box.</summary>
        private static Color PaintLining(Vector2 p, out float height)
        {
            const float dots = 7f;
            float crease = Noise(p.x * 7f, p.y * 7f);
            height = crease * 0.9f;
            float shift = Mathf.Floor(p.y * dots) % 2f * 0.5f;
            var offset = new Vector2(Mathf.Repeat(p.x * dots + shift, 1f) - 0.5f, Mathf.Repeat(p.y * dots, 1f) - 0.5f);
            float dot = Mathf.Clamp01((0.17f - offset.magnitude) * 18f);
            Color color = Color.Lerp(new Color(0.72f, 0.10f, 0.11f), new Color(0.97f, 0.91f, 0.80f), dot);
            float corner = Mathf.Min(p.x, 1f - p.x) * 7f;
            return color * ((0.82f + 0.3f * crease) * Mathf.Lerp(0.35f, 1f, p.y) * Mathf.Lerp(0.72f, 1f, corner));
        }

        private static Color PaintCrumple(Vector2 p, out float height)
        {
            // The folds of crumpled paper are where two soft shapes meet.
            float fold = Mathf.Abs(Noise(p.x * 9f, p.y * 9f) - Noise(p.x * 9f + 50f, p.y * 9f + 50f));
            height = Mathf.Clamp01(fold * 3f);
            float rim = Mathf.Min(Mathf.Min(p.x, 1f - p.x), Mathf.Min(p.y, 1f - p.y)) * 6f;
            return new Color(0.99f, 0.93f, 0.80f) * ((0.78f + 0.22f * height) * Mathf.Lerp(0.5f, 1f, rim));
        }

        private static Color PaintTape(Vector2 p, out float height)
        {
            height = Noise(p.x * 60f, p.y * 4f) * 0.15f;
            bool isRed = Mathf.Repeat((p.x + p.y * 0.15f) * 7f, 1f) < 0.5f;
            Color color = isRed ? new Color(0.75f, 0.12f, 0.12f) : new Color(0.95f, 0.90f, 0.80f);
            return color * (0.9f + 0.1f * Noise(p.x * 40f, p.y * 5f));
        }

        /// <summary>The wave between the two layers of cardboard, seen from the cut side.</summary>
        private static Color PaintEdge(Vector2 p, out float height)
        {
            float wave = 0.5f + Mathf.Sin(p.x * 2f * Mathf.PI * 26f) * 0.3f;
            height = Mathf.Max(Mathf.Clamp01(1f - Mathf.Abs(p.y - wave) / 0.14f), Mathf.Clamp01((Mathf.Abs(p.y - 0.5f) - 0.34f) * 12f));
            return Color.Lerp(new Color(0.36f, 0.24f, 0.14f), new Color(0.86f, 0.68f, 0.47f), height);
        }

        private static float Band(float value, float center, float halfWidth) =>
            Mathf.Clamp01((halfWidth - Mathf.Abs(value - center)) * 400f + 0.5f);

        private static float Snowflake(float x, float y, float radius)
        {
            // All six arms are the same one, folded onto each other.
            const float sixth = Mathf.PI / 3f;
            float angle = Mathf.Repeat(Mathf.Atan2(y, x) + sixth / 2f, sixth) - sixth / 2f;
            Vector2 point = new Vector2(Mathf.Cos(angle), Mathf.Abs(Mathf.Sin(angle))) * Mathf.Sqrt(x * x + y * y);
            float distance = DistanceToLine(point, Vector2.zero, new Vector2(radius, 0f));
            distance = Mathf.Min(distance, DistanceToLine(point, new Vector2(radius * 0.5f, 0f), new Vector2(radius * 0.74f, radius * 0.24f)));
            distance = Mathf.Min(distance, DistanceToLine(point, new Vector2(radius * 0.74f, 0f), new Vector2(radius * 0.92f, radius * 0.18f)));
            return Mathf.Clamp01((0.013f - distance) * 400f + 0.5f);
        }

        private static float DistanceToLine(Vector2 point, Vector2 from, Vector2 to)
        {
            Vector2 along = to - from;
            float t = Mathf.Clamp01(Vector2.Dot(point - from, along) / along.sqrMagnitude);
            return (point - from - along * t).magnitude;
        }
    }
}
