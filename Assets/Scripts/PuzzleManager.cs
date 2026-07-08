using UnityEngine;
using System.Collections;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Configuration")]
    [SerializeField] private PuzzlePiece[] puzzlePieces = new PuzzlePiece[6];

    [Header("Manager Reference")]
    [SerializeField] private GameManager1 gameManager;

    [Header("Audio Feedback")]
    [SerializeField] private AudioClip snapSound;
    [SerializeField] private AudioClip completionSound;
    [SerializeField] private AudioSource audioSource;

    [Header("Visual Feedback")]
    [SerializeField] private GameObject completionEffect;

    [Header("Puzzle State")]
    [SerializeField] private int piecesSnapped = 0;
    [SerializeField] private bool isPuzzleComplete = false;

    [Header("Initialization")]
    [Tooltip("If true, puzzle will initialize automatically on Start(). If false, call InitializePuzzle() manually (recommended for intro + Play flow).")]
    [SerializeField] private bool initializeOnStart = false;

    private Vector2[] originalPositions;
    private bool isInitialized = false;

    void Awake()
    {
        SetupAudioSource();
        FindGameManager();
    }

    void Start()
    {
        if (initializeOnStart)
        {
            InitializePuzzle();
        }
    }

    void OnEnable()
    {
        // Always re-validate and cache positions on enable
        StartCoroutine(DelayedSetup());
    }

    private IEnumerator DelayedSetup()
    {
        yield return null; // allow UI to settle

        ValidateAndSetupPuzzlePieces();
        StoreOriginalPositions();
    }

    public void InitializePuzzle(bool force = false)
    {
        if (isInitialized && !force)
        {
            Debug.Log("PuzzleManager: Already initialized, skipping.");
            return;
        }

        if (force && isInitialized)
        {
            Debug.Log("PuzzleManager: Forced re-initialization requested -> resetting first.");
            ResetPuzzle();
        }

        Debug.Log("=== PuzzleManager: Initializing Puzzle ===");

        FindGameManager();
        ValidateAndSetupPuzzlePieces();
        StoreOriginalPositions();
        ResetPuzzleState();

        isInitialized = true;
        Debug.Log("=== PuzzleManager: Initialization Complete ===");
    }

    private void FindGameManager()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager1>();
            if (gameManager == null)
            {
                Debug.LogWarning("PuzzleManager: GameManager1 not found!");
            }
            else
            {
                Debug.Log("PuzzleManager: GameManager1 found automatically.");
            }
        }
    }

    public void SetGameManagerReference(GameManager1 gm)
    {
        gameManager = gm;
    }

    private void SetupAudioSource()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                Debug.Log("PuzzleManager: AudioSource added.");
            }
        }

        audioSource.playOnAwake = false;
        audioSource.volume = 1.0f;
        audioSource.spatialBlend = 0f; // 2D for UI SFX
    }

    public void ValidateAndSetupPuzzlePieces()
    {
        if (puzzlePieces == null || puzzlePieces.Length == 0 || AllPiecesNull())
        {
            Debug.Log("PuzzleManager: Auto-finding puzzle pieces...");
            puzzlePieces = GetComponentsInChildren<PuzzlePiece>(true);

            if (puzzlePieces.Length == 0)
            {
                Transform puzzleParent = transform.parent;
                if (puzzleParent != null)
                {
                    puzzlePieces = puzzleParent.GetComponentsInChildren<PuzzlePiece>(true);
                }
            }
        }

        if (puzzlePieces == null || puzzlePieces.Length == 0)
        {
            Debug.LogError("PuzzleManager: No puzzle pieces found!");
            return;
        }

        int validPieces = 0;
        for (int i = 0; i < puzzlePieces.Length; i++)
        {
            if (puzzlePieces[i] != null)
            {
                validPieces++;
                puzzlePieces[i].SetPuzzleManager(this);
                Debug.Log($"PuzzleManager: Piece {i} ({puzzlePieces[i].name}) configured");
            }
        }

        Debug.Log($"PuzzleManager: {validPieces} puzzle pieces ready");
    }

    private bool AllPiecesNull()
    {
        if (puzzlePieces == null) return true;
        foreach (var piece in puzzlePieces) if (piece != null) return false;
        return true;
    }

    private void StoreOriginalPositions()
    {
        if (puzzlePieces == null) return;

        originalPositions = new Vector2[puzzlePieces.Length];

        for (int i = 0; i < puzzlePieces.Length; i++)
        {
            if (puzzlePieces[i] != null)
            {
                RectTransform rectTransform = puzzlePieces[i].GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    originalPositions[i] = rectTransform.anchoredPosition;
                }
            }
        }
    }

    public void OnPieceSnapped()
    {
        piecesSnapped++;

        Debug.Log($"PuzzleManager: Piece snapped! Progress: {piecesSnapped}/{GetValidPieceCount()}");

        if (snapSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(snapSound);
        }

        if (piecesSnapped >= GetValidPieceCount())
        {
            CompletePuzzle();
        }
    }

    public void PieceSnapped() => OnPieceSnapped(); // legacy

    private void CompletePuzzle()
    {
        if (isPuzzleComplete) return;

        Debug.Log("=== PuzzleManager: Puzzle Completed! ===");
        isPuzzleComplete = true;

        if (completionSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(completionSound);
        }

        if (completionEffect != null)
        {
            completionEffect.SetActive(true);
        }

        if (gameManager != null)
        {
            gameManager.OnPuzzleCompleted();
        }
        else
        {
            Debug.LogError("PuzzleManager: Cannot notify GameManager! Reference is null.");
        }
    }

    public void ResetPuzzle()
    {
        Debug.Log("=== PuzzleManager: Resetting Puzzle ===");

        ResetPuzzleState();

        if (completionEffect != null) completionEffect.SetActive(false);

        ResetAllPieces();

        isInitialized = false;

        Debug.Log("=== PuzzleManager: Reset Complete ===");
    }

    private void ResetPuzzleState()
    {
        piecesSnapped = 0;
        isPuzzleComplete = false;
    }

    private void ResetAllPieces()
    {
        if (puzzlePieces == null) return;

        for (int i = 0; i < puzzlePieces.Length; i++)
        {
            if (puzzlePieces[i] != null)
            {
                puzzlePieces[i].ResetPiece();

                if (originalPositions != null && i < originalPositions.Length)
                {
                    RectTransform rt = puzzlePieces[i].GetComponent<RectTransform>();
                    if (rt != null) rt.anchoredPosition = originalPositions[i];
                }
            }
        }
    }

    private int GetValidPieceCount()
    {
        int count = 0;
        if (puzzlePieces != null)
        {
            foreach (var piece in puzzlePieces) if (piece != null) count++;
        }
        return count;
    }

    public float GetCompletionPercentage()
    {
        int validCount = GetValidPieceCount();
        return validCount == 0 ? 0f : (float)piecesSnapped / validCount;
    }

    public bool IsPuzzleComplete() => isPuzzleComplete;
    public int GetSnappedPieceCount() => piecesSnapped;
    public int GetTotalPieceCount() => GetValidPieceCount();

    [ContextMenu("Complete Puzzle")]
    public void ForceCompletePuzzle()
    {
        piecesSnapped = GetValidPieceCount();
        CompletePuzzle();
    }

    [ContextMenu("Reset Puzzle")]
    public void ForceResetPuzzle() => ResetPuzzle();

    [ContextMenu("Validate Puzzle Setup")]
    public void ValidatePuzzleSetup()
    {
        Debug.Log("=== PuzzleManager: Validation Report ===");

        Debug.Log($"GameManager: {(gameManager != null ? "✓" : "✗")}");
        Debug.Log($"AudioSource: {(audioSource != null ? "✓" : "✗")}");
        Debug.Log($"Snap sound: {(snapSound != null ? "✓" : "✗")}");
        Debug.Log($"Completion sound: {(completionSound != null ? "✓" : "✗")}");
        Debug.Log($"Completion effect: {(completionEffect != null ? "✓" : "✗")}");

        int validPieces = GetValidPieceCount();
        Debug.Log($"Puzzle pieces: {validPieces}/{(puzzlePieces != null ? puzzlePieces.Length : 0)}");

        if (puzzlePieces != null)
        {
            for (int i = 0; i < puzzlePieces.Length; i++)
            {
                if (puzzlePieces[i] != null) Debug.Log($"  ✓ Piece {i}: {puzzlePieces[i].name}");
                else Debug.LogWarning($"  ✗ Piece {i}: null");
            }
        }

        Debug.Log($"Progress: {piecesSnapped}/{validPieces} pieces snapped");
        Debug.Log("=== Validation Complete ===");
    }
}
