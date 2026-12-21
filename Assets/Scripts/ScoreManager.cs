
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class ScoreManager : MonoBehaviour
{
    [Header("Score")]
    public int score = 0;
    public TextMeshProUGUI scoreText;

    [Header("Lives")]
    public int lives = 3;
    public TextMeshProUGUI livesText;
    public bool useHeartIcons = true;
    public Vector2 heartSize = new Vector2(46f, 40f);

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public RectTransform gameOverPanelTransform;
    public CanvasGroup gameOverCanvasGroup;
    public TextMeshProUGUI finalScoreText;

    [Header("Win")]
    public GameObject winPanel;
    public RectTransform winPanelTransform;
    public CanvasGroup winCanvasGroup;

    public TextMeshProUGUI winFinalScoreText;

    private bool gameEnded = false;
    private int resolvedStars = 0;
    public int totalStars = 15;

    private readonly List<Image> hearts = new List<Image>();

    void Start()
    {
        StarJuice.ResetCombo();

        UpdateScoreText();
        BuildHearts();
        UpdateLivesText();

        gameOverPanel.SetActive(false);
        gameOverCanvasGroup.alpha = 0;
        gameOverPanelTransform.localScale = Vector3.one * 0.8f;

        winPanel.SetActive(false);
        winCanvasGroup.alpha = 0;
        winPanelTransform.localScale = Vector3.one * 0.8f;

        // HUD slides in
        SlideIn(scoreText, 0.1f);
        SlideIn(livesText, 0.2f);
    }

    void SlideIn(TMP_Text text, float delay)
    {
        if (text == null) return;
        RectTransform rt = text.rectTransform;
        Vector2 target = rt.anchoredPosition;
        rt.anchoredPosition = target + new Vector2(0f, 120f);
        rt.DOAnchorPos(target, 0.6f).SetDelay(delay).SetEase(Ease.OutBack);
    }

    // ---------- Hearts (moodboard life icons) ----------
    void BuildHearts()
    {
        JuiceSettings s = JuiceSettings.I;
        if (!useHeartIcons || livesText == null || s == null || s.heartFull == null) return;

        GameObject row = new GameObject("Hearts", typeof(RectTransform));
        RectTransform rowRt = row.GetComponent<RectTransform>();
        rowRt.SetParent(livesText.rectTransform, false);
        rowRt.anchorMin = Vector2.zero;
        rowRt.anchorMax = Vector2.one;
        rowRt.offsetMin = Vector2.zero;
        rowRt.offsetMax = Vector2.zero;

        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 8f;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = false;
        layout.childControlHeight = false;

        TextAlignmentOptions a = livesText.alignment;
        bool right = a == TextAlignmentOptions.Right || a == TextAlignmentOptions.TopRight ||
                     a == TextAlignmentOptions.BottomRight || a == TextAlignmentOptions.MidlineRight ||
                     a == TextAlignmentOptions.CaplineRight || a == TextAlignmentOptions.BaselineRight;
        layout.childAlignment = right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;

        for (int i = 0; i < lives; i++)
        {
            GameObject h = new GameObject("Heart" + (i + 1), typeof(RectTransform));
            h.transform.SetParent(row.transform, false);
            Image img = h.AddComponent<Image>();
            img.sprite = s.heartFull;
            img.preserveAspect = true;
            img.raycastTarget = false;
            h.GetComponent<RectTransform>().sizeDelta = heartSize;
            hearts.Add(img);

            // pop in one by one, then keep a soft heartbeat
            h.transform.localScale = Vector3.zero;
            h.transform.DOScale(1f, 0.4f).SetDelay(0.3f + i * 0.12f).SetEase(Ease.OutBack);
            h.transform.DOScale(1.08f, 0.45f).SetDelay(1f + i * 0.15f)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetId("Heartbeat" + i);
        }

        // hide the text, keep the object (its RectTransform holds the hearts)
        livesText.alpha = 0f;
    }

    public void AddScore()
    {
        if (gameEnded) return;

        score++;
        UpdateScoreText();

        JuiceSettings s = JuiceSettings.I;
        if (s != null) JuiceFX.PunchText(scoreText, s.softYellow, 0.25f);

        resolvedStars++;
        CheckWin();
    }

    public void LoseLife()
    {
        if (gameEnded) return;

        lives--;

        if (lives < 0)
            lives = 0;

        UpdateLivesText();
        LifeLostJuice();

        if (lives == 0)
        {
            ShowGameOver();
        }
        else
        {
            resolvedStars++;
            CheckWin();
        }
    }

    void LifeLostJuice()
    {
        JuiceSettings s = JuiceSettings.I;
        StarJuice.ResetCombo();

        if (s != null) SFX.Play(s.starMiss);
        JuiceFX.ShakeCamera(0.35f, 0.3f);

        if (lives < hearts.Count)
        {
            Image heart = hearts[lives];
            DOTween.Kill("Heartbeat" + lives);
            heart.transform.DOKill();
            heart.transform.localScale = Vector3.one;

            Sequence seq = DOTween.Sequence().SetUpdate(true);
            seq.Append(heart.transform.DOPunchScale(Vector3.one * 0.6f, 0.3f, 8, 0.5f));
            seq.Join(heart.transform.DOShakeRotation(0.4f, new Vector3(0, 0, 40f), 20));
            seq.AppendCallback(() =>
            {
                if (s != null && s.heartEmpty != null) heart.sprite = s.heartEmpty;
            });
            seq.Append(heart.transform.DOScale(0.85f, 0.2f).SetEase(Ease.OutBack));
        }
        else if (livesText != null && s != null)
        {
            JuiceFX.PunchText(livesText, s.pastelPink, 0.4f);
        }
    }

    void CheckWin()
    {
        if (resolvedStars >= totalStars && lives > 0)
        {
            ShowWin();
        }
    }

    void ShowGameOver()
    {
        gameEnded = true;

        finalScoreText.text = "YOUR SCORE: 0";

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        gameOverPanelTransform.localScale = Vector3.one * 0.8f;
        gameOverCanvasGroup.alpha = 0;

        JuiceSettings s = JuiceSettings.I;
        if (s != null) SFX.Play(s.gameOver);

        Sequence sequence = DOTween.Sequence().SetUpdate(true);

        sequence.Append(gameOverCanvasGroup.DOFade(1, 0.5f));
        sequence.Join(
            gameOverPanelTransform.DOScale(1, 0.6f)
                .SetEase(Ease.OutBack)
        );
        sequence.Join(gameOverPanelTransform.DOShakeRotation(0.6f, new Vector3(0, 0, 6f), 12));

        JuiceFX.StaggerIn(gameOverPanelTransform, 0.25f, 0.08f);
        SceneDecor.PlayRating(gameOverPanelTransform, score, totalStars, 0.7f);
        sequence.AppendCallback(() => JuiceFX.CountUp(finalScoreText, "YOUR SCORE: ", score, 0.6f + score * 0.03f));
    }

    void ShowWin()
    {
        gameEnded = true;
        winFinalScoreText.text = "YOUR SCORE: 0";

        winPanel.SetActive(true);
        Time.timeScale = 0f;

        winPanelTransform.localScale = Vector3.one * 0.8f;
        winCanvasGroup.alpha = 0;

        JuiceSettings s = JuiceSettings.I;
        if (s != null) SFX.Play(s.win);

        Sequence sequence = DOTween.Sequence().SetUpdate(true);

        sequence.Append(winCanvasGroup.DOFade(1, 0.5f));
        sequence.Join(
            winPanelTransform.DOScale(1, 0.6f)
                .SetEase(Ease.OutBack)
        );

        JuiceFX.StaggerIn(winPanelTransform, 0.25f, 0.08f);
        SceneDecor.PlayRating(winPanelTransform, score, totalStars, 0.7f);
        sequence.AppendCallback(() => JuiceFX.CountUp(winFinalScoreText, "YOUR SCORE: ", score, 0.6f + score * 0.03f));

        // celebration sparkles across the screen
        Camera cam = Camera.main;
        if (cam != null && s != null)
        {
            float h = cam.orthographicSize;
            float w = h * cam.aspect;
            for (int i = 0; i < 6; i++)
            {
                Vector3 p = cam.transform.position + new Vector3(Random.Range(-w * 0.8f, w * 0.8f), Random.Range(-h * 0.5f, h * 0.8f), 10f);
                p.z = 0f;
                Color tint = (s.starTints != null && s.starTints.Length > 0) ? s.starTints[i % s.starTints.Length] : Color.white;
                int index = i;
                DOVirtual.DelayedCall(0.2f + index * 0.18f, () => JuiceFX.SparkleBurst(p, tint, 14, 2f, true), true);
            }
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }

    void UpdateLivesText()
    {
        livesText.text = "Lives: " + lives;
    }

    void OnDestroy()
    {
        for (int i = 0; i < hearts.Count; i++) DOTween.Kill("Heartbeat" + i);
    }
}
