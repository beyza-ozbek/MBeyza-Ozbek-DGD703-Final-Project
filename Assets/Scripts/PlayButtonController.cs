
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class PlayButtonController : MonoBehaviour
{
    public void StartGame()
    {
        RectTransform button = GetComponent<RectTransform>();

        button.DOPunchScale(
            Vector3.one * 0.15f,
            0.3f,
            5,
            0.5f
        ).OnComplete(() =>
        {
            SceneManager.LoadScene("Game");
        });
    }
}
