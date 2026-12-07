using Noel.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Noel.Tests.EditMode
{
    public sealed class PileTests
    {
        private PileConfig _config;
        private PileGrid _grid;

        [SetUp]
        public void SetUp()
        {
            _config = AssetDatabase.LoadAssetAtPath<PileConfig>("Assets/_Project/Data/Floors/5_GroundFloor_Pile.asset");
            _grid = new PileGrid(_config);
        }

        [Test]
        public void PickType_FollowsWeights()
        {
            const int rolls = 100000;
            float totalWeight = 0f;
            foreach (GiftBoxType type in _config.Types)
                totalWeight += type.Weight;

            var counts = new int[_config.Types.Count];
            for (int i = 0; i < rolls; i++)
                counts[_config.PickType((i + 0.5f) / rolls)]++;

            for (int i = 0; i < counts.Length; i++)
                Assert.AreEqual(_config.Types[i].Weight / totalWeight, counts[i] / (float)rolls, 0.001f, _config.Types[i].Id);
            Assert.AreEqual(counts.Length - 1, _config.PickType(1f));
        }

        [TestCase(10000)]
        [TestCase(1500)]
        [TestCase(1)]
        [TestCase(0)]
        public void Fill_PilesUpEveryBox_AndNothingIsLoose(int count)
        {
            _grid.Fill(count, 1);

            int total = 0;
            for (int i = 0; i < _grid.ColumnCount; i++)
            {
                total += _grid.HeightOf(i);
                Assert.AreEqual(-1, _grid.FindRollTarget(i));
            }

            Assert.AreEqual(count, total);
            Assert.AreEqual(count, _grid.BoxCount);
        }

        [Test]
        public void FullPile_IsAMountain_ThatFitsIntoTheHall()
        {
            _grid.Fill(_config.TotalGifts, 1);
            float highest = 0f;
            for (int i = 0; i < _grid.ColumnCount; i++)
                highest = Mathf.Max(highest, _grid.TopOf(i));

            Assert.That(highest, Is.InRange(5f, 9f));
            Assert.Greater(_grid.TopOf(_grid.ColumnAt(Vector3.zero)), highest * 0.7f);
        }

        [Test]
        public void BoxesOfAnyHeight_StandOnEachOther()
        {
            _grid.Fill(5000, 5);
            int column = _grid.ColumnAt(Vector3.zero);
            float lowest = float.MaxValue;
            float highest = 0f;
            for (int layer = 0; layer < _grid.HeightOf(column); layer++)
            {
                var cell = new PileCell(column, layer);
                float bottom = _grid.PositionOf(cell).y;
                float height = _grid.PositionOf(new PileCell(column, layer + 1)).y - bottom;
                Assert.AreEqual(_grid.StandOf(_grid.BoxAt(cell)).Size.y, height, 0.001f);
                Assert.AreEqual(layer, _grid.LayerAt(column, bottom + height * 0.5f));
                lowest = Mathf.Min(lowest, height);
                highest = Mathf.Max(highest, height);
            }

            Assert.Greater(highest, lowest * 2f);
            float top = _grid.TopOf(column);
            _grid.Take(new PileCell(column, 2));
            Assert.AreEqual(top - _grid.TakenHeight, _grid.TopOf(column), 0.001f);
        }

        [Test]
        public void Positions_LeadBackToTheirColumn()
        {
            for (int i = 0; i < _grid.ColumnCount; i++)
                Assert.AreEqual(i, _grid.ColumnAt(_grid.PositionOf(i)));
            Assert.AreEqual(-1, _grid.ColumnAt(new Vector3(0f, 0f, 13f)));
            Assert.AreEqual(-1, _grid.ColumnAt(new Vector3(100f, 0f, 0f)));
        }

        [Test]
        public void Take_LetsTheBoxesAboveFall()
        {
            _grid.Fill(5000, 2);
            int column = _grid.ColumnAt(Vector3.zero);
            int height = _grid.HeightOf(column);
            PileBox taken = _grid.BoxAt(new PileCell(column, 1));
            PileBox below = _grid.BoxAt(new PileCell(column, 0));
            PileBox above = _grid.BoxAt(new PileCell(column, 2));

            Assert.AreEqual(taken, _grid.Take(new PileCell(column, 1)));
            Assert.AreEqual(height - 1, _grid.HeightOf(column));
            Assert.AreEqual(below, _grid.BoxAt(new PileCell(column, 0)));
            Assert.AreEqual(above, _grid.BoxAt(new PileCell(column, 1)));
            Assert.AreEqual(4999, _grid.BoxCount);
        }

        [Test]
        public void DeepHole_PullsBoxesIn_AndLosesNone()
        {
            _grid.Fill(5000, 3);
            int column = _grid.ColumnAt(Vector3.zero);
            while (_grid.HeightOf(column) > 0)
                _grid.Take(new PileCell(column, 0));

            int left = _grid.BoxCount;
            int rolls = 0;
            bool moved = true;
            while (moved)
            {
                moved = false;
                for (int i = 0; i < _grid.ColumnCount; i++)
                {
                    int target = _grid.FindRollTarget(i);
                    if (target < 0)
                        continue;

                    _grid.Roll(i, target);
                    moved = true;
                    Assert.Less(++rolls, 100000, "It has to come to rest");
                }
            }

            Assert.Greater(_grid.HeightOf(column), 0);
            Assert.AreEqual(left, _grid.BoxCount);
        }

        [Test]
        public void SavedPile_ComesBackTheSame()
        {
            _grid.Fill(3000, 4);
            string text = _grid.Encode();
            var loaded = new PileGrid(_config);
            loaded.Decode(text, TypeIds(), 9);

            Assert.AreEqual(3000, loaded.BoxCount);
            Assert.AreEqual(text, loaded.Encode());

            loaded.PutBack(1);
            Assert.AreEqual(3001, loaded.BoxCount);
        }

        [Test]
        public void OddSaves_KeepTheirBoxes()
        {
            _grid.Decode("abz/" + new string('a', 60) + "/", new[] { "small", "gone" }, 1);

            Assert.AreEqual(63, _grid.BoxCount);
            Assert.AreEqual(_config.IndexOfType("small"), _grid.BoxAt(new PileCell(0, 1)).Type);
            for (int i = 0; i < _grid.ColumnCount; i++)
                Assert.LessOrEqual(_grid.HeightOf(i), PileGrid.MaxLayers);
        }

        private string[] TypeIds()
        {
            var ids = new string[_config.Types.Count];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = _config.Types[i].Id;
            return ids;
        }
    }
}
