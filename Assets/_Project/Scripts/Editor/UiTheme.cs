using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using Object = UnityEngine.Object;

namespace Noel.Editor
{
    /// <summary>
    /// The look of all UI: dark green paper with golden frames, and Grandstander for every text. New UI gets it from UiSetupUtility; the menu command puts it on the existing prefabs.
    /// </summary>
    public static class UiTheme
    {
        internal const string PanelSprite = "Panel";
        internal const string BoxSprite = "Box";
        internal const string BarSprite = "Bar";
        internal const string RedPanelSprite = "PanelRed";
        internal const string BluePanelSprite = "PanelBlue";
        internal const string FrameSprite = "Frame";
        internal const string CardSprite = "Card";
        internal const string RingSprite = "Ring";
        internal const string TrackSprite = "BarTrack";
        internal const string FillSprite = "BarFill";

        private const string FontFolder = "Assets/_Project/Art/Fonts";
        private const string SpriteFolder = "Assets/_Project/Art/UI";
        private const string PrefabFolder = "Assets/_Project/Prefabs";

        private const string Letters =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
            "ÇĞİÖŞÜçğıöşüÂâÎîÛû×–—‘’“”•…";

        private static readonly Color PaperColor = new Color32(0x16, 0x3F, 0x32, 0xEE);
        private static readonly Color RedPaperColor = new Color32(0x6E, 0x1A, 0x1E, 0xF2);
        private static readonly Color BluePaperColor = new Color32(0x17, 0x3C, 0x5E, 0xEE);
        private static readonly Color GrooveColor = new Color32(0x07, 0x16, 0x11, 0xFF);
        private static readonly Color FrameLight = new Color32(0xF8, 0xDD, 0x8C, 0xFF);
        private static readonly Color FrameDark = new Color32(0xA8, 0x74, 0x26, 0xFF);
        private static readonly Color OutlineColor = new Color32(0x0C, 0x26, 0x1E, 0xFF);

        // The colours from before this look.
        private static readonly Color OldGold = new Color(1f, 0.8f, 0.25f);
        private static readonly Color OldCream = new Color(1f, 0.95f, 0.85f);
        private static readonly Color OldShop = new Color(0.13f, 0.06f, 0.05f, 0.94f);

        private static readonly string[] Prefabs = { "Hud", "Shop", "UpgradeNode", "GoldenHud", "Chimney", "Ending", "Grinder", "SlotMachine" };

        public static TMP_FontAsset TextFont => Load<TMP_FontAsset>($"{FontFolder}/Grandstander SDF.asset");

        internal static Sprite LoadSprite(string name) => Load<Sprite>($"{SpriteFolder}/{name}.png");

        /// <summary>With a dark edge, for texts that have no panel behind them.</summary>
        internal static void SetFont(TMP_Text text, TMP_FontAsset font, bool isOutlined)
        {
            text.font = font;
            text.fontSharedMaterial = isOutlined ? Load<Material>($"{FontFolder}/{font.name} Outline.mat") : font.material;

            // The font is heavy enough; a second bold would only blur it.
            text.fontStyle &= ~FontStyles.Bold;
        }

        internal static void SetSprite(Image image, string name)
        {
            image.sprite = LoadSprite(name);
            image.type = Image.Type.Sliced;
        }

        [MenuItem("Noel/Setup/Apply UI Theme")]
        public static void Apply()
        {
            CreateAssets();
            UiSetupUtility.OverwriteTexts(new[] { ("slot.title", "Noel\nŞansı"), ("grinder.sign", "Neşe\nÖğütücü") });
            foreach (string name in Prefabs)
            {
                using var scope = new PrefabUtility.EditPrefabContentsScope($"{PrefabFolder}/{name}.prefab");
                Transform root = scope.prefabContentsRoot.transform;
                foreach (Image image in root.GetComponentsInChildren<Image>(true))
                    Restyle(image);
                foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
                    Restyle(text, name);
                UiPolish.Apply(root.gameObject, name);
            }

            AssetDatabase.SaveAssets();
        }

        private static void CreateAssets()
        {
            CreateFolder(SpriteFolder);
            CreateFont("Grandstander-Bold.ttf", "Grandstander SDF");

            // Twice as big as on a 1080p screen. Corners that curve inwards, like on an old ticket.
            CreateSprite(PanelSprite, 96, 40, point => PaintPanel(point, PaperColor));
            CreateSprite(RedPanelSprite, 96, 40, point => PaintPanel(point, RedPaperColor));
            CreateSprite(BluePanelSprite, 96, 40, point => PaintPanel(point, BluePaperColor));
            CreateSprite(BoxSprite, 64, 24, point => new Color(1f, 1f, 1f, Cover(BoxDistance(point, 32f, 18f))));
            CreateSprite(BarSprite, 32, 14, point => new Color(1f, 1f, 1f, Cover(BoxDistance(point, 16f, 12f))));

            // The area of the upgrade tree: a thin golden edge around a dark hollow.
            CreateSprite(FrameSprite, 64, 28, point =>
            {
                float edge = BoxDistance(point, 32f, 22f);
                Color hollow = GrooveColor;
                hollow.a = Mathf.Lerp(0.75f, 0.5f, Mathf.Clamp01(-edge / 24f));
                Color color = Color.Lerp(hollow, Gilt(point.y / 32f), Cover(Mathf.Abs(edge + 3f) - 2f));
                color.a *= Cover(edge);
                return color;
            });

            // Grey, so that it takes any colour: light from above, dark lower edge.
            CreateSprite(CardSprite, 64, 26, point =>
            {
                float edge = BoxDistance(point, 32f, 20f);
                float shade = Mathf.Lerp(0.78f, 0.95f, Mathf.InverseLerp(-28f, 28f, point.y));
                float rim = Cover(Mathf.Abs(edge + 2f) - 1.5f);
                shade = Mathf.Lerp(shade, point.y > 0f ? 1f : 0.55f, rim * Mathf.Clamp01(Mathf.Abs(point.y) / 14f));
                return new Color(shade, shade, shade, Cover(edge));
            });
            CreateSprite(RingSprite, 64, 30, point => new Color(1f, 1f, 1f, Cover(Mathf.Abs(BoxDistance(point, 32f, 28f) + 4f) - 3f)));

            // Both stretch to the height of the bar; only the round ends keep their shape.
            CreateSprite(TrackSprite, 48, new Vector4(23f, 0f, 23f, 0f), point =>
            {
                float edge = BoxDistance(point, 24f, 24f);
                Color groove = Color.Lerp(GrooveColor, PaperColor, 0.6f * Mathf.InverseLerp(14f, -20f, point.y));
                groove.a = 1f;
                Color color = Color.Lerp(groove, Gilt(point.y / 24f), Cover(Mathf.Abs(edge + 2.5f) - 2f));
                color.a = Cover(edge);
                return color;
            });
            CreateSprite(FillSprite, 36, new Vector4(17f, 0f, 17f, 0f), point =>
            {
                float edge = BoxDistance(point, 18f, 18f);
                float shade = Mathf.Lerp(0.72f, 0.96f, Mathf.InverseLerp(-17f, 6f, point.y));
                float shine = Cover(Mathf.Abs(point.y - 8f) - 3f) * Cover(edge + 4f);
                shade = Mathf.Lerp(shade, 1f, shine);
                return new Color(shade, shade, shade, Cover(edge));
            });
        }

        private static Color PaintPanel(Vector2 point, Color paper)
        {
            float edge = TicketDistance(point, 48f, 18f);

            // A little darker towards the frame, as if the paper lay inside it.
            Color color = paper * Mathf.Lerp(0.68f, 1.08f, Mathf.Clamp01((-edge - 6f) / 30f));
            color.a = paper.a;
            Color gilt = Gilt(point.y / 48f);
            color = Color.Lerp(color, gilt, Cover(Mathf.Abs(edge + 4f) - 3f));
            color = Color.Lerp(color, gilt, 0.55f * Cover(Mathf.Abs(edge + 12f) - 0.8f));
            color.a *= Cover(edge);
            return color;
        }

        /// <summary>Gold that is lit from above; height goes from -1 to 1.</summary>
        private static Color Gilt(float height) => Color.Lerp(FrameDark, FrameLight, Mathf.Clamp01(height * 0.5f + 0.5f));

        private static void Restyle(Image image)
        {
            if (IsClose(image.color, OldShop))
                image.color = UiSetupUtility.ShopColor;
            if (image.sprite == null)
                return;

            switch (image.sprite.name)
            {
                case "Background":
                    SetSprite(image, PanelSprite);
                    image.color = Color.white;
                    break;
                case "UISprite":
                    SetSprite(image, BoxSprite);
                    break;
            }
        }

        private static void Restyle(TMP_Text text, string prefab)
        {
            bool isSign = text is TextMeshPro;
            SetFont(text, TextFont, !isSign && prefab != "Ending" && !HasPanel(text.transform));
            if (IsClose(text.color, OldGold))
                text.color = UiSetupUtility.Gold;
            else if (IsClose(text.color, OldCream))
                text.color = UiSetupUtility.Cream;
        }

        private static bool HasPanel(Transform text)
        {
            for (Transform parent = text.parent; parent != null; parent = parent.parent)
            {
                if (parent.TryGetComponent(out Image _))
                    return true;
            }

            return false;
        }

        private static bool IsClose(Color a, Color b) =>
            Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.02f;

        private static void CreateFont(string source, string name)
        {
            string path = $"{FontFolder}/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (asset == null)
            {
                // The padding leaves room for the outline.
                asset = TMP_FontAsset.CreateFontAsset(Load<Font>($"{FontFolder}/{source}"), 72, 9, GlyphRenderMode.SDFAA, 1024, 2048);
                asset.name = name;
                AssetDatabase.CreateAsset(asset, path);
                asset.material.name = name + " Material";
                asset.atlasTexture.name = name + " Atlas";
                AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
                AssetDatabase.AddObjectToAsset(asset.material, asset);
                if (!asset.TryAddCharacters(Letters, out string missing))
                    throw new InvalidOperationException($"{name} has no '{missing}'");

                asset.atlasPopulationMode = AtlasPopulationMode.Static;
                EditorUtility.SetDirty(asset);
                AssetDatabase.SaveAssets();
            }

            string outlinePath = $"{FontFolder}/{name} Outline.mat";
            var outline = AssetDatabase.LoadAssetAtPath<Material>(outlinePath);
            if (outline == null)
            {
                outline = new Material(asset.material);
                AssetDatabase.CreateAsset(outline, outlinePath);
            }

            outline.EnableKeyword("OUTLINE_ON");
            outline.SetColor(ShaderUtilities.ID_OutlineColor, OutlineColor);
            outline.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.3f);
            outline.SetFloat(ShaderUtilities.ID_FaceDilate, 0.28f);
            EditorUtility.SetDirty(outline);
        }

        /// <summary>The paint gets points with the middle at zero, in pixels.</summary>
        private static void CreateSprite(string name, int size, int border, Func<Vector2, Color> paint) =>
            CreateSprite(name, size, Vector4.one * border, paint);

        private static void CreateSprite(string name, int size, Vector4 border, Func<Vector2, Color> paint)
        {
            string path = $"{SpriteFolder}/{name}.png";
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                    texture.SetPixel(x, y, paint(new Vector2(x + 0.5f, y + 0.5f) - Vector2.one * (size * 0.5f)));
            }

            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 200f;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        /// <summary>From the edge of a square without its corners; negative inside.</summary>
        private static float TicketDistance(Vector2 point, float half, float notch)
        {
            var p = new Vector2(Mathf.Abs(point.x), Mathf.Abs(point.y));
            return Mathf.Max(Mathf.Max(p.x, p.y) - half, notch - (p - Vector2.one * half).magnitude);
        }

        private static float BoxDistance(Vector2 point, float half, float radius)
        {
            var p = new Vector2(Mathf.Abs(point.x), Mathf.Abs(point.y)) - Vector2.one * (half - radius);
            return Vector2.Max(p, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(p.x, p.y), 0f) - radius;
        }

        private static float Cover(float distance) => Mathf.Clamp01(0.5f - distance);

        private static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
                throw new InvalidOperationException($"{path} is missing; run Noel > Setup > Apply UI Theme");
            return asset;
        }
    }
}
