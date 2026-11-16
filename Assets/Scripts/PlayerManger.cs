/*
    Daven Lim
    16/11/2026
    PlayerManager class responsible for coordinating player inventory access and providing save and load entry points.
*/

using UnityEngine;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] string username;

    [SerializeField] GameObject inventoryManager;

    InventoryManager playerInventory;

    PlayerData playerData;

    void Awake()
    {
        // Create new player
        username = "crambite";
        PetData startingPetData = new PetData("Doggo", 1, 0, 100, 0);
        List<PetData> startingPets = new List<PetData>{startingPetData};
        playerData = new PlayerData(username, startingPets);
    }

    void Start()
    {
        if (!inventoryManager.TryGetComponent(out playerInventory))
        {
            return;
        }
        
        LoadData();

        playerInventory.SetCurrentPet("Doggo");
    }

    /// <summary>
    /// Add new pet to inventory.
    /// </summary>
    /// <param name="petName"> Name of pet</param>
    public void AddNewPet(string petName)
    {
        playerInventory.AddPetToInventory(petName);
    }
    
    /// <summary>
    /// Updates the PlayerData object with the username and current data for each owned pet.
    /// </summary>
    public void SaveData()
    {
        if (playerInventory == null)
        {
            return;
        }

        // Save all the pet data into a list and pass it to playerData
        List<PetData> ownedPetData = new List<PetData>();

        foreach (GameObject pet in playerInventory.petInventory.Values)
        {
            if (!pet.TryGetComponent<PetManager>(out PetManager petManager))
            {
                continue;
            }

            petManager.SavePetData();
            ownedPetData.Add(petManager.petData);
        }

        playerData = new PlayerData(username, ownedPetData);

        // FOR DEBUGGING PURPOSES
        Debug.Log($"Saved Player Data:\nUsername: {playerData.username}");
        foreach (PetData petData in playerData.ownedPetData)
        {
            Debug.Log($"Pet: {petData.petName}, Level: {petData.currentLevel}, EXP: {petData.currentExp}, EXP Multiplier: {petData.currentExpMultiplierPercentage}%, Bond: {petData.bondMeterPercentage}%");
        }
    }

    /// <summary>
    /// Restores the username and owned pets from the current PlayerData object.
    /// </summary>
    public void LoadData()
    {
        username = playerData.username;
        playerInventory.petInventory.Clear();
        playerInventory.LoadInventory(playerData.ownedPetData);
    }

    // Temperory for testing
    public void SwitchToDog()
    {
        playerInventory.SetCurrentPet("Doggo");
    }

    // Temperory for testing
    public void SwitchToCat()
    {
        playerInventory.SetCurrentPet("Cat");
    }

    // Temperory for testing
    public void SwitchToRabbit()
    {
        playerInventory.SetCurrentPet("Rabbit");
    }
}
