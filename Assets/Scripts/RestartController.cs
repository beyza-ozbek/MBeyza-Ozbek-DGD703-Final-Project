
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class RestartController : MonoBehaviour
{
    public void RestartGame()
    {
        Time.timeScale = 1f;

        RectTransform button = UnityEngine.EventSystems.EventSystem.current
            .currentSelectedGameObject.GetComponent<RectTransform>();

        button.DOKill();
        button.localScale = Vector3.one;

        button.DOPunchScale(
            Vector3.one * 0.15f,
            0.3f,
            5,
            0.5f
        )
        .SetUpdate(true)
        .OnComplete(() =>
        {
            SceneManager.LoadScene("Game");
        });
    }
}

