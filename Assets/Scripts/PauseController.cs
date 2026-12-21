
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

        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        pauseCanvasGroup.DOKill();
        pauseCanvasGroup.alpha = 0f;
        pauseCanvasGroup.DOFade(1f, 0.25f).SetUpdate(true);
        JuiceFX.StaggerIn(pausePanel.transform, 0.05f, 0.07f);
    }

    public void ResumeGame()
    {
        RectTransform resumeButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();

        resumeButton.DOKill();
        resumeButton.localScale = Vector3.one;

        resumeButton.DOPunchScale(Vector3.one * 0.15f, 0.3f, 5, 0.5f)
            .SetUpdate(true)
            .OnComplete(ClosePanel);
    }

    void ClosePanel()
    {
        pauseCanvasGroup.DOKill();
        pauseCanvasGroup.DOFade(0f, 0.18f).SetUpdate(true).OnComplete(() =>
        {
            pausePanel.SetActive(false);
            pauseCanvasGroup.alpha = 1f;
            Time.timeScale = 1f;
        });
    }
}
