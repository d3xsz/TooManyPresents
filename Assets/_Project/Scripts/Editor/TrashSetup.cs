using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Noel.Editor.ExtrasSetup;
using static Noel.Editor.FloorDecorSetup;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.HandsSetup;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// The paper of the opened gifts, the sack and the stove. Part of Build Extras; the numbers are in
    /// Data/TrashConfig.asset and the stove's heat in ExtrasData.
    /// </summary>
    internal static class TrashSetup
    {
        private const string PrefabFolder = "Assets/_Project/Prefabs/";
        private const string ConfigPath = "Assets/_Project/Data/TrashConfig.asset";
        private const int Pieces = 8;

        // In the fireplace of the left wall, beside the grinder: where DecorSetup puts it, 0.68 m out of the wall.
        private static readonly Vector3 StovePlace = new Vector3(-FactorySetup.HallWidth / 2f + 0.68f, 0f, 0f);
        // Beside the fireplace, out of the way of the player who feeds it.
        private static readonly Vector3 SweeperHome = new Vector3(-7.75f, 0f, 1.75f);
        private const string DecorPath = "Assets/_Project/Prefabs/HallDecor.prefab";

        public static void Build(Scene scene, TextTable texts)
        {
            TrashConfig config = ExtrasData.Load<TrashConfig>(ConfigPath);
            var serialized = new SerializedObject(config);
            serialized.FindProperty("_heat").objectReferenceValue = ExtrasData.WriteStove();
            serialized.ApplyModifiedPropertiesWithoutUndo();

            TrashHeap heap = CreateHeap(out Mesh[] meshes, out Material[] materials);
            PutIn(scene, "Trash", CreateTrash(config, heap, meshes, materials), Vector3.zero, Vector3.forward);
            RemoveDecorFire();
            PutIn(scene, "Stove", CreateStove(), StovePlace, Vector3.right);
            PutIn(scene, "Sweeper", ElfSetup.CreateSweeper(config), SweeperHome, Vector3.right);
            AddHud(texts);
        }

        internal static void PutIn(Scene scene, string name, GameObject root, Vector3 place, Vector3 facing)
        {
            foreach (AudioSource source in root.GetComponentsInChildren<AudioSource>(true))
                source.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}{name}.prefab");
            Object.DestroyImmediate(root);
            Place(scene, prefab, place);
            foreach (GameObject instance in scene.GetRootGameObjects())
            {
                if (PrefabUtility.GetCorrespondingObjectFromSource(instance) == prefab)
                    instance.transform.SetPositionAndRotation(place, Quaternion.LookRotation(facing));
            }
        }

        private static TrashHeap CreateHeap(out Mesh[] meshes, out Material[] materials)
        {
            var root = new GameObject("TrashHeap");
            var collider = root.AddComponent<BoxCollider>();
            collider.center = Vector3.up * 0.1f;
            collider.size = new Vector3(0.36f, 0.2f, 0.36f);
            Transform model = AddGroup(root.transform, "Model", Vector3.zero);
            Material blue = Paint("Trash_Blue", new Color(0.18f, 0.38f, 0.7f), 0.2f);
            Material pink = Paint("Trash_Pink", new Color(0.86f, 0.42f, 0.55f), 0.2f);
            Material card = Paint("Trash_Card", new Color(0.66f, 0.48f, 0.3f), 0.1f);

            // Every look is one shape in one color: crumpled balls, torn sheets, ribbon curls, a squashed box and strips.
            var looks = new (string Shape, Material Material)[]
            {
                ("Ball", Red), ("Ball", Green), ("Ball", Snow),
                ("Sheet", Gold), ("Sheet", blue), ("Sheet", Red),
                ("Curl", Red), ("Curl", Gold),
                ("Box", card), ("Box", Green),
                ("Strips", Snow), ("Strips", pink)
            };
            materials = new Material[looks.Length];
            meshes = new Mesh[looks.Length];
            var pieces = new Object[looks.Length];
            var random = new System.Random(7);
            for (int i = 0; i < looks.Length; i++)
            {
                materials[i] = looks[i].Material;
                ModelBuilder b = BuildLook(looks[i].Shape, looks[i].Material, random, out float lift);
                Renderer piece = AddMesh(model, $"Trash_{looks[i].Shape}_{i}", b, Vector3.up * lift);
                meshes[i] = piece.GetComponent<MeshFilter>().sharedMesh;
                pieces[i] = piece.gameObject;
            }

            var heap = root.AddComponent<TrashHeap>();
            SetReferences(heap, ("_collider", collider));
            var view = root.AddComponent<TrashHeapView>();
            SetReferences(view, ("_heap", heap), ("_model", model));
            SetReferenceArray(view, "_pieces", pieces);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "TrashHeap.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<TrashHeap>();
        }

        private static float Next(System.Random random, float from, float to) => from + (float)random.NextDouble() * (to - from);

        // Each shape sits on the floor; lift is the height of its middle.
        private static ModelBuilder BuildLook(string shape, Material material, System.Random random, out float lift)
        {
            const float Size = 0.17f;
            var b = new ModelBuilder();
            switch (shape)
            {
                case "Sheet":
                    // A torn sheet of wrapping paper, folded twice, one corner up.
                    b.Box(material, new Vector3(-0.05f, 0f, 0f), new Vector3(0.14f, 0.008f, 0.2f), 0.003f, Quaternion.Euler(0f, 8f, 6f), 1)
                        .Box(material, new Vector3(0.07f, 0.02f, 0.01f), new Vector3(0.12f, 0.008f, 0.18f), 0.003f, Quaternion.Euler(0f, -4f, -22f), 1)
                        .Box(material, new Vector3(0.0f, 0.035f, -0.06f), new Vector3(0.08f, 0.008f, 0.07f), 0.003f, Quaternion.Euler(-35f, 25f, 10f), 1);
                    lift = 0.01f;
                    break;
                case "Curl":
                    // A ribbon that curls up from the floor.
                    for (int step = 0; step < 14; step++)
                    {
                        float angle = step * 0.75f;
                        float radius = 0.035f + step * 0.0035f;
                        var place = new Vector3(Mathf.Cos(angle) * radius, 0.01f + step * 0.006f, Mathf.Sin(angle) * radius);
                        b.Box(material, place, new Vector3(0.012f, 0.03f, 0.03f), 0.004f, Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f), 1);
                    }

                    lift = 0.01f;
                    break;
                case "Box":
                    // A small gift box stepped flat.
                    b.Box(material, Vector3.zero, new Vector3(0.2f, 0.03f, 0.17f), 0.008f, Quaternion.Euler(4f, 12f, -3f), 1)
                        .Box(material, new Vector3(0.06f, 0.03f, 0.02f), new Vector3(0.1f, 0.012f, 0.13f), 0.005f, Quaternion.Euler(0f, 30f, 18f), 1);
                    lift = 0.016f;
                    break;
                case "Strips":
                    // Shreds of paper thrown in a little pile.
                    for (int strip = 0; strip < 6; strip++)
                    {
                        var place = new Vector3(Next(random, -0.05f, 0.05f), 0.006f + strip * 0.006f, Next(random, -0.05f, 0.05f));
                        b.Box(material, place, new Vector3(0.018f, 0.006f, Next(random, 0.12f, 0.18f)), 0.002f,
                            Quaternion.Euler(Next(random, -10f, 10f), Next(random, 0f, 180f), Next(random, -12f, 12f)), 1);
                    }

                    lift = 0.004f;
                    break;
                default:
                    // Three crossing sheets make a crumpled ball.
                    for (int sheet = 0; sheet < 3; sheet++)
                    {
                        var shift = new Vector3(Next(random, -0.5f, 0.5f), Next(random, -0.5f, 0.5f), Next(random, -0.5f, 0.5f)) * Size * 0.25f;
                        b.Box(material, shift, new Vector3(Size, Size * 0.8f, Size * 0.9f) * (1f - sheet * 0.12f), Size * 0.3f,
                            Quaternion.Euler(random.Next(0, 90), random.Next(0, 90), random.Next(0, 90)), 1);
                    }

                    lift = Size * 0.42f;
                    break;
            }

            return b;
        }

        private static GameObject CreateTrash(TrashConfig config, TrashHeap heap, Mesh[] meshes, Material[] materials)
        {
            var root = new GameObject("Trash");
            var trash = root.AddComponent<PaperTrash>();
            SetReferences(trash, ("_config", config), ("_heapPrefab", heap));

            ParticleSystem scraps = CreateParticles(root.transform, "Scraps", ExtrasSetup.Scraps, new Vector3(0.06f, 0.08f, 1f), 2.6f, 0.7f);
            ParticleSystem.MainModule main = scraps.main;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.85f, 0.12f, 0.12f), new Color(1f, 0.95f, 0.88f)) { mode = ParticleSystemGradientMode.TwoColors };
            main.gravityModifier = -0.2f;
            var pops = new Object[4];
            for (int i = 0; i < pops.Length; i++)
            {
                AudioSource pop = ChimneySetup.AddFlatSound(root.transform, "Pop_" + i, null, 0.75f);
                pops[i] = pop;
            }

            var feedback = root.AddComponent<TrashFeedback>();
            SetReferences(feedback, ("_scraps", scraps), ("_refuseClip", GameAudio.Load("Deny")));
            // Soft rustles made by tools/audio/paper_pick.py.
            SetReferenceArray(feedback, "_crumpleClips", new Object[] { GameAudio.Load("PaperPick_1"), GameAudio.Load("PaperPick_2"), GameAudio.Load("PaperPick_3") });
            SetReferenceArray(feedback, "_pops", pops);
            SetReferenceArray(feedback, "_meshes", meshes);
            SetReferenceArray(feedback, "_materials", materials);
            return root;
        }

        // An open hearth of bricks: the fire burns on logs behind a low iron rail, under a hood and a pipe into the wall.
        // The fireplace had a fire of its own before the stove moved into it.
        private static void RemoveDecorFire()
        {
            using var decor = new PrefabUtility.EditPrefabContentsScope(DecorPath);
            Transform fireplace = decor.prefabContentsRoot.transform.Find("Fireplace");
            foreach (string name in new[] { "Flames", "FireGlow" })
            {
                Transform old = fireplace != null ? fireplace.Find(name) : null;
                if (old != null)
                    Object.DestroyImmediate(old.gameObject);
            }
        }

        /// <summary>
        /// The fire in the fireplace (its frame and logs come from DecorSetup), in the frame of the fireplace: it
        /// opens to +Z, its front is 0.68 m out. Embers, two layers of flames, sparks, light and crackling.
        /// </summary>
        private static GameObject CreateStove()
        {
            var root = new GameObject("Stove");
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.75f, 0.82f);
            collider.size = new Vector3(1.7f, 1.5f, 0.3f);
            Transform body = AddGroup(root.transform, "Body", Vector3.zero);

            Material coal = GetOrCreateMaterial("Stove_Coals", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(0.12f, 0.05f, 0.03f));
                m.SetFloat("_Smoothness", 0.2f);
            });
            GrinderSetup.EnsureGlow(coal);
            var b = new ModelBuilder();
            float[,] lumps = { { -0.3f, 0.3f, 0.16f }, { -0.1f, 0.45f, 0.14f }, { 0.12f, 0.28f, 0.17f }, { 0.32f, 0.42f, 0.13f }, { 0f, 0.55f, 0.12f }, { -0.38f, 0.5f, 0.1f }, { 0.4f, 0.24f, 0.11f } };
            for (int i = 0; i < lumps.GetLength(0); i++)
                b.Box(coal, new Vector3(lumps[i, 0], 0.03f, lumps[i, 1]), new Vector3(lumps[i, 2], 0.07f, lumps[i, 2] * 0.8f), 0.025f);
            Renderer coals = AddMesh(body, "Coals", b, Vector3.zero);

            Transform fire = AddGroup(body, "Fire", new Vector3(0f, 0.3f, 0.4f));
            var light = AddGroup(body, "Light", new Vector3(0f, 0.8f, 1.3f)).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.52f, 0.2f);
            light.range = 9f;
            light.shadows = LightShadows.None;

            Material flame = GetOrCreateMaterial("Stove_Flame", "Universal Render Pipeline/Particles/Unlit", m =>
            {
                m.SetTexture("_BaseMap", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
                m.SetColor("_BaseColor", new Color(1.6f, 1.6f, 1.6f));
                ChristmasPack.MakeTransparent(m, UnityEngine.Rendering.BlendMode.One);
            });

            ParticleSystem flames = AddFire(body, "Flames", flame, fire.localPosition, new Vector3(0.85f, 0.3f, 0.05f), 0.5f, 0.9f,
                new Color(1f, 0.62f, 0.2f), new Color(1f, 0.3f, 0.05f), new Color(0.55f, 0.06f, 0.02f), 0.35f);
            ParticleSystem core = AddFire(body, "Core", flame, fire.localPosition + new Vector3(0f, -0.05f, 0f), new Vector3(0.55f, 0.15f, 0.05f), 0.35f, 0.6f,
                new Color(1f, 0.95f, 0.7f), new Color(1f, 0.75f, 0.3f), new Color(1f, 0.4f, 0.08f), 0.2f);
            ParticleSystem embers = AddFire(body, "Embers", flame, fire.localPosition, new Vector3(0.8f, 0.3f, 0.05f), 1.4f, 2.2f,
                new Color(1f, 0.85f, 0.4f), new Color(1f, 0.5f, 0.1f), new Color(0.8f, 0.15f, 0.02f), 1.2f);
            ParticleSystem.MainModule sparks = embers.main;
            sparks.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.06f);
            ParticleSystem.NoiseModule drift = embers.noise;
            drift.strength = 0.6f;
            drift.frequency = 0.8f;

            // Smoke goes up the chimney, so only a little shows at the top of the opening.
            var steam = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Grinder_Steam.mat");
            ParticleSystem smoke = CreateLoop(body, "Smoke", steam, new Vector3(0f, 1.15f, 0.25f), new Color(0.35f, 0.33f, 0.32f, 0.35f), 0.4f, 0.4f, 1.6f, -0.05f);

            ParticleSystem burst = AddFire(body, "Burst", flame, fire.localPosition, new Vector3(0.5f, 0.2f, 0.05f), 2.4f, 0.7f,
                new Color(1f, 0.9f, 0.5f), new Color(1f, 0.45f, 0.08f), new Color(0.7f, 0.1f, 0.02f), 0.18f);
            ParticleSystem.MainModule pop = burst.main;
            pop.loop = false;
            pop.playOnAwake = false;
            ParticleSystem.EmissionModule none = burst.emission;
            none.rateOverTime = 0f;

            AudioSource crackle = PileSetup.AddSound(body, "Crackle", GameAudio.Load("Fire"), 0.12f);
            crackle.loop = true;
            crackle.playOnAwake = true;
            crackle.transform.localPosition = fire.localPosition;
            AudioSource audio = PileSetup.AddSound(body, "Audio", null, 0.9f);
            audio.transform.localPosition = fire.localPosition;

            var stove = root.AddComponent<Stove>();
            SetReferences(root.AddComponent<StoveView>(), ("_stove", stove), ("_body", body), ("_light", light),
                ("_flames", flames), ("_core", core), ("_embers", embers), ("_smoke", smoke), ("_burst", burst), ("_coals", coals),
                ("_crackle", crackle), ("_audio", audio),
                ("_landClip", GameAudio.Load("Thud")), ("_roarClip", GameAudio.Load("Wind")), ("_refuseClip", GameAudio.Load("Deny")));
            return root;
        }

        /// <summary>Soft glowing puffs that rise from a flat box, change color and shrink as they go.</summary>
        private static ParticleSystem AddFire(Transform parent, string name, Material material, Vector3 place, Vector3 area, float speed,
            float seconds, Color hot, Color warm, Color cold, float size)
        {
            var system = AddGroup(parent, name, place).gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 400;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(seconds * 0.6f, seconds);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.startColor = Color.white;

            // A box blows along its own forward axis, which points up here.
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.scale = area;

            ParticleSystem.NoiseModule noise = system.noise;
            noise.enabled = true;
            noise.strength = 0.25f;
            noise.frequency = 1.5f;
            noise.scrollSpeed = 1f;

            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(hot, 0f), new GradientColorKey(warm, 0.4f), new GradientColorKey(cold, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.9f, 0.12f), new GradientAlphaKey(0.5f, 0.6f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            color.color = gradient;
            ParticleSystem.SizeOverLifetimeModule shrink = system.sizeOverLifetime;
            shrink.enabled = true;
            shrink.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0.15f)));
            system.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return system;
        }

        private static ParticleSystem CreateLoop(Transform parent, string name, Material material, Vector3 place, Color color, float size, float speed,
            float seconds, float gravity)
        {
            var system = AddGroup(parent, name, place).gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 200;
            main.startLifetime = new ParticleSystem.MinMaxCurve(seconds * 0.6f, seconds);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = color;
            main.gravityModifier = gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            ParticleSystem.SizeOverLifetimeModule fade = system.sizeOverLifetime;
            fade.enabled = true;
            fade.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0f)));
            system.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return system;
        }

        // A copy of the bag above the keys.
        private static void AddHud(TextTable texts)
        {
            using var hud = new PrefabUtility.EditPrefabContentsScope("Assets/_Project/Prefabs/Hud.prefab");
            Transform root = hud.prefabContentsRoot.transform;
            Transform old = root.Find("Sack");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            Transform bag = root.Find("Bag");
            GameObject sack = Object.Instantiate(bag.gameObject, root);
            sack.name = "Sack";
            sack.transform.SetSiblingIndex(bag.GetSiblingIndex() + 1);
            ((RectTransform)sack.transform).anchoredPosition = new Vector2(-32f, 276f);
            var bagHud = sack.GetComponent<BagHud>();
            var source = new SerializedObject(bagHud);
            var view = sack.AddComponent<SackHud>();
            SetReferences(view, ("_texts", texts), ("_label", source.FindProperty("_label").objectReferenceValue),
                ("_value", source.FindProperty("_value").objectReferenceValue), ("_bar", source.FindProperty("_bar").objectReferenceValue),
                ("_punch", source.FindProperty("_punch").objectReferenceValue), ("_group", sack.AddComponent<CanvasGroup>()));
            var target = new SerializedObject(view);
            target.FindProperty("_normalColor").colorValue = source.FindProperty("_normalColor").colorValue;
            target.FindProperty("_fullColor").colorValue = source.FindProperty("_fullColor").colorValue;
            target.ApplyModifiedPropertiesWithoutUndo();
            Object.DestroyImmediate(bagHud);
        }
    }
}
