/*
    Daven Lim
    16/11/2026
    InventoryManager class responsible for tracking owned pets and selecting the current pet.
*/

using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{   
    public static InventoryManager Instance;

    [SerializeField] List<GameObject> petList = new List<GameObject>();

    

    Dictionary<string, GameObject> petDictionary = new Dictionary<string, GameObject>();

    public List<PetData> ownedPetData {get; private set;} = new List<PetData>();

    public static GameObject currentPet {get; private set;}
    
    private PetInventoryUIManager petUI;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitialiseDictionary();
    }
    

    /// <summary>
    /// Fills the pet dictionary with the pets available
    /// </summary>
    public void InitialiseDictionary()
    {
        foreach (GameObject pet in petList)
        {
            if (!pet.TryGetComponent<PetManager>(out PetManager petManager))
            {
                continue;
            }

            petDictionary.Add(petManager.petName, pet);
        }
    }

    /// <summary>
    /// Adds a new pet to the inventory
    /// </summary>
    /// <param name="petName">Name of the pet </param>
    public void AddPetToInventory(string petName)
    {
        // Prevent duplicate of pets
        if (CheckIfPetOwned(petName))
        {
            return;
        }

        // Ensure that pet exists
        if (!petDictionary.ContainsKey(petName))
        {
            return;
        }

        // Spawn pet to load PetManager class
        GameObject addedPet = Instantiate(petDictionary[petName], transform.position, transform.rotation);

        addedPet.TryGetComponent<PetManager>(out PetManager addedPetManager);

        ownedPetData.Add(addedPetManager.petData);

        Destroy(addedPet);
    }

    /// <summary>
    /// Sets the current pet to the pet stored under the specified inventory name
    /// </summary>
    /// <param name="petName"> Name of the pet </param>
    public void SetCurrentPet(string petName)
    {
        // Make sure player owns the pet
        if (!CheckIfPetOwned(petName))
        {
            Debug.LogError($"Player does not own {petName}");
            PetInventoryUIManager petUI = FindFirstObjectByType<PetInventoryUIManager>();
            if (petUI != null)
            {
                petUI.ToggleErrorPanel();
            }

            return;
        }

        // Ensure that pet exists
        if (!petDictionary.ContainsKey(petName))
        {
            Debug.LogError($"No {petName} in the game");

            return;
        }

        // Destroy the previous equipped pet 
        if (currentPet != null)
        {
            currentPet.TryGetComponent<PetManager>(out PetManager petManager);

            Debug.Log(petManager.petName);

            petManager.SavePetData();

            SavePetData(petManager);

            Destroy(currentPet);
        }

        // Spawn current equipped pet
        currentPet = Instantiate(petDictionary[petName], transform.position, transform.rotation);

        LoadPetData(currentPet); 
    }
    
    /// <summary>
    /// Save pet data to ownedPetData
    /// </summary>
    /// <param name="petManager"></param>
    void SavePetData(PetManager petManager)
    {
        foreach (PetData petData in ownedPetData)
        {
            if (petData.petName != petManager.petName)
            {
                continue;
            }
            
            // Replace old data with new data
            petData.currentLevel = petManager.petData.currentLevel;
            petData.currentExp = petManager.petData.currentExp;
            petData.currentExpMultiplierPercentage = petManager.petData.currentExpMultiplierPercentage;
            petData.bondMeterPercentage = petManager.petData.bondMeterPercentage;
        }
    }

    /// <summary>
    /// Save data of currently equipped pet
    /// </summary>
    public void SaveCurrentPetData()
    {
        currentPet.TryGetComponent<PetManager>(out PetManager petManager);

        petManager.SavePetData();

        SavePetData(petManager);
    }

    /// <summary>
    /// Loads the data of a pet
    /// </summary>
    public void LoadPetData(GameObject currentPet)
    {
        foreach(PetData petData in ownedPetData)
        {
            // Ensure that pet exists
            if (!petDictionary.ContainsKey(petData.petName))
            {
                continue;
            }

            currentPet.TryGetComponent<PetManager>(out PetManager currentPetManager);

            // Ensure that the data is from the correct pet
            if (currentPetManager.petName != petData.petName)
            {
                continue;
            }

            currentPetManager.LoadPetData(petData);
        }
    }

    /// <summary>
    /// Discards the previous account's equipped pet before equipping the starter
    /// </summary>
    public void ResetPetInventory(List<PetData> startingPets)
    {
        if (currentPet != null)
        {
            currentPet.SetActive(false);
            Destroy(currentPet);
            currentPet = null;
        }

        LoadPetInventory(startingPets);
        SetCurrentPet(startingPets[0].petName);
    }

    /// <summary>
    /// Loads each owned pet's saved data and adds the pet to the inventory
    /// </summary>
    /// <param name="ownedPetData"> The saved data for the player's owned pets </param>
    public void LoadPetInventory(List<PetData> ownedPetData)
    {
        this.ownedPetData = ownedPetData;

        if (currentPet != null) 
        { 
            LoadPetData(currentPet); 
        } 
    }

    /// <summary>
    /// Check if player owns a particular pet
    /// </summary>
    /// <param name="petName"> Name of pet </param>
    /// <returns> True if pet is owned </returns>
    bool CheckIfPetOwned(string petName)
    {
        foreach (PetData petData in ownedPetData)
        {
            if (petName != petData.petName)
            {
                continue;
            }

            return true;
        }

        return false;
    }
}
