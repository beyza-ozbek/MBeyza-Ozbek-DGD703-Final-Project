using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Lays out and styles the settings panels (menu + in-game) to match the STARRY style guide:
// dark purple Fredoka title with twinkling stars, big readable rows, pastel controls.
public static class SettingsPanelStyle
{
    public static bool IsSettingsPanel(string name)
    {
        return name == "SettingsPanel" || name == "GameSettingsPanel";
    }

    public static void Apply(RectTransform panel, JuiceSettings s)
    {
        if (panel == null || s == null) return;
        Color dark = s.darkPurple;

        Slider slider = null;
        Toggle toggle = null;
        TMP_Dropdown dropdown = null;
        Button back = null;
        TMP_Text title = null;
        TMP_Text volumeLabel = null;

        foreach (Transform child in panel)
        {
            if (slider == null) slider = child.GetComponent<Slider>();
            if (toggle == null) toggle = child.GetComponent<Toggle>();
            if (dropdown == null) dropdown = child.GetComponent<TMP_Dropdown>();
            Button b = child.GetComponent<Button>();
            if (b != null && child.name.ToLower().Contains("back")) back = b;

            TMP_Text t = child.GetComponent<TMP_Text>();
            if (t == null) continue;
            string n = child.name.ToLower();
            if (n.Contains("title")) title = t;
            else if (n.Contains("volume")) volumeLabel = t;
        }

        // ----- title -----
        if (title != null)
        {
            Place(title.rectTransform, new Vector2(0f, 205f), new Vector2(520f, 100f));
            Heading(title, s, 68f, dark);
            AddTitleStar(panel, s, new Vector2(-235f, 210f), 0);
            AddTitleStar(panel, s, new Vector2(235f, 210f), 1);
        }

        // ----- volume -----
        if (volumeLabel == null && slider != null)
            volumeLabel = slider.GetComponentInChildren<TMP_Text>(true);   // label lives inside the slider
        if (volumeLabel != null)
        {
            bool insideSlider = slider != null && volumeLabel.transform.IsChildOf(slider.transform);
            Place(volumeLabel.rectTransform, insideSlider ? new Vector2(0f, 52f) : new Vector2(0f, 100f), new Vector2(440f, 48f));
            Body(volumeLabel, s, 34f, dark);
        }
        if (slider != null)
        {
            Place((RectTransform)slider.transform, new Vector2(0f, 48f), new Vector2(430f, 30f));
            if (slider.handleRect != null)
                slider.handleRect.sizeDelta = new Vector2(52f, 30f);
        }

        // ----- music toggle -----
        if (toggle != null)
        {
            RectTransform trt = (RectTransform)toggle.transform;
            Place(trt, new Vector2(0f, -42f), new Vector2(430f, 58f));

            Graphic bg = toggle.targetGraphic;
            if (bg != null)
            {
                RectTransform brt = bg.rectTransform;
                brt.anchorMin = brt.anchorMax = new Vector2(0f, 0.5f);
                brt.pivot = new Vector2(0f, 0.5f);
                brt.anchoredPosition = new Vector2(60f, 0f);
                brt.sizeDelta = new Vector2(54f, 54f);
            }
            if (toggle.graphic != null)
            {
                RectTransform crt = toggle.graphic.rectTransform;
                crt.anchorMin = Vector2.zero;
                crt.anchorMax = Vector2.one;
                crt.offsetMin = new Vector2(7f, 8f);
                crt.offsetMax = new Vector2(-7f, -6f);
            }
            TMP_Text label = toggle.GetComponentInChildren<TMP_Text>(true);
            Text legacy = toggle.GetComponentInChildren<Text>(true);
            if (label == null && legacy != null)
            {
                // the toggle used a legacy UI Text: swap it for TextMeshPro so it can use the style guide font
                GameObject labelGo = legacy.gameObject;
                string content = legacy.text;
                Object.DestroyImmediate(legacy);
                label = labelGo.AddComponent<TextMeshProUGUI>();
                label.text = content;
                label.raycastTarget = false;
            }
            if (label != null)
            {
                RectTransform lrt = label.rectTransform;
                lrt.anchorMin = Vector2.zero;
                lrt.anchorMax = Vector2.one;
                lrt.offsetMin = new Vector2(130f, 0f);
                lrt.offsetMax = Vector2.zero;
                Body(label, s, 34f, dark);
                label.alignment = TextAlignmentOptions.MidlineLeft;
            }
        }

        // ----- quality dropdown -----
        if (dropdown != null)
        {
            Place((RectTransform)dropdown.transform, new Vector2(0f, -140f), new Vector2(430f, 64f));
            if (dropdown.captionText != null)
            {
                Body(dropdown.captionText, s, 30f, dark);
                RectTransform crt = dropdown.captionText.rectTransform;
                crt.offsetMin = new Vector2(26f, crt.offsetMin.y);
            }
            if (dropdown.itemText != null) Body(dropdown.itemText, s, 28f, dark);

            Transform arrow = dropdown.transform.Find("Arrow");
            if (arrow != null)
            {
                RectTransform art = (RectTransform)arrow;
                art.sizeDelta = new Vector2(34f, 34f);
                art.anchoredPosition = new Vector2(-30f, 0f);
            }
        }

        // ----- back button -----
        if (back != null)
        {
            RectTransform brt = (RectTransform)back.transform;
            brt.anchorMin = brt.anchorMax = new Vector2(0f, 1f);
            brt.pivot = new Vector2(0f, 1f);
            brt.anchoredPosition = new Vector2(30f, -30f);
            brt.sizeDelta = new Vector2(150f, 58f);
            Image img = back.GetComponent<Image>();
            if (img != null) img.color = s.pastelPink;
            TMP_Text bt = back.GetComponentInChildren<TMP_Text>(true);
            if (bt != null)
            {
                Heading(bt, s, 28f, dark);
                bt.text = "BACK";
                RectTransform tr = bt.rectTransform;
                tr.anchorMin = Vector2.zero;
                tr.anchorMax = Vector2.one;
                tr.offsetMin = Vector2.zero;
                tr.offsetMax = new Vector2(0f, 4f);
            }
        }
    }

    static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Heading(TMP_Text t, JuiceSettings s, float size, Color color)
    {
        if (s.headingFont != null) { t.font = s.headingFont; t.fontSharedMaterial = s.headingFont.material; }
        t.enableAutoSizing = false;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = FontStyles.Normal;
        t.alignment = TextAlignmentOptions.Center;
        t.characterSpacing = 2f;
    }

    static void Body(TMP_Text t, JuiceSettings s, float size, Color color)
    {
        if (s.bodyFont != null) { t.font = s.bodyFont; t.fontSharedMaterial = s.bodyFont.material; }
        t.enableAutoSizing = false;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = FontStyles.Normal;
        t.alignment = TextAlignmentOptions.Center;
    }

    static void AddTitleStar(RectTransform panel, JuiceSettings s, Vector2 pos, int index)
    {
        if (s.starSprites == null || s.starSprites.Length == 0) return;
        GameObject go = new GameObject("TitleStar", typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(panel, false);
        Place(rt, pos, new Vector2(60f, 60f));
        Image img = go.AddComponent<Image>();
        img.sprite = s.starSprites[index == 0 ? 0 : 2];
        img.preserveAspect = true;
        img.raycastTarget = false;

        rt.localRotation = Quaternion.Euler(0, 0, index == 0 ? -12f : 12f);
        rt.DORotate(new Vector3(0, 0, index == 0 ? 12f : -12f), 1.4f)
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(go);
        rt.DOScale(1.12f, 0.9f).SetDelay(index * 0.4f)
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(go);
    }
}
