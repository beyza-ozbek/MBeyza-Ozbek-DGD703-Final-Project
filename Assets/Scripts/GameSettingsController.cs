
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
            float volume = PlayerPrefs.GetFloat(StarryPrefs.Volume, musicSource.volume);
            bool musicOn = PlayerPrefs.GetInt(StarryPrefs.MusicOn, musicSource.mute ? 0 : 1) == 1;
            musicSource.volume = volume;
            musicSource.mute = !musicOn;

            volumeSlider.SetValueWithoutNotify(volume);
            musicToggle.SetIsOnWithoutNotify(musicOn);
        }

        if (PlayerPrefs.HasKey(StarryPrefs.Quality))
        {
            int q = PlayerPrefs.GetInt(StarryPrefs.Quality);
            qualityDropdown.SetValueWithoutNotify(Mathf.Clamp(q, 0, qualityDropdown.options.Count - 1));
        }

        volumeSlider.onValueChanged.RemoveListener(SetVolume);
        musicToggle.onValueChanged.RemoveListener(ToggleMusic);
        qualityDropdown.onValueChanged.RemoveListener(SetQuality);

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
        PlayerPrefs.SetFloat(StarryPrefs.Volume, volume);
    }

    public void ToggleMusic(bool isOn)
    {
        if (musicSource != null)
        {
            musicSource.mute = !isOn;
        }
        PlayerPrefs.SetInt(StarryPrefs.MusicOn, isOn ? 1 : 0);
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(StarryPrefs.ClampQuality(qualityIndex));
        PlayerPrefs.SetInt(StarryPrefs.Quality, qualityIndex);
    }
}
