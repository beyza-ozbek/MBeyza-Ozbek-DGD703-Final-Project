using UnityEngine;

// Small pooled one-shot player so every sound can have its own pitch.
public static class SFX
{
    const int PoolSize = 10;
    static AudioSource[] pool;
    static int next;

    static void EnsurePool()
    {
        if (pool != null && pool[0] != null) return;

        GameObject go = new GameObject("[SFX]");
        Object.DontDestroyOnLoad(go);

        pool = new AudioSource[PoolSize];
        for (int i = 0; i < PoolSize; i++)
        {
            AudioSource src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            src.ignoreListenerPause = true;
            pool[i] = src;
        }
    }

    public static void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;
        EnsurePool();

        JuiceSettings s = JuiceSettings.I;
        float master = s != null ? s.sfxVolume : 0.8f;

        AudioSource src = pool[next];
        next = (next + 1) % PoolSize;

        src.Stop();
        src.clip = clip;
        src.pitch = pitch;
        src.volume = volume * master;
        src.Play();
    }

    public static void PlayRandomPitch(AudioClip clip, float volume = 1f, float range = 0.06f)
    {
        Play(clip, volume, 1f + Random.Range(-range, range));
    }
}
