
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SplashController : MonoBehaviour
{
    [Header("Splash Elements")]
    public RectTransform splashLogo;
    public CanvasGroup logoCanvasGroup;
    public Image loadingBarFill;
    public CanvasGroup loadingTextGroup;
    public CanvasGroup screenCanvasGroup;

    void Start()
    {
        loadingBarFill.fillAmount = 0;
        logoCanvasGroup.alpha = 0;
        screenCanvasGroup.alpha = 1;
        loadingTextGroup.alpha = 1;
        loadingTextGroup.DOFade(0.35f, 0.7f)
    .SetLoops(-1, LoopType.Yoyo)
    .SetEase(Ease.InOutSine);

        Sequence splashSequence = DOTween.Sequence();

        splashSequence.Append(logoCanvasGroup.DOFade(1, 0.8f));
        splashSequence.Join(splashLogo.DOScale(1, 0.8f).From(0.5f));

        splashSequence.Append(
            loadingBarFill.DOFillAmount(1, 3f)
        );

        splashSequence.Append(
            splashLogo.DOPunchScale(Vector3.one * 0.1f, 0.4f)
        );

        splashSequence.Append(
            screenCanvasGroup.DOFade(0, 0.8f)
        );

        splashSequence.OnComplete(() =>
        {
            loadingTextGroup.DOKill();
            SceneManager.LoadScene("MainMenu");
        });
    }
}
