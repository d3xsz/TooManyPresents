using Noel.Presentation;
using UnityEngine;
using UnityEngine.Rendering;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.HandsSetup;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// Fills the hall around the pile: garlands, baubles and carpets on every floor, and for every floor its
    /// own things along the walls. The biggest pile is 14 m wide, so nothing solid at the side walls is
    /// deeper than 1.4 m there. Part of HallDecor.prefab, see DecorSetup; the things are in FloorDecorParts.
    /// </summary>
    internal static class FloorDecorSetup
    {
        private const string MeshFolder = "Assets/_Project/Art/Decor";
        private const float HalfWidth = FactorySetup.HallWidth / 2f;
        private const float HalfLength = FactorySetup.HallLength / 2f;

        // The free part of the side walls between fireplace or table and the trees at the door.
        private const float SideZ = 7f;

        internal static Material Red => Paint("Grinder_Red", new Color(0.72f, 0.11f, 0.12f), 0.45f);
        internal static Material Green => Paint("Grinder_Green", new Color(0.09f, 0.33f, 0.20f), 0.45f);
        internal static Material Brass => Paint("Grinder_Brass", new Color(0.92f, 0.66f, 0.24f), 0.65f);
        internal static Material Dark => Paint("Grinder_Dark", new Color(0.09f, 0.08f, 0.09f), 0.3f);
        internal static Material Snow => Paint("Slot_Snow", new Color(0.95f, 0.97f, 1f), 0.15f);
        internal static Material Steel => Paint("Tool_Steel", new Color(0.78f, 0.82f, 0.88f), 0.75f);
        internal static Material Wood => Paint("Decor_Wood", new Color(0.45f, 0.27f, 0.15f), 0.25f);
        internal static Material LightWood => Paint("Decor_LightWood", new Color(0.70f, 0.49f, 0.29f), 0.25f);
        internal static Material Iron => Paint("Decor_Iron", new Color(0.24f, 0.23f, 0.25f), 0.5f);
        private static Material Blue => Paint("Decor_Blue", new Color(0.16f, 0.36f, 0.66f), 0.5f);

        public static void Add(Transform root)
        {
            CreateFolder(MeshFolder);
            AddGarlands(root);
            AddBaubles(root);
            AddCarpets(root);
            AddWallDecor(root);
            AddSantaCorner(root);

            Transform floors = AddGroup(root, "Floors", Vector3.zero);
            SetReferenceArray(root.gameObject.AddComponent<FloorDecor>(), "_sets",
                CreateAttic(floors), CreateWorkshop(floors), CreateIceCellar(floors), CreateBoilerRoom(floors), CreateGroundFloor(floors));
        }

        private static void AddGarlands(Transform root)
        {
            const float Y = 7.2f;
            const float Off = 0.16f;
            const float Span = 5f;
            var b = new ModelBuilder();
            foreach (float side in new[] { -1f, 1f })
            {
                for (int i = 0; i < 6; i++)
                {
                    var from = new Vector3(side * (HalfWidth - Off), Y, -HalfLength + i * Span);
                    AddGarland(b, from, from + Vector3.forward * Span, Vector3.left * side);
                }

                for (int i = 0; i < 4; i++)
                {
                    var from = new Vector3(-HalfWidth + i * Span, Y, side * (HalfLength - Off));
                    AddGarland(b, from, from + Vector3.right * Span, Vector3.back * side);
                }
            }

            AddModel(root, "Garlands", b, false);
        }

        /// <summary>Hangs between two nails; the one at its start gets a golden star.</summary>
        private static void AddGarland(ModelBuilder b, Vector3 from, Vector3 to, Vector3 intoHall)
        {
            const int Steps = 20;
            const float Sag = 0.75f;
            Material needles = Paint("Decor_Needles", new Color(0.07f, 0.30f, 0.13f), 0.1f);
            Material tips = Paint("Decor_NeedleTips", new Color(0.13f, 0.42f, 0.19f), 0.1f);
            var path = new Vector3[Steps + 1];
            for (int i = 0; i <= Steps; i++)
            {
                float t = i / (float)Steps;
                path[i] = Vector3.Lerp(from, to, t) + Vector3.down * (Sag * 4f * t * (1f - t));
            }

            b.Tube(needles, 0.12f, false, path, tips, 1);
            for (int i = 2; i < Steps; i += 4)
                b.Turned(i % 8 == 2 ? Red : Brass, path[i] + intoHall * 0.1f + Vector3.down * 0.12f, Quaternion.identity, 10, Ball(0.11f));
            MachineParts.AddStar(b, Brass, from + intoHall * 0.14f, Quaternion.LookRotation(intoHall), 0.34f);
        }

        /// <summary>Below the beams of the ceiling, between the lamps.</summary>
        private static void AddBaubles(Transform root)
        {
            float[] rows = { -12f, -6f, 0f, 6f, 12f };
            float[] columns = { -7.8f, -2.4f, 2.4f, 7.8f };
            Material[] colors = { Red, Brass, Green, Blue, Snow };
            var b = new ModelBuilder();
            for (int i = 0; i < rows.Length; i++)
            {
                for (int j = 0; j < columns.Length; j++)
                {
                    float y = 7.1f + (i * 3 + j * 2) % 5 * 0.22f;
                    float radius = 0.26f + (i + j) % 3 * 0.07f;
                    var place = new Vector3(columns[j], y, rows[i]);
                    b.Box(Dark, new Vector3(place.x, (y + FactorySetup.HallHeight) / 2f, place.z),
                        new Vector3(0.025f, FactorySetup.HallHeight - y, 0.025f), 0.005f, null, 1);
                    if ((i + j) % 4 == 3)
                    {
                        MachineParts.AddStar(b, Brass, place, Quaternion.identity, radius * 1.6f);
                        continue;
                    }

                    Material color = colors[(i * 2 + j) % colors.Length];
                    b.Turned(color, place, Quaternion.identity, 20, Ball(radius, 13));
                    b.Turned(Brass, place + Vector3.up * (radius * 0.94f), Quaternion.identity, 12,
                        new Vector2(0.07f, 0f), new Vector2(0.07f, 0.09f), new Vector2(0f, 0.09f));
                    b.Turned(color == Brass ? Red : Brass, place + Vector3.down * 0.035f, Quaternion.identity, 20, new Vector2(radius * 0.97f, 0f),
                        new Vector2(radius * 1.03f, 0.01f), new Vector2(radius * 1.03f, 0.06f), new Vector2(radius * 0.97f, 0.07f));
                }
            }

            AddModel(root, "Baubles", b, false);
        }

        private static void AddCarpets(Transform root)
        {
            Material cloth = Paint("Decor_Carpet", new Color(0.50f, 0.07f, 0.09f), 0.05f);

            // From the place where the game starts to the pile, and one in front of both machines.
            var b = new ModelBuilder();
            AddCarpet(b, cloth, new Vector3(0f, 0f, -11.1f), new Vector2(3f, 6.8f));
            AddCarpet(b, cloth, new Vector3(-6.7f, 0f, -6f), new Vector2(2f, 3.4f));
            AddCarpet(b, cloth, new Vector3(7.5f, 0f, -6f), new Vector2(2f, 2.6f));
            AddModel(root, "Carpets", b, false);
        }

        private static void AddCarpet(ModelBuilder b, Material cloth, Vector3 place, Vector2 size)
        {
            Material edge = Paint("Decor_CarpetEdge", new Color(0.80f, 0.60f, 0.26f), 0.1f);
            b.Box(edge, place + Vector3.up * 0.006f, new Vector3(size.x, 0.014f, size.y), 0.005f, null, 1);
            b.Box(cloth, place + Vector3.up * 0.014f, new Vector3(size.x - 0.3f, 0.014f, size.y - 0.3f), 0.005f, null, 1);
        }

        private static void AddWallDecor(Transform root)
        {
            Transform walls = AddGroup(root, "Walls", Vector3.zero);
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -9.5f, 10.6f })
                    ChristmasPack.AddModel(walls, "Wreath_Wall", new Vector3(side * (HalfWidth - 0.1f), 4.5f, z), side * -90f, 2.8f);

                // Candy canes as tall as Santa on both sides of each machine.
                const float scale = 11.5f;
                float gap = side < 0f ? 1.95f : 1.35f;
                foreach (float end in new[] { -1f, 1f })
                {
                    var place = new Vector3(side * (HalfWidth - 0.45f), 0f, -6f + end * gap);
                    ChristmasPack.AddModel(walls, "Candy_Cane", place + Vector3.up * (0.09f * scale), side < 0f ? 0f : 180f, scale);
                    AddSolid(walls, place + Vector3.up * 1.1f, new Vector3(0.3f, 2.2f, 0.3f));
                }
            }

            // Above the table with the toys.
            ChristmasPack.AddModel(walls, "Christmas_Stockings", new Vector3(HalfWidth - 0.1f, 3.5f, 0f), -90f, 2.2f);
        }

        /// <summary>Two chairs, milk and cookies left of the place where the game starts.</summary>
        private static void AddSantaCorner(Transform root)
        {
            const float top = 0.78f;
            Transform corner = AddGroup(root, "SantaCorner", new Vector3(-4.6f, 0f, -HalfLength + 0.9f));
            var b = new ModelBuilder();
            b.Turned(Wood, Vector3.zero, Quaternion.identity, 28, new Vector2(0f, 0f), new Vector2(0.3f, 0f), new Vector2(0.28f, 0.05f),
                new Vector2(0.07f, 0.12f), new Vector2(0.06f, 0.62f), new Vector2(0.14f, 0.7f), new Vector2(0.46f, 0.72f),
                new Vector2(0.48f, 0.75f), new Vector2(0.46f, top), new Vector2(0f, top));
            AddCarpet(b, Paint("Decor_CarpetGreen", new Color(0.10f, 0.30f, 0.18f), 0.05f), Vector3.zero, new Vector2(3.4f, 1.6f));
            AddModel(corner, "RoundTable", b, true);
            ChristmasPack.AddModel(corner, "Santa_Milk_And_Cookies", new Vector3(0f, top, 0f), 0f, 1.2f);
            ChristmasPack.AddModel(corner, "Chair_Dinner_Christmas", new Vector3(-1.05f, 0f, 0f), 70f, 1.25f);
            ChristmasPack.AddModel(corner, "Chair_Dinner_Christmas", new Vector3(1.05f, 0f, 0f), -70f, 1.25f);
            AddSolid(corner, new Vector3(0f, 0.6f, 0f), new Vector3(2.7f, 1.2f, 0.9f));
        }

        private static GameObject CreateAttic(Transform parent)
        {
            Transform set = AddGroup(parent, "Attic", Vector3.zero);

            // Where else would Santa keep his sleigh? The pile of this floor is small enough for it.
            ChristmasPack.AddModel(set, "Sleigh_Christmas", new Vector3(HalfWidth - 1.35f, 0f, 4.2f), 0f, 0.85f);
            AddSolid(set, new Vector3(HalfWidth - 1.35f, 0.9f, 7f), new Vector3(1.8f, 1.8f, 9f));

            Transform left = AddSide(set, -1f);
            var b = new ModelBuilder();
            FloorDecorParts.AddTrunk(b, new Vector3(-1.5f, 0f, 0.7f), new Vector3(1.3f, 0.75f, 0.8f), 4f, Wood);
            FloorDecorParts.AddTrunk(b, new Vector3(0f, 0f, 0.75f), new Vector3(1.4f, 0.8f, 0.9f), -5f, Red);
            FloorDecorParts.AddTrunk(b, new Vector3(-0.8f, 0.97f, 0.7f), new Vector3(1.1f, 0.6f, 0.7f), 9f, Green);
            FloorDecorParts.AddTrunk(b, new Vector3(1.5f, 0f, 0.65f), new Vector3(1.1f, 0.65f, 0.75f), 11f, LightWood);
            FloorDecorParts.AddBarrel(b, new Vector3(2.6f, 0f, 0.65f));
            FloorDecorParts.AddBarrel(b, new Vector3(3.4f, 0f, 0.6f));
            AddModel(left, "AtticThings", b, true);
            ChristmasPack.AddModel(left, "Toy_Teddy_Bear_A", new Vector3(1.5f, 0.79f, 0.65f), -10f, 1.8f);
            ChristmasPack.AddModel(left, "Candle_Holder_Short_A_Lit_Christmas", new Vector3(2.6f, 1.02f, 0.65f), 0f, 1.4f);
            ChristmasPack.AddModel(left, "Hat_Santa", new Vector3(0.35f, 0.97f, 0.75f), 25f, 1.6f);
            AddSolid(left, new Vector3(0.8f, 0.8f, 0.65f), new Vector3(6f, 1.6f, 1.1f));
            return set.gameObject;
        }

        private static GameObject CreateWorkshop(Transform parent)
        {
            Transform set = AddGroup(parent, "Workshop", Vector3.zero);

            // A bench with toys in the making, tools and cogs above it.
            Transform left = AddSide(set, -1f);
            float top = AddTable(left);
            for (int i = 0; i < 3; i++)
                ChristmasPack.AddModel(left, "Nutcracker", new Vector3(-1.4f + i * 0.3f, top, 0.75f), 10f - i * 9f, 1.4f);
            ChristmasPack.AddModel(left, "Toy_Train", new Vector3(1.25f, top, 1.05f), 0f, 1.2f);
            ChristmasPack.AddModel(left, "Toy_Teddy_Bear_B", new Vector3(1.3f, top, 0.6f), -15f, 1.4f);
            var b = new ModelBuilder();
            b.Box(LightWood, new Vector3(0f, 2.35f, 0.1f), new Vector3(3.4f, 1.4f, 0.06f), 0.02f)
                .Box(Wood, new Vector3(0f, 3.07f, 0.12f), new Vector3(3.6f, 0.1f, 0.12f), 0.02f)
                .Box(Wood, new Vector3(0f, 1.63f, 0.12f), new Vector3(3.6f, 0.1f, 0.12f), 0.02f);
            for (int i = 0; i < 3; i++)
                FloorDecorParts.AddHammer(b, new Vector3(-1.35f + i * 0.4f, 2.05f, 0.18f), 1f - i * 0.15f);
            FloorDecorParts.AddSaw(b, new Vector3(0.1f, 2.2f, 0.16f));
            FloorDecorParts.AddPaintPot(b, new Vector3(-0.2f, top, 1.05f), Red);
            FloorDecorParts.AddPaintPot(b, new Vector3(0.05f, top, 0.8f), Green);
            FloorDecorParts.AddPaintPot(b, new Vector3(0.3f, top, 0.65f), Blue);
            AddModel(left, "Bench", b, true);
            AddModel(left, "CogBig", MachineParts.CreateCog(Brass, Red, 0.55f, 14), true).localPosition = new Vector3(1.15f, 2.45f, 0.14f);
            AddModel(left, "CogSmall", MachineParts.CreateCog(Steel, Green, 0.3f, 10), true).localPosition = new Vector3(0.42f, 2.8f, 0.14f);

            AddShelves(AddSide(set, 1f));
            return set.gameObject;
        }

        /// <summary>Full of finished toys.</summary>
        private static void AddShelves(Transform wall)
        {
            const float Width = 4.6f;
            const float Step = 0.85f;
            var b = new ModelBuilder();
            for (int i = 0; i < 4; i++)
                b.Box(Wood, new Vector3(0f, 0.2f + i * Step, 0.4f), new Vector3(Width, 0.08f, 0.6f), 0.02f);
            foreach (float x in new[] { -Width / 2f, 0f, Width / 2f })
                b.Box(Wood, new Vector3(x, 1.45f, 0.4f), new Vector3(0.09f, 2.9f, 0.62f), 0.02f);
            MachineParts.AddSnowEdge(b, Snow, new Vector3(0f, 2.8f, 0.72f), Width / 2f);
            AddModel(wall, "Shelves", b, true);
            AddSolid(wall, new Vector3(0f, 1.45f, 0.4f), new Vector3(Width + 0.1f, 2.9f, 0.65f));

            (string Name, float Scale)[] toys =
            {
                ("Toy_Teddy_Bear_A", 1.5f), ("Nutcracker", 1.2f), ("Snow_Globe", 1.8f), ("Ginger_House", 1.8f),
                ("Toy_Teddy_Bear_B", 1.5f), ("Hat_Santa", 1.6f), ("Nutcracker", 1.2f)
            };
            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 6; i++)
                {
                    (string name, float scale) = toys[(i + row * 3) % toys.Length];
                    float x = (i < 3 ? -1.9f : 0.4f) + i % 3 * 0.75f;
                    ChristmasPack.AddModel(wall, name, new Vector3(x, 0.24f + row * Step, 0.42f), (i * 37 + row * 23) % 30 - 15f, scale);
                }
            }
        }

        private static GameObject CreateIceCellar(Transform parent)
        {
            Material ice = GetOrCreateMaterial("Decor_Ice", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(0.50f, 0.80f, 1f));
                m.SetFloat("_Smoothness", 0.9f);
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", new Color(0.08f, 0.22f, 0.38f));
            });
            Transform set = AddGroup(parent, "IceCellar", Vector3.zero);
            foreach (float side in new[] { -1f, 1f })
            {
                Transform wall = AddSide(set, side);
                var b = new ModelBuilder();
                FloorDecorParts.AddCrystals(b, ice, new Vector3(-2.5f, 0f, 0.65f), 1f);
                FloorDecorParts.AddCrystals(b, ice, new Vector3(2.9f, 0f, 0.6f), 0.75f);
                FloorDecorParts.AddSnowHeap(b, new Vector3(-2.4f, 0f, 0.5f), 1.1f, 0.3f);
                FloorDecorParts.AddSnowHeap(b, new Vector3(0.2f, 0f, 0.55f), 1f, 0.22f);
                FloorDecorParts.AddSnowHeap(b, new Vector3(2.8f, 0f, 0.5f), 1f, 0.28f);

                // Blocks of ice that wait for the summer.
                b.Box(ice, new Vector3(-0.9f, 0.4f, 0.6f), new Vector3(0.8f, 0.8f, 0.7f), 0.06f, Quaternion.Euler(0f, 6f, 0f))
                    .Box(ice, new Vector3(-0.05f, 0.35f, 0.6f), new Vector3(0.7f, 0.7f, 0.7f), 0.06f, Quaternion.Euler(0f, -8f, 0f))
                    .Box(ice, new Vector3(-0.5f, 1.1f, 0.6f), new Vector3(0.7f, 0.6f, 0.6f), 0.06f, Quaternion.Euler(0f, 15f, 0f));
                AddModel(wall, "Ice", b, true);
                ChristmasPack.AddModel(wall, side < 0f ? "Snowman_A" : "Snowman_B", new Vector3(1.35f, 0.15f, 0.75f), 0f, 1.1f);
                AddSolid(wall, new Vector3(0.1f, 0.8f, 0.6f), new Vector3(6.8f, 1.6f, 1.05f));
            }

            // Icicles below the beams.
            var icicles = new ModelBuilder();
            for (int row = -2; row <= 2; row++)
            {
                for (int i = 0; i < 26; i++)
                {
                    float length = 0.3f + (i * 7 + row * 5 + 20) % 9 * 0.09f;
                    icicles.Turned(ice, new Vector3(-9.6f + i * 0.77f, 9.62f, row * 6f + (i % 3 - 1) * 0.1f), Quaternion.Euler(180f, 0f, 0f), 6,
                        new Vector2(0.075f, 0f), new Vector2(0.05f, length * 0.45f), new Vector2(0f, length));
                }
            }

            AddModel(set, "Icicles", icicles, false);
            return set.gameObject;
        }

        private static GameObject CreateBoilerRoom(Transform parent)
        {
            Material fire = GetOrCreateMaterial("Decor_Furnace", "Universal Render Pipeline/Unlit", m => m.SetColor("_BaseColor", new Color(3f, 1.1f, 0.25f)));
            Material copper = Paint("Decor_Copper", new Color(0.78f, 0.42f, 0.25f), 0.6f);
            Transform set = AddGroup(parent, "BoilerRoom", Vector3.zero);

            Transform left = AddSide(set, -1f);
            var b = new ModelBuilder();
            FloorDecorParts.AddBoiler(b, copper, fire, new Vector3(-1.1f, 0f, 0.7f), 3.2f);
            FloorDecorParts.AddBoiler(b, Iron, fire, new Vector3(0.85f, 0f, 0.7f), 2.7f);
            FloorDecorParts.AddPipe(b, copper, new Vector3(-1.1f, 3.1f, 0.7f), new Vector3(-1.1f, 5.9f, 0.7f), new Vector3(-1.1f, 5.9f, 0.2f),
                new Vector3(3.6f, 5.9f, 0.2f), new Vector3(3.6f, 9.9f, 0.2f));
            FloorDecorParts.AddPipe(b, Brass, new Vector3(0.85f, 2.6f, 0.7f), new Vector3(0.85f, 4.5f, 0.7f), new Vector3(0.85f, 4.5f, 0.2f),
                new Vector3(-2.7f, 4.5f, 0.2f), new Vector3(-2.7f, 9.9f, 0.2f));
            AddModel(left, "Boilers", b, true);
            AddSolid(left, new Vector3(-0.1f, 1.5f, 0.68f), new Vector3(3.4f, 3f, 1.36f));
            var glow = AddGroup(left, "FurnaceGlow", new Vector3(-0.1f, 0.8f, 2f)).gameObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.5f, 0.2f);
            glow.range = 6f;
            glow.intensity = 7f;

            Transform right = AddSide(set, 1f);
            b = new ModelBuilder();
            FloorDecorParts.AddCoalBox(b, new Vector3(-1.2f, 0f, 0.65f));
            FloorDecorParts.AddBarrel(b, new Vector3(0.7f, 0f, 0.6f));
            FloorDecorParts.AddPipe(b, copper, new Vector3(2.6f, 0f, 0.3f), new Vector3(2.6f, 4.8f, 0.3f), new Vector3(-3f, 4.8f, 0.3f), new Vector3(-3f, 9.9f, 0.3f));
            FloorDecorParts.AddPipe(b, Iron, new Vector3(2.1f, 0f, 0.25f), new Vector3(2.1f, 4.1f, 0.25f), new Vector3(-3.5f, 4.1f, 0.25f), new Vector3(-3.5f, 9.9f, 0.25f));
            for (int i = 0; i < 3; i++)
                FloorDecorParts.AddGauge(b, new Vector3(-0.1f + i * 0.6f, 2.1f + i % 2 * 0.3f, 0.1f));
            FloorDecorParts.AddValve(b, new Vector3(2.6f, 1.4f, 0.45f));
            FloorDecorParts.AddValve(b, new Vector3(2.1f, 2.2f, 0.4f));
            AddModel(right, "CoalAndPipes", b, true);
            AddSolid(right, new Vector3(0.3f, 0.6f, 0.6f), new Vector3(5f, 1.2f, 1.1f));
            return set.gameObject;
        }

        private static GameObject CreateGroundFloor(Transform parent)
        {
            Transform set = AddGroup(parent, "GroundFloor", Vector3.zero);

            // The feast that waits for Santa.
            Transform left = AddSide(set, -1f);
            float top = AddTable(left);
            ChristmasPack.AddModel(left, "Turkey_Roasted", new Vector3(0f, top, 0.8f), 20f, 1.3f);
            ChristmasPack.AddModel(left, "Etagere_Christmas_Full", new Vector3(-0.9f, top, 0.7f), 0f, 1.5f);
            ChristmasPack.AddModel(left, "Christmas_Pudding", new Vector3(0.9f, top, 0.75f), 0f, 1.5f);
            ChristmasPack.AddModel(left, "Candle_Holder_Tall_A_Lit_Christmas", new Vector3(-0.5f, top, 0.5f), 0f, 1.1f);
            ChristmasPack.AddModel(left, "Candle_Holder_Tall_A_Lit_Christmas", new Vector3(0.5f, top, 0.5f), 0f, 1.1f);
            ChristmasPack.AddModel(left, "Hot_Chocolate", new Vector3(-1.45f, top, 0.95f), 30f, 1.4f);
            ChristmasPack.AddModel(left, "Hot_Chocolate", new Vector3(1.45f, top, 0.95f), -20f, 1.4f);

            // A village of gingerbread for the elves.
            Transform right = AddSide(set, 1f);
            var b = new ModelBuilder();
            foreach (float x in new[] { -2.2f, -0.7f, 0.8f, 2.3f })
                FloorDecorParts.AddSnowHeap(b, new Vector3(x, 0f, 0.6f), 1.05f, 0.18f);
            AddModel(right, "VillageSnow", b, true);
            ChristmasPack.AddModel(right, "Ginger_House", new Vector3(-1.6f, 0.1f, 0.62f), 94f, 3.8f);
            ChristmasPack.AddModel(right, "Ginger_House", new Vector3(0f, 0.1f, 0.65f), 88f, 4.6f);
            ChristmasPack.AddModel(right, "Ginger_House", new Vector3(1.6f, 0.1f, 0.62f), 96f, 3.6f);
            ChristmasPack.AddModel(right, "Tree_Christmass", new Vector3(-2.7f, 0.1f, 0.6f), 40f, 0.8f);
            ChristmasPack.AddModel(right, "Tree_Christmass", new Vector3(2.7f, 0.1f, 0.6f), 110f, 0.7f);
            AddSolid(right, new Vector3(0f, 0.7f, 0.6f), new Vector3(6f, 1.4f, 1.1f));
            return set.gameObject;
        }

        /// <summary>Returns the height of its top.</summary>
        private static float AddTable(Transform wall)
        {
            const float Scale = 1.2f;
            const float Top = 0.875f * Scale;
            ChristmasPack.AddModel(wall, "Table_Dinner_Christmas", new Vector3(0f, 0f, 0.75f), 0f, Scale);
            AddSolid(wall, new Vector3(0f, Top / 2f, 0.75f), new Vector3(3.6f, Top, 1.2f));
            return Top;
        }

        /// <summary>A place at a side wall; its Z axis points into the hall.</summary>
        private static Transform AddSide(Transform parent, float side)
        {
            Transform place = AddGroup(parent, side < 0f ? "Left" : "Right", new Vector3(side * (HalfWidth - 0.1f), 0f, SideZ));
            place.localRotation = Quaternion.Euler(0f, side * -90f, 0f);
            return place;
        }

        private static Transform AddModel(Transform parent, string name, ModelBuilder model, bool castsShadows)
        {
            Renderer renderer = ModelBuilder.AddTo(parent, name, Vector3.zero, $"{MeshFolder}/{name}.asset", model);
            renderer.shadowCastingMode = castsShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return renderer.transform;
        }

        private static void AddSolid(Transform parent, Vector3 center, Vector3 size) =>
            AddGroup(parent, "Collider", center).gameObject.AddComponent<BoxCollider>().size = size;

        private static Vector2[] Ball(float radius, int points = 7)
        {
            var profile = new Vector2[points];
            for (int i = 0; i < points; i++)
            {
                float angle = Mathf.PI * (i / (points - 1f) - 0.5f);
                profile[i] = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
            }

            return profile;
        }
    }
}
