using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manager : MonoBehaviour
{

    public GameObject[] Levels;

    int currentLevel;

// Add this method that DialogueManager2 is trying to call
    public void startFunction()
    {
        Debug.Log("startFunction called - starting the game!");
        // Add any game start logic here
        // For example, you might want to activate the first level:
        if (Levels.Length > 0)
        {
            Levels[0].SetActive(true);
        }
    }
    public void correctAnswer()
    {
        if (currentLevel + 1 != Levels.Length)
        {
            Levels[currentLevel].SetActive(false);

            currentLevel++;
            Levels[currentLevel].SetActive(true);
        }
    }


}
  
