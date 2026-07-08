using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager1 : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialogueBoxImage;
    public TMP_Text DialogueText;
    public Button nextButton;
    public Button playButton;

    [Header("Sprites & Panels")]
    public GameObject izzahSprite;

    [Header("Dialogue Lines")]
    [TextArea(3, 5)]
    public string[] dialogueLines;
    private int currentLine = 0;

    [HideInInspector] public int flagForContinue = 0;
    [HideInInspector] public GameManager1 gm;

    private bool isInitialized = false;

    void Awake()
    {
        Debug.Log("DialogueManager1: Awake() called");
    }

    void Start()
    {
        Debug.Log("=== DialogueManager1 START() Called ===");
        TryAutoFindGameManager();

        if (!isInitialized && AreReferencesValid())
        {
            InitializeDialogue();
        }
    }

    void OnEnable()
    {
        Debug.Log("DialogueManager1: OnEnable() called");
        TryAutoFindGameManager();

        if (!isInitialized && AreReferencesValid())
        {
            InitializeDialogue();
        }
    }

    void OnDisable()
    {
        // Clean up listeners to avoid duplicates on re-enable
        if (nextButton != null) nextButton.onClick.RemoveListener(DisplayNextLine);
        if (playButton != null) playButton.onClick.RemoveListener(OnPlayButtonClicked);
        isInitialized = false;
    }

    private void TryAutoFindGameManager()
    {
        if (gm == null)
        {
            gm = FindObjectOfType<GameManager1>();
            if (gm != null)
            {
                Debug.Log("DialogueManager1: GameManager1 auto-found and set.");
            }
        }
    }

    private bool AreReferencesValid()
    {
        bool valid = true;

        if (dialogueBoxImage == null)
        {
            Debug.LogWarning("DialogueManager1: dialogueBoxImage not assigned.");
            valid = false;
        }

        if (DialogueText == null)
        {
            Debug.LogWarning("DialogueManager1: DialogueText (TMP_Text) not assigned.");
            valid = false;
        }

        if (nextButton == null)
        {
            Debug.LogWarning("DialogueManager1: nextButton not assigned.");
            valid = false;
        }

        if (playButton == null)
        {
            Debug.LogWarning("DialogueManager1: playButton not assigned.");
            valid = false;
        }

        if (gm == null)
        {
            Debug.LogWarning("DialogueManager1: GameManager1 not assigned (will try to find automatically when needed).");
        }

        return valid;
    }

    private void AttachButtonListeners()
    {
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(DisplayNextLine);
        }

        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }
    }

    private void InitializeDialogue()
    {
        Debug.Log("=== DialogueManager1 INITIALIZING ===");

        currentLine = 0;
        flagForContinue = 0;

        AttachButtonListeners();

        // Ensure the dialogue box is visible
        if (dialogueBoxImage != null) dialogueBoxImage.SetActive(true);

        // Validate dialogue lines
        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            Debug.LogWarning("No dialogue lines assigned!");
            if (DialogueText != null) DialogueText.text = "No dialogue assigned. Click Play to start puzzle.";
            if (playButton != null) playButton.gameObject.SetActive(true);
            if (nextButton != null) nextButton.gameObject.SetActive(false);
            if (izzahSprite != null) izzahSprite.SetActive(false);
            isInitialized = true;
            return;
        }

        Debug.Log("Setting up dialogue with " + dialogueLines.Length + " lines");

        if (DialogueText != null)
            DialogueText.text = dialogueLines[currentLine];

        if (playButton != null) playButton.gameObject.SetActive(false);
        if (nextButton != null) nextButton.gameObject.SetActive(true);
        if (izzahSprite != null) izzahSprite.SetActive(true);

        isInitialized = true;
        Debug.Log("=== DialogueManager1 INITIALIZATION COMPLETE ===");
    }

    public void DisplayNextLine()
    {
        if (!isInitialized) return;

        Debug.Log("DisplayNextLine: currentLine=" + currentLine);

        if (DialogueText == null)
        {
            Debug.LogError("Cannot display next line - DialogueText is null!");
            return;
        }

        currentLine++;

        if (currentLine < dialogueLines.Length)
        {
            DialogueText.text = dialogueLines[currentLine];
            Debug.Log("Showing: " + dialogueLines[currentLine]);
        }
        else
        {
            Debug.Log("=== END OF DIALOGUE - SHOWING PLAY BUTTON ===");

            if (izzahSprite != null) izzahSprite.SetActive(false);

            if (dialogueBoxImage != null) dialogueBoxImage.SetActive(true); // keep box visible for Play button

            if (playButton != null)
            {
                playButton.gameObject.SetActive(true);
                Debug.Log("✓ Play button activated");
            }

            if (nextButton != null) nextButton.gameObject.SetActive(false);

            DialogueText.text = "Click Play to start the puzzle!";
            flagForContinue = 1;
        }
    }

    public void OnPlayButtonClicked()
    {
        Debug.Log("=== PLAY BUTTON CLICKED ===");

        flagForContinue = 1;

        if (dialogueBoxImage != null) dialogueBoxImage.SetActive(false);
        if (playButton != null) playButton.gameObject.SetActive(false);

        if (gm == null)
        {
            gm = FindObjectOfType<GameManager1>();
            if (gm == null)
            {
                Debug.LogError("GameManager1 reference is null! Cannot start puzzle.");
                return;
            }
        }

        Debug.Log("Starting puzzle via GameManager");
        gm.StartPuzzle();
    }

    public void ResetDialogue()
    {
        Debug.Log("=== RESETTING DIALOGUE ===");

        currentLine = 0;
        flagForContinue = 0;
        isInitialized = false;

        if (AreReferencesValid())
        {
            InitializeDialogue();
        }
        else
        {
            Debug.LogWarning("DialogueManager1: Cannot reinitialize - references invalid.");
        }
    }

    public void SkipToEnd()
    {
        if (dialogueLines != null && dialogueLines.Length > 0)
        {
            currentLine = dialogueLines.Length - 1;
            DisplayNextLine();
        }
    }

    public bool IsDialogueComplete()
    {
        if (dialogueLines == null || dialogueLines.Length == 0) return true;
        return currentLine >= dialogueLines.Length;
    }

    [ContextMenu("Force Show Play Button")]
    public void ForceShowPlayButton()
    {
        if (playButton != null)
        {
            playButton.gameObject.SetActive(true);
            if (nextButton != null) nextButton.gameObject.SetActive(false);
            if (dialogueBoxImage != null) dialogueBoxImage.SetActive(true);
            Debug.Log("Forced Play button to show");
        }
    }
}
