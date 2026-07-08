using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapSelector : MonoBehaviour
{
    [Header("Hotspot Buttons")]
    [SerializeField] private Button hotspotA;
    [SerializeField] private Button hotspotB;
    [SerializeField] private Button hotspotC;
    

    [Header("Scene Names (must match Build Profiles exactly)")]
    //[SerializeField] private string sceneA = "SampleScene - level0";
    [SerializeField] private string sceneA = "Scenes/Digital divide";
    [SerializeField] private string sceneB = "Scenes/MiddayMealScheme";
    [SerializeField] private string sceneC = "Scenes/WaterAndSanitation";

    [Header("Optional")]
    [SerializeField] private SceneLoader sceneLoader; // if assigned, we’ll use it (fades, etc.)

    void Awake()
    {
        if (hotspotA) { hotspotA.onClick.RemoveAllListeners(); hotspotA.onClick.AddListener(() => Load(sceneA)); }
        if (hotspotB) { hotspotB.onClick.RemoveAllListeners(); hotspotB.onClick.AddListener(() => Load(sceneB)); }
        if (hotspotC) { hotspotC.onClick.RemoveAllListeners(); hotspotC.onClick.AddListener(() => Load(sceneC)); }
      //  if (hotspotD) { hotspotD.onClick.RemoveAllListeners(); hotspotD.onClick.AddListener(() => Load(sceneD)); }
    }

    private void Load(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("[MapSelector] Scene name is empty.");
            return;
        }

        // Check it’s in the active Build Profile (and enabled)
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"[MapSelector] Scene \"{sceneName}\" cannot be loaded.\n" +
                "• Make sure it’s added to File → Build Profiles… → Scenes (and checked).\n" +
                "• Ensure the name matches EXACTLY (spaces, hyphens, capitals).\n"
            );
            return;
        }

        if (sceneLoader != null)
            sceneLoader.LoadScene(sceneName); // uses your fade-safe loader
        else
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }
}
