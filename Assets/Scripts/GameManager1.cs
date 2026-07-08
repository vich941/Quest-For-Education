using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class GameManager1 : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private DialogueManager1 dialogueManager;
    [SerializeField] private PuzzleManager puzzleManager;

    [Header("Game Panels")]
    [SerializeField] private GameObject introPanel;       // Contains dialogue elements
    [SerializeField] private GameObject puzzlePanel;      // Contains puzzle elements
    [SerializeField] private GameObject completionPanel;  // Shows when puzzle is complete

    [Header("Backgrounds")]
    [Tooltip("UI GameObject (e.g. Image) used as the intro background")]
    [SerializeField] private GameObject introBackground;
    [Tooltip("UI GameObject (e.g. Image) used as the puzzle background")]
    [SerializeField] private GameObject puzzleBackground;
    [SerializeField] private float backgroundFadeDuration = 0.25f;

    [Header("UI Buttons")]
    [SerializeField] private Button restartButton;        // Button to restart game
    [SerializeField] private Button nextLevelButton;      // Button for next level

    [Header("Game State")]
    [SerializeField] private bool isPuzzleActive = false;
    [SerializeField] private bool isPuzzleComplete = false;

    private bool isInitialized = false;

    void Awake()
    {
        ValidateReferences();
        EnsureCanvasGroup(introBackground);
        EnsureCanvasGroup(puzzleBackground);
    }

    void Start()
    {
        // EventSystem sanity check
        var systems = FindObjectsOfType<EventSystem>();
        if (systems.Length == 0) Debug.LogError("No EventSystem in scene – UI interactions will not work.");
        else if (systems.Length > 1) Debug.LogWarning($"Multiple EventSystems detected ({systems.Length}). This can cause erratic UI input.");

        if (!isInitialized)
        {
            InitializeGame();
        }
    }

    void OnDisable()
    {
        if (restartButton != null) restartButton.onClick.RemoveAllListeners();
        if (nextLevelButton != null) nextLevelButton.onClick.RemoveAllListeners();
    }

    private void InitializeGame()
    {
        Debug.Log("=== GameManager1: Initializing Game ===");

        ShowIntroScene();
        SetupButtons();

        isInitialized = true;
        Debug.Log("=== GameManager1: Game Initialization Complete ===");
    }

    private void ValidateReferences()
    {
        bool allValid = true;

        if (dialogueManager == null)
        {
            dialogueManager = FindObjectOfType<DialogueManager1>();
            if (dialogueManager == null)
            {
                Debug.LogWarning("GameManager1: DialogueManager1 not found in scene!");
                allValid = false;
            }
            else
            {
                Debug.Log("GameManager1: DialogueManager1 found automatically.");
                dialogueManager.gm = this;
            }
        }
        else
        {
            dialogueManager.gm = this;
        }

        if (puzzleManager == null)
        {
            puzzleManager = FindObjectOfType<PuzzleManager>();
            if (puzzleManager == null)
            {
                Debug.LogWarning("GameManager1: PuzzleManager not found in scene!");
                allValid = false;
            }
            else
            {
                Debug.Log("GameManager1: PuzzleManager found automatically.");
                puzzleManager.SetGameManagerReference(this);
            }
        }
        else
        {
            puzzleManager.SetGameManagerReference(this);
        }

        if (introPanel == null)
        {
            Debug.LogWarning("GameManager1: Intro Panel not assigned!");
            allValid = false;
        }

        if (puzzlePanel == null)
        {
            Debug.LogWarning("GameManager1: Puzzle Panel not assigned!");
            allValid = false;
        }

        if (completionPanel == null)
        {
            Debug.Log("GameManager1: Completion Panel not assigned (optional).");
        }

        if (!allValid)
        {
            Debug.LogWarning("GameManager1: Some critical references missing. Assign them in the Inspector or ensure objects exist in scene.");
        }
    }

    private void SetupButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
            Debug.Log("GameManager1: Restart button configured.");
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(LoadNextLevel);
            Debug.Log("GameManager1: Next level button configured.");
        }
    }

    public void StartPuzzle()
    {
        Debug.Log("=== GameManager1: Starting Puzzle Phase ===");

        if (puzzleManager == null)
        {
            Debug.LogWarning("GameManager1: Cannot start puzzle - PuzzleManager is null! Trying to find one...");
            puzzleManager = FindObjectOfType<PuzzleManager>();
            if (puzzleManager == null)
            {
                Debug.LogError("GameManager1: No PuzzleManager found. Aborting StartPuzzle.");
                return;
            }
            else
            {
                puzzleManager.SetGameManagerReference(this);
            }
        }

        puzzleManager.InitializePuzzle(true);
        StartCoroutine(TransitionToPuzzle());
    }

    private IEnumerator TransitionToPuzzle()
    {
        yield return null; // let UI update after Play click

        ShowPuzzleScene();

        if (puzzleBackground != null)
        {
            puzzleBackground.SetActive(true);
            BringPuzzleBgToFront();
        }

        if (backgroundFadeDuration <= 0f)
        {
            if (introBackground != null) introBackground.SetActive(false);
            if (puzzleBackground != null) puzzleBackground.SetActive(true);
        }
        else
        {
            if (introBackground != null) EnsureCanvasGroup(introBackground);
            if (puzzleBackground != null) EnsureCanvasGroup(puzzleBackground);

            CanvasGroup cgFrom = introBackground != null ? introBackground.GetComponent<CanvasGroup>() : null;
            CanvasGroup cgTo = puzzleBackground != null ? puzzleBackground.GetComponent<CanvasGroup>() : null;

            if (cgTo != null) cgTo.alpha = 0f;
            if (cgFrom != null) cgFrom.alpha = 1f;

            yield return StartCoroutine(FadeSwapBackground(introBackground, puzzleBackground, backgroundFadeDuration));
        }

        if (puzzleManager != null)
        {
            puzzleManager.ValidatePuzzleSetup();
            Debug.Log("GameManager1: Puzzle ready to play!");
        }
    }

    private void BringPuzzleBgToFront()
    {
        var introCanvas = introBackground ? introBackground.GetComponent<Canvas>() : null;
        var puzzleCanvas = puzzleBackground ? puzzleBackground.GetComponent<Canvas>() : null;

        if (puzzleCanvas != null)
        {
            if (introCanvas != null)
            {
                puzzleCanvas.sortingLayerID = introCanvas.sortingLayerID;
                puzzleCanvas.sortingOrder = introCanvas.sortingOrder + 1;
            }
            else
            {
                puzzleCanvas.sortingOrder = 1;
            }
        }
    }

    public void startFunction() => StartPuzzle(); // legacy

    public void OnPuzzleCompleted()
    {
        Debug.Log("=== GameManager1: Puzzle Completed! ===");
        isPuzzleComplete = true;
        ShowCompletionScene();
    }

    public void PuzzleCompleted() => OnPuzzleCompleted(); // legacy

    private void ShowIntroScene()
    {
        Debug.Log("GameManager1: Showing intro scene");

        isPuzzleActive = false;
        isPuzzleComplete = false;

        if (introPanel != null)
        {
            introPanel.SetActive(true);
            Debug.Log("GameManager1: ✓ Intro panel activated");
        }

        if (puzzlePanel != null)
        {
            puzzlePanel.SetActive(false);
            Debug.Log("GameManager1: ✓ Puzzle panel deactivated");
        }

        if (completionPanel != null)
        {
            completionPanel.SetActive(false);
            Debug.Log("GameManager1: ✓ Completion panel deactivated");
        }

        if (introBackground != null) { EnsureCanvasGroup(introBackground); SetCanvasGroupAlphaImmediate(introBackground, 1f); introBackground.SetActive(true); }
        if (puzzleBackground != null) { EnsureCanvasGroup(puzzleBackground); SetCanvasGroupAlphaImmediate(puzzleBackground, 0f); puzzleBackground.SetActive(false); }
    }

    private void ShowPuzzleScene()
    {
        Debug.Log("GameManager1: Showing puzzle scene");

        isPuzzleActive = true;

        if (introPanel != null)
        {
            introPanel.SetActive(false);
            Debug.Log("GameManager1: ✓ Intro panel deactivated");
        }

        if (puzzlePanel == null)
        {
            Debug.LogError("GameManager1: Cannot show puzzle - puzzlePanel not assigned!");
            return;
        }

        puzzlePanel.SetActive(true);
        Debug.Log("GameManager1: ✓ Puzzle panel activated");
        Canvas.ForceUpdateCanvases();

        if (completionPanel != null) completionPanel.SetActive(false);

        if (puzzleBackground != null) puzzleBackground.SetActive(true);
    }

    private void ShowCompletionScene()
    {
        Debug.Log("GameManager1: Showing completion scene");

        isPuzzleActive = false;

        if (introPanel != null) introPanel.SetActive(false);
        if (puzzlePanel != null) puzzlePanel.SetActive(false);

        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
            Debug.Log("GameManager1: ✓ Completion panel activated");
        }
        else
        {
            Debug.LogWarning("GameManager1: No completion panel - showing debug message");
            Debug.Log("🎉 PUZZLE COMPLETED! 🎉");
        }
    }

    public void RestartGame()
    {
        Debug.Log("=== GameManager1: Restarting Game ===");

        if (puzzleManager != null)
        {
            puzzleManager.ResetPuzzle();
            Debug.Log("GameManager1: ✓ Puzzle reset");
        }

        if (dialogueManager != null)
        {
            dialogueManager.ResetDialogue();
            Debug.Log("GameManager1: ✓ Dialogue reset");
        }

        isPuzzleActive = false;
        isPuzzleComplete = false;

        ShowIntroScene();

        Debug.Log("=== GameManager1: Game Restart Complete ===");
    }

    public void LoadNextLevel()
    {
        Debug.Log("GameManager1: Loading next level");
        // Implement level loading logic here
        RestartGame();
    }

    public bool IsPuzzleActive() => isPuzzleActive;
    public bool IsPuzzleComplete() => isPuzzleComplete;
    public bool IsDialogueComplete() => dialogueManager != null ? dialogueManager.IsDialogueComplete() : true;
    public DialogueManager1 GetDialogueManager() => dialogueManager;
    public PuzzleManager GetPuzzleManager() => puzzleManager;

    [ContextMenu("Force Start Puzzle")]
    public void ForceStartPuzzle()
    {
        Debug.Log("GameManager1: Force starting puzzle");

        if (dialogueManager != null)
        {
            dialogueManager.SkipToEnd();
        }

        StartPuzzle();
    }

    [ContextMenu("Force Complete Puzzle")]
    public void ForceCompletePuzzle()
    {
        Debug.Log("GameManager1: Force completing puzzle");
        OnPuzzleCompleted();
    }

    [ContextMenu("Validate All References")]
    public void ValidateAllReferences() => ValidateReferences();

    // ---------- Background helper utilities ----------

    private void EnsureCanvasGroup(GameObject go)
    {
        if (go == null) return;
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
    }

    private void SetCanvasGroupAlphaImmediate(GameObject go, float alpha)
    {
        if (go == null) return;
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        cg.alpha = alpha;
    }

    private IEnumerator FadeSwapBackground(GameObject from, GameObject to, float duration)
    {
        if (from == null && to == null) yield break;

        if (from != null) EnsureCanvasGroup(from);
        if (to != null) EnsureCanvasGroup(to);

        CanvasGroup cgFrom = from != null ? from.GetComponent<CanvasGroup>() : null;
        CanvasGroup cgTo = to != null ? to.GetComponent<CanvasGroup>() : null;

        if (to != null)
        {
            to.SetActive(true);
            if (cgTo != null) cgTo.alpha = 0f;
        }

        if (cgFrom != null && cgTo != null)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float t = elapsed / duration;
                cgFrom.alpha = Mathf.Lerp(1f, 0f, t);
                cgTo.alpha = Mathf.Lerp(0f, 1f, t);
                elapsed += Time.deltaTime;
                yield return null;
            }
            cgFrom.alpha = 0f;
            cgTo.alpha = 1f;
        }
        else
        {
            yield return null;
            if (cgFrom != null) cgFrom.alpha = 0f;
            if (cgTo != null) cgTo.alpha = 1f;
        }

        if (from != null) from.SetActive(false);
    }
}
