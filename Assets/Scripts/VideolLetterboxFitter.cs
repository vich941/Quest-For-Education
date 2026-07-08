using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[DisallowMultipleComponent]
public class VideoLetterboxFitter : MonoBehaviour
{
    [Header("Assign")]
    public VideoPlayer videoPlayer;           // the same VideoPlayer you use to play
    public RectTransform target;              // the RawImage's RectTransform
    public RectTransform container;           // the panel to fit inside (defaults to target.parent)

    [Tooltip("Re-fit every frame (safe). Turn off later if you want only on changes.")]
    public bool continuous = true;

    int lastVidW, lastVidH;
    Vector2 lastContSize;

    void Reset()
    {
        target = GetComponent<RectTransform>();
        container = target ? target.parent as RectTransform : null;
        videoPlayer = GetComponentInParent<VideoPlayer>();
    }

    void Awake()
    {
        if (!target) target = GetComponent<RectTransform>();
        if (!container && target) container = target.parent as RectTransform;
        if (!videoPlayer) videoPlayer = GetComponentInParent<VideoPlayer>();
    }

    void OnEnable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnPrepared;
            videoPlayer.prepareCompleted += OnPrepared;
        }
        Fit(true);
    }

    void OnDisable()
    {
        if (videoPlayer != null)
            videoPlayer.prepareCompleted -= OnPrepared;
    }

    void Update()
    {
        if (!continuous) return;
        Fit(false);
    }

    void OnPrepared(VideoPlayer vp) => Fit(true);

    void Fit(bool force)
    {
        if (videoPlayer == null || target == null || container == null) return;

        int vw = Mathf.Max(1, (int)videoPlayer.width);
        int vh = Mathf.Max(1, (int)videoPlayer.height);
        var rect = container.rect;
        float cw = Mathf.Max(1f, rect.width);
        float ch = Mathf.Max(1f, rect.height);

        if (!force &&
            vw == lastVidW && vh == lastVidH &&
            Mathf.Approximately(cw, lastContSize.x) &&
            Mathf.Approximately(ch, lastContSize.y))
            return;

        // compute letterbox size
        float scale = Mathf.Min(cw / vw, ch / vh);
        float w = vw * scale;
        float h = vh * scale;

        // center inside container
        target.anchorMin = target.anchorMax = new Vector2(0.5f, 0.5f);
        target.pivot = new Vector2(0.5f, 0.5f);
        target.sizeDelta = new Vector2(w, h);
        target.anchoredPosition = Vector2.zero;
        target.localScale = Vector3.one;

        // ensure full UV (no crop)
        var raw = target.GetComponent<RawImage>();
        if (raw) raw.uvRect = new Rect(0, 0, 1, 1);

        lastVidW = vw; lastVidH = vh;
        lastContSize = new Vector2(cw, ch);
    }
}
