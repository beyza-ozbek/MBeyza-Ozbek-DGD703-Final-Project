using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class ButtonJuice : MonoBehaviour
{
    private Button button;
    private RectTransform rectTransform;

    void Awake()
    {
        button = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();

        button.onClick.AddListener(PlayAnimation);
    }

    void PlayAnimation()
    {
        rectTransform.DOKill();

        rectTransform.localScale = Vector3.one;

        rectTransform.DOPunchScale(
            Vector3.one * 0.15f,
            0.3f,
            5,
            0.5f
        ).SetUpdate(true);
    }
}