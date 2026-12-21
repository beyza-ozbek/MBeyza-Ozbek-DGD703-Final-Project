using UnityEngine;
using DG.Tweening;

// Pastel dreamy sky from the moodboard. Fills the camera view and
// adds slowly drifting, twinkling sparkles behind the gameplay and UI.
[RequireComponent(typeof(SpriteRenderer))]
public class DreamyBackground : MonoBehaviour
{
    public int sparkleCount = 26;
    public float driftAmount = 0.25f;

    SpriteRenderer sr;
    Camera cam;
    float lastAspect;
    float lastSize;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        Fit();

        // slow breathing drift
        transform.DOMoveX(transform.position.x + driftAmount, 6f)
            .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(gameObject);

        SpawnSparkles();
    }

    void LateUpdate()
    {
        if (cam == null) return;
        if (!Mathf.Approximately(cam.aspect, lastAspect) || !Mathf.Approximately(cam.orthographicSize, lastSize))
            Fit();
    }

    void Fit()
    {
        if (cam == null || sr == null || sr.sprite == null) return;

        lastAspect = cam.aspect;
        lastSize = cam.orthographicSize;

        float h = cam.orthographic ? cam.orthographicSize * 2f : 2f * Mathf.Abs(transform.position.z - cam.transform.position.z) * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float w = h * cam.aspect;
        Vector2 size = sr.sprite.bounds.size;
        float scale = Mathf.Max(w / size.x, h / size.y) * 1.08f;
        transform.localScale = new Vector3(scale, scale, 1f);

        Vector3 p = cam.transform.position;
        transform.position = new Vector3(p.x, p.y, transform.position.z);
    }

    void SpawnSparkles()
    {
        JuiceSettings s = JuiceSettings.I;
        if (s == null || s.sparkle == null || cam == null) return;

        float h = cam.orthographicSize;
        float w = h * cam.aspect;
        Color[] tints = { Color.white, s.softYellow, s.pastelPink, s.softLavender };

        for (int i = 0; i < sparkleCount; i++)
        {
            GameObject go = new GameObject("BgSparkle");
            go.transform.SetParent(transform, true);
            go.transform.position = new Vector3(
                cam.transform.position.x + Random.Range(-w, w),
                cam.transform.position.y + Random.Range(-h * 0.6f, h),
                transform.position.z - 0.1f);

            SpriteRenderer spr = go.AddComponent<SpriteRenderer>();
            spr.sprite = s.sparkle;
            spr.sortingOrder = sr.sortingOrder + 1;
            Color c = tints[Random.Range(0, tints.Length)];
            c.a = 0f;
            spr.color = c;

            float size = Random.Range(0.12f, 0.35f);
            go.transform.localScale = Vector3.one * size / Mathf.Max(0.0001f, transform.localScale.x);

            float delay = Random.Range(0f, 3f);
            float dur = Random.Range(0.8f, 1.8f);
            Sequence seq = DOTween.Sequence().SetLoops(-1).SetUpdate(true).SetDelay(delay).SetLink(go);
            seq.Append(spr.DOFade(Random.Range(0.6f, 1f), dur).SetEase(Ease.InOutSine));
            seq.Join(go.transform.DORotate(new Vector3(0, 0, 90f), dur * 2f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
            seq.Append(spr.DOFade(0f, dur).SetEase(Ease.InOutSine));
            seq.AppendInterval(Random.Range(0.3f, 2f));
        }
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}
