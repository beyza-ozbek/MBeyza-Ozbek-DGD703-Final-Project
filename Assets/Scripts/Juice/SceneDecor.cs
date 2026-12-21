using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Sprinkles twinkling stars over the Splash, Main Menu, Game HUD and the Game Over / Win panels,
// and gives the end panels a 3-star rating that fills in based on the score.
public static class SceneDecor
{
    const string RatingName = "DecoRating";

    public static void Apply(string sceneName, JuiceSettings s)
    {
        if (s == null || s.starSprites == null || s.starSprites.Length < 6) return;

        AddTitleLetterStar("SplashLogo", s);
        AddTitleLetterStar("GameTitle", s);

        Canvas canvas = RootCanvas();
        if (canvas == null) return;
        Transform root = canvas.transform;

        switch (sceneName)
        {
            case "Splash": DecorateSplash(root, s); break;
            case "MainMenu": DecorateMenu(root, s); break;
            case "Game": DecorateGame(root, s); break;
        }
    }

    // ---------- scenes ----------

    static void DecorateSplash(Transform root, JuiceSettings s)
    {
        Sprite[] st = s.starSprites;
        Behind(Star(root, st[0], new Vector2(-560f, 150f), 86f, -14f));
        Behind(Star(root, st[1], new Vector2(560f, 140f), 76f, 12f));
        Behind(Star(root, st[4], new Vector2(-500f, -40f), 52f, 10f));
        Behind(Star(root, st[3], new Vector2(510f, -50f), 58f, -8f));
        Behind(Star(root, st[5], new Vector2(-300f, 230f), 40f, 6f));
        Behind(Star(root, st[2], new Vector2(330f, 235f), 44f, -6f));

        SparkleField(root, s, new[]
        {
            new Vector2(-760f, 330f), new Vector2(780f, 300f), new Vector2(-700f, -280f), new Vector2(720f, -320f),
            new Vector2(-180f, 300f), new Vector2(200f, -380f), new Vector2(-420f, -380f), new Vector2(430f, 380f),
        });
    }

    static void DecorateMenu(Transform root, JuiceSettings s)
    {
        Sprite[] st = s.starSprites;
        // flanking the title (title center is ~370 px above the middle)
        Behind(Star(root, st[0], new Vector2(-540f, 380f), 96f, -15f));
        Behind(Star(root, st[1], new Vector2(540f, 370f), 84f, 14f));

        // floating stars on both sides
        Behind(Floating(Star(root, st[2], new Vector2(-740f, 140f), 72f, 8f), 18f));
        Behind(Floating(Star(root, st[4], new Vector2(760f, 80f), 66f, -10f), 22f));
        Behind(Floating(Star(root, st[3], new Vector2(-660f, -250f), 58f, -6f), 16f));
        Behind(Floating(Star(root, st[5], new Vector2(690f, -290f), 62f, 12f), 20f));
        Behind(Floating(Star(root, st[0], new Vector2(-850f, -60f), 40f, 4f), 12f));
        Behind(Floating(Star(root, st[1], new Vector2(850f, 230f), 44f, -4f), 14f));

        // little sparkles next to the buttons
        SparkleField(root, s, new[]
        {
            new Vector2(-235f, 40f), new Vector2(235f, -80f), new Vector2(-235f, -200f), new Vector2(240f, -275f),
            new Vector2(-380f, 300f), new Vector2(390f, 290f),
        });
    }

    static void DecorateGame(Transform root, JuiceSettings s)
    {
        Sprite[] st = s.starSprites;

        // star icon in front of the score
        RectTransform scoreRt = FindRect("ScoreText");
        if (scoreRt != null)
        {
            TMP_Text scoreText = scoreRt.GetComponent<TMP_Text>();
            RectTransform icon = Star(scoreRt, st[2], Vector2.zero, 54f, -8f);
            icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f);
            icon.anchoredPosition = new Vector2(26f, 0f);
            if (scoreText != null)
            {
                Vector4 m = scoreText.margin;
                scoreText.margin = new Vector4(60f, m.y, m.z, m.w);
            }
        }

        // a few soft stars in the corners of the sky
        RectTransform a = Behind(Star(root, s.plainStar != null ? s.plainStar : st[2], new Vector2(-880f, -470f), 46f, 12f));
        RectTransform b = Behind(Star(root, s.plainStar != null ? s.plainStar : st[2], new Vector2(880f, -460f), 40f, -12f));
        SetAlpha(a, 0.75f);
        SetAlpha(b, 0.75f);
        SparkleField(root, s, new[]
        {
            new Vector2(-420f, 470f), new Vector2(380f, 480f), new Vector2(-800f, -380f), new Vector2(810f, -360f),
        });

        DecorateEndPanel(FindRect("GameOverPanel"), s, false);
        DecorateEndPanel(FindRect("WinPanel"), s, true);

        RectTransform pause = FindRect("PausePanel");
        if (pause != null)
        {
            Star(pause, st[0], new Vector2(-265f, -215f), 46f, -12f);
            Star(pause, st[2], new Vector2(265f, -215f), 46f, 12f);
        }
    }

    static void DecorateEndPanel(RectTransform panel, JuiceSettings s, bool win)
    {
        if (panel == null) return;
        Sprite[] st = s.starSprites;

        // stars beside the title (title center ~330 px above the panel middle)
        Star(panel, win ? st[2] : st[0], new Vector2(-410f, 330f), 84f, -14f);
        Star(panel, win ? st[2] : st[1], new Vector2(410f, 330f), 84f, 14f);

        // corner stars
        Star(panel, st[4], new Vector2(-520f, -370f), 50f, -10f);
        Star(panel, st[3], new Vector2(520f, -370f), 50f, 10f);
        Star(panel, st[5], new Vector2(-525f, 375f), 40f, 8f);
        Star(panel, st[1], new Vector2(525f, 375f), 40f, -8f);

        // 3-star rating row (filled when the panel opens)
        GameObject row = new GameObject(RatingName, typeof(RectTransform));
        RectTransform rowRt = row.GetComponent<RectTransform>();
        rowRt.SetParent(panel, false);
        rowRt.anchorMin = rowRt.anchorMax = new Vector2(0.5f, 0.5f);
        rowRt.anchoredPosition = new Vector2(0f, 138f);
        rowRt.sizeDelta = new Vector2(480f, 140f);

        float[] xs = { -118f, 0f, 118f };
        float[] sizes = { 78f, 96f, 78f };
        float[] ys = { -4f, 6f, -4f };
        float[] rots = { 12f, 0f, -12f };
        Sprite empty = s.plainStar != null ? s.plainStar : st[2];
        for (int i = 0; i < 3; i++)
        {
            // empty slot
            GameObject slot = new GameObject("Slot" + i, typeof(RectTransform));
            RectTransform slotRt = slot.GetComponent<RectTransform>();
            slotRt.SetParent(rowRt, false);
            slotRt.anchoredPosition = new Vector2(xs[i], ys[i]);
            slotRt.sizeDelta = new Vector2(sizes[i], sizes[i]);
            slotRt.localRotation = Quaternion.Euler(0, 0, rots[i]);
            Image slotImg = slot.AddComponent<Image>();
            slotImg.sprite = empty;
            slotImg.preserveAspect = true;
            slotImg.raycastTarget = false;
            slotImg.color = new Color(0.32f, 0.27f, 0.42f, 0.22f);

            // filled star (hidden until the rating plays)
            GameObject fill = new GameObject("Fill", typeof(RectTransform));
            RectTransform fillRt = fill.GetComponent<RectTransform>();
            fillRt.SetParent(slotRt, false);
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImg = fill.AddComponent<Image>();
            fillImg.sprite = st[2];
            fillImg.preserveAspect = true;
            fillImg.raycastTarget = false;
            fillRt.localScale = Vector3.zero;
        }
    }

    // Called by ScoreManager when Game Over / Win opens.
    public static void PlayRating(RectTransform panel, int score, int total, float delay)
    {
        if (panel == null) return;
        Transform row = panel.Find(RatingName);
        if (row == null) return;

        float ratio = total > 0 ? (float)score / total : 0f;
        int filled = ratio >= 0.9f ? 3 : ratio >= 0.6f ? 2 : ratio >= 0.3f ? 1 : 0;
        JuiceSettings s = JuiceSettings.I;

        for (int i = 0; i < 3; i++)
        {
            Transform slot = row.GetChild(i);
            Transform fill = slot.Find("Fill");
            if (fill == null) continue;
            fill.DOKill();
            fill.localScale = Vector3.zero;
            if (i >= filled) continue;

            int index = i;
            Sequence seq = DOTween.Sequence().SetUpdate(true).SetLink(fill.gameObject);
            seq.AppendInterval(delay + i * 0.35f);
            seq.AppendCallback(() =>
            {
                if (s != null) SFX.Play(s.starCatch, 0.9f, 1f + index * 0.15f);
            });
            seq.Append(fill.DOScale(1.35f, 0.22f).SetEase(Ease.OutBack));
            seq.Join(fill.DORotate(new Vector3(0, 0, 360f), 0.4f, RotateMode.LocalAxisAdd));
            seq.Append(fill.DOScale(1f, 0.18f).SetEase(Ease.OutQuad));
            seq.AppendCallback(() => UISparkles((RectTransform)slot, s, 8));
        }
    }

    // ---------- helpers ----------

    static void AddTitleLetterStar(string objectName, JuiceSettings s)
    {
        RectTransform rt = FindRect(objectName);
        if (rt == null || rt.GetComponent<TMP_Text>() == null) return;
        if (rt.GetComponent<TitleStarLetter>() != null) return;
        TitleStarLetter letter = rt.gameObject.AddComponent<TitleStarLetter>();
        letter.starSprite = s.plainStar;
    }

    static Canvas RootCanvas()
    {
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay && c.name == "Canvas") return c;
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay && c.sortingOrder < 100) return c;
        return null;
    }

    static RectTransform FindRect(string name)
    {
        foreach (RectTransform rt in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (rt.name == name) return rt;
        return null;
    }

    static RectTransform Star(Transform parent, Sprite sprite, Vector2 pos, float size, float rotation)
    {
        GameObject go = new GameObject("DecoStar", typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        rt.localRotation = Quaternion.Euler(0, 0, rotation);

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;

        // pop in, then twinkle forever
        float delay = Random.Range(0.1f, 0.9f);
        rt.localScale = Vector3.zero;
        rt.DOScale(1f, 0.5f).SetDelay(delay).SetEase(Ease.OutBack).SetUpdate(true).SetLink(go);
        rt.DOScale(1.12f, Random.Range(0.8f, 1.4f)).SetDelay(delay + 0.5f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(go);
        rt.DORotate(new Vector3(0, 0, rotation + (rotation >= 0 ? -16f : 16f)), Random.Range(1.4f, 2.2f))
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(go);
        return rt;
    }

    static RectTransform Floating(RectTransform rt, float amplitude)
    {
        rt.DOAnchorPosY(rt.anchoredPosition.y + amplitude, Random.Range(1.6f, 2.4f))
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(rt.gameObject);
        return rt;
    }

    // Sits right above a disabled full-screen background (if any), behind everything else.
    static RectTransform Behind(RectTransform rt)
    {
        Transform parent = rt.parent;
        int index = 0;
        if (parent.childCount > 0 && parent.GetChild(0).name.ToLower() == "background") index = 1;
        rt.SetSiblingIndex(index);
        return rt;
    }

    static void SetAlpha(RectTransform rt, float a)
    {
        Image img = rt.GetComponent<Image>();
        if (img == null) return;
        Color c = img.color;
        c.a = a;
        img.color = c;
    }

    static void SparkleField(Transform root, JuiceSettings s, Vector2[] points)
    {
        if (s.sparkle == null) return;
        Color[] tints = { Color.white, s.softYellow, s.pastelPink, s.softLavender };
        foreach (Vector2 p in points)
        {
            GameObject go = new GameObject("DecoSparkle", typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(root, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = p;
            float size = Random.Range(26f, 44f);
            rt.sizeDelta = new Vector2(size, size);
            Image img = go.AddComponent<Image>();
            img.sprite = s.sparkle;
            img.raycastTarget = false;
            Color c = tints[Random.Range(0, tints.Length)];
            c.a = 0f;
            img.color = c;
            Behind(rt);

            float dur = Random.Range(0.7f, 1.3f);
            Sequence seq = DOTween.Sequence().SetLoops(-1).SetUpdate(true).SetLink(go).SetDelay(Random.Range(0f, 1.5f));
            seq.Append(img.DOFade(1f, dur).SetEase(Ease.InOutSine));
            seq.Join(rt.DORotate(new Vector3(0, 0, 90f), dur * 2f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
            seq.Append(img.DOFade(0f, dur).SetEase(Ease.InOutSine));
            seq.AppendInterval(Random.Range(0.2f, 1.2f));
        }
    }

    static void UISparkles(RectTransform at, JuiceSettings s, int count)
    {
        if (s == null || s.sparkle == null || at == null) return;
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("DecoBurst", typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(at, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            float size = Random.Range(18f, 32f);
            rt.sizeDelta = new Vector2(size, size);
            Image img = go.AddComponent<Image>();
            img.sprite = s.sparkle;
            img.raycastTarget = false;
            img.color = i % 2 == 0 ? s.softYellow : Color.white;

            float angle = i / (float)count * Mathf.PI * 2f;
            Vector2 target = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(70f, 110f);
            rt.localScale = Vector3.zero;
            Sequence seq = DOTween.Sequence().SetUpdate(true).SetLink(go);
            seq.Append(rt.DOScale(1f, 0.1f));
            seq.Join(rt.DOAnchorPos(target, 0.5f).SetEase(Ease.OutCubic));
            seq.Insert(0.25f, img.DOFade(0f, 0.25f));
            seq.OnComplete(() => Object.Destroy(go));
        }
    }
}
