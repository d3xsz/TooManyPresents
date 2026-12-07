using System;
using Noel.Core;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Noel.Editor
{
    /// <summary>Shared building blocks for the UI prefabs of the Noel > Setup commands.</summary>
    internal static class UiSetupUtility
    {
        internal const string TextsPath = "Assets/_Project/Data/Text/TextTable.asset";

        public static readonly Color ShopColor = new Color32(0x0B, 0x21, 0x1A, 0xFF);
        public static readonly Color Gold = new Color32(0xF4, 0xCF, 0x72, 0xFF);
        public static readonly Color Cream = new Color32(0xFB, 0xF1, 0xD8, 0xFF);
        public static readonly Color Ice = new Color(0.65f, 0.88f, 1f);

        /// <summary>Creates the table if needed and adds missing keys; existing texts stay as they are.</summary>
        public static TextTable GetOrCreateTexts((string Key, string Text)[] texts)
        {
            var table = AssetDatabase.LoadAssetAtPath<TextTable>(TextsPath);
            if (table == null)
            {
                table = ScriptableObject.CreateInstance<TextTable>();
                AssetDatabase.CreateAsset(table, TextsPath);
            }

            var serialized = new SerializedObject(table);
            SerializedProperty entries = serialized.FindProperty("_entries");
            foreach ((string key, string text) in texts)
            {
                if (IndexOfKey(entries, key) >= 0)
                    continue;

                entries.arraySize++;
                SerializedProperty entry = entries.GetArrayElementAtIndex(entries.arraySize - 1);
                entry.FindPropertyRelative("Key").stringValue = key;
                entry.FindPropertyRelative("Text").stringValue = text;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return table;
        }

        /// <summary>Writes these texts over the existing ones.</summary>
        public static void OverwriteTexts((string Key, string Text)[] texts)
        {
            var serialized = new SerializedObject(GetOrCreateTexts(texts));
            SerializedProperty entries = serialized.FindProperty("_entries");
            foreach ((string key, string text) in texts)
                entries.GetArrayElementAtIndex(IndexOfKey(entries, key)).FindPropertyRelative("Text").stringValue = text;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>A label that stays as it is while playing: written again in the player's language when it appears.</summary>
        public static TMP_Text Localize(TMP_Text text, TextTable texts, string key)
        {
            text.text = texts.Get(key);
            var label = text.gameObject.AddComponent<LocalizedText>();
            var serialized = new SerializedObject(label);
            serialized.FindProperty("_texts").objectReferenceValue = texts;
            serialized.FindProperty("_key").stringValue = key;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return text;
        }

        public static void RemoveTexts(Predicate<string> isOld)
        {
            var serialized = new SerializedObject(AssetDatabase.LoadAssetAtPath<TextTable>(TextsPath));
            SerializedProperty entries = serialized.FindProperty("_entries");
            for (int i = entries.arraySize - 1; i >= 0; i--)
            {
                if (isOld(entries.GetArrayElementAtIndex(i).FindPropertyRelative("Key").stringValue))
                    entries.DeleteArrayElementAtIndex(i);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static int IndexOfKey(SerializedProperty entries, string key)
        {
            for (int i = 0; i < entries.arraySize; i++)
            {
                if (entries.GetArrayElementAtIndex(i).FindPropertyRelative("Key").stringValue == key)
                    return i;
            }

            return -1;
        }

        /// <summary>Bigger than the screen it is made for, so that the whole interface is drawn a little smaller.</summary>
        public static readonly Vector2 ReferenceResolution = new Vector2(2240f, 1260f);

        /// <summary>Gives every canvas of the game's prefabs the reference resolution above.</summary>
        [UnityEditor.MenuItem("Noel/Setup/Apply UI Scale")]
        public static void ApplyScale()
        {
            foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs" }))
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab.GetComponentInChildren<CanvasScaler>(true) == null)
                    continue;

                using var scope = new UnityEditor.PrefabUtility.EditPrefabContentsScope(path);
                foreach (CanvasScaler scaler in scope.prefabContentsRoot.GetComponentsInChildren<CanvasScaler>(true))
                    scaler.referenceResolution = ReferenceResolution;
            }
        }

        public static void AddCanvas(GameObject root, int sortingOrder)
        {
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;
        }

        public static Vector2 Center => new Vector2(0.5f, 0.5f);

        /// <summary>The pivot follows the anchor, so positions are offsets from that screen edge.</summary>
        public static RectTransform AddRect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = (anchorMin + anchorMax) / 2f;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        public static RectTransform AddPanel(Transform parent, string name, Vector2 corner, Vector2 position, Vector2 size)
        {
            RectTransform panel = AddRect(parent, name, corner, corner, position, size);
            AddImage(panel, UiTheme.PanelSprite, Color.white);
            return panel;
        }

        /// <summary>One line of text across the panel, measured from its top edge.</summary>
        public static TMP_Text AddLine(Transform panel, string name, float top, float height, float fontSize,
            Color color, TextAlignmentOptions alignment)
        {
            RectTransform rect = AddRect(panel, name, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -top), new Vector2(-48f, height));
            return AddText(rect, fontSize, color, alignment);
        }

        /// <summary>Texts without a panel behind them need the outline, see UiTheme.SetFont.</summary>
        public static TMP_Text AddText(RectTransform rect, float fontSize, Color color, TextAlignmentOptions alignment)
        {
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            UiTheme.SetFont(text, UiTheme.TextFont, false);
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        public static Image AddImage(RectTransform rect, string sprite, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            if (sprite != null)
                UiTheme.SetSprite(image, sprite);
            return image;
        }

        public static void SetSelectableColors(Selectable selectable, Color normal, Color highlighted, Color pressed)
        {
            ColorBlock colors = selectable.colors;
            colors.normalColor = normal;
            colors.highlightedColor = highlighted;
            colors.selectedColor = highlighted;
            colors.pressedColor = pressed;
            selectable.colors = colors;
        }

        public static UiPunch AddPunch(TMP_Text text)
        {
            var punch = text.gameObject.AddComponent<UiPunch>();
            punch.enabled = false;
            return punch;
        }
    }
}
