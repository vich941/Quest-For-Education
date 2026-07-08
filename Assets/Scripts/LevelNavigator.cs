using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelNavigator : MonoBehaviour
{
    [Header("Navigation")]
    [Tooltip("EXACT Intro scene NAME (not a path). Example: SampleScene")]
    [SerializeField] private string mapSceneName = "SampleScene";

    [Tooltip("Optional explicit level order. If empty, build settings order is used.")]
    [SerializeField] private string[] levelOrder;

    [Tooltip("If true and you're on the last level, Next wraps to the first level instead of going to the map.")]
    [SerializeField] private bool loopAtEnd = false;

    [Header("Optional UI")]
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonLabel;
    [SerializeField] private string nextLabel = "Next Level";
    [SerializeField] private string lastLabel = "Back to Map";

    [Header("Optional Fade Loader")]
    [SerializeField] private SceneLoader sceneLoader;

    void Awake()
    {
        if (nextButton == null) nextButton = GetComponentInChildren<Button>(true);
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextLevel);
        }
    }

    void Start() => UpdateNextButtonLabel();

    // -------- Public Button Hooks --------
    public void OnNextLevel()
    {
        bool isLast;
        string next = GetNextSceneName(out isLast);

        if (string.IsNullOrEmpty(next))
        {
            OnBackToMap();
            return;
        }
        Load(next);
    }

    public void OnRestartLevel() => Load(SceneManager.GetActiveScene().name);

    public void OnBackToMap()
    {
        // Tell the Intro scene to show the MAP directly (skip menu & video)
        ReturnToMapSignal.mode = ReturnToMapSignal.Mode.ShowMapDirect;

        string intro = NormalizeSceneName(mapSceneName);
        if (!string.IsNullOrEmpty(intro)) Load(intro);
        else Debug.LogWarning("[LevelNavigator] mapSceneName is empty.");
    }

    // -------- Internals --------
    private void Load(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("[LevelNavigator] Load called with empty scene name.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"[LevelNavigator] Scene \"{sceneName}\" cannot be loaded.\n" +
                "• Add it to File → Build Profiles… → Scene List (checked).\n" +
                "• Ensure the NAME matches exactly (case/spacing).\n"
            );
            return;
        }

        if (sceneLoader != null) sceneLoader.LoadScene(sceneName);
        else SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    private string GetNextSceneName(out bool isLast)
    {
        isLast = false;
        string current = SceneManager.GetActiveScene().name;

        if (levelOrder != null && levelOrder.Length > 0)
        {
            int idx = System.Array.IndexOf(levelOrder, current);
            if (idx >= 0)
            {
                if (idx + 1 < levelOrder.Length) return levelOrder[idx + 1];
                isLast = true;
                return loopAtEnd ? levelOrder[0] : NormalizeSceneName(mapSceneName);
            }
            else
            {
                Debug.LogWarning($"[LevelNavigator] Current scene \"{current}\" not in levelOrder; falling back to Build index.");
            }
        }

        int ci = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = ci + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(nextIndex);
            return System.IO.Path.GetFileNameWithoutExtension(path);
        }
        isLast = true;
        return loopAtEnd ? GetFirstLevelNameFromBuildOrList() : NormalizeSceneName(mapSceneName);
    }

    private string GetFirstLevelNameFromBuildOrList()
    {
        if (levelOrder != null && levelOrder.Length > 0) return levelOrder[0];
        string path0 = SceneUtility.GetScenePathByBuildIndex(0);
        return System.IO.Path.GetFileNameWithoutExtension(path0);
    }

    private void UpdateNextButtonLabel()
    {
        if (nextButtonLabel == null) return;
        bool isLast; GetNextSceneName(out isLast);
        nextButtonLabel.text = (isLast && !loopAtEnd) ? lastLabel : nextLabel;
    }

    private string NormalizeSceneName(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        if (s.Contains("/")) s = System.IO.Path.GetFileNameWithoutExtension(s);
        return s;
    }
}
