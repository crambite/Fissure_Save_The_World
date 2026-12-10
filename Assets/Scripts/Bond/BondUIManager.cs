/*
    Daven Lim
    7/12/2026
    BondUIManager class handling the UI interactions from the Bond scene
*/

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BondUIManager : MonoBehaviour
{
    SceneLoader sceneLoader;

    [Header("Setup")]
    [SerializeField] BondManager bondManager;

    [Header("Feed")]
    [SerializeField] TMP_Text currentFood;

    [SerializeField] TMP_Text maxFood;

    [SerializeField] Image feedProgressBar;

    [Header("Play")]
    [SerializeField] TMP_Text currentTimePlayed;

    [SerializeField] TMP_Text requiredTimePlayed;

    [SerializeField] Image playProgressBar;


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

        playProgressBar.fillAmount = bondManager.requiredMoveTimeSeconds > 0f ? Mathf.Clamp01(toyManager.timer / bondManager.requiredMoveTimeSeconds) : 0f;
    }

    /// <summary>
    /// Updates the current food value real time
    /// </summary>
    void UpdateFeedValue()
    {
        currentFood.text = bondManager.currentFoodAmount.ToString();

        feedProgressBar.fillAmount = bondManager.foodToIncreaseBond > 0f ? Mathf.Clamp01(bondManager.currentFoodAmount / bondManager.foodToIncreaseBond) : 0f;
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
