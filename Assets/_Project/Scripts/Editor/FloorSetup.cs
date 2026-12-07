using System.IO;
using Noel.Gameplay;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the floors of the factory: their boxes, piles and values, and adds the floors and the blasts
    /// to the game systems. Existing assets are kept; delete one to rebuild it.
    /// </summary>
    public static class FloorSetup
    {
        internal const string FactoryPath = Folder + "/FactoryConfig.asset";

        private const string Folder = "Assets/_Project/Data/Floors";
        private const string BlastPath = "Assets/_Project/Data/BlastConfig.asset";
        internal const string SystemsPath = "Assets/_Project/Prefabs/GameSystems.prefab";
        private const int BoxPool = 48;

        private sealed class Floor
        {
            public string Name;
            public int Gifts;
            public Vector2 Radius;
            public double ToyValue;
            public float Toughness;

            /// <summary>Four for small boxes, two for ribboned ones, two for giant ones. Null: the first boxes of the game.</summary>
            public (string Paper, string Ribbon)[] Looks;

            /// <summary>Worth 1, 1, 1, 2, 2, 3, 4, 8, 10, 15, 25, 40 and 100.</summary>
            public string[] Toys;
        }

        // Starting values from the balance simulation in docs/gdd.md; tune them in the assets.
        private static readonly Floor[] Floors =
        {
            new Floor { Name = "Attic", Gifts = 1200, Radius = new Vector2(3.2f, 3.4f), ToyValue = 1d, Toughness = 1f },
            new Floor
            {
                Name = "Workshop", Gifts = 3000, Radius = new Vector2(4.5f, 4.8f), ToyValue = 2d, Toughness = 5f,
                Looks = new[]
                {
                    ("Orange", "White"), ("Lime", "Red"), ("Yellow", "Red"), ("Sky", "White"),
                    ("Sky", "Gold"), ("Orange", "Gold"), ("Lime", "Gold"), ("Yellow", "Red")
                },
                Toys = new[]
                {
                    "ChocolateCookie", "Pinecone", "Ball", "HandBell", "Mug", "GingerHeart", "Hat", "RedTeddy", "Firecracker",
                    "Train", "SnowGlobe", "GingerHouse", "Sleigh"
                }
            },
            new Floor
            {
                Name = "IceCellar", Gifts = 6000, Radius = new Vector2(5.7f, 6.1f), ToyValue = 4.4d, Toughness = 20f,
                Looks = new[]
                {
                    ("Ice", "White"), ("Silver", "Gold"), ("Navy", "White"), ("Mint", "Red"),
                    ("Navy", "Gold"), ("Ice", "Red"), ("Silver", "Red"), ("Navy", "White")
                },
                Toys = new[]
                {
                    "SnowflakeCookie", "JamCookie", "Pinecone", "Bell", "HandBell", "Gingerbread", "Hat", "Teddy", "Snowman",
                    "TallSnowman", "WoodenSleigh", "GingerHouse", "Sleigh"
                }
            },
            new Floor
            {
                Name = "BoilerRoom", Gifts = 9000, Radius = new Vector2(6.7f, 7.1f), ToyValue = 9.8d, Toughness = 90f,
                Looks = new[]
                {
                    ("Ember", "Gold"), ("Coal", "Red"), ("Copper", "White"), ("Wine", "Gold"),
                    ("Coal", "Gold"), ("Ember", "White"), ("Wine", "White"), ("Copper", "Gold")
                },
                Toys = new[]
                {
                    "Candle", "Pie", "ChocolateCookie", "HotChocolate", "Bell", "Pudding", "Hat", "RedTeddy", "Nutcracker",
                    "CandleArch", "Fireplace", "GingerHouse", "Sleigh"
                }
            },
            new Floor
            {
                Name = "GroundFloor", Gifts = 10000, Radius = new Vector2(7f, 7.5f), ToyValue = 23d, Toughness = 400f,
                Looks = new[]
                {
                    ("Royal", "Gold"), ("Ruby", "Gold"), ("Emerald", "Gold"), ("Pearl", "Red"),
                    ("Pearl", "Gold"), ("Ruby", "White"), ("Royal", "White"), ("Emerald", "Red")
                },
                Toys = new[]
                {
                    "StarCookie", "CandyCane", "Ball", "SilverBell", "HotChocolate", "Pudding", "Hat", "Wreath", "LittleTree",
                    "Train", "SnowGlobe", "CakeTower", "Sleigh"
                }
            }
        };

        [MenuItem("Noel/Setup/Build Floors")]
        public static void Build()
        {
            CreateFolder(Folder);
            CreateBlastingBox();

            var floors = new Object[Floors.Length];
            for (int i = 0; i < floors.Length; i++)
                floors[i] = GetOrCreateFloor(Floors[i], i + 1);

            var factory = GetOrCreate<FactoryConfig>(FactoryPath, serialized => SetArray(serialized.FindProperty("_floors"), floors));
            AddToSystems(factory, GetOrCreate<BlastConfig>(BlastPath, _ => { }));
            AssetDatabase.SaveAssets();
        }

        /// <summary>The same on every floor, so the player always knows it.</summary>
        private static void CreateBlastingBox()
        {
            GiftSetup.GetOrCreateType("Blast", "blast", 1f, 10, false, 0.41f, 1.2f, null,
                new[] { ("Powder", "Gold") }, ("Hat", 20f), ("Teddy", 40f), ("Nutcracker", 40f));

            var type = LoadType("Blast");
            var serialized = new SerializedObject(type);
            serialized.FindProperty("_blastCount").intValue = 6;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static FloorConfig GetOrCreateFloor(Floor floor, int number)
        {
            string suffix = floor.Looks != null ? "_" + floor.Name : string.Empty;
            if (floor.Looks != null)
                CreateTypes(floor, suffix);

            var pile = GetOrCreate<PileConfig>($"{Folder}/{number}_{floor.Name}_Pile.asset", serialized =>
            {
                serialized.FindProperty("_totalGifts").intValue = floor.Gifts;
                serialized.FindProperty("_radius").vector2Value = floor.Radius;
                serialized.FindProperty("_boxPool").intValue = BoxPool;
                SetArray(serialized.FindProperty("_types"), LoadType("Small" + suffix), LoadType("Ribboned" + suffix),
                    LoadType("Giant" + suffix), LoadType("Star"), LoadType("Blast"));
            });

            return GetOrCreate<FloorConfig>($"{Folder}/{number}_{floor.Name}.asset", serialized =>
            {
                serialized.FindProperty("_nameKey").stringValue = $"floor.{number}.name";
                serialized.FindProperty("_pile").objectReferenceValue = pile;
                serialized.FindProperty("_toyValue").doubleValue = floor.ToyValue;
                serialized.FindProperty("_toughness").floatValue = floor.Toughness;
            });
        }

        // Every floor has the same chances for the same values, only with other paper and other toys.
        private static void CreateTypes(Floor floor, string suffix)
        {
            string[] t = floor.Toys;

            GiftSetup.GetOrCreateType("Small" + suffix, "small", 70f, 6, false, 0.40f, 1f, null,
                new[] { floor.Looks[0], floor.Looks[1], floor.Looks[2], floor.Looks[3] },
                (t[0], 22f), (t[1], 22f), (t[2], 20f), (t[3], 14f), (t[4], 10f), (t[5], 8f), (t[6], 3.5f), (t[7], 0.5f));
            GiftSetup.GetOrCreateType("Ribboned" + suffix, "ribboned", 23f, 8, false, 0.41f, 1.1f, null,
                new[] { floor.Looks[4], floor.Looks[5] },
                (t[4], 26f), (t[5], 26f), (t[6], 22f), (t[7], 14f), (t[8], 8f), (t[9], 4f));
            GiftSetup.GetOrCreateType("Giant" + suffix, "giant", 5f, 14, false, 0.42f, 1.5f, null,
                new[] { floor.Looks[6], floor.Looks[7] },
                (t[7], 22f), (t[8], 24f), (t[9], 22f), (t[10], 18f), (t[11], 10f), (t[12], 4f));
        }

        private static void AddToSystems(FactoryConfig factory, BlastConfig blast)
        {
            using var systems = new PrefabUtility.EditPrefabContentsScope(SystemsPath);
            GameObject root = systems.prefabContentsRoot;
            if (!root.TryGetComponent(out FloorSystem floors))
                floors = root.AddComponent<FloorSystem>();
            if (!root.TryGetComponent(out GiftBlast blasts))
                blasts = root.AddComponent<GiftBlast>();
            SetReferences(floors, ("_config", factory), ("_autoSave", root.GetComponent<AutoSave>()));
            SetReferences(blasts, ("_config", blast));
        }

        internal static T GetOrCreate<T>(string path, System.Action<SerializedObject> setUp) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;

            asset = ScriptableObject.CreateInstance<T>();
            var serialized = new SerializedObject(asset);
            setUp(serialized);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        internal static GiftBoxType LoadType(string name) => Load<GiftBoxType>($"{GiftSetup.TypeFolder}/{name}.asset");

        internal static GiftBox LoadBox() => Load<GameObject>(GiftSetup.BoxPath).GetComponent<GiftBox>();

        internal static Material Paper(string name) => Load<Material>($"Assets/_Project/Materials/Wrap_{name}.mat");

        internal static Material Ribbon(string name) => Load<Material>($"Assets/_Project/Materials/Ribbon_{name}.mat");

        private static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            return asset != null ? asset : throw new FileNotFoundException("Run the earlier setup commands first.", path);
        }
    }
}
