using System;
using System.Collections.Generic;
using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>What makes one floor look different from the others.</summary>
    [Serializable]
    public struct FloorLook
    {
        public Material Wall;
        public Material Floor;
        public Material Ceiling;
        public Material Panel;

        [Tooltip("Multiplies the colour of the lamps.")]
        public Color Lamp;
        [Tooltip("Multiplies the light in the shadows.")]
        public Color Ambient;
    }

    /// <summary>Dresses the hall for the floor the player is on. All floors share the same walls.</summary>
    public sealed class HallTheme : MonoBehaviour
    {
        [SerializeField, Tooltip("In the order of the floors.")]
        private FloorLook[] _looks;
        [SerializeField, Tooltip("What the hall wears in the scene; replaced by the look of the floor.")]
        private FloorLook _original;
        [SerializeField, Tooltip("Nailed over the door on every floor without a way out.")]
        private GameObject _barricade;

        [Header("Set on the instance in the scene")]
        [SerializeField] private FloorSystem _floors;
        [SerializeField] private Transform _hall;
        [SerializeField] private HallWarmth _warmth;

        private void Awake()
        {
            _barricade.SetActive(!_floors.IsLast);
            FloorLook look = _looks[Mathf.Min(_floors.Index, _looks.Length - 1)];
            _warmth.SetTint(look.Lamp, look.Ambient);

            var replacements = new Dictionary<Material, Material>
            {
                [_original.Wall] = look.Wall,
                [_original.Floor] = look.Floor,
                [_original.Ceiling] = look.Ceiling,
                [_original.Panel] = look.Panel
            };
            foreach (MeshRenderer part in _hall.GetComponentsInChildren<MeshRenderer>())
            {
                if (part.sharedMaterial != null && replacements.TryGetValue(part.sharedMaterial, out Material material))
                    part.sharedMaterial = material;
            }
        }
    }
}
