using UnityEngine;

[DisallowMultipleComponent]
public class LevelMusicTag : MonoBehaviour
{
    [Header("Music for THIS scene")]
    public AudioClip clip;               // e.g., Mario Paint in MiddayMealScheme scene
    [Range(0f,1f)] public float volume = 1f;
    public bool loop = true;
    public float fadeSeconds = 0.6f;

    [Header("When to trigger")]
    public bool playOnStart = true;      // plays in Start()
    public bool stopOnDestroy = false;   // optional fade-out on scene unload

    void Start()
    {
        if (playOnStart && clip != null)
            MusicManager.Instance?.Play(clip, loop, volume, fadeSeconds);
    }

    void OnDestroy()
    {
        if (stopOnDestroy)
            MusicManager.Instance?.Stop(fadeSeconds);
    }
}
