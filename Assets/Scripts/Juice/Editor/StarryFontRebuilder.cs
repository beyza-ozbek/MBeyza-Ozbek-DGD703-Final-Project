#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using TMPro;

// The original TMP font assets were baked from the *variable* TTFs, which default to their
// lightest instance (Fredoka Light / Nunito ExtraLight), so every text looked thin.
// This creates proper font assets from the static Fredoka SemiBold / Nunito Bold files
// (headings / body, as in the style guide) and points every text in the build scenes to them.
// Runs once automatically; re-run any time from Tools > Starry > Setup Fonts.
[InitializeOnLoad]
public static class StarryFontRebuilder
{
    const string Characters =
        " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
        "ÇĞİÖŞÜçğıöşüÂâÎîÛû•…‘’“”–—×";

    const string HeadingAssetPath = "Assets/Fonts/Fredoka SemiBold SDF.asset";
    const string BodyAssetPath = "Assets/Fonts/Nunito Bold SDF.asset";
    const string HeadingTtf = "Assets/Fonts/Fredoka-SemiBold.ttf";
    const string BodyTtf = "Assets/Fonts/Nunito-Bold.ttf";
    const string OldHeadingAsset = "Assets/Fonts/Fredoka SDF.asset";
    const string SettingsPath = "Assets/Resources/JuiceSettings.asset";
    const string VersionKey = "StarryFontsVersion";
    const int Version = 2;

    static StarryFontRebuilder()
    {
        EditorApplication.delayCall += () => Run(false);
    }

    [MenuItem("Tools/Starry/Setup Fonts")]
    static void RunFromMenu()
    {
        Run(true);
    }

    static void Run(bool force)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;

        TMP_FontAsset heading = GetOrCreate(HeadingAssetPath, HeadingTtf);
        TMP_FontAsset body = GetOrCreate(BodyAssetPath, BodyTtf);
        if (heading == null || body == null) return;

        if (!force && EditorPrefs.GetInt(VersionKey, 0) >= Version) return;

        JuiceSettings settings = AssetDatabase.LoadAssetAtPath<JuiceSettings>(SettingsPath);
        if (settings == null) settings = Resources.Load<JuiceSettings>("JuiceSettings");

        // keep whatever the user has open
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string startScene = SceneManager.GetActiveScene().path;

        TMP_FontAsset oldHeading = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OldHeadingAsset);

        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (!buildScene.enabled || string.IsNullOrEmpty(buildScene.path)) continue;
            Scene scene = EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
            int changed = 0;

            foreach (TMP_Text text in Resources.FindObjectsOfTypeAll<TMP_Text>())
            {
                if (EditorUtility.IsPersistent(text) || text.gameObject.scene != scene) continue;

                TMP_FontAsset target = (text.font == oldHeading || text.font == heading) ? heading : body;
                bool italic = (text.fontStyle & FontStyles.Italic) != 0;
                if (text.font == target && text.fontSharedMaterial == target.material && !italic) continue;

                Undo.RecordObject(text, "Starry fonts");
                text.font = target;
                text.fontSharedMaterial = target.material;
                text.fontStyle &= ~FontStyles.Italic;   // one label was italic, keep the style guide consistent
                EditorUtility.SetDirty(text);
                changed++;
            }

            if (changed > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            Debug.Log("[Starry] Fonts updated in " + buildScene.path + ": " + changed + " texts");
        }

        if (settings != null)
        {
            settings.headingFont = heading;
            settings.bodyFont = body;
            EditorUtility.SetDirty(settings);
        }
        AssetDatabase.SaveAssets();
        EditorPrefs.SetInt(VersionKey, Version);

        if (!string.IsNullOrEmpty(startScene))
            EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
    }

    static TMP_FontAsset GetOrCreate(string assetPath, string ttfPath)
    {
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (existing != null) return existing;

        Font font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (font == null)
        {
            Debug.LogWarning("[Starry] Font file missing: " + ttfPath);
            return null;
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
            AtlasPopulationMode.Dynamic, false);
        if (fontAsset == null) return null;

        string name = Path.GetFileNameWithoutExtension(assetPath);
        fontAsset.name = name;
        AssetDatabase.CreateAsset(fontAsset, assetPath);

        fontAsset.atlasTexture.name = name + " Atlas";
        AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
        fontAsset.material.name = name + " Material";
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);

        fontAsset.TryAddCharacters(Characters);
        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(assetPath);

        Debug.Log("[Starry] Created " + assetPath);
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
    }
}
#endif
