
using UnityEngine;
using DG.Tweening;
public class PauseController : MonoBehaviour
{
    public GameObject pausePanel;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel.activeSelf)
            {
                pausePanel.SetActive(false);
                Time.timeScale = 1f;
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        RectTransform resumeButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();

        resumeButton.DOKill();
        resumeButton.localScale = Vector3.one;

        resumeButton.DOPunchScale(Vector3.one * 0.15f, 0.3f, 5, 0.5f)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                pausePanel.SetActive(false);
                Time.timeScale = 1f;
            });
    }
}
