/*
    Daven Lim
    15/11/2026
    UIManager class responsible for navigating between the home, rift, and bond screens by managing their visibility.
*/

using UnityEngine;

public class HomeUIManager : MonoBehaviour
{
    SceneLoader sceneLoader;

    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();
    }

    /// <summary>
    /// Navigate to rift UI
    /// </summary>
    public void GoToRift()
    {
        sceneLoader.StartLoadingScene(SceneList.Rift);
    }

    /// <summary>
    /// Navigate to bond UI
    /// </summary>
    public void GoToBond()
    {
        sceneLoader.StartLoadingScene(SceneList.Bond);
    }

    /// <summary>
    /// Navigate to inventory UI
    /// </summary>
    public void GoToInventory()
    {
        sceneLoader.StartLoadingScene(SceneList.Inventory);
    }

    /// <summary>
    /// Navigate to settings UI
    /// </summary>
    public void GoToSettings()
    {
        sceneLoader.StartLoadingScene(SceneList.Settings);
    }
}
