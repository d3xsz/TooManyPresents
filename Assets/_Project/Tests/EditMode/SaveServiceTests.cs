using System.IO;
using System.Text.RegularExpressions;
using Noel.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Noel.Tests.EditMode
{
    public sealed class SaveServiceTests
    {
        private string _folder;
        private string _path;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Application.temporaryCachePath, "SaveServiceTests");
            _path = Path.Combine(_folder, "save.json");
            DeleteFolder();
        }

        [TearDown]
        public void DeleteFolder()
        {
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, true);
        }

        [Test]
        public void Load_ReturnsNull_WithoutFile()
        {
            Assert.IsNull(new SaveService(_path).Load());
        }

        [Test]
        public void SaveThenLoad_KeepsEverything()
        {
            var service = new SaveService(_path);
            service.Save(new SaveData { joy = 1d, giftsLeft = 1 });
            service.Save(new SaveData
            {
                joy = 123456789012.5d,
                giftsLeft = 4321,
                pile = "aab//c/",
                pileTypes = new[] { "small", "star" },
                bag = new[] { new ToySave { id = "cookie", count = 3, value = 4.5d } },
                grinderToys = 7,
                grinderValue = 8.5d,
                playSeconds = 90.5d,
                goldenSeed = 42,
                finished = true
            });

            SaveData loaded = service.Load();

            Assert.AreEqual(SaveData.CurrentVersion, loaded.version);
            Assert.AreEqual(123456789012.5d, loaded.joy);
            Assert.AreEqual(4321, loaded.giftsLeft);
            Assert.AreEqual("aab//c/", loaded.pile);
            CollectionAssert.AreEqual(new[] { "small", "star" }, loaded.pileTypes);
            Assert.AreEqual("cookie", loaded.bag[0].id);
            Assert.AreEqual(3, loaded.bag[0].count);
            Assert.AreEqual(4.5d, loaded.bag[0].value);
            Assert.AreEqual(7, loaded.grinderToys);
            Assert.AreEqual(8.5d, loaded.grinderValue);
            Assert.AreEqual(90.5d, loaded.playSeconds);
            Assert.AreEqual(42, loaded.goldenSeed);
            Assert.IsTrue(loaded.finished);
        }

        [TestCase("{ this is not json")]
        [TestCase("")]
        [TestCase("{\"version\": 1, \"giftsLeft\": 10}")]
        [TestCase("{\"version\": 999, \"giftsLeft\": 10}")]
        public void Load_SetsUnusableFileAside(string content)
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(_path, content);
            LogAssert.Expect(LogType.Warning, new Regex("set aside"));

            Assert.IsNull(new SaveService(_path).Load());
            Assert.AreEqual(content, File.ReadAllText(_path + ".broken"));
        }
    }
}
