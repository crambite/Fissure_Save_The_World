/*
    Daven Lim
    26/11/2026
    SceneLoader class handling loading of different scenes
*/

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public enum SceneList
{
    Auth,
    Home,
    Bond,
    Rift,
    Inventory,
    Settings
}

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance {get; private set;}

    /// <summary>
    /// Minimum loading time
    /// </summary>
    [SerializeField] float loadingTimeSeconds;

    float timer;

    void Awake()
    {
        // Allow only one copy of this script
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Set timer
        timer = loadingTimeSeconds;
    }

    /// <summary>
    /// Loads the loading scene and asynchronusly load the next game scene
    /// </summary>
    /// <param name="sceneList"> Enum of names of scenes </param>
    public void StartLoadingScene(SceneList sceneList)
    {
        SceneManager.LoadScene("Loading");

        string sceneName;

        // Get the index of the scene
        switch (sceneList)
        {
            case SceneList.Auth:
                sceneName = "Auth";
                break;
            case SceneList.Home:
                sceneName = "Home";
                break;
            case SceneList.Bond:
                sceneName = "Bond";
                break;
            case SceneList.Rift:
                sceneName = "Rift";
                break;
            case SceneList.Inventory:
                sceneName = "Inventory";
                break;
            case SceneList.Settings:
                sceneName = "Settings";
                break;
            default:
                sceneName = "Auth";
                break;
        }

        StartCoroutine(LoadNextScene(sceneName));
    }

    /// <summary>
    /// Asynchronusly load game scene
    /// </summary>
    IEnumerator LoadNextScene(string sceneIndex)
    {   
        // Allow loading scene to load
        yield return null;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);

        asyncLoad.allowSceneActivation = false;
        
        Debug.Log("Swapping scenes");

        // Wait for timer to be 0
        while (timer > 0)
        {
            timer -= Time.deltaTime;

            yield return null;
        }

        // Wait until the asynchronous scene loads
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        Debug.Log("Complete swapping scenes");

        // Reset timer
        timer = loadingTimeSeconds;

        asyncLoad.allowSceneActivation = true;
    }
}
