using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialogueBoxImage;   // The dialogue box background image
    public TMP_Text DialogueText;         // The text inside the dialogue box
    public Button nextButton;             // The "Next" button
    public Button playButton;            // The "Play" button

    [Header("Sprites & Panels")]
    public GameObject sashaSprite;
    public GameObject kid1;

    [Header("Dialogue Lines")]
    [TextArea(3, 5)]
    public string[] dialogueLines;        // List of dialogues
    private int currentLine = 0;          // Track which line is showing

    public int flagForContinue = 0;
    public GameManager gameManager;

    void Start()
    {
        currentLine = 0;
        Debug.Log("Everything loaded");
        
        // Make sure dialogue box is active
        dialogueBoxImage.SetActive(true);
        kid1.SetActive(false);

        // Add button listeners
        nextButton.onClick.AddListener(DisplayNextLine);
        playButton.onClick.AddListener(OnPlayButtonClicked);

        // Hide play button at the start
        playButton.gameObject.SetActive(false);
        
        // Display the first dialogue line
        if (dialogueLines.Length > 0)
        {
            DialogueText.text = dialogueLines[currentLine];
            Debug.Log("First dialogue: " + dialogueLines[currentLine]);
        }
        else
        {
            Debug.LogError("No dialogue lines assigned!");
        }
        
        Debug.Log("Current Line: " + currentLine);
        Debug.Log("Dialogue Lines Length: " + dialogueLines.Length);
    }

    public void DisplayNextLine()
    {        
        Debug.Log("DisplayNextLine called. Current line before increment: " + currentLine);
        
        // Move to next line
        currentLine++;
        
        Debug.Log("DisplayNextLine called. Current line after increment: " + currentLine);
        
        if (currentLine < dialogueLines.Length)
        {
            // Show dialogue from inspector array
            DialogueText.text = dialogueLines[currentLine];
            Debug.Log("Showing dialogue from array[" + currentLine + "]: " + dialogueLines[currentLine]);
        }
        else
        {
            // If no more dialogue, hide Sasha and show Play button
            Debug.Log("End of dialogue reached");
            
            if (sashaSprite != null) 
            {
                sashaSprite.SetActive(false);
            }
            
            // Show Play button and hide Next button
            playButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(false);
            
            // Update dialogue text to indicate what to do next
            DialogueText.text = "Click Play to help the students choose healthy foods!";
        }
    }

    public void OnPlayButtonClicked()
{
    Debug.Log("Play button clicked!");
    flagForContinue = 1;
    
    // Clear the dialogue text immediately
    DialogueText.text = "";
    
    // Check if GameManager is connected
    if (gameManager != null)
    {
        Debug.Log("Calling GameManager.StartFoodSelection()");
        gameManager.StartFoodSelection();
    }
    else
    {
        Debug.LogError("GameManager is not assigned in DialogueManager!");
    }
}
    // Method called by GameManager to hide dialogue UI
    public void HideDialogueUI()
    {
        Debug.Log("Hiding dialogue UI");
        dialogueBoxImage.SetActive(false);
        nextButton.gameObject.SetActive(false);
        playButton.gameObject.SetActive(false);
        
        if (sashaSprite != null)
        {
            sashaSprite.SetActive(false);
        }
    }
    
    // Method to show dialogue UI (useful for returning from game to dialogue)
    public void ShowDialogueUI()
    {
        Debug.Log("Showing dialogue UI");
        dialogueBoxImage.SetActive(true);
        
        // Determine which button to show based on dialogue progress
        if (currentLine >= dialogueLines.Length)
        {
            playButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(false);
        }
        else
        {
            nextButton.gameObject.SetActive(true);
            playButton.gameObject.SetActive(false);
        }
        
        if (sashaSprite != null && currentLine < dialogueLines.Length)
        {
            sashaSprite.SetActive(true);
        }
    }
    
    // Method to reset dialogue to the beginning
    public void ResetDialogue()
    {
        currentLine = 0;
        
        if (dialogueLines.Length > 0)
        {
            DialogueText.text = dialogueLines[currentLine];
        }
        
        // Reset UI state
        dialogueBoxImage.SetActive(true);
        nextButton.gameObject.SetActive(true);
        playButton.gameObject.SetActive(false);
        
        if (sashaSprite != null)
        {
            sashaSprite.SetActive(true);
        }
        
        flagForContinue = 0;
    }
}