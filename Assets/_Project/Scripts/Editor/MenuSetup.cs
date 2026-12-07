using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// The main menu scene on the cover picture, the Esc menu of the game and the settings both share.
    /// Noel > Setup > Build Menus makes the prefabs, fills the menu scene and puts the Esc menu into the game.
    /// </summary>
    internal static class MenuSetup
    {
        private const string PrefabFolder = "Assets/_Project/Prefabs/";
        private const string MenuScene = "Assets/_Project/Scenes/MainMenu.unity";
        private const string GameScene = "Assets/_Project/Scenes/Factory.unity";
        private const string ArtFolder = "Assets/_Project/Art/Menu/";
        private const string BackgroundPath = ArtFolder + "Background.png";
        private const string LogoPath = ArtFolder + "Logo.png";
        internal const string PlankPath = ArtFolder + "ButtonPlank.png";
        internal const string ClosePath = ArtFolder + "ButtonClose.png";
        // The wooden sign is 430 x 170; the wood (where the label goes) leaves out the bow and the arrow point.
        private const float PlankShape = 170f / 430f;
        private static readonly Vector2 PlankWoodMin = new Vector2(0.27f, 0.22f);
        private static readonly Vector2 PlankWoodMax = new Vector2(0.9f, 0.78f);
        private static readonly Color ButtonRed = new Color(0.6f, 0.14f, 0.12f);

        private static readonly (string Key, string Text)[] Texts =
        {
            ("menu.continue", "Devam Et"),
            ("menu.new", "Yeni Oyun"),
            ("menu.settings", "Ayarlar"),
            ("menu.quit", "Çıkış"),
            ("menu.new_ask", "Kayıtlı oyunun silinip en baştan yeni bir oyun başlayacak. Emin misin?"),
            ("menu.yes", "Evet"),
            ("menu.no", "Vazgeç"),
            ("menu.paused", "Duraklatıldı"),
            ("menu.resume", "Devam Et"),
            ("menu.restart", "Baştan Başla"),
            ("menu.restart_ask", "Bütün ilerlemen silinip oyun çatı katından yeniden başlayacak. Emin misin?"),
            ("menu.main", "Ana Menü"),
            ("menu.quit_game", "Oyundan Çık"),
            ("settings.title", "Ayarlar"),
            ("settings.master", "Ana ses"),
            ("settings.music", "Müzik"),
            ("settings.sfx", "Efektler"),
            ("settings.look", "Fare hassasiyeti"),
            ("settings.fullscreen", "Tam ekran"),
            ("settings.back", "Geri"),
            ("settings.language", "Dil"),
            ("settings.turkish", "Türkçe"),
            ("settings.english", "English")
        };

        private static TextTable _texts;
        private static AudioSource _signAudio;

        [MenuItem("Noel/Setup/Build Menus")]
        public static void Build()
        {
            TextTable texts = GetOrCreateTexts(Texts);
            OverwriteTexts(Texts);
            _texts = texts;
            MixerSetup.ExposeVolumes(MixerSetup.GetOrCreate());
            ImportArt();
            GameObject pause = SavePrefab(CreatePauseMenu(texts), "PauseMenu");
            GameObject menu = SavePrefab(CreateMainMenu(texts), "MainMenu");
            FillMenuScene(menu);
            PutPauseIntoGame(pause);
            SetBuildScenes();
            AssetDatabase.SaveAssets();
        }

        private static GameObject SavePrefab(GameObject root, string name)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + name + ".prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        internal static void ImportArt()
        {
            foreach (string path in new[] { BackgroundPath, LogoPath, PlankPath, ClosePath })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }
        }

        private static GameObject CreatePauseMenu(TextTable texts)
        {
            var root = new GameObject("PauseMenu");
            AddCanvas(root, 60);
            root.AddComponent<GraphicRaycaster>();
            SettingsApplier applier = AddApplier(root);
            _signAudio = AddSignAudio(root);

            RectTransform panel = AddRect(root.transform, "Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            AddImage(panel, null, new Color(0f, 0f, 0f, 0.6f)).raycastTarget = true;
            RectTransform buttons = AddPanel(panel, "Buttons", Center, Vector2.zero, new Vector2(620f, 800f));
            TMP_Text title = AddLine(buttons, "Title", 40f, 72f, 60f, UiSetupUtility.Gold, TextAlignmentOptions.Center);
            string[] keys = { "menu.resume", "menu.settings", "menu.restart", "menu.main", "menu.quit_game" };
            var made = new Button[keys.Length];
            for (int i = 0; i < keys.Length; i++)
                made[i] = AddSignButton(buttons, keys[i], new Vector2(0.5f, 1f), new Vector2(0f, -120f - i * 124f), 430f, keys[i]);

            SettingsPanel settings = AddSettings(panel, texts, applier);
            ConfirmPanel confirm = AddConfirm(panel, texts);
            var menu = root.AddComponent<PauseMenu>();
            SetReferences(menu, ("_texts", texts), ("_panel", panel.gameObject), ("_buttons", buttons.gameObject), ("_title", title),
                ("_resume", made[0]), ("_settings", made[1]), ("_restart", made[2]), ("_mainMenu", made[3]), ("_quit", made[4]),
                ("_settingsPanel", settings), ("_confirm", confirm), ("_punch", AddPunch(title)));
            return root;
        }

        private static GameObject CreateMainMenu(TextTable texts)
        {
            var root = new GameObject("MainMenu");
            AddCanvas(root, 10);
            root.AddComponent<GraphicRaycaster>();
            SettingsApplier applier = AddApplier(root);
            _signAudio = AddSignAudio(root);

            // The attic fills the screen whatever its shape; the edges may be cut.
            RectTransform background = AddRect(root.transform, "Background", Center, Center, Vector2.zero, new Vector2(1672f, 941f));
            Image picture = AddImage(background, null, Color.white);
            picture.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);
            var fitter = background.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = 1672f / 941f;

            // Santa and the pile fill the left; the title and the signs go on the quiet wall to the right.
            var topRight = new Vector2(1f, 1f);
            RectTransform logo = AddRect(root.transform, "Logo", topRight, topRight, new Vector2(-50f, -30f), new Vector2(900f, 360f));
            AddImage(logo, null, Color.white).sprite = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);

            var corner = new Vector2(1f, 0f);
            RectTransform buttons = AddRect(root.transform, "Buttons", corner, corner, new Vector2(-180f, 60f), new Vector2(480f, 660f));
            string[] keys = { "menu.continue", "menu.new", "menu.settings", "menu.quit" };
            var made = new Button[keys.Length];
            for (int i = 0; i < keys.Length; i++)
                made[i] = AddSignButton(buttons, keys[i], new Vector2(0.5f, 1f), new Vector2(0f, -10f - i * 156f), 460f, keys[i]);

            SettingsPanel settings = AddSettings(root.transform, texts, applier);
            ConfirmPanel confirm = AddConfirm(root.transform, texts);

            AddSnow(root.transform);
            var signs = new RectTransform[made.Length];
            for (int i = 0; i < made.Length; i++)
                signs[i] = (RectTransform)made[i].transform;
            var intro = root.AddComponent<MenuIntro>();
            SetReferences(intro, ("_background", background), ("_logo", logo));
            var introSigns = new SerializedObject(intro);
            SetArray(introSigns.FindProperty("_signs"), signs);
            introSigns.ApplyModifiedPropertiesWithoutUndo();

            RectTransform fadeRect = AddRect(root.transform, "Fade", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            AddImage(fadeRect, null, Color.black);
            var fade = fadeRect.gameObject.AddComponent<CanvasGroup>();
            fade.blocksRaycasts = false;
            fade.interactable = false;

            var music = root.AddComponent<AudioSource>();
            music.clip = GameAudio.LoadMusic("Music_Calm");
            music.loop = true;
            music.playOnAwake = true;
            music.spatialBlend = 0f;
            music.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Music/Calm");

            SetReferences(root.AddComponent<MainMenu>(), ("_texts", texts), ("_buttons", buttons.gameObject),
                ("_continue", made[0]), ("_newGame", made[1]), ("_settings", made[2]), ("_quit", made[3]),
                ("_settingsPanel", settings), ("_confirm", confirm), ("_fade", fade));
            return root;
        }

        private static SettingsApplier AddApplier(GameObject root)
        {
            var applier = root.AddComponent<SettingsApplier>();
            SetReferences(applier, ("_mixer", MixerSetup.GetOrCreate()));
            return applier;
        }

        private static SettingsPanel AddSettings(Transform parent, TextTable texts, SettingsApplier applier)
        {
            RectTransform panel = AddPanel(parent, "Settings", Center, Vector2.zero, new Vector2(980f, 790f));
            Localize(AddLine(panel, "Title", 36f, 70f, 56f, UiSetupUtility.Gold, TextAlignmentOptions.Center), texts, "settings.title");
            Slider master = AddSlider(panel, "settings.master", 0, 0f, 1f);
            Slider music = AddSlider(panel, "settings.music", 1, 0f, 1f);
            Slider sfx = AddSlider(panel, "settings.sfx", 2, 0f, 1f);
            Slider look = AddSlider(panel, "settings.look", 3, 0.25f, 2.5f);
            Toggle fullScreen = AddToggle(panel, "settings.fullscreen", 4);
            // The button shows the language in use, in its own name; a click switches to the other one.
            RectTransform languageRow = AddRow(panel, "settings.language", 5);
            Button language = AddButton(languageRow, "Language", new Vector2(1f, 0.5f), Vector2.zero, new Vector2(460f, 60f), null);
            // Measured from the top like the rows, so it always sits below the last one.
            Button back = AddSignButton(panel, "Back", new Vector2(0.5f, 1f), new Vector2(0f, -636f), 340f, "settings.back");
            var view = panel.gameObject.AddComponent<SettingsPanel>();
            SetReferences(view, ("_applier", applier), ("_panel", panel.gameObject), ("_master", master), ("_music", music),
                ("_sfx", sfx), ("_look", look), ("_fullScreen", fullScreen), ("_back", back), ("_language", language),
                ("_languageName", language.GetComponentInChildren<TMP_Text>()), ("_texts", texts));
            return view;
        }

        private static ConfirmPanel AddConfirm(Transform parent, TextTable texts)
        {
            RectTransform panel = AddPanel(parent, "Confirm", Center, Vector2.zero, new Vector2(900f, 420f));
            TMP_Text question = AddLine(panel, "Question", 50f, 170f, 38f, Cream, TextAlignmentOptions.Center);
            question.textWrappingMode = TextWrappingModes.Normal;
            question.enableAutoSizing = true;
            question.fontSizeMin = 22f;
            question.fontSizeMax = 38f;
            var bottom = new Vector2(0.5f, 0f);
            Button yes = AddSignButton(panel, "Yes", bottom, new Vector2(-190f, 34f), 330f, "menu.yes");
            Button no = AddSignButton(panel, "No", bottom, new Vector2(190f, 34f), 330f, "menu.no");
            var view = panel.gameObject.AddComponent<ConfirmPanel>();
            SetReferences(view, ("_panel", panel.gameObject), ("_question", question), ("_yes", yes), ("_no", no));
            return view;
        }

        // One row of the settings: the name on the left, the slider on the right.
        private static Slider AddSlider(RectTransform panel, string label, int row, float min, float max)
        {
            RectTransform line = AddRow(panel, label, row);
            GameObject made = DefaultControls.CreateSlider(new DefaultControls.Resources());
            var rect = (RectTransform)made.transform;
            rect.SetParent(line, false);
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(460f, 30f);
            var slider = made.GetComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            Paint(made.transform.Find("Background"), UiTheme.BoxSprite, new Color(0.2f, 0.08f, 0.06f));
            Paint(made.transform.Find("Fill Area/Fill"), UiTheme.BoxSprite, UiSetupUtility.Gold);
            Transform handle = made.transform.Find("Handle Slide Area/Handle");
            Paint(handle, UiTheme.BoxSprite, Cream);
            ((RectTransform)handle).sizeDelta = new Vector2(34f, 14f);
            SetSelectableColors(slider, Cream, Color.white, UiSetupUtility.Gold);
            return slider;
        }

        private static Toggle AddToggle(RectTransform panel, string label, int row)
        {
            RectTransform line = AddRow(panel, label, row);
            GameObject made = DefaultControls.CreateToggle(new DefaultControls.Resources());
            var rect = (RectTransform)made.transform;
            rect.SetParent(line, false);
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = new Vector2(-420f, 0f);
            rect.sizeDelta = new Vector2(48f, 48f);
            Object.DestroyImmediate(made.transform.Find("Label").gameObject);
            var background = (RectTransform)made.transform.Find("Background");
            background.anchorMin = Vector2.zero;
            background.anchorMax = Vector2.one;
            background.sizeDelta = Vector2.zero;
            background.anchoredPosition = Vector2.zero;
            Paint(background, UiTheme.BoxSprite, new Color(0.2f, 0.08f, 0.06f));
            var check = (RectTransform)background.Find("Checkmark");
            check.anchorMin = new Vector2(0.18f, 0.18f);
            check.anchorMax = new Vector2(0.82f, 0.82f);
            check.sizeDelta = Vector2.zero;
            Paint(check, UiTheme.BoxSprite, UiSetupUtility.Gold);
            var toggle = made.GetComponent<Toggle>();
            SetSelectableColors(toggle, Cream, Color.white, UiSetupUtility.Gold);
            return toggle;
        }

        private static RectTransform AddRow(RectTransform panel, string label, int row)
        {
            var top = new Vector2(0.5f, 1f);
            RectTransform line = AddRect(panel, "Row_" + row, top, top, new Vector2(0f, -140f - row * 82f), new Vector2(820f, 64f));
            RectTransform labelRect = AddRect(line, "Label", new Vector2(0f, 0f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero);
            Localize(AddText(labelRect, 34f, Cream, TextAlignmentOptions.Left), _texts, label);
            return line;
        }

        private static void Paint(Transform target, string sprite, Color color)
        {
            var image = target.GetComponent<Image>();
            UiTheme.SetSprite(image, sprite);
            image.color = color;
        }

        // A wooden sign with a bow, the label on the wood in the outlined font; the label is a text key.
        private static Button AddSignButton(Transform parent, string name, Vector2 corner, Vector2 position, float width, string label)
        {
            RectTransform rect = AddRect(parent, name, corner, corner, position, new Vector2(width, width * PlankShape));
            Image background = AddImage(rect, null, Color.white);
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlankPath);
            background.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            SetSelectableColors(button, Color.white, new Color(1f, 0.9f, 0.7f), new Color(0.75f, 0.62f, 0.5f));
            TMP_Text text = AddText(AddRect(rect, "Label", PlankWoodMin, PlankWoodMax, Vector2.zero, Vector2.zero), width * 0.1f, Cream, TextAlignmentOptions.Center);
            UiTheme.SetFont(text, UiTheme.TextFont, true);
            text.enableAutoSizing = true;
            text.fontSizeMin = width * 0.05f;
            text.fontSizeMax = width * 0.1f;
            Localize(text, _texts, label);
            SetReferences(rect.gameObject.AddComponent<MenuButtonFeel>(), ("_audio", _signAudio),
                ("_hoverClip", GameAudio.Load("ComboNote")), ("_pressClip", GameAudio.Load("Pop")));
            return button;
        }

        private static AudioSource AddSignAudio(GameObject root)
        {
            var audio = root.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            audio.volume = 0.5f;
            audio.ignoreListenerPause = true;
            audio.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            return audio;
        }

        // Soft round flakes over the whole menu; they never catch a click.
        private static void AddSnow(Transform parent)
        {
            RectTransform area = AddRect(parent, "Snow", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var flake = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            var flakes = new Image[70];
            for (int i = 0; i < flakes.Length; i++)
            {
                RectTransform rect = AddRect(area, "Flake", Center, Center, Vector2.zero, new Vector2(16f, 16f));
                flakes[i] = AddImage(rect, null, Color.white);
                flakes[i].sprite = flake;
                flakes[i].raycastTarget = false;
            }

            var snow = area.gameObject.AddComponent<MenuSnow>();
            SetReferences(snow, ("_area", area));
            var serialized = new SerializedObject(snow);
            SetArray(serialized.FindProperty("_flakes"), flakes);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // The label is a text key; null leaves the label to the code that owns the button.
        private static Button AddButton(Transform parent, string name, Vector2 corner, Vector2 position, Vector2 size, string label)
        {
            RectTransform rect = AddRect(parent, name, corner, corner, position, size);
            Image background = AddImage(rect, UiTheme.BoxSprite, Color.white);
            background.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            SetSelectableColors(button, ButtonRed, new Color(0.8f, 0.24f, 0.18f), new Color(0.42f, 0.1f, 0.08f));
            TMP_Text text = AddText(AddRect(rect, "Label", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), 38f, Cream, TextAlignmentOptions.Center);
            if (label != null)
                Localize(text, _texts, label);
            return button;
        }

        // The menu scene holds the menu, a camera that clears to black and the event system.
        private static void FillMenuScene(GameObject menu)
        {
            Scene scene = EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Additive);
            foreach (GameObject root in scene.GetRootGameObjects())
                Object.DestroyImmediate(root);

            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            SceneManager.MoveGameObjectToScene(camera.gameObject, scene);
            PrefabUtility.InstantiatePrefab(menu, scene);
            var events = new GameObject("Events");
            SceneManager.MoveGameObjectToScene(events, scene);
            ShopSetup.CreateEventSystem(events.transform);
            EditorSceneManager.SaveScene(scene);
            EditorSceneManager.CloseScene(scene, true);
        }

        private static void PutPauseIntoGame(GameObject pause)
        {
            Scene scene = SceneManager.GetSceneByPath(GameScene);
            bool wasOpen = scene.isLoaded;
            if (!wasOpen)
                scene = EditorSceneManager.OpenScene(GameScene, OpenSceneMode.Additive);
            Place(scene, pause, Vector3.zero);
            var menu = FindInScene<PauseMenu>(scene);
            SetReferences(menu, ("_gate", FindInScene<PlayerInputGate>(scene)));
            SetReferences(menu.GetComponent<SettingsApplier>(), ("_player", FindInScene<PlayerController>(scene)));
            EditorSceneManager.SaveScene(scene);
            if (!wasOpen)
                EditorSceneManager.CloseScene(scene, true);
        }

        // The game starts in the menu; the old boot scene is left out.
        private static void SetBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MenuScene, true),
                new EditorBuildSettingsScene(GameScene, true)
            };
        }
    }
}
