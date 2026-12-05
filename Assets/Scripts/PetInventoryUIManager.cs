/*
    Daven Lim
    5/12/26
    PetInventoryUIManager handles the swapping of pets
*/

using UnityEngine;

public class PetInventoryUIManager : MonoBehaviour
{
    PlayerManager player;

    SceneLoader sceneLoader;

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
    /// Adds gengar for the player
    /// </summary>
    public void AddGengar()
    {
        player.AddNewPet("Gengar");
    }

    /// <summary>
    /// Adds verity for the player
    /// </summary>
    public void AddVerity()
    {
        player.AddNewPet("Verity");
    }

    /// <summary>
    /// Switch to kiew pet
    /// </summary>
    public void SwitchToKiew()
    {
        player.inventoryManager.SetCurrentPet("Kiew");
    }

    /// <summary>
    /// Switch to gengar pet
    /// </summary>
    public void SwitchToGengar()
    {
        player.inventoryManager.SetCurrentPet("Gengar");
    }

    /// <summary>
    /// Switch to verity pet
    /// </summary>
    public void SwitchToVerity()
    {
        player.inventoryManager.SetCurrentPet("Verity");
    }
}
