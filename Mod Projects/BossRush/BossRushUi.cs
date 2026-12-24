using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BossRush
{
    /// <summary>
    /// 临时的三栏选择界面。之后可以换成正式 UI。
    /// </summary>
    public class BossRushUi : MonoBehaviour
    {
        static BossRushUi current;
        static Font font;

        public static int BlockPauseFrame = -1;

        readonly List<Button> recordButtons = new List<Button>();
        readonly List<Button> queueButtons = new List<Button>();
        readonly List<Button> regionButtons = new List<Button>();
        readonly List<string> recordIds = new List<string>();
        readonly List<string> queueKeys = new List<string>();
        readonly List<string> regionKeys = new List<string>();
        List<BossRushClearRecord> records = new List<BossRushClearRecord>();
        List<BossRushQueueChoice> queues = new List<BossRushQueueChoice>();
        List<BossRushRegion> regions = new List<BossRushRegion>();
        string selectedRecordId;
        string selectedQueue;
        string selectedRegionKey;
        Button challengeButton;
        Text statusText;

        public static bool IsOpen
        {
            get { return current != null; }
        }

        public static void Open()
        {
            if (current != null)
            {
                current.Reload();
                return;
            }
            GameObject root = new GameObject("BossRushCanvas");
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            root.AddComponent<GraphicRaycaster>();
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);
            scaler.matchWidthOrHeight = 0.5f;
            PlayerStop stop = root.AddComponent<PlayerStop>();
            stop.CanStatOpen = false;
            stop.Blur = false;
            current = root.AddComponent<BossRushUi>();
            current.Build();
        }

        public static void Close()
        {
            if (current == null)
            {
                return;
            }
            GameObject root = current.gameObject;
            current = null;
            Destroy(root);
        }

        void Update()
        {
            bool cancel = Input.GetKeyDown(KeyCode.Escape);
            if (!cancel && GamepadManager.PadOn && Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
            {
                cancel = true;
            }
            if (cancel)
            {
                BlockPauseFrame = Time.frameCount;
                Close();
            }
        }

        void LateUpdate()
        {
            if (FieldSystem.instance == null || FieldSystem.instance.Playercontrol == null)
            {
                return;
            }
            if (FieldSystem.instance.Playercontrol.enabled)
            {
                FieldSystem.instance.Playercontrol.Stop();
            }
            FieldSystem.instance.Playercontrol.enabled = false;
            FieldSystem.instance.Playercontrol.StopRun = true;
            PlayerStop.IsUsing = true;
        }

        void Build()
        {
            Image mask = CreateImage("Mask", transform, new Color(0f, 0f, 0f, 0.62f));
            Stretch(mask.rectTransform, 0f, 0f, 0f, 0f);
            mask.raycastTarget = true;

            Image panel = CreateImage("Panel", transform, new Color(0.05f, 0.06f, 0.08f, 0.94f));
            Stretch(panel.rectTransform, 36f, 36f, 36f, 36f);

            Text title = CreateText("BOSS RUSH", panel.transform, 32, TextAnchor.MiddleLeft);
            SetRect(title.rectTransform, 24f, -16f, 400f, 48f, new Vector2(0f, 1f), new Vector2(0f, 1f));

            statusText = CreateText("请选择通关记录、敌人队列和区域。", panel.transform, 18, TextAnchor.MiddleRight);
            SetRect(statusText.rectTransform, -24f, -16f, 760f, 48f, new Vector2(1f, 1f), new Vector2(1f, 1f));

            RectTransform columns = CreateRect("Columns", panel.transform);
            Stretch(columns, 20f, 150f, 20f, 76f);
            HorizontalLayoutGroup row = columns.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 16f;
            row.childForceExpandWidth = true;
            row.childForceExpandHeight = true;
            row.childControlWidth = true;
            row.childControlHeight = true;

            CreateColumn(columns, "通关记录", recordButtons);
            CreateColumn(columns, "敌人队列", queueButtons);
            CreateColumn(columns, "区域", regionButtons);

            RectTransform bar = CreateRect("Buttons", panel.transform);
            SetRect(bar, 20f, 16f, -20f, 76f, new Vector2(0f, 0f), new Vector2(1f, 0f));
            HorizontalLayoutGroup buttons = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            buttons.spacing = 12f;
            buttons.childForceExpandWidth = false;
            buttons.childForceExpandHeight = true;
            buttons.childControlWidth = false;
            buttons.childControlHeight = true;

            challengeButton = CreateBarButton(bar, "挑战", OnChallenge);
            CreateBarButton(bar, "删除记录", OnDelete);
            CreateBarButton(bar, "关闭", Close);
            Reload();
        }

        void Reload()
        {
            records = BossRushRecordStore.Load();
            queues = BossRushLaunch.ListQueues();
            regions = BossRushLaunch.ListRegions();
            if (!ContainsRecord(selectedRecordId))
            {
                selectedRecordId = "";
            }
            if (!ContainsQueue(selectedQueue))
            {
                selectedQueue = "";
            }
            if (!ContainsRegion(selectedRegionKey))
            {
                selectedRegionKey = "";
            }
            FillRecords();
            FillQueues();
            FillRegions();
            RefreshStatus();
        }

        void CreateColumn(RectTransform parent, string title, List<Button> bucket)
        {
            RectTransform column = CreateRect(title, parent);
            Image background = column.gameObject.AddComponent<Image>();
            background.color = new Color(0.12f, 0.14f, 0.18f, 1f);
            VerticalLayoutGroup layout = column.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.spacing = 8f;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.childControlHeight = true;
            layout.childControlWidth = true;

            Text header = CreateText(title, column, 22, TextAnchor.MiddleLeft);
            LayoutElement headerLayout = header.gameObject.AddComponent<LayoutElement>();
            headerLayout.preferredHeight = 36f;

            RectTransform scroll = CreateRect("Scroll", column);
            LayoutElement scrollLayout = scroll.gameObject.AddComponent<LayoutElement>();
            scrollLayout.flexibleHeight = 1f;
            scrollLayout.minHeight = 200f;
            ScrollRect scrollRect = scroll.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            Image scrollImage = scroll.gameObject.AddComponent<Image>();
            scrollImage.color = new Color(0.08f, 0.09f, 0.11f, 1f);

            RectTransform viewport = CreateRect("Viewport", scroll);
            Stretch(viewport, 0f, 0f, 0f, 0f);
            viewport.gameObject.AddComponent<RectMask2D>();
            scrollRect.viewport = viewport;

            RectTransform content = CreateRect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = new Vector2(0f, 0f);
            content.offsetMax = new Vector2(0f, 0f);
            VerticalLayoutGroup list = content.gameObject.AddComponent<VerticalLayoutGroup>();
            list.spacing = 4f;
            list.childForceExpandHeight = false;
            list.childForceExpandWidth = true;
            list.childControlHeight = true;
            list.childControlWidth = true;
            ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = content;
            bucket.Clear();
            column.gameObject.name = title;
        }

        void FillRecords()
        {
            RectTransform content = FindContent("通关记录");
            ClearChildren(content);
            recordButtons.Clear();
            recordIds.Clear();
            if (records.Count == 0)
            {
                Text empty = CreateText("还没有通关记录。", content, 18, TextAnchor.MiddleLeft);
                LayoutElement layout = empty.gameObject.AddComponent<LayoutElement>();
                layout.preferredHeight = 40f;
                return;
            }
            for (int i = 0; i < records.Count; i++)
            {
                BossRushClearRecord record = records[i];
                if (record == null)
                {
                    continue;
                }
                string id = record.Id;
                Button button = CreateListButton(content, record.Label(), delegate { SelectRecord(id); });
                recordButtons.Add(button);
                recordIds.Add(id);
                Paint(button, id == selectedRecordId);
            }
            RebuildContent(content);
        }

        void FillQueues()
        {
            RectTransform content = FindContent("敌人队列");
            ClearChildren(content);
            queueButtons.Clear();
            queueKeys.Clear();
            for (int i = 0; i < queues.Count; i++)
            {
                BossRushQueueChoice choice = queues[i];
                if (choice == null || string.IsNullOrEmpty(choice.Key))
                {
                    continue;
                }
                string key = choice.Key;
                string label = string.IsNullOrEmpty(choice.Label) ? key : choice.Label;
                Button button = CreateListButton(content, label, delegate { SelectQueue(key); });
                queueButtons.Add(button);
                queueKeys.Add(key);
                Paint(button, key == selectedQueue);
            }
            RebuildContent(content);
        }

        void FillRegions()
        {
            RectTransform content = FindContent("区域");
            ClearChildren(content);
            regionButtons.Clear();
            regionKeys.Clear();
            for (int i = 0; i < regions.Count; i++)
            {
                BossRushRegion region = regions[i];
                string key = region.Key;
                Button button = CreateListButton(content, region.Label, delegate { SelectRegion(key); });
                regionButtons.Add(button);
                regionKeys.Add(key);
                Paint(button, key == selectedRegionKey);
            }
            RebuildContent(content);
        }

        void SelectRecord(string id)
        {
            selectedRecordId = id;
            PaintButtons(recordButtons, recordIds, selectedRecordId);
            RefreshStatus();
        }

        void SelectQueue(string key)
        {
            selectedQueue = key;
            PaintButtons(queueButtons, queueKeys, selectedQueue);
            RefreshStatus();
        }

        void SelectRegion(string key)
        {
            selectedRegionKey = key;
            PaintButtons(regionButtons, regionKeys, selectedRegionKey);
            RefreshStatus();
        }

        void RefreshStatus()
        {
            bool ready = !string.IsNullOrEmpty(selectedRecordId) && !string.IsNullOrEmpty(selectedQueue) && !string.IsNullOrEmpty(selectedRegionKey);
            if (challengeButton != null)
            {
                challengeButton.interactable = ready;
            }
            if (statusText == null)
            {
                return;
            }
            if (!ready)
            {
                statusText.text = "请选择通关记录、敌人队列和区域。";
                return;
            }
            statusText.text = "已选择，可以挑战。";
        }

        void OnChallenge()
        {
            BossRushClearRecord record = FindRecord(selectedRecordId);
            BossRushRegion region = FindRegion(selectedRegionKey);
            if (record == null || region == null || string.IsNullOrEmpty(selectedQueue))
            {
                return;
            }
            string queue = selectedQueue;
            Close();
            BossRushLaunch.Begin(record, queue, region);
        }

        void OnDelete()
        {
            if (string.IsNullOrEmpty(selectedRecordId))
            {
                return;
            }
            BossRushRecordStore.Delete(selectedRecordId);
            selectedRecordId = "";
            Reload();
        }

        BossRushClearRecord FindRecord(string id)
        {
            for (int i = 0; i < records.Count; i++)
            {
                if (records[i] != null && records[i].Id == id)
                {
                    return records[i];
                }
            }
            return null;
        }

        BossRushRegion FindRegion(string key)
        {
            for (int i = 0; i < regions.Count; i++)
            {
                if (regions[i] != null && regions[i].Key == key)
                {
                    return regions[i];
                }
            }
            return null;
        }

        bool ContainsRecord(string id)
        {
            return FindRecord(id) != null;
        }

        bool ContainsRegion(string key)
        {
            return FindRegion(key) != null;
        }

        bool ContainsQueue(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }
            for (int i = 0; i < queues.Count; i++)
            {
                if (queues[i] != null && queues[i].Key == key)
                {
                    return true;
                }
            }
            return false;
        }

        static void PaintButtons(List<Button> buttons, List<string> keys, string selected)
        {
            int count = buttons.Count < keys.Count ? buttons.Count : keys.Count;
            for (int i = 0; i < count; i++)
            {
                Paint(buttons[i], keys[i] == selected);
            }
        }

        RectTransform FindContent(string columnName)
        {
            Transform column = transform.Find("Panel/Columns/" + columnName + "/Scroll/Viewport/Content");
            return column as RectTransform;
        }

        static void ClearChildren(RectTransform content)
        {
            if (content == null)
            {
                return;
            }
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                Destroy(content.GetChild(i).gameObject);
            }
        }

        static void RebuildContent(RectTransform content)
        {
            if (content == null)
            {
                return;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        }

        Button CreateListButton(RectTransform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.22f, 0.26f, 0.32f, 1f);
            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            // 使用 VerticalLayoutGroup 按文本实际折行高度自适应撑开按钮，避免多敌人或多波次截断。
            VerticalLayoutGroup group = go.AddComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(10, 10, 6, 6);
            group.childAlignment = TextAnchor.MiddleLeft;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;

            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.minHeight = 36f;

            Text text = CreateText(label, go.transform, 18, TextAnchor.MiddleLeft);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return button;
        }

        Button CreateBarButton(RectTransform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            Button button = CreateButton(label, parent, onClick, 22);
            LayoutElement layout = button.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = 180f;
            layout.preferredHeight = 52f;
            return button;
        }

        Button CreateButton(string label, Transform parent, UnityEngine.Events.UnityAction onClick, int size)
        {
            GameObject go = new GameObject(label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.22f, 0.26f, 0.32f, 1f);
            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            Text text = CreateText(label, go.transform, size, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, 8f, 2f, 8f, 2f);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return button;
        }

        static void Paint(Button button, bool selected)
        {
            if (button == null)
            {
                return;
            }
            Image image = button.GetComponent<Image>();
            if (image == null)
            {
                return;
            }
            image.color = selected ? new Color(0.25f, 0.45f, 0.72f, 1f) : new Color(0.22f, 0.26f, 0.32f, 1f);
        }

        static Text CreateText(string value, Transform parent, int size, TextAnchor anchor)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.font = GetFont();
            text.fontSize = size;
            text.alignment = anchor;
            text.color = Color.white;
            text.text = value;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        static Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Image image = go.AddComponent<Image>();
            image.color = color;
            return image;
        }

        static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        static Font GetFont()
        {
            if (font != null)
            {
                return font;
            }
            try
            {
                font = Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 18);
            }
            catch
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            return font;
        }

        static void Stretch(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        static void SetRect(RectTransform rect, float x, float y, float width, float height, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = anchorMin;
            if (anchorMin == anchorMax)
            {
                rect.anchoredPosition = new Vector2(x, y);
                rect.sizeDelta = new Vector2(width, height);
                return;
            }
            rect.offsetMin = new Vector2(x, y);
            rect.offsetMax = new Vector2(width, height);
        }
    }
}
