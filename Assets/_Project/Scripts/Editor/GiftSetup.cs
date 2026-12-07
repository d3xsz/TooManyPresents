using System.Collections.Generic;
using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the gift boxes: how they are opened in the hands,
    /// their types and the opening feedback. Run Build Toys first. Anything that already exists is kept;
    /// delete an asset to rebuild it. After rebuilding the feedback, run Build Juice again.
    /// </summary>
    public static class GiftSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";
        internal const string BoxPath = "Assets/_Project/Prefabs/GiftBox.prefab";
        private const string FeedbackPath = "Assets/_Project/Prefabs/GiftFeedback.prefab";
        internal const string TypeFolder = "Assets/_Project/Data/GiftBoxTypes";
        private const int AudioSourceCount = 12;

        [MenuItem("Noel/Setup/Build Gift Boxes")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            CreateFolder(TypeFolder);
            GiftShapeSetup.Build();
            GetOrCreatePrefab(BoxPath, CreateBox);
            CreateTypes();
            Place(scene, GetOrCreatePrefab(FeedbackPath, CreateFeedback), Vector3.zero);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        // Starting values from the balance simulation in docs/gdd.md; tune them in the assets.
        private static void CreateTypes()
        {
            GetOrCreateType("Small", "small", 70f, 6, false, 0.40f, 1f, null,
                new[] { ("Red", "Gold"), ("Green", "Red"), ("Cream", "Red"), ("Blue", "White") },
                ("CandyCane", 22f), ("Cookie", 22f), ("Ball", 20f), ("Bell", 14f), ("Mug", 10f), ("Gingerbread", 8f),
                ("Hat", 3.5f), ("Teddy", 0.5f));
            GetOrCreateType("Ribboned", "ribboned", 23f, 8, false, 0.41f, 1.1f, null,
                new[] { ("Pink", "White"), ("Teal", "Gold") },
                ("Mug", 26f), ("Gingerbread", 26f), ("Hat", 22f), ("Teddy", 14f), ("Nutcracker", 8f), ("Train", 4f));
            GetOrCreateType("Giant", "giant", 5f, 14, false, 0.42f, 1.5f, null,
                new[] { ("Red", "White"), ("Blue", "Gold") },
                ("Teddy", 22f), ("Nutcracker", 24f), ("Train", 22f), ("SnowGlobe", 18f), ("GingerHouse", 10f), ("Sleigh", 4f));
            GetOrCreateType("Star", "star", 1f, 6, true, 0.41f, 1.15f, GameAudio.Load("StarJingle"),
                new[] { ("Purple", "Gold") },
                ("Nutcracker", 50f), ("Train", 30f), ("SnowGlobe", 20f));
        }

        /// <summary>The id may be the same on several floors, because every floor has its own pile.</summary>
        internal static void GetOrCreateType(string name, string id, float weight, int strokes, bool startsSnowstorm,
            float size, float heldScale, AudioClip jingle, (string Paper, string Ribbon)[] looks,
            params (string Toy, float Weight)[] toys)
        {
            string path = $"{TypeFolder}/{name}.asset";
            if (AssetDatabase.LoadAssetAtPath<GiftBoxType>(path) != null)
                return;

            var type = ScriptableObject.CreateInstance<GiftBoxType>();
            var serialized = new SerializedObject(type);
            serialized.FindProperty("_id").stringValue = id;
            serialized.FindProperty("_weight").floatValue = weight;
            serialized.FindProperty("_strokeCount").intValue = strokes;
            serialized.FindProperty("_startsSnowstorm").boolValue = startsSnowstorm;
            GiftShapeSetup.Assign(serialized);
            serialized.FindProperty("_size").floatValue = size;
            serialized.FindProperty("_heldScale").floatValue = heldScale;
            serialized.FindProperty("_openJingle").objectReferenceValue = jingle;

            SerializedProperty lookArray = serialized.FindProperty("_looks");
            lookArray.arraySize = looks.Length;
            for (int i = 0; i < looks.Length; i++)
            {
                SerializedProperty look = lookArray.GetArrayElementAtIndex(i);
                look.FindPropertyRelative("Wrap").objectReferenceValue = FloorSetup.Paper(looks[i].Paper);
                look.FindPropertyRelative("Ribbon").objectReferenceValue = FloorSetup.Ribbon(looks[i].Ribbon);
            }

            SerializedProperty toyArray = serialized.FindProperty("_toys");
            toyArray.arraySize = toys.Length;
            for (int i = 0; i < toys.Length; i++)
            {
                SerializedProperty drop = toyArray.GetArrayElementAtIndex(i);
                drop.FindPropertyRelative("Toy").objectReferenceValue = ToySetup.Load(toys[i].Toy);
                drop.FindPropertyRelative("Weight").floatValue = toys[i].Weight;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(type, path);
        }

        internal static CombineInstance Cube(Vector3 center, Vector3 size, float roll) => new CombineInstance
        {
            mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx"),
            transform = Matrix4x4.TRS(center, Quaternion.Euler(0f, 0f, roll), size)
        };

        // The box is modelled as a 1 m cube standing on its pivot. No collider: it is only ever in somebody's hands.
        private static GameObject CreateBox()
        {
            var root = new GameObject();
            Transform visual = AddGroup(root.transform, "Visual", Vector3.zero);
            Transform wrap = AddGroup(visual, "Paper", Vector3.zero);
            Renderer[] pieces = CreatePaper(wrap, FloorSetup.Paper("Red"));

            var box = root.AddComponent<GiftBox>();
            var view = root.AddComponent<GiftBoxView>();
            SetReferences(view, ("_box", box), ("_visual", visual));
            SetReferenceArray(view, "_paper", pieces);
            GiftShapeSetup.AddToBox(root);
            CartonSetup.Add(visual, view);
            return root;
        }

        /// <summary>Two pieces per visible side. The ones the player sees best go first and in turn.</summary>
        private static Renderer[] CreatePaper(Transform parent, Material material)
        {
            var center = new Vector3(0f, 0.5f, 0f);
            Quaternion front = Quaternion.identity;
            Quaternion top = Quaternion.Euler(90f, 0f, 0f);
            Quaternion left = Quaternion.Euler(0f, 90f, 0f);
            Quaternion right = Quaternion.Euler(0f, -90f, 0f);
            Quaternion back = Quaternion.Euler(0f, 180f, 0f);
            (Quaternion Side, float Half)[] order =
            {
                (front, -1f), (top, 1f), (left, 1f), (front, 1f), (right, -1f),
                (top, -1f), (left, -1f), (right, 1f), (back, -1f), (back, 1f)
            };

            var pieces = new Renderer[order.Length];
            for (int i = 0; i < order.Length; i++)
            {
                Vector3 offset = order[i].Side * new Vector3(order[i].Half * 0.25f, 0f, -0.495f);
                Renderer piece = AddPart(parent, "Piece_" + i, center + offset, new Vector3(0.5f, 1f, 0.012f), material);
                piece.transform.localRotation = order[i].Side;
                pieces[i] = piece;
            }

            return pieces;
        }

        internal static Transform AddGroup(Transform parent, string name, Vector3 position)
        {
            Transform group = new GameObject(name).transform;
            group.SetParent(parent, false);
            group.localPosition = position;
            return group;
        }

        internal static Renderer AddPart(Transform parent, string name, Vector3 position, Vector3 size, Material material,
            PrimitiveType shape = PrimitiveType.Cube)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = name;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;

            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }

        private static GameObject CreateFeedback()
        {
            Material material = GetOrCreateMaterial("GiftParticle", "Universal Render Pipeline/Particles/Unlit", m =>
            {
                // Scraps of paper are visible from both sides.
                m.SetFloat("_Cull", 0f);
            });

            var root = new GameObject();
            ParticleSystem paper = CreateParticles(root.transform, "Paper", material, new Vector3(0.09f, 0.12f, 1f), 2.6f, 1.2f);
            ParticleSystem ribbon = CreateParticles(root.transform, "RibbonBits", material, new Vector3(0.03f, 0.18f, 1f), 2f, 0.8f);
            ParticleSystem heldPaper = CreateHeldParticles(root.transform, "HeldPaper", material, new Vector3(0.016f, 0.022f, 1f), 0.9f);
            ParticleSystem heldRibbon = CreateHeldParticles(root.transform, "HeldRibbonBits", material, new Vector3(0.005f, 0.032f, 1f), 0.7f);

            var sources = new Object[AudioSourceCount];
            for (int i = 0; i < sources.Length; i++)
            {
                var source = AddGroup(root.transform, "Audio_" + i, Vector3.zero).gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0.6f;
                source.minDistance = 3f;
                source.maxDistance = 25f;
                sources[i] = source;
            }

            var feedback = root.AddComponent<GiftFeedback>();
            SetReferences(feedback, ("_paper", paper), ("_ribbon", ribbon), ("_heldPaper", heldPaper), ("_heldRibbon", heldRibbon),
                ("_openClip", GameAudio.Load("Pop")), ("_ribbonClip", GameAudio.Load("Ribbon")));
            SetReferenceArray(feedback, "_sources", sources);
            SetReferenceArray(feedback, "_tearClips",
                GameAudio.Load("Tear_1"), GameAudio.Load("Tear_2"), GameAudio.Load("Tear_3"));
            return root;
        }

        private static ParticleSystem CreateHeldParticles(Transform parent, string name, Material material, Vector3 size, float speed)
        {
            ParticleSystem system = CreateParticles(parent, name, material, size, speed, 0.7f);
            ParticleSystem.MainModule main = system.main;
            main.gravityModifier = 0.12f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.radius = 0.05f;
            return system;
        }

        internal static ParticleSystem CreateParticles(Transform parent, string name, Material material,
            Vector3 size, float speed, float lifetime)
        {
            var system = AddGroup(parent, name, Vector3.zero).gameObject.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 600;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.7f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.gravityModifier = 0.45f;
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(size.x * 0.6f, size.x);
            main.startSizeY = new ParticleSystem.MinMaxCurve(size.y * 0.6f, size.y);
            main.startSizeZ = size.z;
            main.startRotation3D = true;
            var anyAngle = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.startRotationX = anyAngle;
            main.startRotationY = anyAngle;
            main.startRotationZ = anyAngle;

            // Bursts come from scripts only.
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.2f;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            ParticleSystem.LimitVelocityOverLifetimeModule drag = system.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.drag = 1.5f;

            ParticleSystem.RotationOverLifetimeModule spin = system.rotationOverLifetime;
            spin.enabled = true;
            spin.separateAxes = true;
            var anySpin = new ParticleSystem.MinMaxCurve(-6f, 6f);
            spin.x = anySpin;
            spin.y = anySpin;
            spin.z = anySpin;

            ParticleSystem.SizeOverLifetimeModule shrink = system.sizeOverLifetime;
            shrink.enabled = true;
            shrink.size = new ParticleSystem.MinMaxCurve(1f,
                new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f)));

            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            renderer.alignment = ParticleSystemRenderSpace.World;
            renderer.sharedMaterial = material;
            return system;
        }
    }
}
