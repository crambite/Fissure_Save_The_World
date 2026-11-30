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

    DatabaseManager databaseManager;

    AuthManager authManager;

    void Start()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();

        sceneLoader = FindFirstObjectByType<SceneLoader>();

        databaseManager = FindFirstObjectByType<DatabaseManager>();

        authManager = FindFirstObjectByType<AuthManager>();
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
        playerManager.SaveCurrentPlayerData();

        databaseManager.SaveToDatabase(playerManager.playerData);
    }

    public void Logout()
    {
        authManager.Logout();

        sceneLoader.StartLoadingScene(SceneList.Auth);
    }
}
