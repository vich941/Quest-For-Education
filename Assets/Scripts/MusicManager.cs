using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using System.Collections;

[DisallowMultipleComponent]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("(Optional) Mixer routing")]
    public AudioMixer mixer;
    public AudioMixerGroup musicGroup;

    [Header("Behaviour")]
    [SerializeField] private float defaultFade = 0.75f;
    [SerializeField] private bool  persistAcrossScenes = true;
    [Tooltip("If a scene has no configured track, fade out whatever was playing (e.g., map music).")]
    [SerializeField] private bool fadeOutOnUnknownScene = true;

    [System.Serializable]
    public class SceneTrack
    {
        [Tooltip("Exact scene name as it appears in Build Profiles.")]
        public string sceneName;
        public AudioClip clip;
        [Range(0f,1f)] public float volume = 1f;
        public bool loop = true;
    }

    [Header("Per-scene music")]
    public SceneTrack[] sceneTracks;

    AudioSource a, b;        // crossfade sources
    AudioSource active, idle;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (persistAcrossScenes) DontDestroyOnLoad(gameObject);

        a = CreateSource("Music_A");
        b = CreateSource("Music_B");
        active = a; idle = b;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    AudioSource CreateSource(string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = true;
        src.spatialBlend = 0f; // 2D
        if (musicGroup) src.outputAudioMixerGroup = musicGroup;
        return src;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var st = FindSceneTrack(scene.name);
        if (st != null && st.clip != null)
        {
            Debug.Log($"[MusicManager] Scene '{scene.name}' → play '{st.clip.name}'");
            Play(st.clip, st.loop, st.volume, defaultFade);
        }
        else
        {
            if (fadeOutOnUnknownScene)
            {
                Debug.Log($"[MusicManager] Scene '{scene.name}' has no configured track → fading out.");
                Stop(defaultFade);
            }
            else
            {
                Debug.Log($"[MusicManager] Scene '{scene.name}' has no configured track → leaving current music.");
            }
        }
    }

    SceneTrack FindSceneTrack(string sceneName)
    {
        if (sceneTracks == null) return null;
        for (int i = 0; i < sceneTracks.Length; i++)
        {
            var st = sceneTracks[i];
            if (st == null || string.IsNullOrEmpty(st.sceneName)) continue;
            if (string.Equals(st.sceneName.Trim(), sceneName.Trim(), System.StringComparison.OrdinalIgnoreCase))
                return st;
        }
        return null;
    }

    // -------- Public API --------
    public void Play(AudioClip clip, bool loop = true, float volume = 1f, float fade = -1f)
    {
        if (clip == null) { Debug.LogWarning("[MusicManager] Play called with NULL clip"); return; }

        // Already playing this clip? Just set params.
        if (active.clip == clip && active.isPlaying)
        {
            active.loop = loop;
            active.volume = volume;
            return;
        }

        idle.clip = clip;
        idle.loop = loop;
        idle.volume = 0f;
        idle.time = 0f;
        idle.Play();

        float dur = (fade >= 0f) ? fade : defaultFade;
        StopAllCoroutines();
        StartCoroutine(Crossfade(active, idle, volume, dur));

        // swap roles
        var tmp = active; active = idle; idle = tmp;
    }

    public void Stop(float fade = -1f)
    {
        float dur = (fade >= 0f) ? fade : defaultFade;
        StopAllCoroutines();
        StartCoroutine(FadeOutThenStop(active, dur));
    }

    public void Duck(float to = 0.25f, float fade = 0.25f) => FadeTo(to, fade);
    public void Unduck(float fade = 0.4f) => FadeTo(1f, fade);

    public void FadeTo(float target, float fade = -1f)
    {
        float dur = (fade >= 0f) ? fade : defaultFade;
        StopAllCoroutines();
        StartCoroutine(Fade(active, target, dur));
    }

    // -------- Fades --------
    IEnumerator Crossfade(AudioSource from, AudioSource to, float toVol, float dur)
    {
        float t = 0f;
        float from0 = from.isPlaying ? from.volume : 0f;
        float to0   = to.volume;

        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = dur > 0f ? t / dur : 1f;
            if (from.isPlaying) from.volume = Mathf.Lerp(from0, 0f, k);
            to.volume = Mathf.Lerp(to0, toVol, k);
            yield return null;
        }
        if (from.isPlaying) { from.Stop(); from.volume = 0f; }
        to.volume = toVol;
    }

    IEnumerator FadeOutThenStop(AudioSource src, float dur)
    {
        yield return Fade(src, 0f, dur);
        src.Stop();
    }

    IEnumerator Fade(AudioSource src, float toVol, float dur)
    {
        if (src == null) yield break;
        float t = 0f;
        float v0 = src.volume;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = dur > 0f ? t/dur : 1f;
            src.volume = Mathf.Lerp(v0, toVol, k);
            yield return null;
        }
        src.volume = toVol;
    }
}
