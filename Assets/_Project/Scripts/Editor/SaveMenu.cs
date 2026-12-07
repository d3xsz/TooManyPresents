using System.IO;
using Noel.Core;
using Noel.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Noel.Editor
{
    /// <summary>Editor commands for the save file, also to start over while there is no "New game" button yet (task 010).</summary>
    public static class SaveMenu
    {
        private const string DeleteItem = "Noel/Save/Delete Save File";
        private const string JumpItem = "Noel/Save/Jump to the Golden Gift";
        private const string HatchItem = "Noel/Save/Jump to the Hatch";
        private const string SpecialItem = "Noel/Save/Show Special Gifts";
        private const string RestoreItem = "Noel/Save/Restore Backup";

        private static string BackupPath => SaveService.DefaultPath + ".backup";

        [MenuItem(DeleteItem)]
        public static void Delete()
        {
            string path = SaveService.DefaultPath;
            if (!File.Exists(path))
            {
                Debug.Log($"There is no save file at {path}");
                return;
            }

            if (!EditorUtility.DisplayDialog("Delete save file", $"Delete {path}? This cannot be undone.", "Delete", "Cancel"))
                return;

            File.Delete(path);
            Debug.Log("Save file deleted; the next Play starts a new game.");
        }

        /// <summary>
        /// To look at the ending without opening thousands of gifts first. Only for checking by eye;
        /// tests and balance measurements always play the real way.
        /// </summary>
        [MenuItem(JumpItem)]
        public static void JumpToGoldenGift()
        {
            var service = new SaveService(SaveService.DefaultPath);
            SaveData save = service.Load() ?? new SaveData();
            BackUp();

            var golden = AssetDatabase.LoadAssetAtPath<GoldenGiftConfig>("Assets/_Project/Data/GoldenGiftConfig.asset");
            FactoryConfig factory = LoadFactory();
            if (save.goldenSeed == 0)
                save.goldenSeed = Random.Range(1, int.MaxValue);

            save.floor = factory.Floors.Count - 1;
            save.arriving = false;
            save.finished = false;
            save.pile = string.Empty;
            save.giftsLeft = new GoldenPlan(golden, factory.Floors[save.floor].Pile.TotalGifts, save.goldenSeed).AppearsAtRemaining + 3;
            service.Save(save);
            Debug.Log("The Golden Gift appears after three more gifts. Use Noel > Save > Restore Backup to go back.");
        }

        /// <summary>To look at the chimney; like the jump above only for checking by eye.</summary>
        [MenuItem(HatchItem)]
        public static void JumpToHatch()
        {
            var service = new SaveService(SaveService.DefaultPath);
            SaveData save = service.Load() ?? new SaveData();
            FactoryConfig factory = LoadFactory();
            if (save.floor >= factory.Floors.Count - 1)
            {
                Debug.Log("The last floor has no hatch.");
                return;
            }

            BackUp();
            save.arriving = false;
            save.pile = string.Empty;
            save.giftsLeft = Mathf.CeilToInt(factory.Floors[save.floor].Pile.TotalGifts * 0.04f) + 3;
            service.Save(save);
            Debug.Log("The hatch unlocks after three more gifts. Use Noel > Save > Restore Backup to go back.");
        }

        /// <summary>To look at the matryoshka, locked and runaway boxes without playing down to their floors.</summary>
        [MenuItem(SpecialItem)]
        public static void ShowSpecialGifts()
        {
            var service = new SaveService(SaveService.DefaultPath);
            SaveData save = service.Load() ?? new SaveData();
            BackUp();
            PutSpecialGiftsOnTop(save, LoadFactory());
            service.Save(save);
            Debug.Log("Special gifts lie on top of the pile. Use Noel > Save > Restore Backup to go back.");
        }

        private static void PutSpecialGiftsOnTop(SaveData save, FactoryConfig factory)
        {
            const int Keys = 3;
            const int ColumnsPerSpecialGift = 4;

            // The first floor that has every kind.
            string[] special = { "matryoshka", "locked", "runner" };
            int floor = 0;
            while (System.Array.Exists(special, id => factory.Floors[floor].Pile.IndexOfType(id) < 0))
                floor++;

            PileConfig config = factory.Floors[floor].Pile;
            var grid = new PileGrid(config);
            grid.Fill(config.TotalGifts / 2, Random.Range(0, int.MaxValue));
            string[] columns = grid.Encode().Split('/');
            for (int i = 0; i < columns.Length; i += ColumnsPerSpecialGift)
            {
                if (columns[i].Length == 0)
                    continue;

                int type = config.IndexOfType(special[i / ColumnsPerSpecialGift % special.Length]);
                columns[i] = columns[i].Substring(0, columns[i].Length - 1) + (char)('a' + type);
            }

            save.floor = floor;
            save.arriving = false;
            save.finished = false;
            save.pile = string.Join("/", columns);
            save.pileTypes = new string[config.Types.Count];
            for (int i = 0; i < save.pileTypes.Length; i++)
                save.pileTypes[i] = config.Types[i].Id;
            save.giftsLeft = grid.BoxCount;
            save.keys = Keys;
        }

        private static FactoryConfig LoadFactory() =>
            AssetDatabase.LoadAssetAtPath<FactoryConfig>(FloorSetup.FactoryPath);

        private static void BackUp()
        {
            if (File.Exists(SaveService.DefaultPath) && !File.Exists(BackupPath))
                File.Copy(SaveService.DefaultPath, BackupPath);
        }

        [MenuItem(RestoreItem)]
        public static void RestoreBackup()
        {
            File.Copy(BackupPath, SaveService.DefaultPath, true);
            File.Delete(BackupPath);
            Debug.Log("The save from before the jump is back.");
        }

        [MenuItem(RestoreItem, true)]
        private static bool CanRestore() => CanChange() && File.Exists(BackupPath);

        // While playing, leaving Play mode would write the file again.
        [MenuItem(DeleteItem, true)]
        [MenuItem(JumpItem, true)]
        [MenuItem(HatchItem, true)]
        [MenuItem(SpecialItem, true)]
        private static bool CanChange() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Noel/Save/Show Save Folder")]
        public static void Show() => EditorUtility.RevealInFinder(SaveService.DefaultPath);
    }
}
