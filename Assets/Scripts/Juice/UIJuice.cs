using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

// Hover / press / click juice + a unique sound for every UI control.
// Added automatically to every Button, Toggle, Slider and Dropdown by JuiceBootstrap,
// but can also be added by hand in the Inspector.
public class UIJuice : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public enum Kind { Auto, Button, Toggle, Slider, Dropdown, DropdownItem }

    public Kind kind = Kind.Auto;
    [Tooltip("Leave empty to use the sound mapped to this object's name in JuiceSettings")]
    public AudioClip clickSound;
    public float hoverScale = 1.07f;
    public float pressScale = 0.92f;

    const string TweenId = "UIJuice";

    RectTransform rt;
    Selectable selectable;
    Vector3 baseScale = Vector3.one;
    bool hovered;
    float lastTick;

    void Awake()
    {
        rt = transform as RectTransform;
        selectable = GetComponent<Selectable>();
        baseScale = transform.localScale == Vector3.zero ? Vector3.one : transform.localScale;

        if (kind == Kind.Auto) kind = Detect();

        switch (kind)
        {
            case Kind.Button:
                GetComponent<Button>().onClick.AddListener(OnButtonClick);
                break;
            case Kind.Toggle:
            case Kind.DropdownItem:
                GetComponent<Toggle>().onValueChanged.AddListener(OnToggle);
                break;
            case Kind.Slider:
                GetComponent<Slider>().onValueChanged.AddListener(OnSlider);
                break;
            case Kind.Dropdown:
                TMP_Dropdown dd = GetComponent<TMP_Dropdown>();
                if (dd != null) dd.onValueChanged.AddListener(_ => OnDropdownChanged());
                break;
        }
    }

    Kind Detect()
    {
        if (GetComponent<TMP_Dropdown>() != null || GetComponent<Dropdown>() != null) return Kind.Dropdown;
        if (GetComponent<Toggle>() != null)
            return GetComponentInParent<TMP_Dropdown>(true) != null ? Kind.DropdownItem : Kind.Toggle;
        if (GetComponent<Slider>() != null) return Kind.Slider;
        return Kind.Button;
    }

    JuiceSettings S => JuiceSettings.I;
    bool Interactable => selectable == null || selectable.IsInteractable();

    // ---------- Pointer feedback ----------
    public void OnPointerEnter(PointerEventData e)
    {
        if (!Interactable || kind == Kind.Slider) return;
        hovered = true;

        DOTween.Kill(TweenId + GetInstanceID());
        transform.DOScale(baseScale * hoverScale, 0.18f).SetEase(Ease.OutBack)
            .SetUpdate(true).SetId(TweenId + GetInstanceID());
        transform.DOPunchRotation(new Vector3(0, 0, 4f), 0.3f, 8, 0.6f)
            .SetUpdate(true).SetId(TweenId + GetInstanceID());

        if (S != null) SFX.PlayRandomPitch(S.hover, S.hoverVolume, 0.08f);
    }

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
        if (kind == Kind.Slider) return;
        DOTween.Kill(TweenId + GetInstanceID());
        transform.localRotation = Quaternion.identity;
        transform.DOScale(baseScale, 0.15f).SetEase(Ease.OutQuad)
            .SetUpdate(true).SetId(TweenId + GetInstanceID());
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (!Interactable || kind == Kind.Slider) return;
        DOTween.Kill(TweenId + GetInstanceID());
        transform.DOScale(baseScale * pressScale, 0.08f).SetEase(Ease.OutQuad)
            .SetUpdate(true).SetId(TweenId + GetInstanceID());

        if (kind == Kind.Dropdown && S != null) SFX.PlayRandomPitch(S.dropdown, 0.9f, 0.04f);
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (kind == Kind.Slider) return;
        DOTween.Kill(TweenId + GetInstanceID());
        transform.DOScale(baseScale * (hovered ? hoverScale : 1f), 0.2f).SetEase(Ease.OutBack)
            .SetUpdate(true).SetId(TweenId + GetInstanceID());
    }

    void OnDisable()
    {
        DOTween.Kill(TweenId + GetInstanceID());
        hovered = false;
        transform.localScale = baseScale;
        transform.localRotation = Quaternion.identity;
    }

    // ---------- Value feedback ----------
    void OnButtonClick()
    {
        AudioClip clip = clickSound != null ? clickSound : (S != null ? S.GetButtonClip(gameObject.name) : null);
        SFX.Play(clip);

        // Our own scale tweens give way to the button's own punch (ButtonJuice, PlayButtonController...).
        DOTween.Kill(TweenId + GetInstanceID());
        if (isActiveAndEnabled) StartCoroutine(PunchIfIdle());
    }

    IEnumerator PunchIfIdle()
    {
        yield return null;
        if (this == null || !isActiveAndEnabled) yield break;
        if (DOTween.IsTweening(rt) || DOTween.IsTweening(transform)) yield break;

        transform.localScale = baseScale;
        transform.DOPunchScale(Vector3.one * 0.15f, 0.3f, 6, 0.6f)
            .SetUpdate(true).SetId(TweenId + GetInstanceID());
    }

    void OnToggle(bool isOn)
    {
        if (S == null) return;

        if (kind == Kind.DropdownItem)
        {
            if (isOn) SFX.PlayRandomPitch(S.defaultClick, 0.8f);
            return;
        }

        SFX.Play(clickSound != null ? clickSound : (isOn ? S.toggleOn : S.toggleOff));

        Toggle t = GetComponent<Toggle>();
        Transform target = t.graphic != null ? t.graphic.transform : transform;
        target.DOKill();
        target.localScale = Vector3.one;
        target.DOPunchScale(Vector3.one * 0.35f, 0.35f, 7, 0.5f).SetUpdate(true);
    }

    void OnSlider(float value)
    {
        if (S == null) return;
        if (Time.unscaledTime - lastTick < 0.06f) return;
        lastTick = Time.unscaledTime;

        Slider sl = GetComponent<Slider>();
        float t = Mathf.InverseLerp(sl.minValue, sl.maxValue, value);
        SFX.Play(clickSound != null ? clickSound : S.sliderTick, 0.8f, 0.75f + t * 0.7f);

        if (sl.handleRect != null)
        {
            sl.handleRect.DOKill();
            sl.handleRect.localScale = Vector3.one;
            sl.handleRect.DOPunchScale(Vector3.one * 0.25f, 0.2f, 6, 0.5f).SetUpdate(true);
        }
    }

    void OnDropdownChanged()
    {
        if (S == null) return;
        SFX.Play(clickSound != null ? clickSound : S.dropdown, 1f, 1.15f);
        transform.DOKill();
        transform.localScale = baseScale;
        transform.DOPunchScale(Vector3.one * 0.1f, 0.25f, 6, 0.5f).SetUpdate(true);
    }
}
