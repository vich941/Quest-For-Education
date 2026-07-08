using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager2 : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialogueBoxImage;   // The dialogue box background image
    public TMP_Text DialogueText;         // The text inside the dialogue box
    public Button nextButton;             // The "Next" button
    public Button playButton;            // The "Play" button

    [Header("Sprites & Panels")]
    public GameObject rooSprite;
    //public GameObject level1

    [Header("Dialogue Lines")]
    [TextArea(3, 5)]
    public string[] dialogueLines;        // List of dialogues
    private int currentLine = 0;          // Track which line is showing

    public int flagForContinue = 0;
    public Manager gm;

    void Start()
    {
        currentLine = 0;
        Debug.Log("Everything loaded");
        
        // Validate arrays and references
        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            Debug.LogError("DialogueLines array is empty or null!");
            return;
        }
        
        if (DialogueText == null)
        {
            Debug.LogError("DialogueText is not assigned!");
            return;
        }
        
        if (nextButton == null)
        {
            Debug.LogError("NextButton is not assigned!");
            return;
        }
        
        if (playButton == null)
        {
            Debug.LogError("PlayButton is not assigned!");
            return;
        }

        Debug.Log("First dialogue: " + dialogueLines[currentLine]);
        
        // Make sure dialogue box is active
        dialogueBoxImage.SetActive(true);
        
        // Show the first dialogue immediately
        DialogueText.text = dialogueLines[currentLine];
        
        // Add button listeners
        nextButton.onClick.RemoveAllListeners(); // Clear existing listeners first
        nextButton.onClick.AddListener(DisplayNextLine);
        
        playButton.onClick.RemoveAllListeners(); // Clear existing listeners first
        playButton.onClick.AddListener(OnPlayButtonClicked);

        // Hide play button at the start
        Debug.Log("Play button active before hiding: " + playButton.gameObject.activeSelf);
        playButton.gameObject.SetActive(false);
        Debug.Log("Play button active after hiding: " + playButton.gameObject.activeSelf);
        
        Debug.Log("Current Line: " + currentLine);
        Debug.Log("Dialogue Lines Length: " + dialogueLines.Length);
    }

    public void DisplayNextLine()
    {
        Debug.Log("DisplayNextLine called. CurrentLine: " + currentLine);
        
        currentLine++; // Move to next line first
        
        if (currentLine < dialogueLines.Length)
        {
            Debug.Log("Showing dialogue line " + currentLine + ": " + dialogueLines[currentLine]);
            DialogueText.text = dialogueLines[currentLine]; // Show next dialogue
        }
        else
        {
            Debug.Log("End of dialogue reached. Showing play button.");
            // If no more dialogue, hide Roo sprite and show Play button
            if (rooSprite != null)
            {
                rooSprite.SetActive(false);
            }
            
            playButton.gameObject.SetActive(true); // Show Play button
            nextButton.gameObject.SetActive(false); // Hide Next button
            
            Debug.Log("Play button should now be visible: " + playButton.gameObject.activeSelf);
        }
    }

    public void OnPlayButtonClicked()
    {
        Debug.Log("Play Button clicked!");
        
        // Check if GameManager reference exists
        if (gm == null)
        {
            Debug.LogError("GameManager reference is null! Please assign it in the inspector.");
            return;
        }
        
        flagForContinue = 1;
        
        // Check if GameManager has the startFunction method
        try
        {
            gm.startFunction();
            Debug.Log("GameManager.startFunction() called successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error calling GameManager.startFunction(): " + e.Message);
        }
        
        // Optional: Hide the play button after clicking
        // playButton.gameObject.SetActive(false);
    }
    

}