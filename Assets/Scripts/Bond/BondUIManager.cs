using System;
using UnityEngine;

public class BondUIManager : MonoBehaviour
{
    PlayerManager player;

    SceneLoader sceneLoader;

    [SerializeField] BondManager bondManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindFirstObjectByType<PlayerManager>();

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
    /// Saves the player's data
    /// </summary>
    public void SaveGame()
    {
        player.SaveCurrentPlayerData();
    }

    /// <summary>
    /// Adds a cat for the player
    /// </summary>
    public void AddCat()
    {
        player.AddNewPet("Cat");
    }

    /// <summary>
    /// Adds a rabbit for the player
    /// </summary>
    public void AddRabbit()
    {
        player.AddNewPet("Rabbit");
    }

    /// <summary>
    /// Switch to dog pet
    /// </summary>
    public void SwitchToDog()
    {
        player.inventoryManager.SetCurrentPet("Doggo");
    }

    /// <summary>
    /// Switch to cat pet
    /// </summary>
    public void SwitchToCat()
    {
        player.inventoryManager.SetCurrentPet("Cat");
    }

    /// <summary>
    /// Switch to rabbit pet
    /// </summary>
    public void SwitchToRabbit()
    {
        player.inventoryManager.SetCurrentPet("Rabbit");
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
