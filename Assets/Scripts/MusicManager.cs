
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Settings are saved so the menu and the game share the same volume / music / quality.
public static class StarryPrefs
{
    public const string Volume = "starry_volume";
    public const string MusicOn = "starry_music_on";
    public const string Quality = "starry_quality";

    public static int ClampQuality(int index)
    {
        return Mathf.Clamp(index, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
    }
}

public class MusicManager : MonoBehaviour
{
    public AudioSource musicSource;
    public Slider volumeSlider;
    public Toggle musicToggle;
    public TMP_Dropdown qualityDropdown;

    void Start()
    {
        float volume = PlayerPrefs.GetFloat(StarryPrefs.Volume, musicSource.volume);
        bool musicOn = PlayerPrefs.GetInt(StarryPrefs.MusicOn, musicSource.mute ? 0 : 1) == 1;

        musicSource.volume = volume;
        musicSource.mute = !musicOn;

        volumeSlider.SetValueWithoutNotify(volume);
        musicToggle.SetIsOnWithoutNotify(musicOn);

        // The toggle had no listener in the scene, so wire everything here.
        volumeSlider.onValueChanged.RemoveListener(SetVolume);
        volumeSlider.onValueChanged.AddListener(SetVolume);
        musicToggle.onValueChanged.RemoveListener(ToggleMusic);
        musicToggle.onValueChanged.AddListener(ToggleMusic);

        if (qualityDropdown == null)
            qualityDropdown = FindFirstObjectByType<TMP_Dropdown>(FindObjectsInactive.Include);
        if (qualityDropdown != null && PlayerPrefs.HasKey(StarryPrefs.Quality))
        {
            int q = PlayerPrefs.GetInt(StarryPrefs.Quality);
            qualityDropdown.SetValueWithoutNotify(Mathf.Clamp(q, 0, qualityDropdown.options.Count - 1));
        }
    }

    public void SetVolume(float volume)
    {
        musicSource.volume = volume;
        PlayerPrefs.SetFloat(StarryPrefs.Volume, volume);
    }

    public void ToggleMusic(bool isOn)
    {
        musicSource.mute = !isOn;
        PlayerPrefs.SetInt(StarryPrefs.MusicOn, isOn ? 1 : 0);
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(StarryPrefs.ClampQuality(qualityIndex));
        PlayerPrefs.SetInt(StarryPrefs.Quality, qualityIndex);
    }

    void OnDisable()
    {
        PlayerPrefs.Save();
    }
}
