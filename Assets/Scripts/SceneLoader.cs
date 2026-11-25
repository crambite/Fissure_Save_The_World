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
    Home
}

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance {get; private set;}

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
    }

    /// <summary>
    /// Loads the loading scene and asynchronusly load the next game scene
    /// </summary>
    /// <param name="sceneList"> Enum of names of scenes </param>
    public void StartLoadingScene(SceneList sceneList)
    {
        SceneManager.LoadScene(0);

        int sceneIndex;

        // Get the index of the scene
        switch (sceneList)
        {
            case SceneList.Auth:
                sceneIndex = 1;
                break;
            case SceneList.Home:
                sceneIndex = 2;
                break;
            default:
                sceneIndex = 1;
                break;
        }

        StartCoroutine(LoadNextScene(sceneIndex));
    }

    /// <summary>
    /// Asynchronusly load game scene
    /// </summary>
    IEnumerator LoadNextScene(int sceneIndex)
    {   
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);

        asyncLoad.allowSceneActivation = false;

        // Wait until the asynchronous scene loads
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        asyncLoad.allowSceneActivation = true;
    }
}
