using System;
using TMPro;
using UnityEngine;

public class BondUIManager : MonoBehaviour
{
    SceneLoader sceneLoader;

    [Header("Setup")]
    [SerializeField] BondManager bondManager;

    [Header("Feed")]
    [SerializeField] TMP_Text currentFood;

    [SerializeField] TMP_Text maxFood;

    [Header("Play")]
    [SerializeField] TMP_Text currentTimePlayed;

    [SerializeField] TMP_Text requiredTimePlayed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();

        InitializeFeed();
        InitialisePlay();
    }

    void Update()
    {
        UpdatePlayTimer();
        UpdateFeedValue();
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
        bondManager.StartPlay();
    }

    /// <summary>
    /// Despawns the spawned toy
    /// </summary>
    public void DespawnToy()
    {
        bondManager.Despawntoy();
    }

    /// <summary>
    /// Initialise the play UI
    /// </summary>
    void InitialisePlay()
    {
        currentTimePlayed.text = 0.ToString("0.00");
        requiredTimePlayed.text = bondManager.requiredMoveTimeSeconds.ToString("0");
    }

    /// <summary>
    /// Update the play timer
    /// </summary>
    void UpdatePlayTimer()
    {
        if (bondManager.spawnedToy == null)
        {
            currentTimePlayed.text = 0.ToString("0.00");

            return;
        }

        ToyManager toyManager = bondManager.spawnedToy.GetComponent<ToyManager>();

        currentTimePlayed.text = toyManager.timer.ToString("0.00");
    }

    /// <summary>
    /// Feed the pet
    /// </summary>
    public void Feed()
    {
        bondManager.StartFeed();
    }

    /// <summary>
    /// Updates the current food value real time
    /// </summary>
    void UpdateFeedValue()
    {
        currentFood.text = bondManager.currentFoodAmount.ToString();
    }

    /// <summary>
    /// Initialise the feed UI
    /// </summary>
    void InitializeFeed()
    {
        maxFood.text = bondManager.foodToIncreaseBond.ToString();

        currentFood.text = 0.ToString();
    }
}
