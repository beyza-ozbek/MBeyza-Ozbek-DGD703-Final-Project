
using UnityEngine;
using DG.Tweening;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;
    public ScoreManager scoreManager;

    [Header("Juice")]
    public float leanAngle = 12f;
    public float stretchAmount = 0.12f;

    private Vector3 baseScale;
    private float currentLean;
    private float lastHorizontal;

    void Start()
    {
        baseScale = transform.localScale;

        // little idle bounce so the catcher feels alive
        transform.DOScaleY(baseScale.y * 1.05f, 0.6f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetId("PlayerIdle");
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector3.right * horizontal * speed * Time.deltaTime, Space.World);

        // lean into the movement direction
        currentLean = Mathf.Lerp(currentLean, -horizontal * leanAngle, Time.deltaTime * 12f);
        transform.localRotation = Quaternion.Euler(0f, 0f, currentLean);

        // squash & stretch when starting / changing direction
        if (horizontal != lastHorizontal && horizontal != 0f && Time.timeScale > 0f)
        {
            DOTween.Kill("PlayerSquash");
            transform.DOPunchScale(new Vector3(stretchAmount, -stretchAmount, 0f), 0.25f, 6, 0.5f)
                .SetId("PlayerSquash");
        }
        lastHorizontal = horizontal;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Star"))
        {
            StarJuice star = other.GetComponent<StarJuice>();
            if (star != null && star.Collected) return;

            scoreManager.AddScore();

            // happy catch bounce
            DOTween.Kill("PlayerSquash");
            transform.DOPunchScale(new Vector3(0.25f, 0.25f, 0f), 0.3f, 8, 0.6f)
                .SetId("PlayerSquash");

            if (star != null)
                star.Collect(scoreManager.scoreText);
            else
                Destroy(other.gameObject);
        }
    }

    void OnDestroy()
    {
        DOTween.Kill("PlayerIdle");
        DOTween.Kill("PlayerSquash");
    }
}
