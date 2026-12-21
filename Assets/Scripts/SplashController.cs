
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
        JuiceSettings s = JuiceSettings.I;

        loadingBarFill.fillAmount = 0;
        logoCanvasGroup.alpha = 0;
        screenCanvasGroup.alpha = 1;
        loadingTextGroup.alpha = 1;
        loadingTextGroup.DOFade(0.35f, 0.7f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);

        RectTransform bar = loadingBarFill.rectTransform.parent as RectTransform;

        Sequence splashSequence = DOTween.Sequence();

        // logo drops in with a squash
        splashSequence.AppendCallback(() => { if (s != null) SFX.Play(s.splashWhoosh); });
        splashSequence.Append(logoCanvasGroup.DOFade(1, 0.6f));
        splashSequence.Join(splashLogo.DOScale(1, 0.8f).From(0.3f).SetEase(Ease.OutElastic, 1.1f, 0.4f));
        splashSequence.Join(splashLogo.DORotate(Vector3.zero, 0.8f).From(new Vector3(0, 0, -12f)).SetEase(Ease.OutBack));

        // loading bar fills with little bumps
        splashSequence.Append(
            loadingBarFill.DOFillAmount(1, 2.6f).SetEase(Ease.InOutQuad)
        );
        if (bar != null)
            splashSequence.Join(bar.DOPunchScale(new Vector3(0.04f, 0.15f, 0f), 2.6f, 6, 0.3f));

        splashSequence.AppendCallback(() => { if (s != null) SFX.Play(s.splashDing); });
        splashSequence.Append(
            splashLogo.DOPunchScale(Vector3.one * 0.18f, 0.5f, 7, 0.6f)
        );
        splashSequence.Join(splashLogo.DOPunchRotation(new Vector3(0, 0, 8f), 0.5f, 8, 0.6f));

        splashSequence.Append(
            screenCanvasGroup.DOFade(0, 0.7f)
        );
        splashSequence.Join(splashLogo.DOScale(1.25f, 0.7f).SetEase(Ease.InBack));

        splashSequence.OnComplete(() =>
        {
            loadingTextGroup.DOKill();
            SceneManager.LoadScene("MainMenu");
        });
    }
}
