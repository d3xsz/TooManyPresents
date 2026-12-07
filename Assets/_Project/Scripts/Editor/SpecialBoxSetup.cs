using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the boxes with rules of their own: boxes in boxes, locked ones and ones that run away. Adds
    /// them to the piles of their floors, and what they need to the systems, the HUD and the magic. Run
    /// Build Floors and Build Chimney first and Connect Scene afterwards. Anything that exists is kept.
    /// </summary>
    public static class SpecialBoxSetup
    {
        private const string ConfigPath = "Assets/_Project/Data/SpecialGiftsConfig.asset";
        private const string HudPath = "Assets/_Project/Prefabs/Hud.prefab";
        private const string MagicPath = "Assets/_Project/Prefabs/Magic.prefab";

        private static readonly (string Key, string Text)[] Texts =
        {
            ("hud.keys", "Anahtar"),
            ("hint.locked", "Kilitli! Anahtarı başka bir hediyeden çıkacak"),
            ("hint.unlock", "Tıkla, kilidi anahtarla aç"),
            ("hint.runner", "Bu hediye kaçıyor! Peşini bırakma, yorulunca yakalarsın")
        };

        [MenuItem("Noel/Setup/Build Special Gifts")]
        public static void Build()
        {
            CreateTypes();

            var factory = AssetDatabase.LoadAssetAtPath<FactoryConfig>(FloorSetup.FactoryPath);
            AddToFloors(factory, "Matryoshka", 1);
            AddToFloors(factory, "Locked", 2);
            AddToFloors(factory, "Runner", 3);

            AddSystems();
            AddHud(GetOrCreateTexts(Texts));
            AddFeedback();
            AssetDatabase.SaveAssets();
        }

        private static void CreateTypes()
        {
            CreateType("Matryoshka", "matryoshka", 1.2f, 4, 1.45f,
                new[] { ("Ruby", "Gold"), ("Emerald", "Gold"), ("Navy", "Gold") },
                type => type.FindProperty("_innerBoxes").intValue = 2,
                ("SnowGlobe", 45f), ("GingerHouse", 45f), ("Sleigh", 10f));
            CreateType("Locked", "locked", 1f, 5, 1.25f, new[] { ("Vault", "Gold") },
                type => type.FindProperty("_needsKey").boolValue = true,
                ("SnowGlobe", 30f), ("GingerHouse", 50f), ("Sleigh", 20f));
            CreateType("Runner", "runner", 1f, 4, 1.1f, new[] { ("Runner", "White") },
                type => type.FindProperty("_hops").intValue = 3,
                ("Train", 40f), ("SnowGlobe", 40f), ("GingerHouse", 20f));
        }

        private static void CreateType(string name, string id, float weight, int strokes, float heldScale,
            (string Paper, string Ribbon)[] looks, System.Action<SerializedObject> setRule, params (string Toy, float Weight)[] toys)
        {
            GiftSetup.GetOrCreateType(name, id, weight, strokes, false, 0.40f, heldScale, null, looks, toys);
            var type = new SerializedObject(FloorSetup.LoadType(name));
            setRule(type);
            type.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddToFloors(FactoryConfig factory, string name, int firstFloor)
        {
            GiftBoxType type = FloorSetup.LoadType(name);
            for (int i = firstFloor; i < factory.Floors.Count; i++)
            {
                PileConfig pile = factory.Floors[i].Pile;
                if (pile.IndexOfType(type.Id) >= 0)
                    continue;

                var serialized = new SerializedObject(pile);
                SerializedProperty types = serialized.FindProperty("_types");
                types.arraySize++;
                types.GetArrayElementAtIndex(types.arraySize - 1).objectReferenceValue = type;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void AddSystems()
        {
            var config = FloorSetup.GetOrCreate<SpecialGiftsConfig>(ConfigPath, _ => { });
            using var systems = new PrefabUtility.EditPrefabContentsScope(FloorSetup.SystemsPath);
            GameObject root = systems.prefabContentsRoot;
            if (!root.TryGetComponent(out KeyRing keys))
                keys = root.AddComponent<KeyRing>();
            if (!root.TryGetComponent(out RunawayGifts runaways))
                runaways = root.AddComponent<RunawayGifts>();
            SetReferences(keys, ("_config", config));
            SetReferences(runaways, ("_config", config));
        }

        private static void AddHud(TextTable texts)
        {
            using var hud = new PrefabUtility.EditPrefabContentsScope(HudPath);
            Transform root = hud.prefabContentsRoot.transform;
            if (root.Find("Keys") != null)
                return;

            // Right above the bag.
            var corner = new Vector2(1f, 0f);
            RectTransform keys = AddRect(root, "Keys", corner, corner, new Vector2(-32f, 188f), new Vector2(300f, 72f));
            RectTransform panel = AddPanel(keys, "Panel", corner, Vector2.zero, new Vector2(300f, 72f));
            TMP_Text label = AddLine(panel, "Label", 18f, 36f, 28f, Gold, TextAlignmentOptions.Left);
            TMP_Text value = AddLine(panel, "Value", 10f, 52f, 44f, Cream, TextAlignmentOptions.Right);
            SetReferences(keys.gameObject.AddComponent<KeyHud>(), ("_texts", texts), ("_panel", panel.gameObject),
                ("_label", label), ("_value", value), ("_punch", AddPunch(value)));
        }

        private static void AddFeedback()
        {
            using var magic = new PrefabUtility.EditPrefabContentsScope(MagicPath);
            GameObject root = magic.prefabContentsRoot;
            if (root.GetComponent<SpecialGiftFeedback>() != null)
                return;

            AudioSource flat = ChimneySetup.AddFlatSound(root.transform, "Special", null, 0.7f);
            AudioSource hop = PileSetup.AddSound(root.transform, "Hop", GameAudio.Load("Boing"), 0.8f);
            AudioSource gold = root.transform.Find("Gold").GetComponent<AudioSource>();
            flat.outputAudioMixerGroup = gold.outputAudioMixerGroup;
            hop.outputAudioMixerGroup = gold.outputAudioMixerGroup;
            SetReferences(root.AddComponent<SpecialGiftFeedback>(),
                ("_glitter", root.transform.Find("GoldenGlitter").GetComponent<ParticleSystem>()),
                ("_flatAudio", flat), ("_hopAudio", hop),
                ("_keyClip", GameAudio.Load("KeyFound")), ("_unlockClip", GameAudio.Load("Unlock")),
                ("_refuseClip", GameAudio.Load("Deny")), ("_innerClip", GameAudio.Load("InnerBox")));
        }
    }
}
