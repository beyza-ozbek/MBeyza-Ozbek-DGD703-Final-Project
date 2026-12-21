using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

// Reusable DOTween effects shared by the game scripts.
public static class JuiceFX
{
    // ---------- UI ----------

    // Pops every direct child of a panel in one after another.
    public static void StaggerIn(Transform panel, float startDelay = 0.1f, float step = 0.06f)
    {
        if (panel == null) return;
        int i = 0;
        foreach (Transform child in panel)
        {
            if (!child.gameObject.activeSelf || child.name == "TitleStar" || child.name.StartsWith("Deco")) continue;
            child.DOKill();
            Vector3 target = Vector3.one;
            child.localScale = Vector3.zero;
            child.DOScale(target, 0.35f)
                .SetDelay(startDelay + i * step)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
            i++;
        }
    }

    public static CanvasGroup EnsureCanvasGroup(GameObject go)
    {
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }

    public static void PunchText(TMP_Text text, Color flash, float strength = 0.3f)
    {
        if (text == null) return;
        Transform t = text.transform;
        t.DOKill();
        t.localScale = Vector3.one;
        t.DOPunchScale(Vector3.one * strength, 0.35f, 7, 0.5f).SetUpdate(true);

        Color baseColor = text.color;
        DOTween.Kill(text);
        text.color = flash;
        DOTween.To(() => text.color, c => text.color = c, baseColor, 0.4f)
            .SetUpdate(true).SetTarget(text).SetLink(text.gameObject);
    }

    // Counts a number up inside a text, ticking a sound as it goes.
    public static Tween CountUp(TMP_Text text, string prefix, int to, float duration)
    {
        if (text == null) return null;
        int last = -1;
        JuiceSettings s = JuiceSettings.I;
        return DOVirtual.Int(0, to, duration, v =>
        {
            text.text = prefix + v;
            if (v != last)
            {
                last = v;
                if (s != null && v > 0) SFX.Play(s.scoreTick, 0.6f, 1f + Mathf.Min(v, 30) * 0.02f);
            }
        }).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    // ---------- Scene transitions ----------

    static bool sceneLoading;
    const string SceneFadeId = "StarrySceneFade";

    public static void ResetSceneLoading()
    {
        sceneLoading = false;
    }

    // Punches the button that was just clicked (if any).
    public static void PunchSelected()
    {
        EventSystem es = EventSystem.current;
        GameObject selected = es != null ? es.currentSelectedGameObject : null;
        if (selected == null) return;
        Transform t = selected.transform;
        t.DOKill();
        t.localScale = Vector3.one;
        t.DOPunchScale(Vector3.one * 0.15f, 0.3f, 5, 0.5f).SetUpdate(true);
    }

    // Pastel fade with a spinning star, then loads the scene. Never depends on other tweens finishing.
    public static void LoadScene(string sceneName, float delay = 0.15f)
    {
        if (sceneLoading) return;
        sceneLoading = true;

        JuiceSettings s = JuiceSettings.I;

        GameObject root = new GameObject("[SceneFade]");
        Object.DontDestroyOnLoad(root);
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        root.AddComponent<GraphicRaycaster>();

        GameObject fadeGo = new GameObject("Fade", typeof(RectTransform));
        fadeGo.transform.SetParent(root.transform, false);
        RectTransform fadeRt = fadeGo.GetComponent<RectTransform>();
        fadeRt.anchorMin = Vector2.zero;
        fadeRt.anchorMax = Vector2.one;
        fadeRt.offsetMin = Vector2.zero;
        fadeRt.offsetMax = Vector2.zero;
        Image fade = fadeGo.AddComponent<Image>();
        Color c = s != null ? s.softLavender : new Color(0.91f, 0.85f, 1f);
        c.a = 0f;
        fade.color = c;

        RectTransform star = null;
        if (s != null && s.starSprites != null && s.starSprites.Length > 0)
        {
            GameObject starGo = new GameObject("Star", typeof(RectTransform));
            starGo.transform.SetParent(root.transform, false);
            star = starGo.GetComponent<RectTransform>();
            star.sizeDelta = new Vector2(180f, 180f);
            Image starImg = starGo.AddComponent<Image>();
            starImg.sprite = s.starSprites[Random.Range(0, s.starSprites.Length)];
            starImg.raycastTarget = false;
            star.localScale = Vector3.zero;
        }

        Sequence seq = DOTween.Sequence().SetUpdate(true).SetLink(root).SetId(SceneFadeId);
        seq.AppendInterval(delay);
        seq.Append(fade.DOFade(1f, 0.35f));
        if (star != null)
        {
            seq.Join(star.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
            seq.Join(star.DORotate(new Vector3(0, 0, -180f), 0.6f, RotateMode.FastBeyond360));
        }
        seq.AppendCallback(() =>
        {
            Time.timeScale = 1f;
            // the old scene's looping tweens would otherwise keep pointing at destroyed objects
            DOTween.KillAll(false, SceneFadeId);
            SceneManager.LoadScene(sceneName);
        });
        seq.AppendInterval(0.15f);
        seq.Append(fade.DOFade(0f, 0.45f));
        if (star != null) seq.Join(star.DOScale(0f, 0.35f).SetEase(Ease.InBack));
        seq.OnComplete(() =>
        {
            sceneLoading = false;
            Object.Destroy(root);
        });
        seq.OnKill(() => sceneLoading = false);
    }

    // ---------- World ----------

    public static void SparkleBurst(Vector3 position, Color tint, int count = 10, float radius = 1.4f, bool unscaled = false)
    {
        JuiceSettings s = JuiceSettings.I;
        if (s == null || s.sparkle == null) return;

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Sparkle");
            go.transform.position = position;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = (i % 3 == 0 && s.glowDot != null) ? s.glowDot : s.sparkle;
            sr.color = Color.Lerp(tint, Color.white, Random.Range(0.2f, 0.7f));
            sr.sortingOrder = 40;

            float size = Random.Range(0.15f, 0.4f);
            go.transform.localScale = Vector3.zero;

            float angle = (i / (float)count) * Mathf.PI * 2f + Random.Range(-0.3f, 0.3f);
            Vector3 dir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
            float dist = radius * Random.Range(0.6f, 1.1f);
            float dur = Random.Range(0.45f, 0.7f);

            Sequence seq = DOTween.Sequence().SetUpdate(unscaled);
            seq.Append(go.transform.DOScale(size, 0.12f).SetEase(Ease.OutBack));
            seq.Join(go.transform.DOMove(position + dir * dist, dur).SetEase(Ease.OutCubic));
            seq.Join(go.transform.DORotate(new Vector3(0, 0, Random.Range(-360f, 360f)), dur, RotateMode.FastBeyond360));
            seq.Insert(dur * 0.5f, sr.DOFade(0f, dur * 0.5f));
            seq.Insert(dur * 0.5f, go.transform.DOScale(0f, dur * 0.5f).SetEase(Ease.InQuad));
            seq.SetLink(go);
            seq.OnComplete(() => Object.Destroy(go));
        }
    }

    public static void FloatingText(Vector3 position, string message, Color color, float fontSize = 5f)
    {
        JuiceSettings s = JuiceSettings.I;

        GameObject go = new GameObject("FloatingText");
        go.transform.position = position;
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        if (s != null && s.headingFont != null) tmp.font = s.headingFont;
        tmp.text = message;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.outlineWidth = 0.25f;
        tmp.outlineColor = s != null ? (Color32)s.darkPurple : new Color32(0x51, 0x46, 0x6B, 0xFF);
        tmp.sortingOrder = 60;
        tmp.rectTransform.sizeDelta = new Vector2(6f, 2f);

        go.transform.localScale = Vector3.zero;
        Sequence seq = DOTween.Sequence();
        seq.Append(go.transform.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
        seq.Join(go.transform.DOMoveY(position.y + 1.4f, 0.8f).SetEase(Ease.OutCubic));
        seq.Insert(0.45f, DOTween.To(() => tmp.alpha, a => tmp.alpha = a, 0f, 0.35f));
        seq.SetLink(go);
        seq.OnComplete(() => Object.Destroy(go));
    }

    public static void ShakeCamera(float duration = 0.3f, float strength = 0.25f)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        cam.transform.DOComplete();
        cam.transform.DOShakePosition(duration, new Vector3(strength, strength, 0f), 18, 90f, false, true)
            .SetUpdate(true);
    }

    // Screen-space UI element -> world position (for Screen Space Overlay canvases).
    public static Vector3 UIToWorld(RectTransform ui, float z = 0f)
    {
        Camera cam = Camera.main;
        if (ui == null || cam == null) return Vector3.zero;

        Canvas canvas = ui.GetComponentInParent<Canvas>();
        Vector3 screen = (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? ui.position
            : (Vector3)RectTransformUtility.WorldToScreenPoint(canvas != null ? canvas.worldCamera : cam, ui.position);

        screen.z = Mathf.Abs(cam.transform.position.z - z);
        Vector3 world = cam.ScreenToWorldPoint(screen);
        world.z = z;
        return world;
    }
}
