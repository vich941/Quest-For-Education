using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem; // New Input System
#endif

public class IntroVideoController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject videoPanel;   // container holding the RawImage
    [SerializeField] private GameObject mapPanel;     // map to show after video/skip

    [Header("Video Components")]
    [SerializeField] private VideoPlayer videoPlayer; // REQUIRED
    [SerializeField] private RawImage   videoOutput;  // REQUIRED (RawImage to display video)
    [SerializeField] private VideoClip  videoClip;    // optional (else assign on VideoPlayer)

    [Header("Playback")]
    [Tooltip("Use UnscaledGameTime to ignore Time.timeScale (recommended).")]
    [SerializeField] private bool useUnscaledTime = true;
    [SerializeField] private bool loop = false;

    [Header("Skip / Input")]
    [SerializeField] private bool allowSkipWithAnyKey = true;
    [SerializeField] private KeyCode skipKey = KeyCode.Space;
    [SerializeField] private float skipArmingDelay = 0.6f;

    [Header("Flow")]
    [SerializeField] private bool showMapAfter = true;               // <— Option B toggle
    public  bool ShowMapAfter { get => showMapAfter; set => showMapAfter = value; }

    [Header("Music Hooks (optional)")]
    [Tooltip("Plays while the intro video runs (e.g., Island Cove).")]
    [SerializeField] private AudioClip introMusic;
    [Tooltip("Plays when the map is shown (e.g., Birthday Cake).")]
    [SerializeField] private AudioClip mapMusic;
    [SerializeField] private float musicFade = 0.6f;

    [Header("Letterbox Fit")]
    [Tooltip("If true, fit inside container (letterbox). If false, cover/crop to fill.")]
    [SerializeField] private bool fitInside = true;
    [Tooltip("Leave empty to use the RawImage's parent RectTransform.")]
    [SerializeField] private RectTransform fitContainer;

    // runtime
    private bool   flowActive;
    private int    lastScreenW, lastScreenH, lastVideoW, lastVideoH;
    private Vector2 lastContSize;

    void OnValidate()
    {
        if (!videoPlayer) videoPlayer = GetComponentInChildren<VideoPlayer>(true);
        if (!videoOutput && videoPanel) videoOutput = videoPanel.GetComponentInChildren<RawImage>(true);
        if (!fitContainer && videoOutput) fitContainer = videoOutput.transform.parent as RectTransform;
    }

    void Awake()
    {
        if (!videoPlayer || !videoOutput)
        {
            Debug.LogError("[IntroVideoController] Assign VideoPlayer + RawImage in Inspector.");
            return;
        }

        videoPlayer.errorReceived    -= OnVideoError;
        videoPlayer.errorReceived    += OnVideoError;
        videoPlayer.loopPointReached -= OnVideoFinished;
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.prepareCompleted -= OnPrepared;
        videoPlayer.prepareCompleted += OnPrepared;
    }

    void OnDisable()
    {
        if (videoPlayer == null) return;
        videoPlayer.errorReceived    -= OnVideoError;
        videoPlayer.loopPointReached -= OnVideoFinished;
        videoPlayer.prepareCompleted -= OnPrepared;
    }

    /// <summary>Called by MainMenuController. Yields until the video flow ends.</summary>
    public IEnumerator PlayIntro()
    {
        if (flowActive) yield break;
        flowActive = true;

        if (mapPanel) mapPanel.SetActive(false);
        if (!videoPanel || !videoOutput || !videoPlayer)
        {
            Debug.LogError("[IntroVideoController] Missing references.");
            EndFlow(goToMap: true);
            yield break;
        }

        videoPanel.SetActive(true);
        PrimeRawImage();

        // Video setup (API Only is robust to res/fullscreen changes)
        videoPlayer.renderMode    = VideoRenderMode.APIOnly;
        videoPlayer.targetTexture = null;
        videoPlayer.targetCamera  = null;
        if (videoClip) videoPlayer.clip = videoClip;

        videoPlayer.timeUpdateMode = useUnscaledTime ? VideoTimeUpdateMode.UnscaledGameTime
                                                     : VideoTimeUpdateMode.GameTime;
        videoPlayer.playbackSpeed  = 1f;
        videoPlayer.isLooping      = loop;
        videoPlayer.skipOnDrop     = true;

        // Prepare
        videoPlayer.Prepare();
        float timeout = Time.realtimeSinceStartup + 6f;
        while (!videoPlayer.isPrepared)
        {
            if (Time.realtimeSinceStartup > timeout)
            {
                Debug.LogError("[IntroVideoController] Prepare() timed out.");
                EndFlow(goToMap: true);
                yield break;
            }
            yield return null;
        }

        // Bind texture & fit once
        BindAndFit(force: true);

        // MUSIC: start intro track (Island Cove)
        if (introMusic) MusicManager.Instance?.Play(introMusic, loop: true, volume: 1f, fade: musicFade);

        // Play
        videoPlayer.Play();

        // Verify frames advancing
        long f0 = videoPlayer.frame;
        yield return new WaitForSecondsRealtime(0.5f);
        if (!videoPlayer.isPlaying || videoPlayer.frame <= f0)
        {
            // retry once
            videoPlayer.Stop();
            videoPlayer.frame = 0;
            videoPlayer.Prepare();
            while (!videoPlayer.isPrepared) yield return null;
            BindAndFit(force: true);
            videoPlayer.Play();

            f0 = videoPlayer.frame;
            yield return new WaitForSecondsRealtime(0.4f);
            if (!videoPlayer.isPlaying || videoPlayer.frame <= f0)
            {
                Debug.LogError("[IntroVideoController] Not advancing; skipping to map.");
                EndFlow(goToMap: true);
                yield break;
            }
        }

        // Loop: resize + skip handling
        float armedAt = Time.unscaledTime + skipArmingDelay;
        CacheSizes();

        while (videoPlayer && videoPlayer.isPlaying)
        {
            if (SizesChanged() || videoOutput.texture == null)
                BindAndFit(force: false);

            bool skip = false;
            if (Time.unscaledTime >= armedAt)
                skip = allowSkipWithAnyKey ? WasAnyKeyPressedThisFrame()
                                           : WasSkipKeyPressedThisFrame(skipKey);

            if (skip)
            {
                Skip();
                break;
            }

            yield return null;
        }

        // If it ended naturally, EndFlow is called by OnVideoFinished.
        while (flowActive) yield return null;
    }

    public void Skip()
    {
        if (videoPlayer && videoPlayer.isPlaying) videoPlayer.Stop();
        EndFlow(goToMap: true);
    }

    public void HideVideoPanelImmediate()
    {
        if (videoPanel) videoPanel.SetActive(false);
    }

    // -------- internals --------

    private void OnPrepared(VideoPlayer vp) => BindAndFit(force: true);

    private void OnVideoFinished(VideoPlayer vp) => EndFlow(goToMap: true);

    private void OnVideoError(VideoPlayer vp, string msg)
    {
        Debug.LogError("[IntroVideoController] Video error: " + msg);
        EndFlow(goToMap: true);
    }

    private void EndFlow(bool goToMap)
    {
        // Switch to map music (Birthday Cake) when map appears
        if (mapMusic && showMapAfter)
            MusicManager.Instance?.Play(mapMusic, loop: true, volume: 1f, fade: musicFade);

        if (videoPanel) videoPanel.SetActive(false);
        if (goToMap && showMapAfter && mapPanel) mapPanel.SetActive(true);

        flowActive = false;
    }

    private void PrimeRawImage()
    {
        var rt = videoOutput.rectTransform;

        // Disable layout components that could fight our sizing
        var csf = videoOutput.GetComponent<ContentSizeFitter>(); if (csf) csf.enabled = false;
        var hg  = videoOutput.GetComponent<HorizontalLayoutGroup>(); if (hg) hg.enabled = false;
        var vg  = videoOutput.GetComponent<VerticalLayoutGroup>(); if (vg) vg.enabled = false;
        var le  = videoOutput.GetComponent<LayoutElement>(); if (le) le.ignoreLayout = true;

        // Center anchoring; manual sizeDelta
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot     = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;

        videoOutput.uvRect = new Rect(0, 0, 1, 1);
        if (!fitContainer) fitContainer = rt.parent as RectTransform;
    }

    private void BindAndFit(bool force)
    {
        if (!videoPlayer || !videoOutput) return;

        // API Only: playable texture is on videoPlayer.texture
        var tex = videoPlayer.texture;
        if (tex != null && (force || videoOutput.texture != tex))
            videoOutput.texture = tex;

        FitToContainer(force);
        CacheSizes();
    }

    private void FitToContainer(bool force)
    {
        if (!fitContainer || !videoOutput) return;

        // Resolve video size
        int vw = Mathf.Max(1, (int)videoPlayer.width);
        int vh = Mathf.Max(1, (int)videoPlayer.height);

        if ((vw <= 1 || vh <= 1) && videoPlayer.texture != null)
        {
            vw = Mathf.Max(vw, videoPlayer.texture.width);
            vh = Mathf.Max(vh, videoPlayer.texture.height);
        }
        if (vw <= 1 || vh <= 1) { vw = 1920; vh = 1080; } // reasonable fallback

        // Container size
        var r = fitContainer.rect;
        float cw = Mathf.Max(1f, r.width);
        float ch = Mathf.Max(1f, r.height);

        // Letterbox (fit) or cover (crop)
        float scale = fitInside ? Mathf.Min(cw / vw, ch / vh) : Mathf.Max(cw / vw, ch / vh);
        float w = vw * scale;
        float h = vh * scale;

        var rt = videoOutput.rectTransform;
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;

        if (videoOutput.uvRect != new Rect(0, 0, 1, 1))
            videoOutput.uvRect = new Rect(0, 0, 1, 1);
    }

    private void CacheSizes()
    {
        lastScreenW = Screen.width;  lastScreenH = Screen.height;
        lastVideoW  = Mathf.Max(1, (int)videoPlayer.width);
        lastVideoH  = Mathf.Max(1, (int)videoPlayer.height);
        if (fitContainer) lastContSize = fitContainer.rect.size;
    }

    private bool SizesChanged()
    {
        if (Screen.width != lastScreenW || Screen.height != lastScreenH) return true;
        if ((int)videoPlayer.width != lastVideoW || (int)videoPlayer.height != lastVideoH) return true;
        if (fitContainer && fitContainer.rect.size != lastContSize) return true;
        return false;
    }

    // -------- Input helpers (both backends) --------
    private bool WasAnyKeyPressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
        if (Mouse.current != null &&
            (Mouse.current.leftButton.wasPressedThisFrame ||
             Mouse.current.rightButton.wasPressedThisFrame ||
             Mouse.current.middleButton.wasPressedThisFrame)) return true;
        return false;
#else
        return Input.anyKeyDown;
#endif
    }

    private bool WasSkipKeyPressedThisFrame(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        if (Keyboard.current == null) return false;
        switch (key)
        {
            case KeyCode.Space:        return Keyboard.current.spaceKey.wasPressedThisFrame;
            case KeyCode.Escape:       return Keyboard.current.escapeKey.wasPressedThisFrame;
            case KeyCode.Return:
            case KeyCode.KeypadEnter:  return Keyboard.current.enterKey.wasPressedThisFrame;
            default:                   return false;
        }
#else
        return Input.GetKeyDown(key);
#endif
    }
}
