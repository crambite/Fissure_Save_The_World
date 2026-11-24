/*
    Daven Lim
    15/11/2026
    BondManager class responsible for handling play and petting interactions to increase the current pet's bond.
*/

using UnityEngine;

public class BondManager : MonoBehaviour
{
    [SerializeField] InventoryManager inventoryManager;

    PetManager currentPetManager;

    void OnEnable()
    {
        // Subscribe to the SwapCurrentPet event to swap the current pet 
        inventoryManager.SwapCurrentPet += SwapCurrentPet;
    }

    void OnDisable()
    {
        // Unsubscribe to the SwapCurrentPet event to swap the current pet
        inventoryManager.SwapCurrentPet -= SwapCurrentPet;
    }

    /// <summary>
    /// Swaps the pet who gains the bond to the currently equipped one
    /// </summary>
    /// <param name="pet"> Gameobject of the pet </param>
    void SwapCurrentPet(GameObject pet)
    {
        pet.TryGetComponent<PetManager>(out currentPetManager);

        Debug.Log($"Current bond pet: {currentPetManager.petName}");
    }

    /// <summary>
    /// Plays with the current pet to increase its bond
    /// </summary>
    public void Play()
    {
        if (currentPetManager == null)
        {
            return;
        }

        // Inform the pet animation manager to change the animation to play
        currentPetManager.petAnimationManager.SetPetState(PetState.play);

        currentPetManager.petBond.Play(5);
        Debug.Log($"Pet current bond: {currentPetManager.petBond.currentBondMeterPercentage}");
    }

    /// <summary>
    /// Pets the current pet to increase its bond
    /// </summary>
    public void Pet()
    {
        if (currentPetManager == null)
        {
            return;
        }

        // Inform the pet animation manager to change the animation to pet
        currentPetManager.petAnimationManager.SetPetState(PetState.pet);

        currentPetManager.petBond.Pet(2);
        Debug.Log($"Pet current bond: {currentPetManager.petBond.currentBondMeterPercentage}");
    }
}
