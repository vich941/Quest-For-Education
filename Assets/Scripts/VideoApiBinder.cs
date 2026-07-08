using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoApiBinder : MonoBehaviour
{
    [Header("Assign these")]
    public VideoPlayer videoPlayer;   // the same VideoPlayer you're using
    public RawImage   rawImage;       // the RawImage that displays the video
    
    // Optional: rebinding guard against thrash
    private int lastW, lastH;

    void OnEnable()
    {
        if (videoPlayer == null || rawImage == null)
        {
            Debug.LogError("[VideoApiBinder] Assign videoPlayer and rawImage.");
            enabled = false;
            return;
        }

        // Bind whenever the player is prepared
        videoPlayer.prepareCompleted -= OnPrepared;
        videoPlayer.prepareCompleted += OnPrepared;

        // First bind now (if texture already exists)
        Rebind(force:true);
    }

    void OnDisable()
    {
        if (videoPlayer != null)
            videoPlayer.prepareCompleted -= OnPrepared;
    }

    void Update()
    {
        // Rebind when window size changes (fullscreen / resize)
        if (Screen.width != lastW || Screen.height != lastH)
            Rebind();
    }

    private void OnPrepared(VideoPlayer vp) => Rebind(force:true);

    private void Rebind(bool force = false)
    {
        var tex = videoPlayer.texture; // API Only exposes the playable texture here
        if (tex != null && (force || rawImage.texture != tex))
            rawImage.texture = tex;

        lastW = Screen.width;
        lastH = Screen.height;
    }
}
