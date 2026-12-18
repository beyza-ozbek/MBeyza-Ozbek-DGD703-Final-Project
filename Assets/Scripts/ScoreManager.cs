
using UnityEngine;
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

    void Start()
    {
        UpdateScoreText();
        UpdateLivesText();

        gameOverPanel.SetActive(false);
        gameOverCanvasGroup.alpha = 0;
        gameOverPanelTransform.localScale = Vector3.one * 0.8f;

        winPanel.SetActive(false);
        winCanvasGroup.alpha = 0;
        winPanelTransform.localScale = Vector3.one * 0.8f;
    }

    public void AddScore()
    {
        if (gameEnded) return;

        score++;
        UpdateScoreText();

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

        finalScoreText.text = "YOUR SCORE: " + score;

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        gameOverPanelTransform.localScale = Vector3.one * 0.8f;
        gameOverCanvasGroup.alpha = 0;

        Sequence sequence = DOTween.Sequence().SetUpdate(true);

        sequence.Append(gameOverCanvasGroup.DOFade(1, 0.5f));
        sequence.Join(
            gameOverPanelTransform.DOScale(1, 0.6f)
                .SetEase(Ease.OutBack)
        );
    }

    void ShowWin()
    {
        gameEnded = true;
        winFinalScoreText.text = "YOUR SCORE: " + score;

        winPanel.SetActive(true);
        Time.timeScale = 0f;

        winPanelTransform.localScale = Vector3.one * 0.8f;
        winCanvasGroup.alpha = 0;

        Sequence sequence = DOTween.Sequence().SetUpdate(true);

        sequence.Append(winCanvasGroup.DOFade(1, 0.5f));
        sequence.Join(
            winPanelTransform.DOScale(1, 0.6f)
                .SetEase(Ease.OutBack)
        );
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }

    void UpdateLivesText()
    {
        livesText.text = "Lives: " + lives;
    }
}
