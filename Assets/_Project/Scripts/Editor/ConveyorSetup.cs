using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Noel.Editor.ExtrasSetup;
using static Noel.Editor.FloorDecorSetup;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// The toy belt beside the grinder: a wrapped gift chute, a green belt between candy rails and brass rollers.
    /// It stays hidden until the Konveyör Bant upgrade is bought. Part of Build Extras.
    /// </summary>
    internal static class ConveyorSetup
    {
        private const string ConfigPath = "Assets/_Project/Data/GrinderConfig.asset";

        // Along the left wall, between the fireplace and the grinder; the belt rises towards the grinder.
        private static readonly Vector3 Place = new Vector3(-9.2f, 0f, -1.85f);
        private static readonly Vector3 BeltStart = new Vector3(0f, 0.85f, 0.15f);
        private static readonly Vector3 BeltEnd = new Vector3(0f, 1.55f, 1.85f);
        private const float HalfWidth = 0.25f;

        public static void Build(Scene scene) => TrashSetup.PutIn(scene, "Conveyor", Create(), Place, Vector3.back);

        private static GameObject Create()
        {
            var root = new GameObject("Conveyor");
            Transform body = AddGroup(root.transform, "Body", Vector3.zero);
            var collider = body.gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.85f, 0.8f);
            collider.size = new Vector3(0.7f, 1.7f, 2.3f);

            Vector3 along = (BeltEnd - BeltStart).normalized;
            Quaternion tilt = Quaternion.FromToRotation(Vector3.forward, along);
            Vector3 down = tilt * Vector3.down;

            // The chute: a wrapped gift the toys come out of.
            var b = new ModelBuilder();
            var chute = new Vector3(0f, 0.5f, -0.15f);
            b.Box(Red, chute, new Vector3(0.62f, 1f, 0.5f), 0.04f);
            b.Box(Gold, chute, new Vector3(0.12f, 1.02f, 0.52f), 0.02f);
            b.Box(Gold, chute, new Vector3(0.64f, 0.12f, 0.52f), 0.02f);
            b.Box(Gold, chute + new Vector3(0f, 0.52f, 0f), new Vector3(0.66f, 0.06f, 0.54f), 0.02f);
            MachineParts.AddSnowEdge(b, Snow, chute + new Vector3(0f, 0.5f, 0.27f), 0.32f);

            // Belt, its lip at the top and the candy rails with little bulbs.
            float length = Vector3.Distance(BeltStart, BeltEnd);
            b.Box(Green, (BeltStart + BeltEnd) * 0.5f, new Vector3(HalfWidth * 2f, 0.05f, length), 0.02f, tilt);
            b.Box(Brass, BeltEnd + along * 0.1f, new Vector3(HalfWidth * 2f, 0.03f, 0.22f), 0.01f, tilt);
            const int Points = 15;
            Material[] bulbs = { Gold, Snow, Green, Red };
            for (int side = -1; side <= 1; side += 2)
            {
                var path = new Vector3[Points];
                for (int i = 0; i < Points; i++)
                    path[i] = Vector3.Lerp(BeltStart, BeltEnd, i / (Points - 1f)) + new Vector3(side * (HalfWidth + 0.03f), 0.07f, 0f);
                b.Tube(Red, 0.035f, false, path, Snow, 1);
                for (int i = 1; i < Points - 1; i += 2)
                    b.Box(bulbs[(i / 2 + (side > 0 ? 2 : 0)) % bulbs.Length], path[i] + Vector3.up * 0.05f, Vector3.one * 0.05f, 0.022f);
            }

            // Candy legs under the belt.
            float[] legs = { 0.55f, 1.55f };
            foreach (float z in legs)
            {
                float height = Mathf.Lerp(BeltStart.y, BeltEnd.y, (z - BeltStart.z) / (BeltEnd.z - BeltStart.z)) - 0.04f;
                for (int side = -1; side <= 1; side += 2)
                    b.CandyPole(Red, Snow, new Vector3(side * (HalfWidth - 0.05f), 0f, z), Quaternion.identity, 0.035f, height, 10);
            }

            AddMesh(body, "Conveyor_Body", b, Vector3.zero);

            // Brass rollers at both ends and in the middle; turned by the view.
            var roller = new ModelBuilder();
            roller.Turned(Brass, Vector3.zero, Quaternion.Euler(0f, 0f, 90f), 14,
                new Vector2(0f, -HalfWidth - 0.02f), new Vector2(0.06f, -HalfWidth - 0.02f), new Vector2(0.06f, HalfWidth + 0.02f), new Vector2(0f, HalfWidth + 0.02f));
            roller.Box(Red, Vector3.zero, new Vector3(HalfWidth * 2f + 0.06f, 0.03f, 0.125f), 0.01f);
            float[] stops = { 0.02f, 0.5f, 0.98f };
            var rollers = new Transform[stops.Length];
            for (int i = 0; i < stops.Length; i++)
            {
                Vector3 place = Vector3.Lerp(BeltStart, BeltEnd, stops[i]) + down * 0.065f;
                rollers[i] = AddMesh(body, i == 0 ? "Conveyor_Roller" : $"Conveyor_Roller ({i})", i == 0 ? roller : null, place).transform;
                if (i > 0)
                    rollers[i].GetComponent<MeshFilter>().sharedMesh = rollers[0].GetComponent<MeshFilter>().sharedMesh;
                if (i > 0)
                    rollers[i].GetComponent<MeshRenderer>().sharedMaterials = rollers[0].GetComponent<MeshRenderer>().sharedMaterials;
            }

            Transform start = AddGroup(root.transform, "Start", BeltStart + Vector3.up * 0.14f);
            start.localRotation = tilt;
            Transform end = AddGroup(root.transform, "End", BeltEnd + Vector3.up * 0.14f + along * 0.1f);

            var conveyor = root.AddComponent<ToyConveyor>();
            SetReferences(conveyor, ("_config", AssetDatabase.LoadAssetAtPath<GrinderConfig>(ConfigPath)), ("_end", end));
            ConveyorView view = root.AddComponent<ConveyorView>();
            SetReferences(view, ("_conveyor", conveyor), ("_body", body.gameObject), ("_start", start), ("_end", end));
            SetReferenceArray(view, "_rollers", rollers);
            body.gameObject.SetActive(false);
            return root;
        }
    }
}
