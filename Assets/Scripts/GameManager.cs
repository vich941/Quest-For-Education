using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class GameManager : MonoBehaviour
{
    #region Serialized Fields
    [Header("Food Selection UI")]
    public GameObject foodSelectionPanel;
    public Transform foodOptionsParent;
    public Button[] foodButtons;
    public TMP_Text[] foodLabels;
    public Image[] foodIcons;
    public Button confirmSelectionButton;
    public TMP_Text instructionText;
    public TMP_Text selectedCountText;

    [Header("Kid Characters")]
    public GameObject neutralKid1;      // Neutral expression during selection
    public GameObject neutralKid2;     // Neutral expression during selection
    public GameObject happykid1;       // Happy reaction after good selection
    public GameObject happykid2;       // Happy reaction after good selection
    public GameObject sadkid1;         // Sad reaction after bad selection
    public GameObject sadkid2;         // Sad reaction after bad selection
    
    [Header("Game Over Screen")]
    public GameObject happyEndingSprite;
    public GameObject sadEndingSprite;
    public GameObject gameOverPanel;
    public TMP_Text gameOverText;
    public Button playAgainButton;
    
    [Header("Game Progress")]
    public int currentKidIndex = 0;
    public int totalRounds = 5;
    public TMP_Text roundCounterText;

    [Header("Food Options")]
    public FoodItem[] availableFoods;
    
    [Header("Game Settings")]
    public int maxSelections = 3;
    public int foodOptionsCount = 5;
    public float reactionDuration = 3f;
    
    [Header("Legacy End Game UI")]
    public GameObject endGamePanel;
    public Button restartButton;
    public TMP_Text endGameText;
    #endregion

    #region Private Variables
    private List<FoodItem> currentFoodOptions = new List<FoodItem>();
    private List<FoodItem> selectedFoods = new List<FoodItem>();
    private int totalHappyKids = 0;
    private int totalSadKids = 0;
    private List<bool> roundResults = new List<bool>();
    private DialogueManager dialogueManager;
    private int currentKidVariant = 1; // Track which kid variant (1 or 2) is being used
    #endregion

    #region Unity Lifecycle
    private void Start()
    {
        Initialize();
        ValidateSetup();
    }
    #endregion

    #region Initialization
    private void Initialize()
    {
        dialogueManager = FindObjectOfType<DialogueManager>();
        SetupUI();
        ResetGameState();
    }

    private void SetupUI()
    {
        // Hide all panels initially
        SetActiveIfExists(foodSelectionPanel, false);
        SetActiveIfExists(endGamePanel, false);
        SetActiveIfExists(gameOverPanel, false);
        SetActiveIfExists(happyEndingSprite, false);
        SetActiveIfExists(sadEndingSprite, false);
        
        // Setup button listeners
        if (confirmSelectionButton != null)
        {
            confirmSelectionButton.gameObject.SetActive(false);
            confirmSelectionButton.onClick.RemoveAllListeners();
            confirmSelectionButton.onClick.AddListener(ConfirmFoodSelection);
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }
        
        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveAllListeners();
            playAgainButton.onClick.AddListener(RestartGame);
        }
    }

    private void ResetGameState()
    {
        HideAllKids();
        currentKidIndex = 0;
        totalHappyKids = 0;
        totalSadKids = 0;
        roundResults.Clear();
        selectedFoods.Clear();
        currentFoodOptions.Clear();
        currentKidVariant = 1;
        UpdateRoundCounter();
    }
    #endregion

    #region Game Flow
    public void StartFoodSelection()
    {
        Debug.Log($"Starting food selection for student {currentKidIndex + 1}/{totalRounds}");
        
        // Hide dialogue if exists
        if (dialogueManager != null)
            dialogueManager.HideDialogueUI();
        
        // Reset selection state
        HideAllKids();
        selectedFoods.Clear();
        currentFoodOptions.Clear();
        
        // Generate food options
        GenerateRandomFoodOptions();
        
        // Show UI and neutral kid
        SetActiveIfExists(foodSelectionPanel, true);
        SetupFoodButtons();
        UpdateSelectionUI();
        UpdateRoundCounter();
        ShowRandomNeutralKid();
        
        // Update instruction text
        if (instructionText != null)
            instructionText.text = $"Help student {currentKidIndex + 1} choose {maxSelections} healthy foods!";
    }

    public void ConfirmFoodSelection()
    {
        if (selectedFoods.Count != maxSelections)
        {
            Debug.LogWarning("Cannot confirm - wrong number of selections!");
            return;
        }

        Debug.Log($"Food selection confirmed for student {currentKidIndex + 1}!");
        
        // Evaluate selection and update counters
        bool isHappyResult = EvaluateSelection();
        roundResults.Add(isHappyResult);
        
        if (isHappyResult) totalHappyKids++;
        else totalSadKids++;
        
        // Hide UI and show reaction
        SetActiveIfExists(foodSelectionPanel, false);
        HideAllKids();
        ShowKidReaction(isHappyResult);
        
        // Schedule next round
        Invoke(nameof(ProcessNextRound), reactionDuration);
    }

    private void ProcessNextRound()
    {
        currentKidIndex++;
        
        if (currentKidIndex < totalRounds)
        {
            StartFoodSelection();
        }
        else
        {
            ShowFinalGameOver();
        }
    }

    private void ShowFinalGameOver()
    {
        Debug.Log($"GAME COMPLETE - Happy: {totalHappyKids}, Sad: {totalSadKids}");
        
        SetActiveIfExists(foodSelectionPanel, false);
        HideAllKids();
        
        // Calculate win condition (60% success rate)
        float happyPercentage = (float)totalHappyKids / totalRounds;
        bool overallSuccess = happyPercentage >= 0.6f;
        
        // Show game over panel
        SetActiveIfExists(gameOverPanel, true);
        
        if (overallSuccess)
        {
            SetActiveIfExists(happyEndingSprite, true);
            SetActiveIfExists(sadEndingSprite, false);
            
            if (gameOverText != null)
            {
                gameOverText.text = $"Excellent Work!\n\nYou made {totalHappyKids} out of {totalRounds} students happy!\n\nThanks for helping us eat well!";
            }
        }
        else
        {
            SetActiveIfExists(sadEndingSprite, true);
            SetActiveIfExists(happyEndingSprite, false);
            
            if (gameOverText != null)
            {
                gameOverText.text = $"Try Again!\n\nYou made {totalHappyKids} out of {totalRounds} students happy.\n\nChoose more healthy foods next time!";
            }
        }
        
        SetActiveIfExists(playAgainButton?.gameObject, true);
        
        // Legacy end game panel
        if (endGamePanel != null && endGameText != null)
        {
            endGameText.text = $"Game Complete!\nHappy: {totalHappyKids}/{totalRounds}\nSad: {totalSadKids}/{totalRounds}";
        }
    }
    #endregion

    #region Food Management
    private void GenerateRandomFoodOptions()
    {
        currentFoodOptions.Clear();
        
        if (availableFoods == null || availableFoods.Length == 0)
        {
            Debug.LogError("No available foods assigned!");
            return;
        }
        
        // Get all valid foods
        var validFoods = new List<FoodItem>();
        foreach (var food in availableFoods)
        {
            if (food != null)
                validFoods.Add(food);
        }
        
        if (validFoods.Count == 0)
        {
            Debug.LogError("No valid foods found!");
            return;
        }
        
        // Select random foods for this round
        if (validFoods.Count <= foodOptionsCount)
        {
            currentFoodOptions.AddRange(validFoods);
        }
        else
        {
            var tempList = new List<FoodItem>(validFoods);
            while (currentFoodOptions.Count < foodOptionsCount && tempList.Count > 0)
            {
                int randomIndex = Random.Range(0, tempList.Count);
                currentFoodOptions.Add(tempList[randomIndex]);
                tempList.RemoveAt(randomIndex);
            }
        }
        
        // Shuffle the final selection
        ShuffleFoodList();
    }

    private void ShuffleFoodList()
    {
        for (int i = currentFoodOptions.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            var temp = currentFoodOptions[i];
            currentFoodOptions[i] = currentFoodOptions[randomIndex];
            currentFoodOptions[randomIndex] = temp;
        }
    }

    private bool EvaluateSelection()
    {
        int healthyCount = 0;
        int unhealthyCount = 0;
        
        foreach (var food in selectedFoods)
        {
            if (food != null)
            {
                if (food.isHealthy)
                    healthyCount++;
                else
                    unhealthyCount++;
            }
        }
        
        Debug.Log($"Food evaluation: {healthyCount} healthy, {unhealthyCount} unhealthy foods selected");
        
        // Player wins if all selected foods are healthy
        return healthyCount == maxSelections && unhealthyCount == 0;
    }
    #endregion

    #region UI Management
    private void SetupFoodButtons()
    {
        if (foodButtons == null)
        {
            Debug.LogError("Food buttons array is null!");
            return;
        }
        
        for (int i = 0; i < foodButtons.Length; i++)
        {
            if (foodButtons[i] == null) continue;
            
            if (i < currentFoodOptions.Count)
            {
                // Show and configure button
                foodButtons[i].gameObject.SetActive(true);
                
                // Set food name label
                if (foodLabels != null && i < foodLabels.Length && foodLabels[i] != null)
                    foodLabels[i].text = currentFoodOptions[i].name;
                
                // Set food icon
                if (foodIcons != null && i < foodIcons.Length && foodIcons[i] != null)
                {
                    var icon = currentFoodOptions[i].icon;
                    if (icon != null)
                    {
                        foodIcons[i].sprite = icon;
                        foodIcons[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        foodIcons[i].gameObject.SetActive(false);
                    }
                }
                
                // Setup button click listener
                foodButtons[i].onClick.RemoveAllListeners();
                int index = i; // Capture variable for closure
                foodButtons[i].onClick.AddListener(() => OnFoodButtonClicked(index));
                
                // Reset button appearance
                UpdateButtonAppearance(i, false);
            }
            else
            {
                // Hide unused buttons
                foodButtons[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnFoodButtonClicked(int foodIndex)
    {
        if (foodIndex < 0 || foodIndex >= currentFoodOptions.Count)
        {
            Debug.LogWarning($"Invalid food index: {foodIndex}");
            return;
        }
        
        var clickedFood = currentFoodOptions[foodIndex];
        
        if (selectedFoods.Contains(clickedFood))
        {
            // Deselect food
            selectedFoods.Remove(clickedFood);
            UpdateButtonAppearance(foodIndex, false);
        }
        else
        {
            if (selectedFoods.Count < maxSelections)
            {
                // Select food
                selectedFoods.Add(clickedFood);
                UpdateButtonAppearance(foodIndex, true);
            }
            else
            {
                // Show error message
                StartCoroutine(ShowTemporaryMessage("Maximum selections reached! Deselect a food first."));
            }
        }
        
        UpdateSelectionUI();
    }

    private void UpdateButtonAppearance(int buttonIndex, bool selected)
    {
        if (foodButtons == null || buttonIndex < 0 || buttonIndex >= foodButtons.Length) return;
        if (foodButtons[buttonIndex] == null) return;
        
        var colors = foodButtons[buttonIndex].colors;
        colors.normalColor = selected ? Color.green : Color.white;
        colors.selectedColor = selected ? Color.green : Color.white;
        colors.highlightedColor = selected ? Color.green : new Color(0.96f, 0.96f, 0.96f);
        foodButtons[buttonIndex].colors = colors;
    }

    private void UpdateSelectionUI()
    {
        // Update selection counter
        if (selectedCountText != null)
            selectedCountText.text = $"Selected: {selectedFoods.Count}/{maxSelections}";
        
        // Show/hide confirm button
        if (confirmSelectionButton != null)
            confirmSelectionButton.gameObject.SetActive(selectedFoods.Count == maxSelections);
        
        // Update instruction text
        if (instructionText != null)
        {
            if (selectedFoods.Count == 0)
                instructionText.text = $"Help student {currentKidIndex + 1} choose {maxSelections} healthy foods!";
            else if (selectedFoods.Count < maxSelections)
            {
                int remaining = maxSelections - selectedFoods.Count;
                instructionText.text = $"Choose {remaining} more healthy food{(remaining == 1 ? "" : "s")} for student {currentKidIndex + 1}!";
            }
            else
                instructionText.text = "Great! Now confirm your selection.";
        }
    }

    private void UpdateRoundCounter()
    {
        if (roundCounterText != null)
            roundCounterText.text = $"Student {currentKidIndex + 1}/{totalRounds}";
    }

    private IEnumerator ShowTemporaryMessage(string message)
    {
        if (instructionText == null) yield break;
        
        string originalText = instructionText.text;
        instructionText.text = message;
        yield return new WaitForSeconds(2f);
        instructionText.text = originalText;
    }
    #endregion

    #region Character Management
    private void HideAllKids()
    {
        SetActiveIfExists(neutralKid1, false);
        SetActiveIfExists(neutralKid2, false);
        SetActiveIfExists(happykid1, false);
        SetActiveIfExists(happykid2, false);
        SetActiveIfExists(sadkid1, false);
        SetActiveIfExists(sadkid2, false);
        SetActiveIfExists(happyEndingSprite, false);
        SetActiveIfExists(sadEndingSprite, false);
    }

    private void ShowRandomNeutralKid()
    {
        // Randomly choose which kid variant to use for this round (1 or 2)
        currentKidVariant = Random.Range(1, 3); // Returns 1 or 2
        
        if (currentKidVariant == 1 && neutralKid1 != null)
        {
            neutralKid1.SetActive(true);
        }
        else if (currentKidVariant == 2 && neutralKid2 != null)
        {
            neutralKid2.SetActive(true);
        }
        else
        {
            // Fallback if the chosen variant is null
            if (neutralKid1 != null)
            {
                neutralKid1.SetActive(true);
                currentKidVariant = 1;
            }
            else if (neutralKid2 != null)
            {
                neutralKid2.SetActive(true);
                currentKidVariant = 2;
            }
            else
            {
                Debug.LogWarning("No neutral kid sprites assigned!");
            }
        }
        
        Debug.Log($"Showing neutral kid variant {currentKidVariant} for round {currentKidIndex + 1}");
    }

    private void ShowKidReaction(bool isHappy)
    {
        Debug.Log($"Round {currentKidIndex + 1} result: {(isHappy ? "Happy" : "Sad")} - Using kid variant {currentKidVariant}");
        
        if (isHappy)
        {
            ShowHappyKidVariant(currentKidVariant);
        }
        else
        {
            ShowSadKidVariant(currentKidVariant);
        }
    }

    private void ShowHappyKidVariant(int variant)
    {
        if (variant == 1 && happykid1 != null)
        {
            happykid1.SetActive(true);
        }
        else if (variant == 2 && happykid2 != null)
        {
            happykid2.SetActive(true);
        }
        else
        {
            // Fallback to any available happy kid
            if (happykid1 != null)
            {
                happykid1.SetActive(true);
            }
            else if (happykid2 != null)
            {
                happykid2.SetActive(true);
            }
            else
            {
                Debug.LogWarning("No happy kid sprites assigned!");
            }
        }
    }

    private void ShowSadKidVariant(int variant)
    {
        if (variant == 1 && sadkid1 != null)
        {
            sadkid1.SetActive(true);
        }
        else if (variant == 2 && sadkid2 != null)
        {
            sadkid2.SetActive(true);
        }
        else
        {
            // Fallback to any available sad kid
            if (sadkid1 != null)
            {
                sadkid1.SetActive(true);
            }
            else if (sadkid2 != null)
            {
                sadkid2.SetActive(true);
            }
            else
            {
                Debug.LogWarning("No sad kid sprites assigned!");
            }
        }
    }
    #endregion

    #region Utility Methods
    private void SetActiveIfExists(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }
    #endregion

    #region Public Methods
    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        
        CancelInvoke();
        ResetGameState();
        
        // Hide game over UI
        SetActiveIfExists(gameOverPanel, false);
        SetActiveIfExists(happyEndingSprite, false);
        SetActiveIfExists(sadEndingSprite, false);
        
        if (dialogueManager != null)
        {
            dialogueManager.ResetDialogue();
        }
        else
        {
            StartFoodSelection();
        }
    }

    public void EndGame() => ShowFinalGameOver();
    
    public void EndCurrentRound()
    {
        CancelInvoke(nameof(ProcessNextRound));
        ShowFinalGameOver();
    }
    
    public void NextKid() => ProcessNextRound();

    // Getters for external access
    public int GetCurrentRound() => currentKidIndex + 1;
    public int GetTotalRounds() => totalRounds;
    public int GetHappyKidsCount() => totalHappyKids;
    public int GetSadKidsCount() => totalSadKids;
    #endregion

    #region Validation
    private void ValidateSetup()
    {
        Debug.Log("=== GAMEMANAGER SETUP VALIDATION ===");
        
        // Check available foods
        if (availableFoods == null)
        {
            Debug.LogError("❌ Available Foods: NULL!");
        }
        else if (availableFoods.Length == 0)
        {
            Debug.LogError("❌ Available Foods: Empty array!");
        }
        else
        {
            int validFoods = 0;
            int nullFoods = 0;
            
            for (int i = 0; i < availableFoods.Length; i++)
            {
                if (availableFoods[i] == null)
                {
                    nullFoods++;
                    Debug.LogWarning($"⚠️ Food[{i}] is null!");
                }
                else
                {
                    validFoods++;
                    Debug.Log($"✅ Food[{i}]: {availableFoods[i].name} (Healthy: {availableFoods[i].isHealthy})");
                }
            }
            
            Debug.Log($"📊 Available Foods: {validFoods} valid, {nullFoods} null");
        }
        
        // Check UI arrays
        ValidateUIArray(foodButtons, "Food Buttons");
        ValidateUIArray(foodLabels, "Food Labels");
        ValidateUIArray(foodIcons, "Food Icons");
        
        // Check individual UI components
        LogComponentStatus(foodSelectionPanel, "Food Selection Panel");
        LogComponentStatus(confirmSelectionButton, "Confirm Button");
        LogComponentStatus(instructionText, "Instruction Text");
        LogComponentStatus(selectedCountText, "Selected Count Text");
        LogComponentStatus(roundCounterText, "Round Counter Text");
        
        // Check kid sprites
        LogComponentStatus(neutralKid1, "Neutral Kid 1");
        LogComponentStatus(neutralKid2, "Neutral Kid 2");
        LogComponentStatus(happykid1, "Happy Kid 1");
        LogComponentStatus(happykid2, "Happy Kid 2");
        LogComponentStatus(sadkid1, "Sad Kid 1");
        LogComponentStatus(sadkid2, "Sad Kid 2");
        LogComponentStatus(happyEndingSprite, "Happy Ending Sprite");
        LogComponentStatus(sadEndingSprite, "Sad Ending Sprite");
        
        // Check end game UI
        LogComponentStatus(gameOverPanel, "Game Over Panel");
        LogComponentStatus(gameOverText, "Game Over Text");
        LogComponentStatus(playAgainButton, "Play Again Button");
        LogComponentStatus(endGamePanel, "End Game Panel");
        LogComponentStatus(restartButton, "Restart Button");
        LogComponentStatus(endGameText, "End Game Text");
        
        Debug.Log("=== VALIDATION COMPLETE ===");
    }

    private void ValidateUIArray<T>(T[] array, string arrayName) where T : Object
    {
        if (array == null)
        {
            Debug.LogError($"❌ {arrayName}: NULL!");
            return;
        }
        
        if (array.Length == 0)
        {
            Debug.LogWarning($"⚠️ {arrayName}: Empty array!");
            return;
        }
        
        int validCount = 0;
        int nullCount = 0;
        
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == null)
            {
                nullCount++;
                Debug.LogWarning($"⚠️ {arrayName}[{i}] is null!");
            }
            else
            {
                validCount++;
            }
        }
        
        Debug.Log($"📊 {arrayName}: {validCount} valid, {nullCount} null");
    }

    private void LogComponentStatus(Object component, string componentName)
    {
        string status = component != null ? "✅" : "❌";
        Debug.Log($"{status} {componentName}: {(component != null ? "Assigned" : "MISSING")}");
    }
    #endregion
}

[System.Serializable]
public class FoodItem
{
    public string name;
    public bool isHealthy;
    public Sprite icon;
    
    [TextArea(2, 3)]
    public string description;
    
    public FoodItem()
    {
        name = "";
        isHealthy = false;
        icon = null;
        description = "";
    }
    
    public FoodItem(string name, bool isHealthy, Sprite icon = null, string description = "")
    {
        this.name = name;
        this.isHealthy = isHealthy;
        this.icon = icon;
        this.description = description;
    }
}