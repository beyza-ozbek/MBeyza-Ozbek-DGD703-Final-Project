
using UnityEngine;
using DG.Tweening;

public class SettingsPanelController : MonoBehaviour
{
    public RectTransform settingsPanel;
    public CanvasGroup canvasGroup;

    public void OpenSettings()
    {
        settingsPanel.gameObject.SetActive(true);

        canvasGroup.alpha = 0;
        settingsPanel.localScale = Vector3.one * 0.85f;

        canvasGroup.DOFade(1, 0.3f);
        settingsPanel.DOScale(1, 0.3f)
            .SetEase(Ease.OutBack);
    }

    public void CloseSettings()
    {
        canvasGroup.DOFade(0, 0.2f);

        settingsPanel.DOScale(0.9f, 0.2f)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                settingsPanel.gameObject.SetActive(false);
            });
    }
}
