/*
    Daven Lim
    14/11/2026
    PetManagement class responsible for managing an individual pet's information and coordinating its leveling and bonding systems.
*/

using UnityEngine;

public class PetManagement : MonoBehaviour
{
    [SerializeField] string petName;

    [SerializeField] string description;
    
    public PetLevel petLevel {get; private set;}

    public PetBond petBond {get; private set;}

    void Awake()
    {
        petLevel = new PetLevel();
        petBond = new PetBond();

        LoadPetData();
    }

    void OnEnable()
    {
        // Subscribe to bond increases to update the EXP multiplier
        petBond.OnBondIncrease += petLevel.IncreaseMultiplier;
    }

    void OnDisable()
    {
        // Unsubscribe to bond increases to update the EXP multiplier
        petBond.OnBondIncrease -= petLevel.IncreaseMultiplier;
    }

    public void SavePetData()
    {
        PetData petData = new PetData(petName, description, petLevel.currentLevel, petLevel.currentExp, petLevel.currentMultiplierExpPercentage, petBond.currentBondMeterPercentage);
        
        string petDataJson = JsonUtility.ToJson(petData);

        // Save to database code here
    }

    void LoadPetData()
    {
        // Load from database code here
    }
}
