/*
    Daven Lim
    15/11/2026
    UIManager class responsible for navigating between the home, rift, and bond screens by managing their visibility.
*/

using UnityEngine;

public class HomeUIManager : MonoBehaviour
{
    PlayerManager playerManager;

    SceneLoader sceneLoader;

    void Start()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();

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
    /// Save the game
    /// </summary>
    public void SaveGame()
    {
        playerManager.SavePlayerData();
    }
}
