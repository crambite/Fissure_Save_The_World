using System;
using UnityEngine;

public class BondUIManager : MonoBehaviour
{
    SceneLoader sceneLoader;

    [SerializeField] BondManager bondManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();
    }

    /// <summary>
    /// Returns to home screen
    /// </summary>
    public void GoHome()
    {
        sceneLoader.StartLoadingScene(SceneList.Home);
    }

    /// <summary>
    /// Play with the pet
    /// </summary>
    public void Play()
    {
        bondManager.Play();
    }

    /// <summary>
    /// Pet the pet
    /// </summary>
    public void Pet()
    {
        bondManager.Pet();
    }
}
