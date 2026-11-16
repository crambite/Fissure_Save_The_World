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
    /// <summary>
    /// Triggered when current pet is swapped
    /// </summary>
    public event Action<GameObject> SwapCurrentPet;

    [SerializeField] List<GameObject> petList = new List<GameObject>();

    Dictionary<string, GameObject> petDictionary = new Dictionary<string, GameObject>();

    public Dictionary<string, GameObject> petInventory {get; private set;} = new Dictionary<string, GameObject>();

    public GameObject currentPet {get; private set;}

    void Awake()
    {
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
    /// Adds a new pet to the inventory.
    /// </summary>
    /// <param name="petName">Name of the pet </param>
    public void AddPetToInventory(string petName)
    {
        // Prevent duplicate of pets
        if (petInventory.ContainsKey(petName))
        {
            return;
        }

        // Ensure that pet exists
        if (!petDictionary.ContainsKey(petName))
        {
            return;
        }

        petInventory.Add(petName, petDictionary[petName]);
    }

    /// <summary>
    /// Sets the current pet to the pet stored under the specified inventory name.
    /// </summary>
    /// <param name="petName"> Name of the pet </param>
    public void SetCurrentPet(string petName)
    {
        // Make sure player owns the pet
        if (!petInventory.ContainsKey(petName))
        {
            Debug.Log($"Player does not own {petName}");

            return;
        }

        // Ensure that pet exists
        if (!petDictionary.ContainsKey(petName))
        {
            Debug.Log($"No {petName} in the game");

            return;
        }

        currentPet = petInventory[petName];

        SwapCurrentPet?.Invoke(currentPet);
    }
    
    /// <summary>
    /// Loads each owned pet's saved data and adds the pet to the inventory.
    /// </summary>
    /// <param name="ownedPetData"> The saved data for the player's owned pets </param>
    public void LoadInventory(List<PetData> ownedPetData)
    {
        foreach (PetData petData in ownedPetData)
        {
            // Ensure that pet exists
            if (!petDictionary.ContainsKey(petData.petName))
            {
                continue;
            }

            // Get game object of pet and load it's data
            petDictionary[petData.petName].TryGetComponent<PetManager>(out PetManager loadedPetManager);

            loadedPetManager.LoadPetData(petData);

            petInventory.Add(petData.petName, petDictionary[petData.petName]);
        }
    }
}
