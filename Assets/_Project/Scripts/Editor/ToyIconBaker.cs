using System.IO;
using Noel.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Noel.Editor
{
    /// <summary>
    /// Photographs every toy for the collection book. Each toy is drawn twice, on black and on white, so the
    /// difference gives a clean see-through edge whatever the render pipeline does with alpha.
    /// </summary>
    public static class ToyIconBaker
    {
        private const string ToyFolder = "Assets/_Project/Data/Toys";
        private const string IconFolder = "Assets/_Project/Art/ToyIcons";
        private const int Size = 256;
        private const float Margin = 1.06f;

        [MenuItem("Noel/Setup/Bake Toy Icons")]
        public static void BakeAll()
        {
            if (!AssetDatabase.IsValidFolder(IconFolder))
                AssetDatabase.CreateFolder("Assets/_Project/Art", "ToyIcons");

            var preview = new PreviewRenderUtility();
            try
            {
                Camera camera = preview.camera;
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 20f;
                preview.lights[0].transform.rotation = Quaternion.Euler(40f, -30f, 0f);
                preview.lights[0].intensity = 1.3f;
                preview.lights[1].transform.rotation = Quaternion.Euler(20f, 150f, 0f);
                preview.lights[1].intensity = 0.6f;
                preview.ambientColor = new Color(0.45f, 0.42f, 0.4f);
                foreach (string guid in AssetDatabase.FindAssets("t:ToyType", new[] { ToyFolder }))
                {
                    var toy = AssetDatabase.LoadAssetAtPath<ToyType>(AssetDatabase.GUIDToAssetPath(guid));
                    if (toy.Mesh != null)
                        Bake(toy, preview);
                }
            }
            finally
            {
                preview.Cleanup();
            }

            AssetDatabase.SaveAssets();
        }

        private static void Bake(ToyType toy, PreviewRenderUtility preview)
        {
            // Turned a little, as it would stand on a shelf, and looked at from slightly above.
            Quaternion turn = Quaternion.Euler(0f, 200f, 0f);
            Quaternion look = Quaternion.Euler(12f, 0f, 0f);
            Vector3 right = look * Vector3.right, up = look * Vector3.up;
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            foreach (Vector3 vertex in toy.Mesh.vertices)
            {
                Vector3 point = turn * vertex;
                var flat = new Vector2(Vector3.Dot(point, right), Vector3.Dot(point, up));
                min = Vector2.Min(min, flat);
                max = Vector2.Max(max, flat);
            }

            Vector2 middle = (min + max) / 2f;
            Vector3 center = right * middle.x + up * middle.y;
            Camera camera = preview.camera;
            camera.transform.SetPositionAndRotation(center - look * Vector3.forward * 4f, look);
            camera.orthographicSize = Mathf.Max(max.x - min.x, max.y - min.y) / 2f * Margin;
            Matrix4x4 place = Matrix4x4.TRS(Vector3.zero, turn, Vector3.one);

            Color[] black = Render(preview, toy, place, Color.black);
            Color[] white = Render(preview, toy, place, Color.white);
            var picture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            var pixels = new Color[black.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                float alpha = Mathf.Clamp01(1f - (white[i].r - black[i].r + white[i].g - black[i].g + white[i].b - black[i].b) / 3f);
                Color color = alpha > 0.001f ? black[i] / alpha : Color.clear;
                color.a = alpha;
                pixels[i] = color;
            }

            picture.SetPixels(pixels);
            string path = $"{IconFolder}/{toy.Id}.png";
            File.WriteAllBytes(path, picture.EncodeToPNG());
            Object.DestroyImmediate(picture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();

            var data = new SerializedObject(toy);
            data.FindProperty("_icon").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Color[] Render(PreviewRenderUtility preview, ToyType toy, Matrix4x4 place, Color background)
        {
            preview.BeginStaticPreview(new Rect(0f, 0f, Size, Size));
            preview.camera.backgroundColor = background;
            for (int i = 0; i < toy.Mesh.subMeshCount && i < toy.Materials.Length; i++)
                preview.DrawMesh(toy.Mesh, place, toy.Materials[i], i);
            preview.Render(true);
            Texture2D read = preview.EndStaticPreview();
            Color[] pixels = read.GetPixels();
            Object.DestroyImmediate(read);
            return pixels;
        }
    }
}
