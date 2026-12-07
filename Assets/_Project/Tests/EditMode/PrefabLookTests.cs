using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Noel.Tests.EditMode
{
    /// <summary>Finds what would be pink or invisible in the game.</summary>
    public sealed class PrefabLookTests
    {
        [Test]
        public void EveryRenderer_HasAUrpMaterial_AndAMesh()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs" }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
                {
                    string name = $"{prefab.name}/{renderer.name}";
                    if (renderer.TryGetComponent(out MeshFilter filter))
                        Assert.IsNotNull(filter.sharedMesh, name);

                    // A particle system has a second, unused slot for trails.
                    int count = renderer is ParticleSystemRenderer ? 1 : renderer.sharedMaterials.Length;
                    for (int i = 0; i < count; i++)
                    {
                        Material material = renderer.sharedMaterials[i];
                        Assert.IsNotNull(material, name);
                        if (renderer.TryGetComponent(out TMPro.TMP_Text _))
                            continue;

                        StringAssert.StartsWith("Universal Render Pipeline/", material.shader.name, name);
                    }
                }
            }
        }
    }
}
