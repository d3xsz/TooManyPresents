using System.Collections.Generic;
using Noel.Gameplay;
using Noel.Presentation;
using UnityEditor;
using UnityEngine;
using static Noel.Editor.ExtrasSetup;
using static Noel.Editor.FloorDecorSetup;
using static Noel.Editor.GiftSetup;
using static Noel.Editor.SetupUtility;

namespace Noel.Editor
{
    /// <summary>Puts the giant gift onto the hatch in Chimney.prefab, built anew every time. Part of Build Extras.</summary>
    internal static class GiantGiftSetup
    {
        private const string ChimneyPath = "Assets/_Project/Prefabs/Chimney.prefab";
        private const string ConfigPath = "Assets/_Project/Data/GiantGiftConfig.asset";

        // Metres of its edge. The pieces of paper are a quarter of it.
        private const float Size = 2.4f;
        private const int Pieces = 4;

        public static void AddToHatch()
        {
            using var chimney = new PrefabUtility.EditPrefabContentsScope(ChimneyPath);
            var hatch = chimney.prefabContentsRoot.GetComponentInChildren<ChimneyHatch>(true);
            Transform old = hatch.transform.Find("GiantGift");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            GiantGift gift = Create(hatch);
            var serialized = new SerializedObject(hatch);
            serialized.FindProperty("_giant").objectReferenceValue = gift;
            serialized.FindProperty("_freeRadius").floatValue = Size * 0.5f + 0.6f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GiantGift Create(ChimneyHatch hatch)
        {
            // Stands on the frame of the hatch.
            Transform root = AddGroup(hatch.transform, "GiantGift", Vector3.up * 0.11f);
            var collider = root.gameObject.AddComponent<BoxCollider>();
            collider.center = Vector3.up * (Size / 2f);
            collider.size = Vector3.one * (Size + 0.1f);

            var carton = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Carton.mat");
            float piece = Size / Pieces;
            ModelBuilder paper = new ModelBuilder().Box(Red, Vector3.zero, new Vector3(piece, piece, 0.025f), 0.008f, null, 1)
                .Turned(Snow, Vector3.forward * 0.01f, Quaternion.Euler(90f, 0f, 0f), 20, new Vector2(0.11f, 0f), new Vector2(0.1f, 0.008f), new Vector2(0f, 0.008f));
            ModelBuilder side = new ModelBuilder().Box(carton, new Vector3(0f, Size / 2f, 0f), new Vector3(Size, Size, 0.05f), 0.015f, null, 1);

            Transform model = AddGroup(root, "Model", Vector3.zero);
            var patches = new List<Object>();
            var walls = new Object[4];
            for (int i = 0; i < walls.Length; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, i * 90f, 0f);
                Transform wall = AddGroup(model, "Wall_" + i, turn * Vector3.forward * (Size / 2f - 0.03f));
                wall.localRotation = turn;
                AddMesh(wall, "Giant_Side", side, Vector3.zero);
                AddPaper(wall, paper, piece, patches);
                walls[i] = wall;
            }

            Transform lid = AddGroup(model, "Lid", Vector3.up * (Size - 0.02f));
            AddMesh(lid, "Giant_Lid", new ModelBuilder().Box(carton, Vector3.zero, new Vector3(Size, 0.05f, Size), 0.015f, null, 1), Vector3.zero);
            Transform top = AddGroup(lid, "Paper", new Vector3(0f, 0f, Size / 2f));
            top.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            AddPaper(top, paper, piece, patches);

            Transform ribbon = AddMesh(model, "Giant_Ribbon", CreateRibbon(), Vector3.zero).transform;

            ParticleSystem scraps = CreateParticles(root, "Scraps", Scraps, new Vector3(0.14f, 0.18f, 1f), 3.4f, 1.6f);
            ParticleSystem.MainModule main = scraps.main;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.85f, 0.12f, 0.12f), new Color(1f, 0.95f, 0.88f)) { mode = ParticleSystemGradientMode.TwoColors };
            ParticleSystem confetti = AddBurst(root, "Confetti", 9f, 3.2f);
            confetti.transform.localPosition = Vector3.up * 1.2f;

            var steam = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Grinder_Steam.mat");
            ParticleSystem dust = CreateParticles(root, "Dust", steam, new Vector3(0.9f, 0.9f, 1f), 4.5f, 1.3f);
            var dustLook = dust.GetComponent<ParticleSystemRenderer>();
            dustLook.renderMode = ParticleSystemRenderMode.Billboard;
            main = dust.main;
            main.gravityModifier = -0.02f;
            ParticleSystem.ShapeModule shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = Size * 0.6f;

            ParticleSystem sparks = CreateParticles(root, "Sparks", Spark, new Vector3(0.03f, 0.06f, 1f), 6f, 1.4f);
            ParticleSystem.MainModule glitter = sparks.main;
            glitter.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.3f), new Color(1f, 1f, 0.8f)) { mode = ParticleSystemGradientMode.TwoColors };
            glitter.gravityModifier = 0.35f;

            var flash = AddGroup(root, "Flash", Vector3.up * 2.5f).gameObject.AddComponent<Light>();
            flash.type = LightType.Point;
            flash.color = new Color(1f, 0.85f, 0.55f);
            flash.range = 14f;
            flash.intensity = 0f;
            flash.shadows = LightShadows.None;
            flash.enabled = false;

            AudioSource audio = PileSetup.AddSound(root, "Audio", null, 1f);
            AudioSource tear = PileSetup.AddSound(root, "Tear", null, 0.9f);
            foreach (AudioSource source in new[] { audio, tear })
            {
                source.transform.localPosition = Vector3.up;
                source.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            }

            var gift = root.gameObject.AddComponent<GiantGift>();
            SetReferences(gift, ("_config", ExtrasData.Load<GiantGiftConfig>(ConfigPath)), ("_hatch", hatch), ("_collider", collider));
            var view = root.gameObject.AddComponent<GiantGiftView>();
            SetReferences(view, ("_gift", gift), ("_model", model), ("_lid", lid), ("_ribbon", ribbon.gameObject), ("_scraps", scraps),
                ("_confetti", confetti), ("_dust", dust), ("_sparks", sparks), ("_flash", flash),
                ("_thudClip", GameAudio.Load("Thud")), ("_popClip", GameAudio.Load("Pop")), ("_fanfareClip", GameAudio.Load("WinBig")),
                ("_boomClip", GameAudio.Load("Boom")), ("_audio", audio), ("_tear", tear), ("_fallClip", GameAudio.Load("Wind")),
                ("_landClip", GameAudio.Load("Boom")), ("_ribbonClip", GameAudio.Load("Ribbon")), ("_openClip", GameAudio.Load("GoldenOpen")),
                ("_winClip", GameAudio.Load("BigPay")));
            SetReferenceArray(view, "_walls", walls);
            SetReferenceArray(view, "_patches", patches.ToArray());
            SetReferenceArray(view, "_tearClips", GameAudio.Load("Tear_1"), GameAudio.Load("Tear_2"), GameAudio.Load("Tear_3"), GameAudio.Load("Tear_4"));
            return gift;
        }

        /// <summary>Covers the square above the origin; the paper looks along Z.</summary>
        private static void AddPaper(Transform wall, ModelBuilder paper, float piece, List<Object> patches)
        {
            for (int row = 0; row < Pieces; row++)
            {
                for (int column = 0; column < Pieces; column++)
                    patches.Add(AddMesh(wall, "Giant_Paper", paper, new Vector3((column - (Pieces - 1) / 2f) * piece, (row + 0.5f) * piece, 0.04f)));
            }
        }

        private static ModelBuilder CreateRibbon()
        {
            const float Width = 0.34f;
            const float Outside = Size + 0.11f;
            var b = new ModelBuilder();
            foreach (float turn in new[] { 0f, 90f })
            {
                Quaternion heading = Quaternion.Euler(0f, turn, 0f);
                b.Box(Gold, Vector3.up * (Size + 0.045f), new Vector3(Width, 0.03f, Outside), 0.01f, heading, 1);
                foreach (float side in new[] { -0.5f, 0.5f })
                    b.Box(Gold, heading * new Vector3(0f, Size / 2f, side * Outside), new Vector3(Width, Size + 0.08f, 0.03f), 0.01f, heading, 1);
            }

            // The bow: four loops and a knot.
            for (int i = 0; i < 4; i++)
            {
                const int Steps = 18;
                Quaternion heading = Quaternion.Euler(0f, 45f + i * 90f, 0f);
                var loop = new Vector3[Steps];
                for (int step = 0; step < Steps; step++)
                {
                    float angle = step * 2f * Mathf.PI / Steps;
                    float far = (1f - Mathf.Cos(angle)) * 0.38f;
                    loop[step] = Vector3.up * (Size + 0.14f) + heading * new Vector3(0f, far * 0.45f + Mathf.Sin(angle) * 0.2f, far);
                }

                b.Tube(Gold, 0.075f, true, loop);
            }

            return b.Box(Gold, Vector3.up * (Size + 0.17f), new Vector3(0.34f, 0.26f, 0.34f), 0.1f);
        }
    }
}
