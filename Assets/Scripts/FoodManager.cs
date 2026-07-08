using UnityEngine;
using System.Collections.Generic;

public class FoodManager : MonoBehaviour
{
    public List<FoodOption> foodOptions; // Drag all food buttons here in the Inspector
    public GameObject happyKid;
    public GameObject sadKid;
    public GameObject neutralKid;

    private int healthyCount = 0;
    private int badCount = 0;
    private int totalSelected = 0;

    public int maxSelections = 3;

    // Called when a food button is clicked
    public void FoodSelected(FoodOption option)
    {
        totalSelected++;

        if (option.isHealthy)
        {
            healthyCount++;
        }
        else
        {
            badCount++;
        }

        // Check if player finished picking
        if (totalSelected >= maxSelections)
        {
            EndSelection();
        }
    }

    private void EndSelection()
    {
        // Hide neutral kid
        if (neutralKid != null) neutralKid.SetActive(false);

        // Show result
        if (healthyCount >= 2) // at least 2 good choices
        {
            if (happyKid != null) happyKid.SetActive(true);
        }
        else
        {
            if (sadKid != null) sadKid.SetActive(true);
        }

        // 👉 Move to next kid after showing result
        FindObjectOfType<GameManager>().NextKid();
    }

    // Reset (for next kid)
    public void ResetSelection()
    {
        healthyCount = 0;
        badCount = 0;
        totalSelected = 0;

        foreach (var option in foodOptions)
        {
            option.GetComponent<UnityEngine.UI.Button>().interactable = true;
            if (option.feedbackImage != null)
                option.feedbackImage.enabled = false;
        }

        if (neutralKid != null) neutralKid.SetActive(true);
        if (happyKid != null) happyKid.SetActive(false);
        if (sadKid != null) sadKid.SetActive(false);
    }
}