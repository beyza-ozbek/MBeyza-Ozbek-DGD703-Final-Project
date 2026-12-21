
using UnityEngine;
using DG.Tweening;

public class SettingsPanelController : MonoBehaviour
{
    public RectTransform settingsPanel;
    public CanvasGroup canvasGroup;

    public void OpenSettings()
    {
        settingsPanel.gameObject.SetActive(true);
        canvasGroup.DOKill();
        settingsPanel.DOKill();

        canvasGroup.alpha = 0;
        settingsPanel.localScale = Vector3.one * 0.85f;

        canvasGroup.DOFade(1, 0.3f);
        settingsPanel.DOScale(1, 0.3f)
            .SetEase(Ease.OutBack);

        JuiceSettings juice = JuiceSettings.I;
        if (juice != null) SFX.Play(juice.panelOpen, 0.5f);
        JuiceFX.StaggerIn(settingsPanel, 0.1f, 0.05f);
    }

    public void CloseSettings()
    {
        JuiceSettings juice = JuiceSettings.I;
        if (juice != null) SFX.Play(juice.panelClose, 0.5f);

        canvasGroup.DOKill();
        settingsPanel.DOKill();
        canvasGroup.DOFade(0, 0.2f);

        settingsPanel.DOScale(0.9f, 0.2f)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                settingsPanel.gameObject.SetActive(false);
            });
    }
}
