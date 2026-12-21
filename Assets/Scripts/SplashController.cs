
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

public class SplashController : MonoBehaviour
{
    [Header("Splash Elements")]
    public RectTransform splashLogo;
    public CanvasGroup logoCanvasGroup;
    public Image loadingBarFill;
    public CanvasGroup loadingTextGroup;
    public CanvasGroup screenCanvasGroup;

    [Header("Loading Bar")]
    public float loadDuration = 2.8f;
    public float starSize = 74f;

    private RectTransform bar;
    private RectTransform fillRect;
    private RectTransform rider;
    private TMP_Text loadingLabel;
    private float minFill;
    private float lastSparkle;
    private int lastMilestone;

    void Start()
    {
        JuiceSettings s = JuiceSettings.I;

        logoCanvasGroup.alpha = 0;
        screenCanvasGroup.alpha = 1;
        loadingTextGroup.alpha = 1;
        loadingTextGroup.DOFade(0.45f, 0.7f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);

        loadingLabel = loadingTextGroup.GetComponent<TMP_Text>();
        SetupBar(s);
        SetProgress(0f);

        // bar pops up from below
        bar.localScale = new Vector3(0.6f, 0f, 1f);

        Sequence splashSequence = DOTween.Sequence();

        // logo drops in with a squash
        splashSequence.AppendCallback(() => { if (s != null) SFX.Play(s.splashWhoosh); });
        splashSequence.Append(logoCanvasGroup.DOFade(1, 0.6f));
        splashSequence.Join(splashLogo.DOScale(1, 0.8f).From(0.3f).SetEase(Ease.OutElastic, 1.1f, 0.4f));
        splashSequence.Join(splashLogo.DORotate(Vector3.zero, 0.8f).From(new Vector3(0, 0, -12f)).SetEase(Ease.OutBack));
        splashSequence.Insert(0.35f, bar.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack));

        // loading bar fills with a star riding the edge
        splashSequence.Append(
            DOVirtual.Float(0f, 1f, loadDuration, SetProgress).SetEase(Ease.InOutSine)
        );

        // done!
        splashSequence.AppendCallback(() =>
        {
            if (s != null) SFX.Play(s.splashDing);
            if (rider != null)
            {
                Vector3 burst = rider.position;
                for (int i = 0; i < 10; i++) SpawnUISparkle(burst, 90f, 0.6f);
            }
            if (loadingLabel != null) loadingLabel.text = "Ready!";
        });
        splashSequence.Append(splashLogo.DOPunchScale(Vector3.one * 0.18f, 0.5f, 7, 0.6f));
        splashSequence.Join(splashLogo.DOPunchRotation(new Vector3(0, 0, 8f), 0.5f, 8, 0.6f));
        splashSequence.Join(bar.DOPunchScale(new Vector3(0.06f, 0.25f, 0f), 0.5f, 6, 0.5f));
        if (rider != null)
            splashSequence.Join(rider.DOScale(1.6f, 0.25f).SetLoops(2, LoopType.Yoyo).SetEase(Ease.OutQuad));

        splashSequence.Append(screenCanvasGroup.DOFade(0, 0.7f));
        splashSequence.Join(splashLogo.DOScale(1.25f, 0.7f).SetEase(Ease.InBack));

        splashSequence.OnComplete(() =>
        {
            DOTween.KillAll();
            SceneManager.LoadScene("MainMenu");
        });
    }

    void SetupBar(JuiceSettings s)
    {
        fillRect = loadingBarFill.rectTransform;
        bar = fillRect.parent as RectTransform;
        if (bar == null) bar = fillRect;

        // pill fill that grows in width (keeps the rounded ends) instead of a cropped Filled image
        loadingBarFill.type = Image.Type.Sliced;
        loadingBarFill.fillAmount = 1f;
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = new Vector2(10f, 10f);
        fillRect.offsetMax = new Vector2(10f, -10f);

        float barWidth = Mathf.Max(1f, bar.rect.width);
        float innerHeight = Mathf.Max(1f, bar.rect.height - 20f);
        minFill = Mathf.Clamp01(innerHeight / (barWidth - 20f));

        // star rider
        if (s != null && s.starSprites != null && s.starSprites.Length > 2)
        {
            GameObject go = new GameObject("LoadingStar", typeof(RectTransform));
            rider = go.GetComponent<RectTransform>();
            rider.SetParent(bar, false);
            rider.anchorMin = rider.anchorMax = new Vector2(0f, 0.5f);
            rider.sizeDelta = new Vector2(starSize, starSize);
            Image img = go.AddComponent<Image>();
            img.sprite = s.starSprites[2];
            img.raycastTarget = false;
            img.preserveAspect = true;

            rider.DORotate(new Vector3(0, 0, -360f), 1.6f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear).SetLoops(-1).SetLink(go);
        }
    }

    void SetProgress(float p)
    {
        float inner = bar.rect.width - 20f;
        float fill = Mathf.Lerp(minFill, 1f, p);
        fillRect.sizeDelta = new Vector2(inner * fill, fillRect.sizeDelta.y);

        if (rider != null)
        {
            rider.anchoredPosition = new Vector2(10f + inner * fill - starSize * 0.25f, 4f + Mathf.Sin(p * 18f) * 4f);

            if (p - lastSparkle > 0.05f)
            {
                lastSparkle = p;
                SpawnUISparkle(rider.position, 40f, 0.45f);
            }
        }

        int percent = Mathf.RoundToInt(p * 100f);
        if (loadingLabel != null) loadingLabel.text = "Loading... " + percent + "%";

        int milestone = Mathf.FloorToInt(p * 4f);
        if (milestone > lastMilestone && milestone < 4)
        {
            lastMilestone = milestone;
            JuiceSettings s = JuiceSettings.I;
            if (s != null) SFX.Play(s.scoreTick, 0.7f, 1f + milestone * 0.15f);
            if (rider != null)
            {
                rider.DOComplete();
                rider.DOPunchScale(Vector3.one * 0.35f, 0.3f, 6, 0.5f);
            }
        }
    }

    void SpawnUISparkle(Vector3 worldPos, float distance, float duration)
    {
        JuiceSettings s = JuiceSettings.I;
        if (s == null || s.sparkle == null) return;

        GameObject go = new GameObject("BarSparkle", typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(bar, false);
        rt.position = worldPos;
        float size = Random.Range(14f, 30f);
        rt.sizeDelta = new Vector2(size, size);
        Image img = go.AddComponent<Image>();
        img.sprite = s.sparkle;
        img.raycastTarget = false;
        Color[] tints = { Color.white, s.softYellow, s.pastelPink, s.pastelPurple };
        img.color = tints[Random.Range(0, tints.Length)];

        Vector2 dir = Random.insideUnitCircle.normalized;
        dir.y = Mathf.Abs(dir.y) + 0.3f;
        rt.localScale = Vector3.zero;

        Sequence seq = DOTween.Sequence().SetLink(go);
        seq.Append(rt.DOScale(1f, 0.12f).SetEase(Ease.OutBack));
        seq.Join(rt.DOAnchorPos(rt.anchoredPosition + dir.normalized * distance, duration).SetEase(Ease.OutCubic));
        seq.Join(rt.DORotate(new Vector3(0, 0, Random.Range(-180f, 180f)), duration));
        seq.Insert(duration * 0.5f, img.DOFade(0f, duration * 0.5f));
        seq.OnComplete(() => Destroy(go));
    }
}
