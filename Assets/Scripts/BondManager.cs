/*
    Daven Lim
    15/11/2026
    BondManager class responsible for handling play and petting interactions to increase the current pet's bond.
*/

using UnityEngine;

public class BondManager : MonoBehaviour
{
    [SerializeField] GameObject currentPet;

    PetManager currentPetManager;

    void Start()
    {
        currentPet.TryGetComponent<PetManager>(out currentPetManager);
    }

    /// <summary>
    /// Plays with the current pet to increase its bond
    /// </summary>
    public void Play()
    {
        currentPetManager.petBond.Play();
        Debug.Log($"Pet current bond: {currentPetManager.petBond.currentBondMeterPercentage}");
    }

    /// <summary>
    /// Pets the current pet to increase its bond
    /// </summary>
    public void Pet()
    {
        currentPetManager.petBond.Pet();
        Debug.Log($"Pet current bond: {currentPetManager.petBond.currentBondMeterPercentage}");
    }
}
