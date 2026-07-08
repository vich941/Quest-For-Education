using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class FoodSelectionManager : MonoBehaviour
{
    [Header("Food Options")]
    public List<FoodOption> foodOptions;
    public int maxSelections = 3;

    [Header("Kid Sprites")]
    public GameObject neutralKid;
    public GameObject happyKid;
    public GameObject sadKid;

    [Header("UI Elements")]
    public Button nextKidButton;
    public GameObject instructionText;

    private int healthyCount = 0;
    private int badCount = 0;
    private int totalSelected = 0;
    private bool selectionComplete = false;

    void Start()
    {
        // Set up next kid button
        if (nextKidButton != null)
        {
            nextKidButton.onClick.AddListener(GoToNextKid);
            nextKidButton.gameObject.SetActive(false);
        }
    }

    public void InitializeForNewKid()
    {
        ResetSelection();
        selectionComplete = false;
        
        if (instructionText != null)
            instructionText.SetActive(true);
            
        if (nextKidButton != null)
            nextKidButton.gameObject.SetActive(false);
    }

    public void FoodSelected(FoodOption option)
    {
        if (selectionComplete) return;

        totalSelected++;

        if (option.isHealthy)
            healthyCount++;
        else
            badCount++;

        Debug.Log($"Food selected: {option.foodName}, Healthy: {option.isHealthy}, Total: {totalSelected}/{maxSelections}");

        // When player has picked maxSelections → show result
        if (totalSelected >= maxSelections)
        {
            StartCoroutine(ShowResultAfterDelay());
        }
    }

    IEnumerator ShowResultAfterDelay()
    {
        selectionComplete = true;
        
        // Hide instruction text
        if (instructionText != null)
            instructionText.SetActive(false);

        // Wait a moment for player to see their selections
        yield return new WaitForSeconds(1f);

        EndSelection();
    }

    private void EndSelection()
    {
        // Hide neutral kid
        if (neutralKid != null) neutralKid.SetActive(false);

        // Show happy if 2+ healthy choices, else sad
        if (healthyCount >= 2)
        {
            if (happyKid != null) happyKid.SetActive(true);
            Debug.Log("Kid is happy! Good food choices.");
        }
        else
        {
            if (sadKid != null) sadKid.SetActive(true);
            Debug.Log("Kid is sad. Not enough healthy food.");
        }

        // Show next kid button after showing result
        if (nextKidButton != null)
        {
            StartCoroutine(ShowNextButtonAfterDelay());
        }
        else
        {
            // If no next button, automatically move to next kid
            StartCoroutine(AutoMoveToNextKid());
        }
    }

    IEnumerator ShowNextButtonAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        nextKidButton.gameObject.SetActive(true);
    }

    IEnumerator AutoMoveToNextKid()
    {
        yield return new WaitForSeconds(3f);
        GoToNextKid();
    }

    public void GoToNextKid()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.NextKid();
        }
    }

    public void ResetSelection()
    {
        healthyCount = 0;
        badCount = 0;
        totalSelected = 0;

        // Reset all food options
        foreach (var option in foodOptions)
        {
            if (option != null)
                option.ResetOption();
        }

        // Reset kid sprites
        if (neutralKid != null) neutralKid.SetActive(true);
        if (happyKid != null) happyKid.SetActive(false);
        if (sadKid != null) sadKid.SetActive(false);
    }
}