/*
    Daven Lim
    29/11/2026
    RiftUIManager that manages the UI for the "Rift" scene
*/

using System.Data;
using TMPro;
using Unity.Tutorials.Editor;
using UnityEngine;

public class RiftUIManager : MonoBehaviour
{   
    [Header("Setup")]
    [SerializeField] RiftManager riftManager;

    [Header("Win Panel")]
    [SerializeField] GameObject winPanel;

    [SerializeField] TMP_Text petCurrentlevel;

    [SerializeField] TMP_Text petMaxlevel;

    [SerializeField] TMP_Text xpGained;

    [SerializeField] TMP_Text xpToNextLevel;

    [SerializeField] TMP_Text rewards;

    [Header("Lose Panel")]
    [SerializeField] GameObject losePanel;
 
    SceneLoader sceneLoader;

    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();
    }

    void Update()
    {
        DisplayWinLoss();
    }

    /// <summary>
    /// Spawns the rift ans starts the QTE
    /// </summary>
    public void SpawnRift()
    {
        riftManager.StartRift();
    }

    public void GoHome()
    {
        sceneLoader.StartLoadingScene(SceneList.Home);
    }

    void DisplayWinLoss()
    {
        switch (riftManager.riftOutcome)
        {
            case RiftOutcome.Won:
                ShowWinPanel();
                break;
            case RiftOutcome.Lost:
                ShowLosePanel();
                break;
            case RiftOutcome.InProgress:
                break;
            default:
                break;       
        }
    }

    /// <summary>
    /// Shows the win panel
    /// </summary>
    void ShowWinPanel()
    {
        winPanel.SetActive(true);

        petCurrentlevel.text = riftManager.petManager.petLevel.currentLevel.ToString();
        petMaxlevel.text = riftManager.petManager.petLevel.maxLevel.ToString();
        xpGained.text = (riftManager.expDropped * riftManager.petManager.petLevel.currentExpMultiplierPercentage / 100).ToString("0");
        xpToNextLevel.text = (riftManager.petManager.petLevel.nextLevelExp - riftManager.petManager.petLevel.currentExp).ToString("0");
        
        // Displaying all rewards recieved
        string rewardText = "";

        foreach (string reward in riftManager.rewardsGained)
        {
            // If there is only 1 reward
            if (rewardText == "")
            {
                rewardText = reward;

                continue;
            }

            rewardText = $"{rewardText}, {reward}";
        }

        rewards.text = rewardText;
    }

    /// <summary>
    /// Shows the lose panel
    /// </summary>
    void ShowLosePanel()
    {
        losePanel.SetActive(true);
    }
}
