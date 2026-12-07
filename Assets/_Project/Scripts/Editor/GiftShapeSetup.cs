using System;
using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.SetupUtility;
using Object = UnityEngine.Object;

namespace Noel.Editor
{
    /// <summary>
    /// Builds the shapes of all boxes out of the models of the Poly Christmas pack, their papers and
    /// ribbons, and tells every type of box which ones it has. Can be run again after changing a size.
    /// </summary>
    public static class GiftShapeSetup
    {
        private const string ShapeFolder = "Assets/_Project/Data/GiftShapes";
        private const string MeshFolder = "Assets/_Project/Art/Gifts";

        // Width and depth up to 1.04 fit into a cell of the pile.
        private static readonly (string Name, string Model, Vector3 Size)[] Plain =
        {
            ("Cube", "Cube_B", new Vector3(1f, 0.97f, 1f)),
            ("Little", "Cube_A", new Vector3(0.72f, 0.70f, 0.72f)),
            ("Flat", "Cube_A", new Vector3(1.02f, 0.42f, 0.92f)),
            ("Long", "Long_B", new Vector3(1.03f, 0.50f, 0.64f)),
            ("Tall", "Cube_B", new Vector3(0.66f, 1.40f, 0.66f)),
            ("Wide", "Cube_A", new Vector3(1f, 1.15f, 0.66f)),

            ("LidCube", "Cube_C", new Vector3(0.96f, 0.92f, 0.96f)),
            ("LidLong", "Long_C", new Vector3(1.03f, 0.62f, 0.74f)),
            ("LidTall", "Cube_D", new Vector3(0.74f, 1.30f, 0.74f)),
            ("LidFlat", "Cube_C", new Vector3(1.02f, 0.52f, 1.02f)),

            ("Big", "Cube_C", new Vector3(1.03f, 1.30f, 1.03f)),
            ("BigTall", "Cube_D", new Vector3(0.92f, 1.75f, 0.92f))
        };

        private static readonly (string Id, string[] Shapes)[] Types =
        {
            ("small", new[] { "Cube", "Cube", "Little", "Flat", "Long", "Tall", "Wide" }),
            ("ribboned", new[] { "LidCube", "LidLong", "LidTall", "LidFlat" }),
            ("giant", new[] { "Big", "BigTall" }),
            ("star", new[] { "Star" }),
            ("blast", new[] { "LidCube" }),
            ("matryoshka", new[] { "Matryoshka" }),
            ("locked", new[] { "Locked" }),
            ("runner", new[] { "Runner" })
        };

        [MenuItem("Noel/Setup/Rebuild Gift Shapes")]
        public static void Rebuild()
        {
            Build();
            using (var box = new PrefabUtility.EditPrefabContentsScope(GiftSetup.BoxPath))
                AddToBox(box.prefabContentsRoot);

            foreach (string guid in AssetDatabase.FindAssets("t:GiftBoxType"))
            {
                var serialized = new SerializedObject(AssetDatabase.LoadAssetAtPath<GiftBoxType>(AssetDatabase.GUIDToAssetPath(guid)));
                Assign(serialized);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            AssetDatabase.SaveAssets();
        }

        internal static void Build()
        {
            CreateFolder(ShapeFolder);
            CreateFolder(MeshFolder);
            GiftPapers.Build();
            foreach ((string name, string model, Vector3 size) in Plain)
            {
                var mesh = new GiftMeshBuilder();
                mesh.AddGift(model, size, true);
                Save(name, size, mesh);
            }

            SaveSpecial("Star", "Cube_C", true, AddStars);
            SaveSpecial("Matryoshka", "Cube_B", false, AddFrames);
            SaveSpecial("Locked", "Cube_C", false, AddChains);
            SaveSpecial("Runner", "Cube_A", false, AddFace);
        }

        /// <summary>Sets prefab and shapes by the id of the type.</summary>
        internal static void Assign(SerializedObject type)
        {
            string id = type.FindProperty("_id").stringValue;
            string[] names = Array.Find(Types, entry => entry.Id == id).Shapes;
            var shapes = new Object[names.Length];
            for (int i = 0; i < names.Length; i++)
                shapes[i] = AssetDatabase.LoadAssetAtPath<GiftShape>($"{ShapeFolder}/{names[i]}.asset");
            SetArray(type.FindProperty("_shapes"), shapes);
            type.FindProperty("_prefab").objectReferenceValue = FloorSetup.LoadBox();
        }

        /// <summary>Gives the box the parts that change with its shape.</summary>
        internal static void AddToBox(GameObject root)
        {
            Transform visual = root.transform.Find("Visual");
            foreach (string old in new[] { "Closed", "Ribbon" })
            {
                Transform part = visual.Find(old);
                if (part != null)
                    Object.DestroyImmediate(part.gameObject);
            }

            var cube = AssetDatabase.LoadAssetAtPath<GiftShape>($"{ShapeFolder}/Cube.asset");
            Material paper = FloorSetup.Paper("Red");
            Material gold = FloorSetup.Ribbon("Gold");
            SetReferences(root.GetComponent<GiftBoxView>(),
                ("_closed", AddMesh(visual, "Closed", cube.Mesh, paper, gold, gold)),
                ("_ribbon", AddMesh(visual, "Ribbon", cube.RibbonMesh, gold, paper)));
        }

        private static MeshFilter AddMesh(Transform parent, string name, Mesh mesh, params Material[] materials)
        {
            GameObject part = GiftSetup.AddGroup(parent, name, Vector3.zero).gameObject;
            var filter = part.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterials = materials;
            return filter;
        }

        private static void SaveSpecial(string name, string model, bool hasBand, Action<GiftMeshBuilder> decorate)
        {
            var mesh = new GiftMeshBuilder();
            mesh.AddGift(model, Vector3.one, hasBand);
            decorate(mesh);
            Save(name, Vector3.one, mesh);
        }

        private static void AddStars(GiftMeshBuilder mesh) =>
            mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Star, new Vector3(0f, 0.52f, -0.51f), new Vector3(0.62f, 0.62f, 0.12f));

        // Boxes in boxes, drawn on every side, with a button in the middle.
        private static void AddFrames(GiftMeshBuilder mesh)
        {
            foreach (float size in new[] { 0.84f, 0.5f })
            {
                const float width = 0.055f;
                float middle = (size - width) / 2f;
                foreach (float side in new[] { -1f, 1f })
                {
                    mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Cube, new Vector3(0f, 0.5f + side * middle, -0.5f), new Vector3(size, width, 0.04f));
                    mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Cube, new Vector3(side * middle, 0.5f, -0.5f), new Vector3(width, size - width * 2f, 0.04f));
                }
            }

            mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Ball, new Vector3(0f, 0.5f, -0.5f), new Vector3(0.18f, 0.18f, 0.1f));
        }

        // Two chains around the box and a padlock on every side.
        private static void AddChains(GiftMeshBuilder mesh)
        {
            const int links = 6;
            foreach (float height in new[] { 0.17f, 0.8f })
            {
                for (int i = 0; i < links; i++)
                {
                    float x = -0.5f + (i + 0.5f) / links;
                    bool isFlat = i % 2 == 0;
                    mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Ring, new Vector3(x, height, -0.51f),
                        new Vector3(0.22f, 0.12f, 0.05f), isFlat ? 0f : 75f);
                }
            }

            mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Ring, new Vector3(0f, 0.57f, -0.53f), new Vector3(0.26f, 0.36f, 0.06f));
            mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Cube, new Vector3(0f, 0.42f, -0.53f), new Vector3(0.34f, 0.27f, 0.1f));
            mesh.AddToSides(GiftPart.Detail, GiftBlock.Ball, new Vector3(0f, 0.45f, -0.58f), new Vector3(0.09f, 0.09f, 0.03f));
            mesh.AddToSides(GiftPart.Detail, GiftBlock.Cube, new Vector3(0f, 0.385f, -0.58f), new Vector3(0.035f, 0.1f, 0.024f));
        }

        // Round eyes that look up at the player, a mouth and boots.
        private static void AddFace(GiftMeshBuilder mesh)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Ball, new Vector3(side * 0.17f, 0.62f, -0.49f), new Vector3(0.27f, 0.33f, 0.12f));
                mesh.AddToSides(GiftPart.Detail, GiftBlock.Ball, new Vector3(side * 0.145f, 0.64f, -0.54f), new Vector3(0.12f, 0.16f, 0.06f));
                mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Ball, new Vector3(side * 0.22f, 0.06f, -0.49f), new Vector3(0.27f, 0.15f, 0.18f));
            }

            mesh.AddToSides(GiftPart.Ribbon, GiftBlock.Ball, new Vector3(0f, 0.34f, -0.495f), new Vector3(0.22f, 0.08f, 0.06f));
        }

        private static void Save(string name, Vector3 size, GiftMeshBuilder builder)
        {
            Mesh closed = SaveMesh(name, builder.Build(
                new[] { GiftPart.Paper, GiftPart.Detail }, new[] { GiftPart.Ribbon }, new[] { GiftPart.Bow }));
            Mesh ribbon = SaveMesh(name + "_Ribbon", builder.Build(new[] { GiftPart.Ribbon, GiftPart.Bow }, new[] { GiftPart.Detail }));
            var shape = FloorSetup.GetOrCreate<GiftShape>($"{ShapeFolder}/{name}.asset", _ => { });
            var serialized = new SerializedObject(shape);
            serialized.FindProperty("_size").vector3Value = size;
            serialized.FindProperty("_mesh").objectReferenceValue = closed;
            serialized.FindProperty("_ribbonMesh").objectReferenceValue = ribbon;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Mesh SaveMesh(string name, Mesh mesh) => OverwriteMesh($"{MeshFolder}/{name}.asset", mesh);
    }
}
