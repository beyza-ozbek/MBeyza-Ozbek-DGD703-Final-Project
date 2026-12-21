using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[Serializable]
public class ButtonSound
{
    public string buttonName;
    public AudioClip clip;
}

[CreateAssetMenu(fileName = "JuiceSettings", menuName = "Starry/Juice Settings")]
public class JuiceSettings : ScriptableObject
{
    [Header("Fonts (Style Guide)")]
    public TMP_FontAsset headingFont;   // Fredoka
    public TMP_FontAsset bodyFont;      // Nunito

    [Header("Palette (Style Guide)")]
    public Color softLavender = new Color32(0xE8, 0xD8, 0xFF, 0xFF);
    public Color pastelPurple = new Color32(0xC9, 0xB5, 0xF5, 0xFF);
    public Color pastelPink = new Color32(0xF6, 0xBF, 0xD5, 0xFF);
    public Color softYellow = new Color32(0xFF, 0xE3, 0x9A, 0xFF);
    public Color darkPurple = new Color32(0x51, 0x46, 0x6B, 0xFF);

    [Header("Sprites")]
    public Sprite[] starSprites;
    public Color[] starTints;
    public Sprite plainStar;
    public Sprite sparkle;
    public Sprite glowDot;
    public Sprite heartFull;
    public Sprite heartEmpty;

    [Header("Prefabs")]
    public GameObject backgroundPrefab;

    [Header("Button Sounds (one per button name)")]
    public List<ButtonSound> buttonSounds = new List<ButtonSound>();
    public AudioClip defaultClick;
    public AudioClip hover;
    public AudioClip toggleOn;
    public AudioClip toggleOff;
    public AudioClip sliderTick;
    public AudioClip dropdown;
    public AudioClip panelOpen;
    public AudioClip panelClose;
    public AudioClip pause;
    public AudioClip resume;

    [Header("Gameplay Sounds")]
    public AudioClip starCatch;
    public AudioClip starMiss;
    public AudioClip starSpawn;
    public AudioClip win;
    public AudioClip gameOver;
    public AudioClip scoreTick;

    [Header("Splash Sounds")]
    public AudioClip splashWhoosh;
    public AudioClip splashDing;

    [Header("Mix")]
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float hoverVolume = 0.5f;

    static JuiceSettings instance;

    public static JuiceSettings I
    {
        get
        {
            if (instance == null)
                instance = Resources.Load<JuiceSettings>("JuiceSettings");
            return instance;
        }
    }

    public AudioClip GetButtonClip(string objectName)
    {
        foreach (ButtonSound bs in buttonSounds)
        {
            if (bs != null && bs.clip != null && bs.buttonName == objectName)
                return bs.clip;
        }
        return defaultClick;
    }
}
