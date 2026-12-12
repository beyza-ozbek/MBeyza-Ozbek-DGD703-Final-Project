
using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    public AudioSource musicSource;
    public Slider volumeSlider;
    public Toggle musicToggle;

    void Start()
    {
        volumeSlider.value = musicSource.volume;
        musicToggle.isOn = !musicSource.mute;
    }

    public void SetVolume(float volume)
    {
        musicSource.volume = volume;
    }

    public void ToggleMusic(bool isOn)
    {
        musicSource.mute = !isOn;
    }
    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex + 1);
    }
}
