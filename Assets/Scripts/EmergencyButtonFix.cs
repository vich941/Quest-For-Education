/*using UnityEngine;
using UnityEngine.UI;

public class EmergencyButtonFix : MonoBehaviour
{
    [Header("Manual Button Connections")]
    public Button nextButton;
    public Button playButton;
    public DialogueManager dialogueManager;

    void Start()
    {
        // Force button connections
        if (nextButton != null && dialogueManager != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(() => {
                Debug.Log("Next button clicked!");
                dialogueManager.SendMessage("DisplayNextLine");
            });
        }

        if (playButton != null && dialogueManager != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(() => {
                Debug.Log("Play button clicked!");
                dialogueManager.SendMessage("OnPlayButtonClicked");
            });
        }

        // Check for EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            Debug.LogError("NO EVENTSYSTEM FOUND! Create one: Right-click Hierarchy > UI > Event System");
        }
        else
        {
            Debug.Log("EventSystem found - buttons should work");
        }
    }

    void Update()
    {
        // Emergency keyboard controls for testing
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (nextButton != null && nextButton.gameObject.activeInHierarchy)
            {
                nextButton.onClick.Invoke();
            }
            else if (playButton != null && playButton.gameObject.activeInHierarchy)
            {
                playButton.onClick.Invoke();
            }
        }
    }
}*/