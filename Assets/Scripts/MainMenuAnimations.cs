
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MainMenuAnimations : MonoBehaviour
{
    [Header("Title Animation")]
    public RectTransform gameTitle;

    [Header("Button Animations")]
    public Button[] menuButtons;

    void Start()
    {
        // Title breathing animation
        gameTitle.DOScale(1.06f, 1.2f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);

        // Button punch animations
        foreach (Button button in menuButtons)
        {
            button.onClick.AddListener(() =>
            {
                button.transform.DOPunchScale(
                    Vector3.one * 0.12f,
                    0.25f,
                    8,
                    0.8f
                );
            });
        }
    }
}
