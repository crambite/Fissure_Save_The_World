/*
    Daven Lim
    6/12/2026
    SettingsUIManager to handle all UI events in settings scene
*/

using UnityEngine;

public class SettingsUIManager : MonoBehaviour
{
    SceneLoader sceneLoader;

    AuthManager authManager;

    PlayerManager playerManager;

    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();

        authManager = FindFirstObjectByType<AuthManager>();

        playerManager = FindFirstObjectByType<PlayerManager>();
    }

    /// <summary>
    /// Go back to home scene
    /// </summary>
    public void GoHome()
    {
        sceneLoader.StartLoadingScene(SceneList.Home);
    }
    
    /// <summary>
    /// Log the user out
    /// </summary>
    public void Logout()
    {
        authManager.Logout();

        playerManager.CreateNewPlayer();

        sceneLoader.StartLoadingScene(SceneList.Auth);
    }

    /// <summary>
    /// Quits the game
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }
}