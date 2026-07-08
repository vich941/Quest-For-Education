using UnityEngine;
using UnityEngine.UI;

public class FoodOption : MonoBehaviour
{
    [Header("Food Properties")]
    public bool isHealthy;  
    public string foodName;
    
    [Header("Visual Feedback")]
    public Image feedbackImage; 
    public Sprite tickSprite;   // Green tick image
    public Sprite crossSprite;  // Red cross image

    private Button button;
    private bool isSelected = false;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnFoodSelected);
        
        // Hide feedback initially
        if (feedbackImage != null)
            feedbackImage.enabled = false;
    }

    void OnFoodSelected()
    {
        if (isSelected) return; // Prevent double selection
        
        isSelected = true;

        // Find the active food selection manager
        FoodSelectionManager selectionManager = FindObjectOfType<FoodSelectionManager>();
        if (selectionManager != null && selectionManager.gameObject.activeInHierarchy)
        {
            selectionManager.FoodSelected(this);
        }

        // Show visual feedback
        ShowFeedback();
        
        // Disable button after being clicked
        button.interactable = false;
    }

    void ShowFeedback()
    {
        if (feedbackImage != null)
        {
            feedbackImage.enabled = true;
            
            if (isHealthy)
            {
                feedbackImage.color = Color.green;
                if (tickSprite != null)
                    feedbackImage.sprite = tickSprite;
            }
            else
            {
                feedbackImage.color = Color.red;
                if (crossSprite != null)
                    feedbackImage.sprite = crossSprite;
            }
        }
    }

    public void ResetOption()
    {
        isSelected = false;
        button.interactable = true;
        
        if (feedbackImage != null)
            feedbackImage.enabled = false;
    }
}