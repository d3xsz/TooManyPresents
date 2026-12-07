using System.Collections;
using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>The hands hold the box from outside, whatever its size, and no finger goes into it.</summary>
    public sealed class HandTests : FactorySceneTest
    {
        private const float Tolerance = 0.002f;

        private readonly List<Vector3> _points = new List<Vector3>();

        [UnityTest]
        public IEnumerator Hands_StayOutsideOfTheBox(
            [Values("small", "ribboned", "giant", "star")] string typeId, [Values(0, 1, 2, 3, 4, 5)] int tool)
        {
            SaveData save = CreateInitialSave();
            if (tool > 0)
                save.upgrades = new[] { new UpgradeSave { id = "tool", level = tool } };
            yield return Reload(save);

            yield return LookAt(FindCell(typeId));
            yield return Press(GamepadButton.South);
            yield return WaitForHands(HandsState.Opening);
            yield return new WaitForSeconds(0.2f);

            Transform left = Hand("LeftHand");
            Transform right = Hand("RightHand");
            Assert.IsTrue(left.gameObject.activeInHierarchy && right.gameObject.activeInHierarchy);
            Assert.Less(Distance(left), 0.012f, "The left hand touches the box");

            float deepestLeft = 0f;
            float deepestRight = 0f;
            float nearest = float.MaxValue;
            for (int i = 0; i < 3 && Hands.State == HandsState.Opening; i++)
            {
                yield return Press(GamepadButton.South);
                for (float time = 0f; time < 0.2f && Hands.State == HandsState.Opening; time += Time.deltaTime)
                {
                    yield return new WaitForEndOfFrame();
                    float leftDistance = Distance(left);
                    float rightDistance = Distance(right);
                    deepestLeft = Mathf.Min(deepestLeft, leftDistance);
                    deepestRight = Mathf.Min(deepestRight, rightDistance);
                    nearest = Mathf.Min(nearest, rightDistance);
                }
            }

            string shape = Hands.Box.Shape.name;
            Debug.Log($"Hands on {shape}, tool {tool}: left {deepestLeft * 1000f:0.0} mm, right {deepestRight * 1000f:0.0} mm, nearest {nearest * 1000f:0.0} mm");
            Assert.Greater(deepestLeft, -Tolerance, "Left hand, " + shape);
            Assert.Greater(deepestRight, -Tolerance, "Right hand, " + shape);
            if (tool < 2)
                Assert.Less(nearest, 0.02f, "The fingers reach the paper, " + shape);
        }

        private Transform Hand(string name) => Player.GetComponentInChildren<ToolView>().transform.Find(name);

        /// <summary>Metres between the box and the closest point of hand, sleeve and fur; negative inside of it.</summary>
        private float Distance(Transform hand)
        {
            GiftBox box = Hands.Box;
            Transform visual = box.GetComponent<GiftBoxView>().Visual;
            Vector3 half = box.Shape.Size * 0.5f;
            float scale = visual.lossyScale.x;
            hand.GetComponent<MeshFilter>().sharedMesh.GetVertices(_points);

            float closest = float.MaxValue;
            foreach (Vector3 point in _points)
            {
                Vector3 p = visual.InverseTransformPoint(hand.TransformPoint(point)) - Vector3.up * half.y;
                Vector3 d = new Vector3(Mathf.Abs(p.x), Mathf.Abs(p.y), Mathf.Abs(p.z)) - half;
                float inside = Mathf.Max(d.x, Mathf.Max(d.y, d.z));
                float distance = inside < 0f ? inside : Vector3.Max(d, Vector3.zero).magnitude;
                closest = Mathf.Min(closest, distance * scale);
            }

            return closest;
        }
    }
}
