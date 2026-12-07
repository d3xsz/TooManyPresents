using System.Collections;
using System.Collections.Generic;
using System.IO;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>Loads the Factory scene and plays it through a virtual gamepad.</summary>
    public abstract class FactorySceneTest
    {
        private Gamepad _gamepad;
        protected Transform Player { get; set; }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _gamepad = TestInput.Take();
            LastToy = null;
            GameEvents.GiftOpened += RememberToy;
            StartFrom(CreateInitialSave());
            yield return SceneManager.LoadSceneAsync("Factory", LoadSceneMode.Single);
            Player = GameObject.FindWithTag("Player").transform;
            yield return new WaitForSeconds(0.2f);
        }

        [TearDown]
        public void TearDown()
        {
            GameEvents.GiftOpened -= RememberToy;
            TestInput.GiveBack();
            Time.timeScale = 1f;
        }

        protected static void StartFrom(SaveData save)
        {
            Assert.AreEqual(TestSaveIsolation.Path, SaveService.DefaultPath, "Tests must not touch the real save");

            // Leave the previous scene first; it saves on its way out.
            foreach (AutoSave autoSave in Object.FindObjectsByType<AutoSave>())
                autoSave.enabled = false;

            File.Delete(TestSaveIsolation.Path);
            if (save != null)
                new SaveService(TestSaveIsolation.Path).Save(save);
        }

        protected IEnumerator Hold(GamepadState state, float seconds)
        {
            InputSystem.QueueStateEvent(_gamepad, state);
            yield return new WaitForSecondsRealtime(seconds);
            InputSystem.QueueStateEvent(_gamepad, new GamepadState());
            yield return null;
            yield return null;
        }

        protected IEnumerator Press(GamepadButton button)
        {
            InputSystem.QueueStateEvent(_gamepad, new GamepadState(button));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(_gamepad, new GamepadState());
            yield return null;
            yield return null;
        }

        /// <summary>
        /// The save the scene starts from; null is a new game. By default ten gifts are left, standing
        /// apart on the floor, so every type is there and no box lies on another one.
        /// </summary>
        protected virtual SaveData CreateInitialSave() =>
            CreateSave("small", "ribboned", "small", "star", "small", "giant", "ribboned", "small", "star", "ribboned");

        /// <summary>The one with the Golden Gift.</summary>
        protected const int LastFloor = 4;

        /// <summary>Hands that open every box of the last floor with one stroke.</summary>
        protected static UpgradeSave[] StrongHands(params (string Id, int Level)[] more)
        {
            var upgrades = new List<UpgradeSave>
            {
                new UpgradeSave { id = "tool", level = 5 }, new UpgradeSave { id = "strength", level = 10 }
            };
            foreach ((string id, int level) in more)
                upgrades.Add(new UpgradeSave { id = id, level = level });
            return upgrades.ToArray();
        }

        /// <summary>Single boxes in a wide circle around the middle of the first floor.</summary>
        protected static SaveData CreateSave(params string[] types) => CreateSave(0, types);

        protected static SaveData CreateSave(int floor, params string[] types)
        {
            PileConfig config = LoadPileConfig(floor);
            var grid = new PileGrid(config);
            var columns = new string[grid.ColumnCount];
            string[] ids = TypeIds(config);
            for (int i = 0; i < types.Length; i++)
            {
                float angle = i * 2f * Mathf.PI / types.Length;
                int column = grid.ColumnAt(new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * (config.Radius.x * 0.75f));
                columns[column] = ((char)('a' + System.Array.IndexOf(ids, types[i]))).ToString();
            }

            return new SaveData { floor = floor, giftsLeft = types.Length, pile = string.Join("/", columns) + "/", pileTypes = ids };
        }

        protected static PileConfig LoadPileConfig(int floor)
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase
                .LoadAssetAtPath<FactoryConfig>("Assets/_Project/Data/Floors/FactoryConfig.asset").Floors[floor].Pile;
#else
            throw new System.NotSupportedException("These tests only run in the editor.");
#endif
        }

        /// <summary>What the next level costs, so that new prices do not break the tests.</summary>
        protected static double CostOf(string id, int level = 0)
        {
#if UNITY_EDITOR
            string name = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(id.Replace('_', ' ')).Replace(" ", "");
            return UnityEditor.AssetDatabase
                .LoadAssetAtPath<UpgradeDefinition>($"Assets/_Project/Data/Upgrades/{name}.asset").CostAt(level);
#else
            throw new System.NotSupportedException("These tests only run in the editor.");
#endif
        }

        protected static string[] TypeIds(PileConfig config)
        {
            var ids = new string[config.Types.Count];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = config.Types[i].Id;
            return ids;
        }

        protected static GiftPile Pile => Object.FindAnyObjectByType<GiftPile>();

        protected GiftHands Hands => Player.GetComponent<GiftHands>();

        /// <summary>From the last box that was opened.</summary>
        protected ToyType LastToy { get; private set; }
        protected double LastToyValue { get; private set; }

        private void RememberToy(GiftBox box, ToyType toy, double value)
        {
            LastToy = toy;
            LastToyValue = value;
        }

        /// <summary>Leaves the scene like a player who quits, and comes back with the save.</summary>
        protected IEnumerator Reload()
        {
            yield return SceneManager.LoadSceneAsync("Factory", LoadSceneMode.Single);
            Player = GameObject.FindWithTag("Player").transform;
            yield return null;
            yield return null;
        }

        protected IEnumerator Reload(SaveData save)
        {
            StartFrom(save);
            yield return Reload();
        }

        /// <summary>The highest box of some column with this type on top.</summary>
        protected static PileCell FindCell(string typeId)
        {
            GiftPile pile = Pile;
            for (int column = 0; column < pile.Grid.ColumnCount; column++)
            {
                var cell = new PileCell(column, pile.Grid.HeightOf(column) - 1);
                if (cell.Layer >= 0 && pile.TypeAt(cell).Id == typeId)
                    return cell;
            }

            Assert.Fail($"No {typeId} box in the pile");
            return PileCell.None;
        }

        /// <summary>Stands the player two metres outside the box and aims at its middle.</summary>
        protected IEnumerator LookAt(PileCell cell)
        {
            Vector3 target = Pile.PositionOf(cell) + Vector3.up * (Pile.Grid.StandOf(Pile.Grid.BoxAt(cell)).Size.y * 0.5f);
            var floor = new Vector3(target.x, 0f, target.z);
            Player.GetComponent<PlayerController>().Teleport(floor + floor.normalized * 2f, 0f);

            // The player settles on the floor first, then aims.
            yield return new WaitForSeconds(0.1f);
            Player.GetComponentInChildren<Camera>().transform.LookAt(target);
            yield return null;
            yield return null;
        }

        protected IEnumerator WaitForHands(HandsState state, float seconds = 3f)
        {
            for (float time = 0f; Hands.State != state && time < seconds; time += Time.deltaTime)
                yield return null;
            Assert.AreEqual(state, Hands.State);
        }

        /// <summary>Clicks until the toy is out of the box in the hands.</summary>
        protected IEnumerator TearOpen()
        {
            yield return WaitForHands(HandsState.Opening);
            float deadline = Time.time + 8f;
            while (Hands.State == HandsState.Opening && Time.time < deadline)
                yield return Press(GamepadButton.South);
            Assert.AreEqual(HandsState.ShowingToy, Hands.State);
        }

        /// <summary>Takes a box, opens it and puts the toy into the bag, all with the real Open command.</summary>
        protected IEnumerator OpenBox(string typeId)
        {
            yield return LookAt(FindCell(typeId));
            yield return Press(GamepadButton.South);
            yield return TearOpen();
            yield return new WaitForSeconds(0.25f);
            yield return Press(GamepadButton.South);
            yield return WaitForHands(HandsState.Empty);
        }

        /// <summary>Opens the tree, goes to the upgrade and buys one level of it.</summary>
        protected IEnumerator Buy(string id)
        {
            yield return Press(GamepadButton.West);
            EventSystem.current.SetSelectedGameObject(TreeNode(id).gameObject);
            yield return null;
            yield return Press(GamepadButton.South);
            yield return Press(GamepadButton.West);
        }

        protected static Transform TreeNode(string id)
        {
            Transform node = Object.FindAnyObjectByType<UpgradeTreePanel>().transform.Find("Panel/Tree/Content/Nodes/Node_" + id);
            Assert.IsNotNull(node, id);
            return node;
        }

        protected static Transform HudElement(string path)
        {
            Transform element = GameObject.Find("Hud").transform.Find(path);
            Assert.IsNotNull(element, path);
            return element;
        }

        protected static string HudText(string path, bool mustBeVisible = true)
        {
            var text = HudElement(path).GetComponent<TMP_Text>();
            if (mustBeVisible)
                Assert.IsTrue(text.isActiveAndEnabled, path);

            // Text set through SetText is only in the parsed output.
            text.ForceMeshUpdate();
            return text.GetParsedText();
        }
    }
}
