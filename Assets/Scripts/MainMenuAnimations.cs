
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
        // Title drops in from above and bounces
        Vector2 titlePos = gameTitle.anchoredPosition;
        gameTitle.anchoredPosition = titlePos + new Vector2(0f, 500f);
        gameTitle.DOAnchorPos(titlePos, 0.9f).SetEase(Ease.OutBounce);

        // Title breathing + gentle sway (starts after the drop)
        gameTitle.DOScale(1.06f, 1.2f)
            .SetDelay(0.9f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
        gameTitle.localRotation = Quaternion.Euler(0, 0, -2f);
        gameTitle.DORotate(new Vector3(0, 0, 2f), 1.8f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);

        // Buttons pop in one after another
        for (int i = 0; i < menuButtons.Length; i++)
        {
            Button button = menuButtons[i];
            RectTransform rt = button.GetComponent<RectTransform>();

            Vector2 pos = rt.anchoredPosition;
            rt.anchoredPosition = pos + new Vector2(0f, -60f);
            rt.localScale = Vector3.zero;

            float delay = 0.5f + i * 0.12f;
            rt.DOAnchorPos(pos, 0.5f).SetDelay(delay).SetEase(Ease.OutBack);
            rt.DOScale(1f, 0.5f).SetDelay(delay).SetEase(Ease.OutBack);
        }

        // Button punch animations
        foreach (Button button in menuButtons)
        {
            button.onClick.AddListener(() =>
            {
                button.transform.DOKill();
                button.transform.localScale = Vector3.one;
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
