using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// The finer parts of the look: bars, coloured panels, and the plates of the upgrade tree.
    /// Works on new and on existing prefabs, and can run again at any time.
    /// </summary>
    internal static class UiPolish
    {
        private static readonly Color Berry = new Color32(0xE2, 0x4B, 0x43, 0xFF);
        private static readonly Color Honey = new Color32(0xFF, 0xC2, 0x3C, 0xFF);
        private static readonly Color Frost = new Color32(0x8F, 0xDB, 0xFF, 0xFF);
        private static readonly Color Plate = new Color(0f, 0f, 0f, 0.4f);

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);

        public static void Apply(GameObject root, string prefab)
        {
            switch (prefab)
            {
                case "Hud":
                    PolishHud(root.transform);
                    break;
                case "UpgradeNode":
                    PolishNode(root.transform);
                    break;
                case "Shop":
                    PolishShop(root.transform);
                    break;
            }
        }

        private static void PolishHud(Transform hud)
        {
            SetImage(hud.Find("Joy"), UiTheme.RedPanelSprite, Color.white);

            Transform gifts = hud.Find("GiftsLeft/Panel");
            PlaceLine(gifts.Find("Value"), 38f, 50f, -48f).fontSize = 46f;
            SetReferences(hud.Find("GiftsLeft").GetComponent<GiftsLeftCounter>(), ("_bar", AddBottomBar(gifts, 14f, 22f, Berry)));

            Transform bag = hud.Find("Bag");
            PlaceLine(bag.Find("Value"), 38f, 60f, -48f);
            SetReferences(bag.GetComponent<BagHud>(), ("_bar", AddBottomBar(bag, 14f, 24f, Honey)));

            // Runs out by itself, so it moves without the gliding of UiBar.
            Transform storm = hud.Find("Snowstorm/Panel");
            SetImage(storm, UiTheme.BluePanelSprite, Color.white);
            RectTransform track = GetRect(storm, "BarTrack", Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 16f), new Vector2(-48f, 26f));
            SetReferences(hud.Find("Snowstorm").GetComponent<SnowstormDisplay>(), ("_bar", FillBar(track, Frost).rectTransform));
        }

        private static void PolishNode(Transform node)
        {
            SetImage(node, UiTheme.CardSprite, node.GetComponent<Image>().color);
            SetImage(node.Find("Background"), UiTheme.CardSprite, Color.white);

            RectTransform selected = GetRect(node, "Selected", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(18f, 18f));
            SetImage(selected, UiTheme.RingSprite, Cream).enabled = false;
            selected.SetAsFirstSibling();

            RectTransform plate = GetRect(node, "CostPlate", TopLeft, TopRight, new Vector2(0f, -90f), new Vector2(-32f, 32f));
            SetImage(plate, UiTheme.BoxSprite, Plate);
            plate.SetSiblingIndex(2);
            UiBar bar = AddTopBar(node, 62f, 26f, -56f, Honey);
            bar.transform.SetSiblingIndex(3);

            PlaceLine(node.Find("Name"), 9f, 52f, -28f);
            TMP_Text level = PlaceLine(node.Find("Level"), 62f, 26f, -56f);
            UiTheme.SetFont(level, UiTheme.TextFont, true);
            PlaceLine(node.Find("Cost"), 90f, 32f, -40f);
            SetReferences(node.GetComponent<UpgradeNode>(), ("_selected", selected.GetComponent<Image>()), ("_bar", bar));
        }

        private static void PolishShop(Transform shop)
        {
            Transform panel = shop.Find("Panel");

            // Not see-through: the HUD behind it made the tree hard to read.
            panel.GetComponent<Image>().color = ShopColor;
            PlaceLine(panel.Find("Title"), 16f, 70f, -64f);

            RectTransform joyPlate = GetRect(panel, "JoyPlate", TopRight, TopRight, new Vector2(-32f, -12f), new Vector2(420f, 74f));
            SetImage(joyPlate, UiTheme.RedPanelSprite, Color.white);
            Transform joy = panel.Find("Joy");
            joyPlate.SetSiblingIndex(joy.GetSiblingIndex() < joyPlate.GetSiblingIndex() ? joy.GetSiblingIndex() : joy.GetSiblingIndex() - 1);
            GetRect(panel, "Joy", TopRight, TopRight, new Vector2(-52f, -12f), new Vector2(380f, 74f));
            FitOneLine(joy.GetComponent<TMP_Text>(), 44f, 26f);

            RectTransform tree = GetRect(panel, "Tree", Vector2.zero, Vector2.one, new Vector2(-250f, -18f), new Vector2(-564f, -150f));
            SetImage(tree, UiTheme.FrameSprite, Color.white).raycastTarget = true;
            tree.GetComponent<RectMask2D>().padding = Vector4.one * 4f;
            SetImage(tree.Find("Content/Lines/LinePrefab"), UiTheme.BarSprite, Color.white);

            var right = new Vector2(1f, 0.5f);
            RectTransform detail = GetRect(panel, "Detail", right, right, new Vector2(-32f, -18f), new Vector2(460f, 780f));
            RectTransform header = GetRect(detail, "Header", TopLeft, TopRight, new Vector2(0f, -22f), new Vector2(-44f, 98f));
            Image headerImage = SetImage(header, UiTheme.CardSprite, Color.white);
            header.SetSiblingIndex(0);
            RectTransform plate = GetRect(detail, "CostPlate", TopLeft, TopRight, new Vector2(0f, -656f), new Vector2(-44f, 98f));
            Image plateImage = SetImage(plate, UiTheme.CardSprite, Color.white);
            plate.SetSiblingIndex(1);
            UiBar bar = AddTopBar(detail, 136f, 34f, -56f, Honey);
            bar.transform.SetSiblingIndex(2);
            RectTransform divider = GetRect(detail, "Divider", TopLeft, TopRight, new Vector2(0f, -490f), new Vector2(-110f, 4f));
            SetImage(divider, UiTheme.BarSprite, new Color(Gold.r, Gold.g, Gold.b, 0.6f));

            PlaceLine(detail.Find("Name"), 28f, 86f, -72f).color = Cream;
            TMP_Text level = PlaceLine(detail.Find("Level"), 136f, 34f, -56f);
            UiTheme.SetFont(level, UiTheme.TextFont, true);
            PlaceLine(detail.Find("Description"), 190f, 288f, -56f);
            PlaceLine(detail.Find("Change"), 504f, 138f, -56f);
            PlaceLine(detail.Find("Cost"), 662f, 86f, -76f);

            var screen = shop.GetComponent<UpgradeTreePanel>();
            SetReferences(screen, ("_detailHeader", headerImage), ("_detailBar", bar), ("_detailPlate", plateImage));
            var serialized = new SerializedObject(screen);
            serialized.FindProperty("_lineWidth").floatValue = 10f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static UiBar AddBottomBar(Transform parent, float bottom, float height, Color color) =>
            AddBar(GetRect(parent, "BarTrack", Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, bottom), new Vector2(-48f, height)), color);

        private static UiBar AddTopBar(Transform parent, float top, float height, float width, Color color) =>
            AddBar(GetRect(parent, "BarTrack", TopLeft, TopRight, new Vector2(0f, -top), new Vector2(width, height)), color);

        private static UiBar AddBar(RectTransform track, Color color)
        {
            if (!track.TryGetComponent(out UiBar bar))
                bar = track.gameObject.AddComponent<UiBar>();
            bar.enabled = false;
            SetReferences(bar, ("_fill", FillBar(track, color)));
            return bar;
        }

        /// <summary>A golden groove with the fill inside its rim.</summary>
        internal static Image FillBar(RectTransform track, Color color)
        {
            SetImage(track, UiTheme.TrackSprite, Color.white);
            RectTransform inside = GetRect(track, "Inside", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-7f, -7f));
            Transform old = track.Find("Bar");
            if (old != null)
                old.SetParent(inside, false);
            return SetImage(GetRect(inside, "Bar", Vector2.zero, Vector2.up, Vector2.zero, Vector2.zero), UiTheme.FillSprite, color);
        }

        internal static RectTransform GetRect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)parent.Find(name);
            if (rect == null)
                return AddRect(parent, name, anchorMin, anchorMax, position, size);

            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = (anchorMin + anchorMax) / 2f;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        private static Image SetImage(Transform rect, string sprite, Color color)
        {
            if (!rect.TryGetComponent(out Image image))
                return AddImage((RectTransform)rect, sprite, color);

            UiTheme.SetSprite(image, sprite);
            image.color = color;
            return image;
        }

        /// <summary>Like AddLine, for a text that is already there.</summary>
        private static TMP_Text PlaceLine(Transform line, float top, float height, float width)
        {
            var rect = (RectTransform)line;
            rect.anchoredPosition = new Vector2(0f, -top);
            rect.sizeDelta = new Vector2(width, height);
            return line.GetComponent<TMP_Text>();
        }

        private static void FitOneLine(TMP_Text text, float biggest, float smallest)
        {
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMax = biggest;
            text.fontSizeMin = smallest;
        }
    }
}
