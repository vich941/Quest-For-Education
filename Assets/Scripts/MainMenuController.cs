using UnityEngine;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;   // visible on normal boot
    [SerializeField] private GameObject mapPanel;        // map with hotspots
    [SerializeField] private GameObject videoPanel;      // the video container (to hide if needed)

    [Header("Controllers")]
    [SerializeField] private IntroVideoController introVideo; // optional, used for normal Start flow

    [Header("Optional")]
    [SerializeField] private UIFader fader;              // optional screen fade
    [SerializeField] private SceneLoader sceneLoader;    // optional (for Quit button)

    [Header("Music (optional)")]
    [SerializeField] private AudioClip mapMusicClip;     // e.g., Birthday Cake

    private bool isFlowRunning;

    void Start()
    {
        // Handle return intents
        if (ReturnToMapSignal.mode == ReturnToMapSignal.Mode.ShowMapDirect)
        {
            ReturnToMapSignal.Reset();

            // Hide menu & video, show map immediately
            if (mainMenuPanel) mainMenuPanel.SetActive(false);
            if (videoPanel)    videoPanel.SetActive(false);
            if (mapPanel)      mapPanel.SetActive(true);

            // Start map music
            if (mapMusicClip) MusicManager.Instance?.Play(mapMusicClip, true, 1f, 0.6f);
            return;
        }
        else if (ReturnToMapSignal.mode == ReturnToMapSignal.Mode.PlayVideoThenMap)
        {
            ReturnToMapSignal.Reset();
            StartCoroutine(AutoRunToMapFlow());
            return;
        }

        // Normal boot: show main menu
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
        if (mapPanel)      mapPanel.SetActive(false);
        if (introVideo)    introVideo.HideVideoPanelImmediate();
    }

    // ---------- UI BUTTONS ----------
    public void OnStartGame()
    {
        if (!isActiveAndEnabled || isFlowRunning) return;
        StartCoroutine(StartGameFlow());
    }

    public void OnOpenSettings() => Debug.Log("Open settings UI here.");

    public void OnQuit()
    {
        if (sceneLoader != null) sceneLoader.QuitGame();
        else
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    public void OnSkipVideo() => introVideo?.Skip();

    // ---------- FLOWS ----------
    private IEnumerator StartGameFlow()
    {
        isFlowRunning = true;

        if (fader) yield return fader.FadeOut();

        if (mainMenuPanel) mainMenuPanel.SetActive(false);

        if (introVideo != null)
        {
            yield return introVideo.PlayIntro(); // video plays → map shows
        }
        else
        {
            if (mapPanel) mapPanel.SetActive(true);
        }

        if (fader) yield return fader.FadeIn();
        isFlowRunning = false;
    }

    private IEnumerator AutoRunToMapFlow()
    {
        isFlowRunning = true;

        if (fader) yield return fader.FadeOut();

        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (videoPanel)    videoPanel.SetActive(false);
        if (mapPanel)      mapPanel.SetActive(true);

        if (mapMusicClip) MusicManager.Instance?.Play(mapMusicClip, true, 1f, 0.6f);

        if (fader) yield return fader.FadeIn();
        isFlowRunning = false;
    }
}
