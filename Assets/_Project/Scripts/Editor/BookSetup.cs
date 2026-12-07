using Noel.Core;
using Noel.Presentation;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static Noel.Editor.SetupUtility;
using static Noel.Editor.UiSetupUtility;

namespace Noel.Editor
{
    /// <summary>
    /// The open collection book on the HUD: a red cover with two cream pages, a set on each page and a
    /// picture for every toy. Built by Build Extras.
    /// </summary>
    internal static class BookSetup
    {
        private static readonly Color Cover = new Color(0.42f, 0.09f, 0.08f);
        private static readonly Color Paper = new Color(0.98f, 0.95f, 0.86f);
        private static readonly Color Ink = new Color(0.27f, 0.16f, 0.08f);
        private static readonly Color Heading = new Color(0.6f, 0.1f, 0.09f);
        private static readonly Color Trim = new Color(0.86f, 0.66f, 0.26f);
        private static readonly Color ButtonRed = new Color(0.6f, 0.14f, 0.12f);
        private static readonly Vector2 PageSize = new Vector2(700f, 820f);
        private const int SlotsPerRow = 3;
        private const float SlotGap = 210f;

        internal static void AddBookPage(Transform root, TextTable texts, int setSize)
        {
            var middle = new Vector2(0.5f, 0.5f);
            RectTransform holder = AddRect(root, "Book", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var canvas = holder.gameObject.AddComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = 40;
            holder.gameObject.AddComponent<GraphicRaycaster>();

            RectTransform panel = AddRect(holder, "Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            AddImage(panel, null, new Color(0f, 0f, 0f, 0.55f)).raycastTarget = true;
            RectTransform book = AddRect(panel, "Cover", middle, middle, Vector2.zero, new Vector2(1480f, 880f));
            AddImage(book, UiTheme.BoxSprite, Cover);
            AddImage(AddRect(book, "Trim", middle, middle, Vector2.zero, new Vector2(1452f, 852f)), UiTheme.BoxSprite, Trim);
            AddImage(AddRect(book, "Inner", middle, middle, Vector2.zero, new Vector2(1440f, 840f)), UiTheme.BoxSprite, Cover);

            RectTransform left = AddPaper(book, "LeftPage", 1f);
            RectTransform right = AddPaper(book, "RightPage", 0f);
            AddImage(AddRect(book, "Spine", middle, middle, Vector2.zero, new Vector2(10f, PageSize.y + 10f)), null, new Color(0.25f, 0.06f, 0.05f));

            // The first page: how the collection works.
            RectTransform intro = AddRect(left, "Intro", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            TMP_Text title = AddPaperText(intro, "Title", 50f, 70f, 54f, Heading, TextAlignmentOptions.Center);
            AddImage(AddRect(intro, "Line", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -122f), new Vector2(420f, 5f)), null, Trim);
            TMP_Text count = AddPaperText(intro, "Count", 140f, 80f, 27f, Ink, TextAlignmentOptions.Center);
            count.textWrappingMode = TextWrappingModes.Normal;
            TMP_Text about = AddPaperText(intro, "About", 240f, 480f, 26f, Ink, TextAlignmentOptions.TopLeft);
            about.textWrappingMode = TextWrappingModes.Normal;
            about.rectTransform.offsetMin = new Vector2(56f, about.rectTransform.offsetMin.y);
            about.rectTransform.offsetMax = new Vector2(-56f, about.rectTransform.offsetMax.y);

            BookPageView leftSet = AddSetPage(left, texts, setSize);
            BookPageView rightSet = AddSetPage(right, texts, setSize);
            TMP_Text leftNumber = AddNumber(left);
            TMP_Text rightNumber = AddNumber(right);
            Button previous = AddButton(left, "Previous", new Vector2(0f, 0f), new Vector2(110f, 52f), new Vector2(170f, 64f), null);
            Localize(previous.GetComponentInChildren<TMP_Text>(), texts, "book.previous");
            Button next = AddButton(right, "Next", new Vector2(1f, 0f), new Vector2(-110f, 52f), new Vector2(170f, 64f), null);
            Localize(next.GetComponentInChildren<TMP_Text>(), texts, "book.next");
            Button close = AddButton(book, "Close", new Vector2(1f, 1f), new Vector2(14f, 14f), new Vector2(96f, 91f), null);
            // The round red X of the menu art instead of a box with a letter.
            var closeImage = (Image)close.targetGraphic;
            closeImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(MenuSetup.ClosePath);
            closeImage.color = Color.white;
            closeImage.type = Image.Type.Simple;
            closeImage.preserveAspect = true;
            SetSelectableColors(close, Color.white, new Color(1f, 0.9f, 0.7f), new Color(0.75f, 0.62f, 0.5f));
            Object.DestroyImmediate(close.transform.Find("Label").gameObject);

            AudioSource audio = PileSetup.AddSound(holder, "Audio", null, 0.8f);
            audio.spatialBlend = 0f;
            audio.outputAudioMixerGroup = MixerSetup.FindGroup(MixerSetup.GetOrCreate(), "Sfx");
            var view = holder.gameObject.AddComponent<CollectionBookHud>();
            SetReferences(view, ("_texts", texts), ("_panel", panel.gameObject), ("_left", left), ("_right", right),
                ("_intro", intro.gameObject), ("_title", title), ("_count", count), ("_about", about),
                ("_leftSet", leftSet), ("_rightSet", rightSet), ("_leftNumber", leftNumber), ("_rightNumber", rightNumber),
                ("_previous", previous), ("_next", next), ("_close", close),
                ("_punch", AddPunch(title)), ("_audio", audio), ("_openClip", GameAudio.Load("Ribbon")));
            SetReferenceArray(view, "_turnClips", GameAudio.Load("PageFlip_1"), GameAudio.Load("PageFlip_2"), GameAudio.Load("PageFlip_3"));
        }

        // A page that unfolds from the spine: its pivot is on the spine side.
        private static RectTransform AddPaper(Transform book, string name, float pivotX)
        {
            var middle = new Vector2(0.5f, 0.5f);
            RectTransform page = AddRect(book, name, middle, middle, Vector2.zero, PageSize);
            page.pivot = new Vector2(pivotX, 0.5f);
            page.anchoredPosition = new Vector2(pivotX > 0.5f ? -5f : 5f, 0f);
            AddImage(page, UiTheme.BoxSprite, Paper);
            return page;
        }

        private static BookPageView AddSetPage(Transform page, TextTable texts, int setSize)
        {
            RectTransform root = AddRect(page, "Set", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            TMP_Text title = AddPaperText(root, "Title", 36f, 60f, 44f, Heading, TextAlignmentOptions.Center);
            title.rectTransform.offsetMax = new Vector2(-150f, title.rectTransform.offsetMax.y);
            title.rectTransform.offsetMin = new Vector2(150f, title.rectTransform.offsetMin.y);
            TMP_Text reward = AddPaperText(root, "Reward", 100f, 40f, 26f, Ink, TextAlignmentOptions.Center);

            RectTransform stamp = AddRect(root, "Stamp", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-92f, -62f), new Vector2(170f, 56f));
            stamp.localRotation = Quaternion.Euler(0f, 0f, -12f);
            AddImage(stamp, UiTheme.BoxSprite, new Color(0.75f, 0.12f, 0.1f, 0.9f));
            TMP_Text stampText = AddText(AddRect(stamp, "Text", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), 28f, Cream, TextAlignmentOptions.Center);
            Localize(stampText, texts, "book.stamp");

            var slots = new Object[setSize];
            for (int i = 0; i < setSize; i++)
            {
                int row = i / SlotsPerRow;
                int inRow = Mathf.Min(SlotsPerRow, setSize - row * SlotsPerRow);
                float x = (i % SlotsPerRow - (inRow - 1) / 2f) * SlotGap;
                slots[i] = AddSlot(root, texts, i, new Vector2(x, -(160f + row * 270f)));
            }

            var view = root.gameObject.AddComponent<BookPageView>();
            SetReferences(view, ("_title", title), ("_reward", reward), ("_stamp", stamp.gameObject));
            SetReferenceArray(view, "_slots", slots);
            return view;
        }

        private static BookToySlot AddSlot(Transform page, TextTable texts, int index, Vector2 top)
        {
            var upper = new Vector2(0.5f, 1f);
            RectTransform slot = AddRect(page, "Toy_" + index, upper, upper, top, new Vector2(196f, 250f));
            slot.pivot = upper;
            slot.anchoredPosition = top;
            RectTransform frameRect = AddRect(slot, "Frame", upper, upper, new Vector2(0f, -4f), new Vector2(176f, 176f));
            Image frame = AddImage(frameRect, UiTheme.BoxSprite, Color.white);
            RectTransform pictureRect = AddRect(frameRect, "Picture", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(156f, 156f));
            Image picture = AddImage(pictureRect, null, Color.white);
            picture.preserveAspect = true;
            TMP_Text name = AddPaperText(slot, "Name", 186f, 48f, 25f, Ink, TextAlignmentOptions.Center);
            name.rectTransform.offsetMin = new Vector2(-6f, name.rectTransform.offsetMin.y);
            name.rectTransform.offsetMax = new Vector2(6f, name.rectTransform.offsetMax.y);

            RectTransform note = AddRect(slot, "Note", upper, upper, new Vector2(-40f, -14f), new Vector2(130f, 38f));
            note.localRotation = Quaternion.Euler(0f, 0f, 8f);
            AddImage(note, UiTheme.BoxSprite, new Color(0.22f, 0.55f, 0.2f));
            TMP_Text noteText = AddText(AddRect(note, "Text", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), 21f, Cream, TextAlignmentOptions.Center);
            Localize(noteText, texts, "book.waiting");

            var view = slot.gameObject.AddComponent<BookToySlot>();
            SetReferences(view, ("_frame", frame), ("_picture", picture), ("_name", name), ("_note", note.gameObject));
            return view;
        }

        private static TMP_Text AddNumber(Transform page)
        {
            var bottom = new Vector2(0.5f, 0f);
            TMP_Text number = AddText(AddRect(page, "Number", bottom, bottom, new Vector2(0f, 38f), new Vector2(120f, 40f)), 24f,
                new Color(Ink.r, Ink.g, Ink.b, 0.6f), TextAlignmentOptions.Center);
            return number;
        }

        private static Button AddButton(Transform parent, string name, Vector2 corner, Vector2 position, Vector2 size, string label)
        {
            RectTransform rect = AddRect(parent, name, corner, corner, position, size);
            Image background = AddImage(rect, UiTheme.BoxSprite, Color.white);
            background.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            SetSelectableColors(button, ButtonRed, new Color(0.78f, 0.22f, 0.17f), new Color(0.42f, 0.1f, 0.08f));
            AddText(AddRect(rect, "Label", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), 30f, Cream, TextAlignmentOptions.Center).text = label;
            return button;
        }

        // Ink on paper, measured from the top of the page; it shrinks to fit.
        private static TMP_Text AddPaperText(Transform page, string name, float top, float height, float size, Color color, TextAlignmentOptions alignment)
        {
            RectTransform rect = AddRect(page, name, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -top), new Vector2(-48f, height));
            TMP_Text text = AddText(rect, size, color, alignment);
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = size;
            return text;
        }
    }
}
