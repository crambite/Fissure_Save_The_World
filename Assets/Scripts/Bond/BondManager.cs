/*
    Daven Lim
    15/11/2026
    BondManager class responsible for handling play and petting interactions to increase the current pet's bond.
*/

using UnityEngine;

public class BondManager : MonoBehaviour
{
    PetManager petManager;
    
    [SerializeField] int playBondIncrease;

    [SerializeField] int petBondIncrease;

    void Update()
    {
        SwapCurrentPet(InventoryManager.currentPet);
    }

    /// <summary>
    /// Swaps the pet who gains the bond to the currently equipped one
    /// </summary>
    /// <param name="pet"> Gameobject of the pet </param>
    void SwapCurrentPet(GameObject pet)
    {
        pet.TryGetComponent<PetManager>(out PetManager currentPetManager);

        // Ensure that it is a different pet
        if (currentPetManager == petManager)
        {
            return;
        }

        petManager = currentPetManager;

        Debug.Log($"Current bond pet: {petManager.petName}");
    }

    /// <summary>
    /// Plays with the current pet to increase its bond
    /// </summary>
    public void Play()
    {
        if (petManager == null)
        {
            return;
        }

        // Inform the pet animation manager to change the animation to play
        petManager.petAnimationManager.SetPetState(PetState.play);

        petManager.petBond.Play(playBondIncrease);
        Debug.Log($"Pet current bond: {petManager.petBond.currentBondMeterPercentage}");
    }

    /// <summary>
    /// Pets the current pet to increase its bond
    /// </summary>
    public void Pet()
    {
        if (petManager == null)
        {
            return;
        }

        // Inform the pet animation manager to change the animation to pet
        petManager.petAnimationManager.SetPetState(PetState.pet);

        petManager.petBond.Pet(petBondIncrease);
        Debug.Log($"Pet current bond: {petManager.petBond.currentBondMeterPercentage}");
    }
}
