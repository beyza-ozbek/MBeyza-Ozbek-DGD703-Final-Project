using UnityEngine;
using TMPro;
using DG.Tweening;

// Turns the falling collectible into a juicy jelly star:
// pop-in on spawn, wobble while falling, sparkle burst + fly-to-score when caught.
[RequireComponent(typeof(SpriteRenderer))]
public class StarJuice : MonoBehaviour
{
    public bool randomizeLook = true;
    public float wobbleAngle = 14f;

    public bool Collected { get; private set; }
    public Color Tint { get; private set; } = Color.white;

    static int combo;

    SpriteRenderer sr;
    Vector3 baseScale;
    Tween wobble;
    Tween pulse;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
    }

    void Start()
    {
        JuiceSettings s = JuiceSettings.I;

        if (randomizeLook && s != null && s.starSprites != null && s.starSprites.Length > 0)
        {
            int i = Random.Range(0, s.starSprites.Length);
            sr.sprite = s.starSprites[i];
            sr.color = Color.white;
            if (s.starTints != null && i < s.starTints.Length) Tint = s.starTints[i];
        }

        // pop in
        transform.localScale = Vector3.zero;
        transform.DOScale(baseScale, 0.45f).SetEase(Ease.OutBack).SetLink(gameObject);
        if (s != null) SFX.PlayRandomPitch(s.starSpawn, 0.5f, 0.15f);

        // gentle wobble + breathing while falling
        transform.localRotation = Quaternion.Euler(0, 0, -wobbleAngle);
        wobble = transform.DORotate(new Vector3(0, 0, wobbleAngle), Random.Range(0.55f, 0.8f))
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        pulse = transform.DOScale(baseScale * 1.08f, 0.5f)
            .SetDelay(0.45f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    public void Collect(TMP_Text scoreText)
    {
        if (Collected) return;
        Collected = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        StarMovement move = GetComponent<StarMovement>();
        if (move != null) move.enabled = false;

        wobble?.Kill();
        pulse?.Kill();
        transform.DOKill();

        JuiceSettings s = JuiceSettings.I;
        combo = Mathf.Min(combo + 1, 10);
        if (s != null) SFX.Play(s.starCatch, 1f, 0.95f + combo * 0.05f);

        Vector3 pos = transform.position;
        JuiceFX.SparkleBurst(pos, Tint, 12, 1.5f);
        JuiceFX.FloatingText(pos + Vector3.up * 0.5f, combo > 2 ? "+1  x" + combo : "+1",
            s != null ? s.softYellow : Color.yellow);

        Vector3 target = scoreText != null ? JuiceFX.UIToWorld(scoreText.rectTransform, pos.z) : pos + Vector3.up * 5f;

        sr.sortingOrder = 50;
        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        seq.Append(transform.DOScale(baseScale * 1.6f, 0.12f).SetEase(Ease.OutQuad));
        seq.Join(transform.DORotate(new Vector3(0, 0, 360f), 0.6f, RotateMode.FastBeyond360));
        seq.Append(transform.DOMove(target, 0.45f).SetEase(Ease.InBack));
        seq.Join(transform.DOScale(baseScale * 0.4f, 0.45f).SetEase(Ease.InQuad));
        seq.OnComplete(() =>
        {
            if (scoreText != null && s != null) JuiceFX.PunchText(scoreText, s.pastelPink, 0.35f);
            Destroy(gameObject);
        });
    }

    public static void ResetCombo()
    {
        combo = 0;
    }

    void OnDestroy()
    {
        wobble?.Kill();
        pulse?.Kill();
        transform.DOKill();
    }
}
