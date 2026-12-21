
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
        // the basket always keeps the size it starts with
        baseScale = transform.localScale;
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
            transform.localScale = baseScale;
            transform.DOPunchScale(new Vector3(stretchAmount, -stretchAmount, 0f), 0.25f, 6, 0.5f)
                .SetId("PlayerSquash")
                .OnKill(() => { if (this != null) transform.localScale = baseScale; });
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

            if (star != null)
                star.Collect(scoreManager.scoreText);
            else
                Destroy(other.gameObject);
        }
    }

    void OnDestroy()
    {
        DOTween.Kill("PlayerSquash");
    }
}
