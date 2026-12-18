
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("Score")]
    public int score = 0;
    public TextMeshProUGUI scoreText;

    [Header("Lives")]
    public int lives = 3;
    public TextMeshProUGUI livesText;

    void Start()
    {
        UpdateScoreText();
        UpdateLivesText();
    }

    public void AddScore()
    {
        score++;
        UpdateScoreText();
    }

    public void LoseLife()
    {
        lives--;

        if (lives < 0)
        {
            lives = 0;
        }

        UpdateLivesText();

        if (lives == 0)
        {
            Debug.Log("GAME OVER!");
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
}
