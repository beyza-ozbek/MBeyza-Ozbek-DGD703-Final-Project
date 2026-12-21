
using UnityEngine;
using DG.Tweening;

public class PlayButtonController : MonoBehaviour
{
    public void StartGame()
    {
        RectTransform button = GetComponent<RectTransform>();

        button.DOKill();
        button.localScale = Vector3.one;
        button.DOPunchScale(Vector3.one * 0.15f, 0.3f, 5, 0.5f).SetUpdate(true);

        // Scene load no longer waits for the punch tween (other scripts could kill it)
        JuiceFX.LoadScene("Game", 0.2f);
    }
}
