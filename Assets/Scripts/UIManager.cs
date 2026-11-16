/*
    Daven Lim
    15/11/2026
    UIManager class responsible for navigating between the home, rift, and bond screens by managing their visibility.
*/

using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject player;

    [SerializeField] GameObject homeUi;

    [SerializeField] GameObject riftUi;

    [SerializeField] GameObject bondUi;

    /// <summary>
    /// Navigate to rift UI
    /// </summary>
    public void GoToRift()
    {
        homeUi.SetActive(false);
        riftUi.SetActive(true);
        bondUi.SetActive(false);
    }

    /// <summary>
    /// Navigate to bond UI
    /// </summary>
    public void GoToBond()
    {
        homeUi.SetActive(false);
        riftUi.SetActive(false);
        bondUi.SetActive(true);
    }

    /// <summary>
    /// Navigate to home UI
    /// </summary>
    public void GoToHome()
    {
        homeUi.SetActive(true);
        riftUi.SetActive(false);
        bondUi.SetActive(false);
    }
    
    /// <summary>
    /// Saves the player's data
    /// </summary>
    public void SaveGame()
    {
        if (!player.TryGetComponent<PlayerManager>(out PlayerManager playerManager))
        {
            return;
        }

        playerManager.SaveData();
    }

    /// <summary>
    /// Adds a cat for the player
    /// </summary>
    public void AddCat()
    {
        if (!player.TryGetComponent<PlayerManager>(out PlayerManager playerManager))
        {
            return;
        }

        playerManager.AddNewPet("Cat");
    }

    /// <summary>
    /// Adds a rabbit for the player
    /// </summary>
    public void AddRabbit()
    {
        if (!player.TryGetComponent<PlayerManager>(out PlayerManager playerManager))
        {
            return;
        }

        playerManager.AddNewPet("Rabbit");
    }
}
