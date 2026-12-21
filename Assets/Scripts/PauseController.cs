
using UnityEngine;
using DG.Tweening;
public class PauseController : MonoBehaviour
{
    public GameObject pausePanel;

    private CanvasGroup pauseCanvasGroup;

    void Awake()
    {
        pauseCanvasGroup = JuiceFX.EnsureCanvasGroup(pausePanel);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // game over / win screen is up: ESC shouldn't open pause on top of it
            if (!pausePanel.activeSelf && Time.timeScale == 0f) return;

            JuiceSettings s = JuiceSettings.I;
            if (pausePanel.activeSelf)
            {
                if (s != null) SFX.Play(s.resume);
                ClosePanel();
            }
            else
            {
                if (s != null) SFX.Play(s.pause);
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (pausePanel.activeSelf) return;
        if (Time.timeScale == 0f) return;   // game over / win already showing

        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        pauseCanvasGroup.DOKill();
        pauseCanvasGroup.alpha = 0f;
        pauseCanvasGroup.DOFade(1f, 0.25f).SetUpdate(true);
        JuiceFX.StaggerIn(pausePanel.transform, 0.05f, 0.07f);
    }

    private bool closing;

    public void ResumeGame()
    {
        if (closing) return;
        JuiceFX.PunchSelected();
        closing = true;
        DOVirtual.DelayedCall(0.15f, ClosePanel, true);
    }

    void ClosePanel()
    {
        pauseCanvasGroup.DOKill();
        closing = true;
        pauseCanvasGroup.DOFade(0f, 0.18f).SetUpdate(true).OnComplete(() =>
        {
            closing = false;
            pausePanel.SetActive(false);
            pauseCanvasGroup.alpha = 1f;
            Time.timeScale = 1f;
        });
    }
}
