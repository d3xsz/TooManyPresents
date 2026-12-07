using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.SetupUtility;
using Object = UnityEngine.Object;

namespace Noel.Editor
{
    /// <summary>
    /// Every wrapping paper and ribbon of the game. The papers are matt and calm like the models of the
    /// Poly Christmas pack: one colour with a lighter pattern, some without any.
    /// </summary>
    internal static class GiftPapers
    {
        private const string Folder = "Assets/_Project/Art/Patterns";
        private const int Size = 256;
        private const int Samples = 3;

        // The pattern is white, the rest of the paper a little darker.
        private const float Ground = 0.76f;

        private static readonly (string Name, string Pattern, string Color)[] Papers =
        {
            // Attic
            ("Red", "Snow", "C8403C"), ("Green", "Trees", "4F9450"), ("Cream", "Stripes", "F0DDB4"), ("Blue", "Plain", "5078B4"),
            ("Pink", "Dots", "DE8B92"), ("Teal", "Checks", "4C9A96"), ("Purple", "Stars", "8560B0"),
            // Workshop
            ("Orange", "Stripes", "E08A48"), ("Lime", "Plain", "93B154"), ("Yellow", "Checks", "EBC25C"), ("Sky", "Stars", "7FB2D8"),
            // Ice cellar
            ("Ice", "Snow", "B4D6E8"), ("Silver", "Plain", "BCC5D0"), ("Navy", "Stars", "44598C"), ("Mint", "Trees", "9BD3BE"),
            // Boiler room
            ("Ember", "Stripes", "CB5732"), ("Coal", "Dots", "5C5254"), ("Copper", "Plain", "BB7F58"), ("Wine", "Checks", "8C3743"),
            // Ground floor
            ("Royal", "Stars", "64479A"), ("Ruby", "Plain", "B5303E"), ("Emerald", "Snow", "2F7F5B"), ("Pearl", "Dots", "F1E8DA"),
            // Boxes with rules of their own
            ("Powder", "Stripes", "4A4248"), ("Vault", "Plain", "566577"), ("Runner", "Plain", "E8743A")
        };

        private static readonly (string Name, string Color)[] Ribbons =
        {
            ("Gold", "E9BE4A"), ("Red", "C43936"), ("White", "F4EFE4")
        };

        /// <summary>Creates what is missing and gives everything the colours and patterns from above.</summary>
        public static void Build()
        {
            CreateFolder(Folder);
            foreach (string pattern in new[] { "Plain", "Dots", "Stripes", "Checks", "Stars", "Snow", "Trees" })
                DrawPattern(pattern);

            foreach ((string name, string pattern, string color) in Papers)
                SetUp("Wrap_" + name, color, AssetDatabase.LoadAssetAtPath<Texture2D>(PathOf(pattern)), 0.12f);
            foreach ((string name, string color) in Ribbons)
                SetUp("Ribbon_" + name, color, null, 0.3f);
        }

        private static void SetUp(string name, string html, Texture2D pattern, float smoothness)
        {
            Material material = GetOrCreateMaterial(name, "Universal Render Pipeline/Lit", _ => { });
            ColorUtility.TryParseHtmlString("#" + html, out Color color);
            material.SetColor("_BaseColor", color);
            material.SetTexture("_BaseMap", pattern);
            material.SetFloat("_Smoothness", smoothness);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
        }

        private static string PathOf(string pattern) => $"{Folder}/{pattern}.png";

        private static void DrawPattern(string name)
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGB24, false);
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float sum = 0f;
                    for (int i = 0; i < Samples * Samples; i++)
                    {
                        sum += Pattern(name, (x + (i % Samples + 0.5f) / Samples) / Size,
                            (y + (i / Samples + 0.5f) / Samples) / Size);
                    }

                    texture.SetPixel(x, y, Color.white * Mathf.Lerp(Ground, 1f, sum / (Samples * Samples)));
                }
            }

            File.WriteAllBytes(PathOf(name), texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(PathOf(name));
        }

        /// <summary>How light the paper is, from 0 to 1. Every pattern goes on without a seam.</summary>
        private static float Pattern(string name, float x, float y)
        {
            switch (name)
            {
                case "Dots":
                    return Motifs(x, y, 4, (p, _) => p.magnitude < 0.16f);
                case "Stars":
                    return Motifs(x, y, 3, IsStar);
                case "Snow":
                    return Motifs(x, y, 2, IsFlake);
                case "Trees":
                    return Motifs(x, y, 3, IsTree);
                case "Stripes":
                    // A wide stripe and a thin one next to it.
                    float stripe = Mathf.Repeat((x + y) * 3f, 1f);
                    return stripe < 0.36f || stripe > 0.6f && stripe < 0.68f ? 1f : 0f;
                case "Checks":
                    return ((Mathf.Repeat(x * 4f, 1f) < 0.5f ? 1f : 0f) + (Mathf.Repeat(y * 4f, 1f) < 0.5f ? 1f : 0f)) * 0.5f;
                default:
                    return 0.6f;
            }
        }

        /// <summary>The same little picture again and again, every other column half a step higher.</summary>
        private static float Motifs(float x, float y, int count, Func<Vector2, bool, bool> isInside)
        {
            // Half columns, so an even number of them fits into every pattern.
            float u = x * count * 2f;
            int column = Mathf.FloorToInt(u);
            float v = y * count + (column % 2 == 0 ? 0f : 0.5f);
            var point = new Vector2((u - column - 0.5f) * 0.5f, Mathf.Repeat(v, 1f) - 0.5f);
            return isInside(point * 1.6f, column % 2 == 0) ? 1f : 0f;
        }

        private static bool IsStar(Vector2 point, bool isLarge)
        {
            float size = isLarge ? 0.3f : 0.17f;
            float angle = Mathf.Repeat(Mathf.Atan2(point.x, point.y), Mathf.PI * 0.4f);
            float fromTip = Mathf.Abs(angle - Mathf.PI * 0.2f);
            float radius = point.magnitude;

            // The edge between an inner and an outer corner is a straight line.
            var inner = new Vector2(0.45f, 0f);
            var outer = new Vector2(Mathf.Cos(Mathf.PI * 0.2f), Mathf.Sin(Mathf.PI * 0.2f));
            var p = new Vector2(Mathf.Cos(fromTip), Mathf.Sin(fromTip)) * (radius / size);
            Vector2 edge = outer - inner;
            return edge.x * (p.y - inner.y) - edge.y * (p.x - inner.x) >= 0f;
        }

        private static bool IsFlake(Vector2 point, bool isLarge)
        {
            float size = isLarge ? 0.36f : 0.2f;
            float radius = point.magnitude;
            float angle = Mathf.Repeat(Mathf.Atan2(point.x, point.y) + Mathf.PI / 6f, Mathf.PI / 3f) - Mathf.PI / 6f;
            float along = radius * Mathf.Cos(angle) / size;
            float across = Mathf.Abs(radius * Mathf.Sin(angle)) / size;
            bool isArm = along < 1f && across < 0.07f;
            bool isBranch = across < 0.32f && Mathf.Abs(along - 0.5f - across * 0.8f) < 0.09f;
            return isArm || isBranch;
        }

        private static bool IsTree(Vector2 point, bool isLarge)
        {
            Vector2 p = point / (isLarge ? 0.36f : 0.24f);
            float x = Mathf.Abs(p.x);
            bool isTrunk = x < 0.12f && p.y > -1f && p.y < -0.6f;
            bool isTop = p.y > 0.15f && x < (1f - p.y) * 0.5f;
            bool isBottom = p.y > -0.65f && p.y <= 0.15f && x < (0.5f - p.y) * 0.55f;
            return isTrunk || isTop || isBottom;
        }
    }
}
