using System.Collections.Generic;
using Noel.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Makes the toys out of models of the Poly Christmas pack: every model becomes one mesh, centred and
    /// one metre long. Existing toys are kept; delete an asset to rebuild it.
    /// </summary>
    public static class ToySetup
    {
        private const string ToyFolder = "Assets/_Project/Data/Toys";
        private const string MeshFolder = "Assets/_Project/Art/Toys";

        // Starting values; tune them in the assets.
        private static readonly (string Name, string Id, string Text, double Value, string Model)[] Toys =
        {
            ("CandyCane", "candy_cane", "Baston şeker", 1d, "Candy_Cane"),
            ("Cookie", "cookie", "Kurabiye", 1d, "Cookie_Jam_Heart"),
            ("Ball", "ball", "Cam top", 1d, "Tree_Christmas_Ball"),
            ("Bell", "bell", "Çıngırak", 2d, "Jingle_Bell_Christmas"),
            ("Mug", "mug", "Kakao kupası", 2d, "Mug_Christmas"),
            ("Gingerbread", "gingerbread", "Zencefilli adam", 3d, "Gingerbread_Man"),
            ("Hat", "hat", "Noel şapkası", 4d, "Hat_Santa"),
            ("Teddy", "teddy", "Oyuncak ayı", 8d, "Toy_Teddy_Bear_A"),
            ("Nutcracker", "nutcracker", "Fındıkkıran", 10d, "Nutcracker"),
            ("Train", "train", "Oyuncak tren", 15d, "Toy_Train"),
            ("SnowGlobe", "snow_globe", "Kar küresi", 25d, "Snow_Globe"),
            ("GingerHouse", "ginger_house", "Zencefilli ev", 40d, "Ginger_House"),
            ("Sleigh", "sleigh", "Altın kızak", 100d, "Sleigh_Christmas"),

            // The workshop.
            ("ChocolateCookie", "chocolate_cookie", "Çikolatalı kurabiye", 1d, "Cookie_Chocolate_Chip"),
            ("Pinecone", "pinecone", "Kozalak", 1d, "Pinecone"),
            ("HandBell", "hand_bell", "El çanı", 2d, "Bell_A_Christmas"),
            ("GingerHeart", "ginger_heart", "Zencefilli kalp", 3d, "Gingerbread_Heart_A"),
            ("RedTeddy", "red_teddy", "Tombul ayı", 8d, "Toy_Teddy_Bear_B"),
            ("Firecracker", "firecracker", "Şeker paketi", 10d, "Cracker_A_Christmas"),

            // The ice cellar.
            ("SnowflakeCookie", "snowflake_cookie", "Kar tanesi kurabiyesi", 1d, "Gingerbread_Snowflake"),
            ("JamCookie", "jam_cookie", "Reçelli kurabiye", 1d, "Cookie_Jam_Circle"),
            ("Snowman", "snowman", "Kardan adam", 10d, "Snowman_A"),
            ("TallSnowman", "tall_snowman", "Şapkalı kardan adam", 15d, "Snowman_B"),
            ("WoodenSleigh", "wooden_sleigh", "Ahşap kızak", 25d, "Sleigh_Wooden"),

            // The boiler room.
            ("Candle", "candle", "Süslü mum", 1d, "Candle_Decorated_Unlit_Christmas"),
            ("Pie", "pie", "Minik turta", 1d, "Mince_Pie"),
            ("HotChocolate", "hot_chocolate", "Sıcak çikolata", 2d, "Hot_Chocolate"),
            ("Pudding", "pudding", "Noel pudingi", 3d, "Christmas_Pudding"),
            ("CandleArch", "candle_arch", "Mumlu kemer", 15d, "Candle_Holder_Arch"),
            ("Fireplace", "fireplace", "Minik şömine", 25d, "Fireplace_Brick"),

            // The ground floor.
            ("StarCookie", "star_cookie", "Yıldız kurabiye", 1d, "Gingerbread_Star_A"),
            ("SilverBell", "silver_bell", "Gümüş çan", 2d, "Bell_B_Christmas"),
            ("Wreath", "wreath", "Noel çelengi", 8d, "Wreath_Advent_A"),
            ("LittleTree", "little_tree", "Minik çam", 10d, "Tree_Christmass"),
            ("CakeTower", "cake_tower", "Tatlı kulesi", 40d, "Etagere_Christmas_Full")
        };

        [MenuItem("Noel/Setup/Build Toys")]
        public static void Build()
        {
            CreateFolder(ToyFolder);
            CreateFolder(MeshFolder);
            var texts = new (string, string)[Toys.Length];
            for (int i = 0; i < Toys.Length; i++)
            {
                texts[i] = ("toy." + Toys[i].Id, Toys[i].Text);
                GetOrCreateToy(Toys[i].Name, Toys[i].Id, Toys[i].Value, Toys[i].Model);
            }

            UiSetupUtility.GetOrCreateTexts(texts);
            AssetDatabase.SaveAssets();
        }

        internal static ToyType Load(string name) => AssetDatabase.LoadAssetAtPath<ToyType>($"{ToyFolder}/{name}.asset");

        private static void GetOrCreateToy(string name, string id, double value, string model)
        {
            string path = $"{ToyFolder}/{name}.asset";
            if (AssetDatabase.LoadAssetAtPath<ToyType>(path) != null)
                return;

            Transform source = ChristmasPack.AddModel(null, model, Vector3.zero, 0f, 1f);
            Mesh mesh = Combine(source, out Material[] materials);
            Object.DestroyImmediate(source.gameObject);
            mesh.name = name;
            string meshPath = $"{MeshFolder}/{name}.asset";
            AssetDatabase.DeleteAsset(meshPath);
            AssetDatabase.CreateAsset(mesh, meshPath);

            var toy = ScriptableObject.CreateInstance<ToyType>();
            var serialized = new SerializedObject(toy);
            serialized.FindProperty("_id").stringValue = id;
            serialized.FindProperty("_value").doubleValue = value;
            serialized.FindProperty("_mesh").objectReferenceValue = mesh;
            SetArray(serialized.FindProperty("_materials"), materials);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(toy, path);
        }

        /// <summary>One submesh per material. Also reads meshes that are not readable in the game.</summary>
        private static Mesh Combine(Transform source, out Material[] materials)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var used = new List<Material>();
            var triangles = new List<List<int>>();

            foreach (MeshFilter filter in source.GetComponentsInChildren<MeshFilter>())
            {
                Mesh mesh = filter.sharedMesh;
                Material[] own = filter.GetComponent<MeshRenderer>().sharedMaterials;
                Matrix4x4 matrix = filter.transform.localToWorldMatrix;
                int first = vertices.Count;

                using Mesh.MeshDataArray array = MeshUtility.AcquireReadOnlyMeshData(mesh);
                Mesh.MeshData data = array[0];
                using var positions = new Unity.Collections.NativeArray<Vector3>(data.vertexCount, Unity.Collections.Allocator.Temp);
                using var directions = new Unity.Collections.NativeArray<Vector3>(data.vertexCount, Unity.Collections.Allocator.Temp);
                using var coordinates = new Unity.Collections.NativeArray<Vector2>(data.vertexCount, Unity.Collections.Allocator.Temp);
                data.GetVertices(positions);
                data.GetNormals(directions);
                if (data.HasVertexAttribute(VertexAttribute.TexCoord0))
                    data.GetUVs(0, coordinates);

                Matrix4x4 normalMatrix = matrix.inverse.transpose;
                for (int i = 0; i < data.vertexCount; i++)
                {
                    vertices.Add(matrix.MultiplyPoint3x4(positions[i]));
                    normals.Add(normalMatrix.MultiplyVector(directions[i]).normalized);
                    uvs.Add(coordinates[i]);
                }

                for (int submesh = 0; submesh < data.subMeshCount; submesh++)
                {
                    Material material = own[Mathf.Min(submesh, own.Length - 1)];
                    int slot = used.IndexOf(material);
                    if (slot < 0)
                    {
                        slot = used.Count;
                        used.Add(material);
                        triangles.Add(new List<int>());
                    }

                    using var indices = new Unity.Collections.NativeArray<int>(data.GetSubMesh(submesh).indexCount, Unity.Collections.Allocator.Temp);
                    data.GetIndices(indices, submesh);
                    for (int i = 0; i < indices.Length; i++)
                        triangles[slot].Add(first + indices[i]);
                }
            }

            var bounds = new Bounds(vertices[0], Vector3.zero);
            foreach (Vector3 vertex in vertices)
                bounds.Encapsulate(vertex);
            float scale = 1f / Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            for (int i = 0; i < vertices.Count; i++)
                vertices[i] = (vertices[i] - bounds.center) * scale;

            var combined = new Mesh { indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            combined.SetVertices(vertices);
            combined.SetNormals(normals);
            combined.SetUVs(0, uvs);
            combined.subMeshCount = used.Count;
            for (int i = 0; i < used.Count; i++)
                combined.SetTriangles(triangles[i], i);
            combined.RecalculateBounds();
            materials = used.ToArray();
            return combined;
        }
    }
}
