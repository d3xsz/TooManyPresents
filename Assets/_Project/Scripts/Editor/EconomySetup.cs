using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the economy config, the text table, the systems prefab and the HUD, and places them
    /// in the Factory scene. Anything that already exists is kept; delete an asset to rebuild it.
    /// </summary>
    public static class EconomySetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string ConfigPath = "Assets/_Project/Data/EconomyConfig.asset";
        private const string SystemsPath = "Assets/_Project/Prefabs/GameSystems.prefab";
        private const string HudPath = "Assets/_Project/Prefabs/Hud.prefab";
        private const int PopupCount = 24;

        private static readonly (string Key, string Text)[] Texts =
        {
            ("hud.joy", "Neşe"),
            ("hud.gifts_left", "Kalan Hediye"),
            ("hud.combo", "Kombo {0}"),
            ("hud.snowstorm", "Kar fırtınası!"),
            ("hud.bag", "Çanta"),
            ("hint.take", "Bir hediyeye tıkla ve al"),
            ("hint.tear", "Tıkla, tıkla, tıkla: yırt kâğıdı!"),
            ("hint.hold", "Açmaya devam etmek için basılı tut"),
            ("hint.collect", "Tıkla, oyuncak çantaya girsin"),
            ("hint.bag_full", "Çantan doldu! Oyuncakları Neşe Öğütücü'ye götür"),
            ("hint.grinder", "Tıkla, oyuncakları makineye at")
        };

        [MenuItem("Noel/Setup/Build Economy and HUD")]
        public static void Build()
        {
            if (TMP_Settings.LoadDefaultSettings() == null)
            {
                Debug.LogError("Import the TextMeshPro essentials first: Window > TextMeshPro > Import TMP Essential Resources.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            TextTable texts = GetOrCreateTexts(Texts);
            Place(scene, GetOrCreatePrefab(SystemsPath, CreateSystems), Vector3.zero);
            Place(scene, GetOrCreatePrefab(HudPath, () => CreateHud(texts)), Vector3.zero);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static GameObject CreateSystems()
        {
            var config = AssetDatabase.LoadAssetAtPath<EconomyConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<EconomyConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            var root = new GameObject();
            var economy = root.AddComponent<EconomySystem>();
            SetReferences(economy, ("_config", config));
            SetReferences(root.AddComponent<GameBootstrap>(), ("_economy", economy));
            return root;
        }

        /// <summary>UiPolish adds the bars.</summary>
        private static GameObject CreateHud(TextTable texts)
        {
            var root = new GameObject("Hud", typeof(RectTransform));
            AddCanvas(root, 0);

            // Popups come first, so the counters stay readable on top of them.
            CreatePopups(root.transform, texts);
            CreateCrosshair(root.transform);
            CreateJoy(root.transform, texts);
            CreateGiftsLeft(root.transform, texts);
            CreateCombo(root.transform, texts);
            CreateSnowstorm(root.transform, texts);
            CreateBag(root.transform, texts);
            CreateHint(root.transform, texts);
            UiPolish.Apply(root, "Hud");
            return root;
        }

        private static void CreatePopups(Transform parent, TextTable texts)
        {
            RectTransform group = AddRect(parent, "RewardPopups", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var labels = new Object[PopupCount];
            for (int i = 0; i < PopupCount; i++)
            {
                RectTransform rect = AddRect(group, "Popup_" + i, Center, Center, Vector2.zero, new Vector2(600f, 80f));
                labels[i] = AddText(rect, 48f, Cream, TextAlignmentOptions.Center);
            }

            var popups = group.gameObject.AddComponent<RewardPopups>();
            SetReferences(popups, ("_toyNames", texts));
            SetReferenceArray(popups, "_texts", labels);
        }

        private static void CreateCrosshair(Transform parent)
        {
            RectTransform dot = AddRect(parent, "Crosshair", Center, Center, Vector2.zero, new Vector2(8f, 8f));
            AddImage(dot, UiTheme.BarSprite, new Color(1f, 1f, 1f, 0.7f));
        }

        private static void CreateJoy(Transform parent, TextTable texts)
        {
            var corner = new Vector2(0f, 1f);
            RectTransform panel = AddPanel(parent, "Joy", corner, new Vector2(32f, -32f), new Vector2(300f, 124f));
            TMP_Text label = AddLine(panel, "Label", 10f, 34f, 28f, Gold, TextAlignmentOptions.Left);
            TMP_Text value = AddLine(panel, "Value", 42f, 72f, 60f, Cream, TextAlignmentOptions.Left);

            SetReferences(panel.gameObject.AddComponent<JoyCounter>(),
                ("_texts", texts), ("_label", label), ("_value", value), ("_punch", AddPunch(value)));
        }

        private static void CreateGiftsLeft(Transform parent, TextTable texts)
        {
            var corner = new Vector2(1f, 1f);
            RectTransform root = AddRect(parent, "GiftsLeft", corner, corner, new Vector2(-32f, -32f), new Vector2(300f, 124f));
            RectTransform panel = AddPanel(root, "Panel", corner, Vector2.zero, new Vector2(300f, 124f));
            TMP_Text label = AddLine(panel, "Label", 10f, 34f, 28f, Gold, TextAlignmentOptions.Right);
            TMP_Text value = AddLine(panel, "Value", 42f, 72f, 60f, Cream, TextAlignmentOptions.Right);

            SetReferences(root.gameObject.AddComponent<GiftsLeftCounter>(),
                ("_texts", texts), ("_panel", panel.gameObject), ("_label", label), ("_value", value));
        }

        private static void CreateCombo(Transform parent, TextTable texts)
        {
            var bottom = new Vector2(0.5f, 0f);
            RectTransform root = AddRect(parent, "Combo", bottom, bottom, new Vector2(0f, 120f), new Vector2(320f, 150f));
            RectTransform panel = AddRect(root, "Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            TMP_Text multiplier = AddLine(panel, "Multiplier", 0f, 100f, 88f, Cream, TextAlignmentOptions.Center);
            TMP_Text count = AddLine(panel, "Count", 100f, 40f, 30f, Cream, TextAlignmentOptions.Center);

            SetReferences(root.gameObject.AddComponent<ComboDisplay>(),
                ("_texts", texts), ("_panel", panel.gameObject), ("_multiplier", multiplier),
                ("_count", count), ("_punch", AddPunch(multiplier)));
        }

        private static void CreateSnowstorm(Transform parent, TextTable texts)
        {
            var top = new Vector2(0.5f, 1f);
            RectTransform root = AddRect(parent, "Snowstorm", top, top, new Vector2(0f, -32f), new Vector2(520f, 124f));
            RectTransform panel = AddPanel(root, "Panel", top, Vector2.zero, new Vector2(520f, 124f));
            TMP_Text title = AddLine(panel, "Title", 10f, 64f, 52f, Ice, TextAlignmentOptions.Left);
            TMP_Text seconds = AddLine(panel, "Seconds", 10f, 64f, 52f, Cream, TextAlignmentOptions.Right);

            SetReferences(root.gameObject.AddComponent<SnowstormDisplay>(),
                ("_texts", texts), ("_panel", panel.gameObject), ("_title", title), ("_seconds", seconds),
                ("_punch", AddPunch(title)));
        }

        private static void CreateBag(Transform parent, TextTable texts)
        {
            var corner = new Vector2(1f, 0f);
            RectTransform panel = AddPanel(parent, "Bag", corner, new Vector2(-32f, 32f), new Vector2(300f, 140f));
            TMP_Text label = AddLine(panel, "Label", 10f, 34f, 28f, Gold, TextAlignmentOptions.Right);
            TMP_Text value = AddLine(panel, "Value", 42f, 62f, 48f, Cream, TextAlignmentOptions.Right);

            var hud = panel.gameObject.AddComponent<BagHud>();
            SetReferences(hud, ("_texts", texts), ("_label", label), ("_value", value), ("_punch", AddPunch(value)));
            SetColors(hud, ("_normalColor", Cream), ("_fullColor", Gold));
        }

        private static void CreateHint(Transform parent, TextTable texts)
        {
            var bottom = new Vector2(0.5f, 0f);
            RectTransform rect = AddRect(parent, "HandsHint", bottom, bottom, new Vector2(0f, 48f), new Vector2(1200f, 56f));
            TMP_Text label = AddText(rect, 36f, Cream, TextAlignmentOptions.Center);
            SetReferences(rect.gameObject.AddComponent<HandsHint>(), ("_texts", texts), ("_label", label), ("_punch", AddPunch(label)));
        }

        private static void SetColors(Component target, params (string Name, Color Value)[] colors)
        {
            var serialized = new SerializedObject(target);
            foreach ((string name, Color value) in colors)
                serialized.FindProperty(name).colorValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
