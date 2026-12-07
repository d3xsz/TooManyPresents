using System;
using System.Collections.Generic;
using System.IO;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;
using Object = UnityEngine.Object;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the upgrades and the screen with the upgrade tree, adds selling to the game systems and places
    /// the screen in the Factory scene. Anything that already exists is kept; delete an asset to rebuild it.
    /// </summary>
    public static class ShopSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        private const string InputPath = "Assets/_Project/Input/NoelInput.inputactions";
        private const string UpgradeFolder = "Assets/_Project/Data/Upgrades";
        private const string SystemsPath = "Assets/_Project/Prefabs/GameSystems.prefab";
        private const string NodePath = "Assets/_Project/Prefabs/UpgradeNode.prefab";
        private const string ShopPath = "Assets/_Project/Prefabs/Shop.prefab";


        private static readonly (string Key, string Text)[] Texts =
        {
            ("shop.title", "Geliştirme Ağacı"),
            ("shop.open_hint", "Geliştirmeler"),
            ("shop.level", "Seviye {0} / {1}"),
            ("shop.cost", "{0} Neşe"),
            ("shop.maxed", "Tamam"),
            ("shop.locked", "Önce {0}, seviye {1}"),
            ("shop.locked_cost", "Kilitli"),
            ("shop.change", "Şimdi: {0}\nSonraki seviye: {1}"),
            ("tree.help", "Gez: sürükle   Yakınlaş: fare tekerleği   Al: tıkla   Kapat: Esc"),
            ("tree.level", "{0}/{1}"),
            ("tree.floor", "Kat {0}"),
            ("tree.floor_long", "{0}. katta açılır")
        };

        [MenuItem("Noel/Setup/Build Shop")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            TextTable texts = GetOrCreateTexts(Texts);
            CreateFolder(UpgradeFolder);
            AddUpgradesToSystems(CreateUpgrades(false));

            var node = GetOrCreatePrefab(NodePath, CreateNode).GetComponent<UpgradeNode>();
            Place(scene, GetOrCreatePrefab(ShopPath, () => CreateShop(texts, node)), Vector3.zero);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        internal static UpgradeDefinition LoadUpgrade(string name) =>
            AssetDatabase.LoadAssetAtPath<UpgradeDefinition>($"{UpgradeFolder}/{name}.asset");

        /// <summary>Throws away what was tuned in the upgrade assets, and upgrades that are no longer in the table.</summary>
        [MenuItem("Noel/Setup/Reset Upgrades")]
        public static void ResetUpgrades()
        {
            AddUpgradesToSystems(CreateUpgrades(true));
            DeleteOldUpgrades();
            AssetDatabase.SaveAssets();
        }

        private static void DeleteOldUpgrades()
        {
            var names = new HashSet<string>();
            var ids = new HashSet<string>();
            foreach (UpgradeTable.Offer offer in UpgradeTable.Offers)
            {
                ids.Add(offer.Id);
                names.Add(AssetName(offer.Id));
                names.Add(AssetName(offer.Id) + "Effect");
            }

            foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { UpgradeFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!names.Contains(Path.GetFileNameWithoutExtension(path)))
                    AssetDatabase.DeleteAsset(path);
            }

            // upgrade.<id>.name and so on.
            RemoveTexts(key => key.StartsWith("upgrade.", StringComparison.Ordinal) && !ids.Contains(key.Split('.')[1]));
        }

        private static UpgradeDefinition[] CreateUpgrades(bool overwrite)
        {
            var definitions = new UpgradeDefinition[UpgradeTable.Offers.Length];
            for (int i = 0; i < definitions.Length; i++)
                definitions[i] = GetOrCreateUpgrade(UpgradeTable.Offers[i], overwrite);
            return definitions;
        }

        private static UpgradeDefinition GetOrCreateUpgrade(UpgradeTable.Offer offer, bool overwrite)
        {
            WriteTexts(offer, overwrite);
            string name = AssetName(offer.Id);
            UpgradeDefinition definition = LoadUpgrade(name);
            if (definition != null && !overwrite)
                return definition;

            string effectPath = $"{UpgradeFolder}/{name}Effect.asset";
            var effect = AssetDatabase.LoadAssetAtPath<StatEffect>(effectPath);
            if (effect == null)
            {
                effect = ScriptableObject.CreateInstance<StatEffect>();
                AssetDatabase.CreateAsset(effect, effectPath);
            }

            var serialized = new SerializedObject(effect);
            serialized.FindProperty("_stat").intValue = (int)offer.Stat;
            serialized.FindProperty("_change").intValue = (int)offer.Change;
            SerializedProperty values = serialized.FindProperty("_values");
            values.arraySize = offer.Levels.Length + 1;
            values.GetArrayElementAtIndex(0).floatValue = offer.StartValue;
            for (int i = 0; i < offer.Levels.Length; i++)
                values.GetArrayElementAtIndex(i + 1).floatValue = offer.Levels[i].Value;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<UpgradeDefinition>();
                AssetDatabase.CreateAsset(definition, $"{UpgradeFolder}/{name}.asset");
            }

            serialized = new SerializedObject(definition);
            serialized.FindProperty("_id").stringValue = offer.Id;
            SerializedProperty levels = serialized.FindProperty("_levels");
            levels.arraySize = offer.Levels.Length;
            for (int i = 0; i < offer.Levels.Length; i++)
            {
                SerializedProperty level = levels.GetArrayElementAtIndex(i);
                level.FindPropertyRelative("Floor").intValue = offer.Levels[i].Floor;
                level.FindPropertyRelative("Cost").doubleValue = offer.Levels[i].Cost;
            }

            serialized.FindProperty("_effect").objectReferenceValue = effect;
            serialized.FindProperty("_requires").objectReferenceValue = offer.Requires != null ? LoadUpgrade(AssetName(offer.Requires)) : null;
            serialized.FindProperty("_requiredLevel").intValue = offer.RequiredLevel;
            serialized.FindProperty("_branch").intValue = (int)offer.Branch;
            serialized.FindProperty("_treePosition").vector2Value = new Vector2(offer.X, offer.Y);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }

        private static void WriteTexts(UpgradeTable.Offer offer, bool overwrite)
        {
            string key = "upgrade." + offer.Id;
            var texts = new (string, string)[3 + offer.LevelNames.Length];
            texts[0] = (key + ".name", offer.Name);
            texts[1] = (key + ".description", offer.Description);
            texts[2] = (key + ".value", offer.ValueFormat);
            for (int i = 0; i < offer.LevelNames.Length; i++)
                texts[3 + i] = (key + ".level." + i, offer.LevelNames[i]);

            if (overwrite)
                OverwriteTexts(texts);
            else
                GetOrCreateTexts(texts);
        }

        /// <summary>quick_hands becomes QuickHands.</summary>
        private static string AssetName(string id)
        {
            string[] words = id.Split('_');
            for (int i = 0; i < words.Length; i++)
                words[i] = char.ToUpperInvariant(words[i][0]) + words[i].Substring(1);
            return string.Concat(words);
        }

        /// <summary>Puts exactly these upgrades up for sale.</summary>
        private static void AddUpgradesToSystems(UpgradeDefinition[] definitions)
        {
            using var systems = new PrefabUtility.EditPrefabContentsScope(SystemsPath);
            GameObject root = systems.prefabContentsRoot;
            if (!root.TryGetComponent(out UpgradeSystem upgrades))
            {
                upgrades = root.AddComponent<UpgradeSystem>();
                SetReferences(root.GetComponent<GameBootstrap>(), ("_upgrades", upgrades));
            }

            SetReferenceArray(upgrades, "_definitions", definitions);
        }

        private static GameObject CreateNode()
        {
            var root = new GameObject("UpgradeNode", typeof(RectTransform));
            var rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(240f, 132f);

            Image border = AddImage(rect, UiTheme.BoxSprite, Color.black);
            border.raycastTarget = true;
            RectTransform inside = AddRect(rect, "Background", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-12f, -12f));
            Image background = AddImage(inside, UiTheme.BoxSprite, Color.white);
            var button = root.AddComponent<Button>();
            button.targetGraphic = background;
            SetSelectableColors(button, new Color(0.72f, 0.72f, 0.72f), Color.white, new Color(0.5f, 0.5f, 0.5f));

            TMP_Text name = AddLine(rect, "Name", 12f, 54f, 25f, Cream, TextAlignmentOptions.Center);
            name.rectTransform.sizeDelta = new Vector2(-28f, 54f);
            FitInto(name, 18f);
            TMP_Text level = AddLine(rect, "Level", 64f, 26f, 22f, Cream, TextAlignmentOptions.Center);
            TMP_Text cost = AddLine(rect, "Cost", 90f, 32f, 25f, Gold, TextAlignmentOptions.Center);
            cost.rectTransform.sizeDelta = new Vector2(-28f, 32f);

            var punch = root.AddComponent<UiPunch>();
            punch.enabled = false;
            SetReferences(root.AddComponent<UpgradeNode>(),
                ("_button", button), ("_group", root.AddComponent<CanvasGroup>()), ("_background", background), ("_border", border),
                ("_name", name), ("_level", level), ("_cost", cost), ("_punch", punch), ("_costPunch", AddPunch(cost)));
            UiPolish.Apply(root, "UpgradeNode");
            return root;
        }

        /// <summary>More than one line, and smaller letters for long texts.</summary>
        private static void FitInto(TMP_Text text, float smallest)
        {
            text.textWrappingMode = TextWrappingModes.Normal;
            text.enableAutoSizing = true;
            text.fontSizeMax = text.fontSize;
            text.fontSizeMin = smallest;
        }

        private static GameObject CreateShop(TextTable texts, UpgradeNode node)
        {
            var root = new GameObject("Shop", typeof(RectTransform));
            AddCanvas(root, 10);
            root.AddComponent<GraphicRaycaster>();
            CreateEventSystem(root.transform);
            CreateHint(root.transform, texts);

            RectTransform panel = AddRect(root.transform, "Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            AddImage(panel, null, ShopColor);
            RectTransform content = CreateTree(panel, out RectTransform lines, out RectTransform nodes);

            TMP_Text title = AddLine(panel, "Title", 18f, 70f, 50f, Cream, TextAlignmentOptions.Left);
            TMP_Text joy = AddLine(panel, "Joy", 18f, 70f, 50f, Gold, TextAlignmentOptions.Right);
            var bottom = new Vector2(0.5f, 0f);
            TMP_Text closeHint = AddText(AddRect(panel, "CloseHint", bottom, bottom, new Vector2(0f, 14f), new Vector2(1500f, 36f)),
                24f, Cream, TextAlignmentOptions.Center);

            var right = new Vector2(1f, 0.5f);
            RectTransform detail = AddRect(panel, "Detail", right, right, new Vector2(-32f, 0f), new Vector2(420f, 620f));
            AddImage(detail, UiTheme.PanelSprite, Color.white);
            TMP_Text detailName = AddLine(detail, "Name", 24f, 90f, 40f, Gold, TextAlignmentOptions.Center);
            FitInto(detailName, 26f);
            TMP_Text detailLevel = AddLine(detail, "Level", 120f, 34f, 24f, Cream, TextAlignmentOptions.Center);
            TMP_Text detailText = AddLine(detail, "Description", 176f, 180f, 28f, Cream, TextAlignmentOptions.Top);
            detailText.fontStyle = FontStyles.Normal;
            FitInto(detailText, 20f);
            TMP_Text detailChange = AddLine(detail, "Change", 376f, 90f, 30f, Ice, TextAlignmentOptions.Center);
            FitInto(detailChange, 20f);
            TMP_Text detailCost = AddLine(detail, "Cost", 490f, 90f, 42f, Gold, TextAlignmentOptions.Center);
            FitInto(detailCost, 24f);

            Image line = AddImage(AddRect(lines, "LinePrefab", Center, Center, Vector2.zero, new Vector2(100f, 6f)), null, Color.white);
            line.gameObject.SetActive(false);

            var audio = root.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            var tree = root.AddComponent<UpgradeTreePanel>();
            SetReferences(tree,
                ("_texts", texts), ("_panel", panel.gameObject), ("_title", title), ("_closeHint", closeHint), ("_joy", joy),
                ("_content", content), ("_lineRoot", lines), ("_nodeRoot", nodes), ("_nodePrefab", node), ("_linePrefab", line),
                ("_detailName", detailName), ("_detailLevel", detailLevel), ("_detailText", detailText),
                ("_detailChange", detailChange), ("_detailCost", detailCost), ("_audio", audio),
                ("_buyClip", GameAudio.Load("Buy")), ("_denyClip", GameAudio.Load("Deny")));

            // Hands, bag, machine, elves and magic.
            Color[] colors =
            {
                new Color(0.74f, 0.20f, 0.18f), new Color(0.80f, 0.50f, 0.14f), new Color(0.20f, 0.46f, 0.62f),
                new Color(0.20f, 0.54f, 0.28f), new Color(0.50f, 0.26f, 0.66f)
            };
            var serialized = new SerializedObject(tree);
            SerializedProperty branches = serialized.FindProperty("_branchColors");
            branches.arraySize = colors.Length;
            for (int i = 0; i < colors.Length; i++)
                branches.GetArrayElementAtIndex(i).colorValue = colors[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            UiPolish.Apply(root, "Shop");
            panel.gameObject.SetActive(false);
            return root;
        }

        /// <summary>The part of the screen that can be dragged, left of the details.</summary>
        private static RectTransform CreateTree(Transform panel, out RectTransform lines, out RectTransform nodes)
        {
            RectTransform view = AddRect(panel, "Tree", Vector2.zero, Vector2.one, new Vector2(-232f, -18f), new Vector2(-528f, -150f));
            AddImage(view, UiTheme.BoxSprite, new Color(0f, 0f, 0f, 0.35f)).raycastTarget = true;
            view.gameObject.AddComponent<RectMask2D>();
            RectTransform content = AddRect(view, "Content", Center, Center, Vector2.zero, new Vector2(100f, 100f));
            content.localScale = Vector3.one * 0.85f;
            lines = AddRect(content, "Lines", Center, Center, Vector2.zero, Vector2.zero);
            nodes = AddRect(content, "Nodes", Center, Center, Vector2.zero, Vector2.zero);

            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = view;
            scroll.movementType = ScrollRect.MovementType.Unrestricted;
            scroll.scrollSensitivity = 0f;
            SetReferences(view.gameObject.AddComponent<TreeZoom>(), ("_content", content));
            return content;
        }

        /// <summary>Sits right below the Joy counter of the HUD.</summary>
        private static void CreateHint(Transform parent, TextTable texts)
        {
            var corner = new Vector2(0f, 1f);
            RectTransform hint = AddPanel(parent, "Hint", corner, new Vector2(32f, -168f), new Vector2(380f, 52f));
            TMP_Text label = AddLine(hint, "Label", 6f, 40f, 25f, Cream, TextAlignmentOptions.Left);

            var shopHint = hint.gameObject.AddComponent<ShopHint>();
            SetReferences(shopHint, ("_texts", texts), ("_label", label), ("_punch", AddPunch(label)));
            var serialized = new SerializedObject(shopHint);
            serialized.FindProperty("_idleColor").colorValue = new Color(Cream.r, Cream.g, Cream.b, 0.6f);
            serialized.FindProperty("_affordableColor").colorValue = Gold;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void CreateEventSystem(Transform parent)
        {
            var events = new GameObject("EventSystem");
            events.transform.SetParent(parent, false);
            events.AddComponent<EventSystem>();

            var module = events.AddComponent<InputSystemUIInputModule>();
            SetReferences(module,
                ("m_ActionsAsset", AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath)),
                ("m_PointAction", FindAction("Point")),
                ("m_MoveAction", FindAction("Navigate")),
                ("m_SubmitAction", FindAction("Submit")),
                ("m_CancelAction", FindAction("Cancel")),
                ("m_LeftClickAction", FindAction("Click")),
                ("m_MiddleClickAction", FindAction("MiddleClick")),
                ("m_RightClickAction", FindAction("RightClick")),
                ("m_ScrollWheelAction", FindAction("ScrollWheel")),
                ("m_TrackedDevicePositionAction", null),
                ("m_TrackedDeviceOrientationAction", null));

            // A click next to an upgrade must not leave the gamepad without a selection.
            var serialized = new SerializedObject(module);
            serialized.FindProperty("m_DeselectOnBackgroundClick").boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static InputActionReference FindAction(string name)
        {
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(InputPath))
            {
                if (asset is InputActionReference reference && reference.action != null &&
                    reference.action.name == name && reference.action.actionMap.name == "UI" &&
                    (reference.hideFlags & HideFlags.HideInHierarchy) == 0)
                    return reference;
            }

            throw new InvalidOperationException($"No UI/{name} action in {InputPath}");
        }
    }
}
