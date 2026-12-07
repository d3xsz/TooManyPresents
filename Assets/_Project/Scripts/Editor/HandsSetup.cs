using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Gives the player hands: the place where a box is opened, Santa's arms with one tool per level and
    /// the show of the toys. Run it after Build Shop, and Connect Scene afterwards. Rebuild Arms and Tools
    /// makes only those again.
    /// </summary>
    public static class HandsSetup
    {
        private const string InputPath = "Assets/_Project/Input/NoelInput.inputactions";
        private const string PlayerConfigPath = "Assets/_Project/Data/PlayerConfig.asset";
        private const string ConfigPath = "Assets/_Project/Data/HandsConfig.asset";
        private const string PlayerPath = "Assets/_Project/Prefabs/Player.prefab";

        [MenuItem("Noel/Setup/Build Hands")]
        public static void Build()
        {
            var config = AssetDatabase.LoadAssetAtPath<HandsConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<HandsConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            using (var player = new PrefabUtility.EditPrefabContentsScope(PlayerPath))
                AddHands(player.prefabContentsRoot, config);
            AssetDatabase.SaveAssets();
        }

        /// <summary>For changed poses or tools. The rest of the hands stays.</summary>
        [MenuItem("Noel/Setup/Rebuild Arms and Tools")]
        public static void RebuildTools()
        {
            using (var player = new PrefabUtility.EditPrefabContentsScope(PlayerPath))
            {
                Transform hands = player.prefabContentsRoot.GetComponentInChildren<Camera>().transform.Find("Hands");
                for (int i = hands.childCount - 1; i >= 0; i--)
                    Object.DestroyImmediate(hands.GetChild(i).gameObject);
                CreateTools(hands);
            }

            AssetDatabase.SaveAssets();
        }

        private static void AddHands(GameObject root, HandsConfig config)
        {
            // Looking down, the view ray would otherwise hit the player's own capsule.
            root.layer = LayerMask.NameToLayer("Ignore Raycast");
            Transform head = root.GetComponentInChildren<Camera>().transform;
            if (head.Find("Hands") != null)
                return;

            Transform hands = AddGroup(head, "Hands", Vector3.zero);
            Transform anchor = AddGroup(head, "BoxAnchor", new Vector3(0f, -0.085f, 0.36f));
            Transform bag = AddGroup(head, "BagPoint", new Vector3(0.24f, -0.26f, 0.34f));

            if (!root.TryGetComponent(out GiftHands giftHands))
                giftHands = root.AddComponent<GiftHands>();
            SetReferences(giftHands, ("_config", config), ("_anchor", anchor));

            if (!root.TryGetComponent(out GiftInteractor interactor))
                interactor = root.AddComponent<GiftInteractor>();
            SetReferences(interactor,
                ("_config", AssetDatabase.LoadAssetAtPath<PlayerConfig>(PlayerConfigPath)),
                ("_input", AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath)),
                ("_head", head), ("_hands", giftHands));

            SetReferences(hands.gameObject.AddComponent<ToyShow>(), ("_hands", giftHands), ("_anchor", anchor), ("_bag", bag));
            CreateTools(hands);
        }

        private static void CreateTools(Transform parent)
        {
            Material skin = Paint("Hand_Skin", new Color(0.94f, 0.72f, 0.58f), 0.2f);
            Material wool = Paint("Hand_Mitten", new Color(0.16f, 0.45f, 0.28f), 0.05f);
            Material sleeve = Paint("Hand_Sleeve", new Color(0.78f, 0.10f, 0.11f), 0.1f);
            Material fur = Paint("Hand_Fur", new Color(0.97f, 0.95f, 0.92f), 0f);
            Material steel = Paint("Tool_Steel", new Color(0.78f, 0.82f, 0.88f), 0.75f);
            Material wood = Paint("Tool_Wood", new Color(0.50f, 0.28f, 0.14f), 0.3f);
            Material gold = Paint("Tool_Gold", new Color(1f, 0.74f, 0.2f), 0.7f);
            Material glow = GetOrCreateMaterial("Tool_Glow", "Universal Render Pipeline/Unlit",
                m => m.SetColor("_BaseColor", new Color(2.4f, 1.9f, 0.8f)));

            HandMeshes.Hand hold = HandMeshes.LeftHold();
            HandMeshes.Hand pick = HandMeshes.RightPick();
            HandMeshes.Hand grip = HandMeshes.RightGrip();
            Renderer left = CreateHand(parent, "LeftHand", hold.Mesh, skin, sleeve, fur);
            Renderer right = CreateHand(parent, "RightHand", pick.Mesh, skin, sleeve, fur);
            Transform rightHand = right.transform;

            Transform opener = ToolModels.AddLetterOpener(AddTool(rightHand, "LetterOpener"), steel, sleeve, fur, gold);
            Transform scissors = ToolModels.AddScissors(AddTool(rightHand, "Scissors"), 1f, steel, sleeve, null, gold);
            Transform goldenScissors = ToolModels.AddScissors(AddTool(rightHand, "GoldenScissors"), 1.3f, gold, sleeve, fur, gold);
            Transform wand = ToolModels.AddWand(AddTool(rightHand, "Wand"), wood, gold, glow);

            if (!parent.TryGetComponent(out AudioSource audio))
                audio = parent.gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.volume = 0.6f;

            if (!parent.TryGetComponent(out ToolView view))
                view = parent.gameObject.AddComponent<ToolView>();
            SetReferences(view, ("_hands", parent.GetComponentInParent<GiftHands>(true)), ("_leftHand", left), ("_rightHand", right),
                ("_rightMesh", right.GetComponent<MeshFilter>()), ("_audio", audio),
                ("_fetchClip", GameAudio.Load("Grab")), ("_toolUpgrade", ShopSetup.LoadUpgrade("Tool")));

            AudioClip snip = GameAudio.Load("Snip");
            SetTools(view, pick, grip,
                (null, 0f, skin, null), (null, 0f, wool, null), (opener, 0.112f, wool, null),
                (scissors, 0.102f, wool, snip), (goldenScissors, 0.133f, wool, snip), (wand, 0.13f, wool, GameAudio.Load("Sparkle")));
        }

        private static Renderer CreateHand(Transform parent, string name, Mesh mesh, params Material[] materials)
        {
            GameObject hand = AddGroup(parent, name, Vector3.zero).gameObject;
            hand.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = hand.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            return renderer;
        }

        // The bare hand comes from the lower right, with the palm towards the front of the box, which is turned itself.
        private static readonly Quaternion PickTurn = Quaternion.Euler(-18f, 24f, 0f) *
            Quaternion.LookRotation(new Vector3(-0.49f, 0.655f, 0.57f), new Vector3(-0.34f, 0.46f, -0.82f));

        // A tool points to the left and to the box, the arm comes from below.
        private static readonly Vector3 ToolDirection = new Vector3(-0.55f, 0.35f, 0.76f).normalized;
        private static readonly Vector3 ArmDirection = new Vector3(0.25f, 0.75f, 0.6f).normalized;

        /// <summary>The thumb is on the side of the tool where its blade is.</summary>
        private static readonly Quaternion GripTurn = Quaternion.LookRotation(ArmDirection,
            Vector3.Cross(ArmDirection, Vector3.ProjectOnPlane(-ToolDirection, ArmDirection)));

        /// <summary>A tool points along its own Z axis. Its origin is in the fist.</summary>
        private static Transform AddTool(Transform hand, string name)
        {
            Transform tool = AddGroup(hand, name, Vector3.zero);
            tool.localRotation = Quaternion.Inverse(GripTurn) * Quaternion.LookRotation(ToolDirection, new Vector3(0f, 0.4f, -1f));
            return tool;
        }

        private static void SetTools(ToolView view, HandMeshes.Hand pick, HandMeshes.Hand grip,
            params (Transform Model, float Length, Material Glove, AudioClip Sound)[] tools)
        {
            var serialized = new SerializedObject(view);
            SerializedProperty array = serialized.FindProperty("_tools");
            array.arraySize = tools.Length;
            for (int i = 0; i < tools.Length; i++)
            {
                Transform model = tools[i].Model;
                SerializedProperty tool = array.GetArrayElementAtIndex(i);
                tool.FindPropertyRelative("Model").objectReferenceValue = model != null ? model.gameObject : null;
                tool.FindPropertyRelative("BladeA").objectReferenceValue = model != null ? model.Find("BladeA") : null;
                tool.FindPropertyRelative("BladeB").objectReferenceValue = model != null ? model.Find("BladeB") : null;
                tool.FindPropertyRelative("HandMaterial").objectReferenceValue = tools[i].Glove;
                tool.FindPropertyRelative("Hand").objectReferenceValue = model != null ? grip.Mesh : pick.Mesh;
                tool.FindPropertyRelative("HandAngles").vector3Value = (model != null ? GripTurn : PickTurn).eulerAngles;
                tool.FindPropertyRelative("Tip").vector3Value =
                    model != null ? model.localRotation * Vector3.forward * tools[i].Length : pick.FingerTip;
                tool.FindPropertyRelative("Sound").objectReferenceValue = tools[i].Sound;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static Material Paint(string name, Color color, float smoothness) =>
            GetOrCreateMaterial(name, "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", color);
                m.SetFloat("_Smoothness", smoothness);
            });
    }
}
