using System.Collections;
using Noel.Core;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The hunt on a full size pile.</summary>
    public sealed class GoldenGiftTests : FactorySceneTest
    {
        protected override SaveData CreateInitialSave() => new SaveData { floor = LastFloor, giftsLeft = 10000, goldenSeed = 5 };

        [UnityTest, Timeout(150000)]
        public IEnumerator Opening_FindsRibbonsAndTheGoldenGift_AndReloadKeepsThem()
        {
            var golden = Object.FindAnyObjectByType<GoldenGiftController>();
            Assert.AreEqual(0, golden.RibbonsFound);

            int ribbonEvents = 0;
            int appearedAt = -1;
            void OnRibbon(int collected, int total) => ribbonEvents++;
            void OnAppeared() => appearedAt = Pile.Remaining;
            GameEvents.GoldenRibbonCollected += OnRibbon;
            GameEvents.GoldenGiftAppeared += OnAppeared;
            Time.timeScale = 20f;
            try
            {
                float deadline = Time.realtimeSinceStartup + 120f;
                float next = 0f;
                int column = 0;
                while (appearedAt < 0 && Time.realtimeSinceStartup < deadline)
                {
                    for (int i = 0; i < 12 && Time.time >= next && appearedAt < 0; i++)
                    {
                        do
                            column = (column + 7) % Pile.Grid.ColumnCount;
                        while (Pile.Grid.HeightOf(column) == 0);

                        GiftBox box = Pile.Take(new PileCell(column, Pile.Grid.HeightOf(column) - 1));
                        box.Prepare(20f, false);
                        box.Stroke();
                    }

                    if (Time.time >= next)
                        next = Time.time + 0.65f;
                    yield return null;
                }
            }
            finally
            {
                Time.timeScale = 1f;
                GameEvents.GoldenRibbonCollected -= OnRibbon;
                GameEvents.GoldenGiftAppeared -= OnAppeared;
            }

            Assert.That(appearedAt, Is.InRange(1, 1500), "Only in the last 15 %");
            Assert.AreEqual(5, ribbonEvents);
            Assert.AreEqual(5, golden.RibbonsFound);
            Vector3 place = golden.transform.position;

            yield return Reload();
            golden = Object.FindAnyObjectByType<GoldenGiftController>();
            Assert.IsTrue(golden.HasAppeared);
            Assert.AreEqual(5, golden.RibbonsFound);
            Assert.AreEqual(place.x, golden.transform.position.x, 0.001f);
            Assert.AreEqual(place.z, golden.transform.position.z, 0.001f);
        }

        /// <summary>Digs the way to it with the real controls: walk towards it and hold the Open command.</summary>
        [UnityTest, Timeout(150000)]
        public IEnumerator GoldenGift_CanBeReached([Values(1, 2, 3)] int seed)
        {
            // Find the moment it appears for this seed; that is when the pile around it is largest.
            int remaining = 1500;
            yield return Reload(CreateDiggingSave(remaining, seed));
            while (!Object.FindAnyObjectByType<GoldenGiftController>().HasAppeared)
            {
                remaining -= 100;
                yield return Reload(CreateDiggingSave(remaining, seed));
            }

            var gift = Object.FindAnyObjectByType<GoldenGift>();
            Transform head = Player.GetComponentInChildren<Camera>().transform;
            int opened = 0;
            bool isStuck = false;
            Time.timeScale = 3f;
            try
            {
                for (float time = 0f; time < 240f; time += 0.5f)
                {
                    Vector3 aim = gift.transform.position + Vector3.up * 0.3f - head.position;
                    Player.rotation = Quaternion.LookRotation(new Vector3(aim.x, 0f, aim.z));
                    head.rotation = Quaternion.LookRotation(aim);
                    if (Physics.Raycast(head.position, aim, out RaycastHit hit, 3.5f) &&
                        hit.collider.GetComponentInParent<GoldenGift>() == gift)
                    {
                        Debug.Log($"Golden Gift reached with {remaining} gifts left after {opened} more gifts");
                        yield break;
                    }

                    // Look low, so the boxes in the way go first. When nothing opens, look around and down at
                    // the feet: a single low box there stops the walk but lies below the usual view.
                    float turn = isStuck ? Mathf.Sin(time * 3f) * 40f : 0f;
                    float ahead = isStuck ? 1.1f + Mathf.Sin(time * 1.3f) * 0.7f : 1.8f;
                    head.rotation = Quaternion.LookRotation(Quaternion.Euler(0f, turn, 0f) *
                                                         new Vector3(aim.x, 0f, aim.z).normalized * ahead + Vector3.up * -1.2f);
                    var state = new GamepadState(GamepadButton.South) { leftStick = Vector2.up };
                    yield return Hold(state, 0.5f);
                    isStuck = opened == remaining - Pile.Remaining;
                    opened = remaining - Pile.Remaining;
                }
            }
            finally
            {
                Time.timeScale = 1f;
            }

            Assert.Fail($"The Golden Gift was not reached; {opened} gifts opened");
        }

        private static SaveData CreateDiggingSave(int remaining, int seed) => new SaveData
        {
            floor = LastFloor,
            giftsLeft = remaining,
            goldenSeed = seed,
            upgrades = StrongHands(("hold", 4), ("quick_hands", 4), ("bag", 6))
        };
    }
}
