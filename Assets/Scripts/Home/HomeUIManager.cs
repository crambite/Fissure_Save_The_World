/*
    Daven Lim
    15/11/2026
    UIManager class responsible for navigating between the home, rift, and bond screens by managing their visibility.
*/

using UnityEngine;

public class HomeUIManager : MonoBehaviour
{
    SceneLoader sceneLoader;

    AuthManager authManager;

    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();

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
    /// Navigate to inventory UI
    /// </summary>
    public void GoToInventory()
    {
        sceneLoader.StartLoadingScene(SceneList.Inventory);
    }

    /// <summary>
    /// Log the user out
    /// </summary>
    public void Logout()
    {
        authManager.Logout();

        sceneLoader.StartLoadingScene(SceneList.Auth);
    }
}
