using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Replaces one letter of a TextMeshPro title (the "A" of STARRY) with a twinkling star icon.
// The letter stays in the text but is made invisible, so spacing and kerning don't change.
[RequireComponent(typeof(TMP_Text))]
public class TitleStarLetter : MonoBehaviour
{
    public char letter = 'A';
    public Sprite starSprite;
    public float sizeMultiplier = 1.3f;
    public float verticalOffset = 0.06f;   // star sits a bit higher than the glyph center looks nicer

    IEnumerator Start()
    {
        TMP_Text text = GetComponent<TMP_Text>();
        string original = text.text;
        int index = original.IndexOf(char.ToUpperInvariant(letter));
        if (index < 0) index = original.IndexOf(char.ToLowerInvariant(letter));
        if (index < 0) yield break;

        if (starSprite == null)
        {
            JuiceSettings s = JuiceSettings.I;
            if (s != null) starSprite = s.plainStar != null ? s.plainStar : (s.starSprites != null && s.starSprites.Length > 2 ? s.starSprites[2] : null);
        }
        if (starSprite == null) yield break;

        char target = original[index];
        text.richText = true;
        text.text = original.Substring(0, index) + "<alpha=#00>" + target + "<alpha=#FF>" + original.Substring(index + 1);

        yield return null;
        text.ForceMeshUpdate();

        TMP_TextInfo info = text.textInfo;
        int charIndex = -1;
        int seen = 0;
        for (int i = 0; i < info.characterCount; i++)
        {
            if (info.characterInfo[i].character != target) continue;
            if (seen == 0) { charIndex = i; break; }
            seen++;
        }
        if (charIndex < 0) yield break;

        TMP_CharacterInfo ci = info.characterInfo[charIndex];
        Vector3 center = (ci.bottomLeft + ci.topRight) * 0.5f;
        float height = ci.topRight.y - ci.bottomLeft.y;
        float width = ci.topRight.x - ci.bottomLeft.x;
        float size = Mathf.Max(height, width) * sizeMultiplier;
        center.y += height * verticalOffset;

        GameObject go = new GameObject("DecoStarLetter", typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(text.rectTransform, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(size, size);
        rt.localPosition = center;

        Image img = go.AddComponent<Image>();
        img.sprite = starSprite;
        img.preserveAspect = true;
        img.raycastTarget = false;

        // pop in, then gently wobble and breathe
        rt.localScale = Vector3.zero;
        rt.localRotation = Quaternion.Euler(0, 0, -10f);
        rt.DOScale(1f, 0.5f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(go);
        rt.DORotate(new Vector3(0, 0, 10f), 1.3f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(go);
        rt.DOScale(1.1f, 0.9f).SetDelay(0.5f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(go);
    }
}
