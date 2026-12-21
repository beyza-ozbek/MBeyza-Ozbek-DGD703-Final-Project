
using UnityEngine;
using DG.Tweening;

public class QuitButtonController : MonoBehaviour
{
    private bool quitting;

    public void QuitGame()
    {
        if (quitting) return;
        quitting = true;

        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(Vector3.one * 0.15f, 0.3f, 5, 0.5f).SetUpdate(true);

        DOVirtual.DelayedCall(0.45f, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }, true);
    }
}
