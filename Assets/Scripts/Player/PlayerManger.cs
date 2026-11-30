/*
    Daven Lim
    16/11/2026
    PlayerManager class responsible for coordinating player inventory access and providing save and load entry points.
*/

using UnityEngine;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    [SerializeField] string username;

    public InventoryManager inventoryManager;

    public PlayerData playerData {get; private set;}

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Create new player
        username = "";
        PetData startingPetData = new PetData("Doggo", 1, 0, 100, 0);
        List<PetData> startingPets = new List<PetData>{startingPetData};
        playerData = new PlayerData(username, startingPets);
    }

    void Start()
    {
        LoadPlayerData(playerData);

        inventoryManager.SetCurrentPet("Doggo");
    }

    /// <summary>
    /// Sets the name of the player
    /// </summary>
    public void SetPlayerName(string username)
    {
        this.username = username; 
    }

    /// <summary>
    /// Add new pet to inventory
    /// </summary>
    /// <param name="petName"> Name of pet</param>
    public void AddNewPet(string petName)
    {
        inventoryManager.AddPetToInventory(petName);
    }
    
    /// <summary>
    /// Updates the PlayerData object with the username and current data for each owned pet
    /// </summary>
    public void SaveCurrentPlayerData()
    {
        if (inventoryManager == null)
        {
            return;
        }

        inventoryManager.SaveCurrentPetData();

        playerData = new PlayerData(username, inventoryManager.ownedPetData);   // Use inventoryManager.ownedPetData because it contains the current data of the pets

        // FOR DEBUGGING PURPOSES
        Debug.Log($"Saved Player Data:\nUsername: {playerData.username}");
        foreach (PetData petData in playerData.ownedPetData)
        {
            Debug.Log($"Pet: {petData.petName}, Level: {petData.currentLevel}, EXP: {petData.currentExp}, EXP Multiplier: {petData.currentExpMultiplierPercentage}%, Bond: {petData.bondMeterPercentage}%");
        }
    }

    /// <summary>
    /// Restores the username and owned pets from the current PlayerData object
    /// </summary>
    public void LoadPlayerData(PlayerData playerData)
    {
        this.playerData = playerData;

        username = playerData.username;
        inventoryManager.LoadPetInventory(playerData.ownedPetData);

        // FOR DEBUGGING PURPOSES
        Debug.Log(username);
        foreach (PetData petData in playerData.ownedPetData)
        {
            Debug.Log($"Pet: {petData.petName}, Level: {petData.currentLevel}, EXP: {petData.currentExp}, EXP Multiplier: {petData.currentExpMultiplierPercentage}%, Bond: {petData.bondMeterPercentage}%");
        }
    }
}
