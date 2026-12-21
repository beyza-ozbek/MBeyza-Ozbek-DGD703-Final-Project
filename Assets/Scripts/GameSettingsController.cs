
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class GameSettingsController : MonoBehaviour
{
    [Header("Settings Panel")]
    public GameObject settingsPanel;
    public RectTransform settingsPanelTransform;
    public CanvasGroup settingsCanvasGroup;

    [Header("Audio Settings")]
    public AudioSource musicSource;
    public Slider volumeSlider;
    public Toggle musicToggle;

    [Header("Quality Settings")]
    public TMP_Dropdown qualityDropdown;

    void Start()
    {
        settingsPanel.SetActive(false);

        settingsCanvasGroup.alpha = 0;
        settingsPanelTransform.localScale = Vector3.one * 0.85f;

        if (musicSource != null)
        {
            volumeSlider.SetValueWithoutNotify(musicSource.volume);
            musicToggle.SetIsOnWithoutNotify(!musicSource.mute);
        }

        volumeSlider.onValueChanged.AddListener(SetVolume);
        musicToggle.onValueChanged.AddListener(ToggleMusic);
        qualityDropdown.onValueChanged.AddListener(SetQuality);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);

        settingsCanvasGroup.DOKill();
        settingsPanelTransform.DOKill();

        settingsCanvasGroup.alpha = 0;
        settingsPanelTransform.localScale = Vector3.one * 0.85f;

        settingsCanvasGroup.DOFade(1, 0.3f).SetUpdate(true);

        settingsPanelTransform
            .DOScale(1, 0.3f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);

        JuiceSettings juice = JuiceSettings.I;
        if (juice != null) SFX.Play(juice.panelOpen, 0.5f);
        JuiceFX.StaggerIn(settingsPanelTransform, 0.1f, 0.05f);
    }

    public void CloseSettings()
    {
        JuiceSettings juice = JuiceSettings.I;
        if (juice != null) SFX.Play(juice.panelClose, 0.5f);

        settingsCanvasGroup.DOKill();
        settingsPanelTransform.DOKill();

        settingsCanvasGroup.DOFade(0, 0.2f).SetUpdate(true);

        settingsPanelTransform
            .DOScale(0.9f, 0.2f)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() => settingsPanel.SetActive(false));
    }

    public void SetVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
        }
    }

    public void ToggleMusic(bool isOn)
    {
        if (musicSource != null)
        {
            musicSource.mute = !isOn;
        }
    }

    public void SetQuality(int qualityIndex)
    {
        if (qualityIndex >= 0 &&
            qualityIndex < QualitySettings.names.Length)
        {
            QualitySettings.SetQualityLevel(qualityIndex);
        }
    }
}
