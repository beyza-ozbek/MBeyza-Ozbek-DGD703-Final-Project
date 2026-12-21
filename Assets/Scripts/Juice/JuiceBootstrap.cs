using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

// Runs on every scene load:
//  - adds UIJuice (hover/press animation + unique sound) to every UI control
//  - drops the dreamy sky background (from JuiceSettings) behind the scene
public static class JuiceBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        DOTween.Init().SetCapacity(500, 100);
        JuiceFX.ResetSceneLoading();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        JuiceSettings s = JuiceSettings.I;
        if (s == null)
        {
            Debug.LogWarning("JuiceSettings asset not found in Resources. Juice is disabled.");
            return;
        }

        AddUIJuice();
        AddBackground(s);
        StylePanels(s);
        SceneDecor.Apply(scene.name, s);
    }

    static void AddUIJuice()
    {
        Selectable[] all = Object.FindObjectsByType<Selectable>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Selectable sel in all)
        {
            if (sel is Scrollbar) continue;
            if (sel.GetComponent<UIJuice>() != null) continue;

            UIJuice juice = sel.gameObject.AddComponent<UIJuice>();

            // Items inside a dropdown template are cloned later, so set their kind now.
            if (sel is Toggle && sel.GetComponentInParent<TMP_Dropdown>(true) != null)
                juice.kind = UIJuice.Kind.DropdownItem;
        }
    }

    static void AddBackground(JuiceSettings s)
    {
        if (s.backgroundPrefab == null) return;
        if (Object.FindFirstObjectByType<DreamyBackground>() != null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 pos = cam.transform.position + cam.transform.forward * 20f;
        Object.Instantiate(s.backgroundPrefab, pos, Quaternion.identity);

        // Flat full-screen "Background" images directly under a canvas would hide the sky.
        foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (!canvas.isRootCanvas) continue;
            foreach (Transform child in canvas.transform)
            {
                if (child.name.ToLower() != "background") continue;
                Image img = child.GetComponent<Image>();
                if (img != null && img.sprite == null) img.enabled = false;
            }
        }
    }

    static void StylePanels(JuiceSettings s)
    {
        foreach (RectTransform rt in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (SettingsPanelStyle.IsSettingsPanel(rt.name))
                SettingsPanelStyle.Apply(rt, s);
        }
    }
}
