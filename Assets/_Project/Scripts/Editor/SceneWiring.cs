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
    /// Connects the systems in the Factory scene with each other. Always the last setup command; run it
    /// again whenever a prefab in the scene has been rebuilt.
    /// </summary>
    public static class SceneWiring
    {
        private const string ScenePath = "Assets/_Project/Scenes/Factory.unity";

        [MenuItem("Noel/Setup/Connect Scene")]
        public static void Connect()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var bootstrap = FindInScene<GameBootstrap>(scene);
            var player = FindInScene<PlayerController>(scene);
            var hands = FindInScene<GiftHands>(scene);
            var pile = FindInScene<GiftPile>(scene);
            var grinder = FindInScene<ToyGrinder>(scene);
            var golden = FindInScene<GoldenGiftController>(scene);
            var upgrades = FindInScene<UpgradeSystem>(scene);
            var shop = FindInScene<UpgradeTreePanel>(scene);
            var floors = FindInScene<FloorSystem>(scene);
            var blast = FindInScene<GiftBlast>(scene);
            var hatch = FindInScene<ChimneyHatch>(scene);
            var keys = FindInScene<KeyRing>(scene);
            var gate = FindInScene<PlayerInputGate>(scene);
            var boosts = FindInScene<BoostSystem>(scene);
            var events = FindInScene<FloorEventSystem>(scene);
            var requests = FindInScene<RequestBoard>(scene);
            var shelf = FindInScene<ToyShelf>(scene);
            var giant = FindInScene<GiantGift>(scene);
            Transform eye = player.GetComponentInChildren<Camera>().transform;
            var floorHud = FindInScene<FloorHud>(scene);
            var ending = FindInScene<EndingSequence>(scene);
            ElfHelper[] elves = Object.FindObjectsByType<ElfHelper>(FindObjectsInactive.Include);

            // Elf, Elf (1), Elf (2)... are hired in this order.
            System.Array.Sort(elves, (a, b) => string.CompareOrdinal(a.name, b.name));
            SetReferences(bootstrap, ("_pile", pile), ("_hands", hands), ("_grinder", grinder), ("_golden", golden),
                ("_slot", FindInScene<SlotMachine>(scene)), ("_boosts", boosts), ("_events", events),
                ("_requests", requests), ("_shelf", shelf), ("_giant", giant),
                ("_trash", FindInScene<PaperTrash>(scene)), ("_stove", FindInScene<Stove>(scene)), ("_conveyor", FindInScene<ToyConveyor>(scene)),
                ("_sweeper", FindInScene<TrashElf>(scene)),
                ("_floors", floors), ("_blast", blast), ("_keys", keys), ("_hatch", hatch), ("_player", player),
                ("_interactor", player.GetComponent<GiftInteractor>()));
            SetReferenceArray(bootstrap, "_elves", elves);

            SetReferences(pile, ("_player", player.transform));
            SetReferences(golden, ("_pile", pile));
            SetReferences(hatch, ("_pile", pile));
            SetReferences(giant, ("_pile", pile), ("_player", player.transform), ("_grinder", grinder));
            SetReferences(giant.GetComponent<GiantGiftView>(), ("_eye", eye));
            SetReferences(events, ("_pile", pile), ("_player", player.GetComponent<Collider>()), ("_blast", blast));
            SetReferences(FindInScene<RequestHud>(scene), ("_board", requests));
            SetReferences(FindInScene<BoostHud>(scene), ("_boosts", boosts), ("_events", events));
            SetReferences(FindInScene<FloorEventHud>(scene), ("_events", events));
            SetReferences(FindInScene<NewsBanner>(scene), ("_shelf", shelf));
            SetReferences(blast, ("_pile", pile), ("_grinder", grinder));
            SetReferences(shelf, ("_player", player.transform));
            var book = FindInScene<CollectionBook>(scene);
            SetReferences(FindInScene<CollectionBookHud>(scene), ("_book", book));
            SetReferences(gate, ("_book", book));
            var pause = FindInScene<PauseMenu>(scene);
            SetReferences(pause, ("_gate", gate));
            SetReferences(pause.GetComponent<SettingsApplier>(), ("_player", player.GetComponent<PlayerController>()));
            SetReferences(FindInScene<ToyFoundCard>(scene), ("_shelf", shelf), ("_eye", eye));
            var stoveView = FindInScene<StoveView>(scene);
            SetReferences(FindInScene<TrashFeedback>(scene), ("_eye", eye), ("_stove", stoveView), ("_fire", stoveView.transform.Find("Body/Fire")));
            SetReferences(FindInScene<TrashElf>(scene), ("_trash", FindInScene<PaperTrash>(scene)), ("_stove", FindInScene<Stove>(scene)), ("_pile", pile));
            SetReferences(FindInScene<PaperTrash>(scene), ("_player", player.transform), ("_playerCollider", player.GetComponent<Collider>()));
            SetReferences(FindInScene<RunawayGifts>(scene), ("_pile", pile), ("_eye", eye));
            SetReferences(FindInScene<SpecialGiftFeedback>(scene), ("_pile", pile));
            foreach (ElfHelper elf in elves)
                SetReferences(elf, ("_pile", pile), ("_grinder", grinder), ("_player", player.transform));

            // Thrown toys start at the bag.
            SetReferences(grinder, ("_player", eye.Find("BagPoint")));
            SetReferences(FindInScene<ToyShow>(scene), ("_grinderMouth", grinder.transform.Find("Mouth")));
            SetReferences(FindInScene<ToolView>(scene), ("_upgrades", upgrades));
            SetReferences(FindInScene<RewardPopups>(scene), ("_camera", player.GetComponentInChildren<Camera>()));
            SetReferences(FindInScene<HandsHint>(scene), ("_hands", hands), ("_floors", floors));
            SetReferences(shop, ("_upgrades", upgrades));
            SetReferences(FindInScene<ShopHint>(scene), ("_upgrades", upgrades));
            SetReferences(FindInScene<SnowstormSnow>(scene), ("_player", player.transform));

            SetReferences(ending,
                ("_player", player), ("_gate", gate), ("_golden", golden),
                ("_playTime", FindInScene<PlayTime>(scene)), ("_door", FindInScene<FactoryDoor>(scene)),
                ("_floors", floors));
            var gameUi = new Object[]
            {
                FindInScene<JoyCounter>(scene).GetComponentInParent<Canvas>(true), shop.GetComponent<Canvas>(),
                FindInScene<GoldenHud>(scene).GetComponent<Canvas>(), floorHud.GetComponent<Canvas>()
            };
            SetReferenceArray(ending, "_gameUi", gameUi);

            var fall = FindInScene<ChimneyFall>(scene);
            SetReferences(fall, ("_player", player), ("_gate", gate), ("_floors", floors));
            SetReferenceArray(fall, "_gameUi", gameUi);
            SetReferences(floorHud, ("_floors", floors));
            SetReferences(FindInScene<FloorDecor>(scene), ("_floors", floors));
            SetReferences(FindInScene<HallTheme>(scene), ("_floors", floors), ("_warmth", FindInScene<HallWarmth>(scene)),
                ("_hall", GameObject.Find("FactoryBlockout").transform));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
