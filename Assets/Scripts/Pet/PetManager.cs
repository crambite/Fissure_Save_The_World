/*
    Daven Lim
    14/11/2026
    PetManagement class responsible for managing an individual pet's information and coordinating its leveling and bonding systems.
*/

using UnityEngine;

[RequireComponent(typeof(PetAnimationManager))]
public class PetManager : MonoBehaviour
{
    public string petName;

    [SerializeField] string description;
    
    public PetLevel petLevel {get; private set;}

    public PetBond petBond {get; private set;}

    public PetData petData {get; private set;}

    public PetAnimationManager petAnimationManager {get; private set;}

    void Awake()
    {
        petLevel = new PetLevel();
        petBond = new PetBond();

        petData = new PetData(petName, petLevel.currentLevel, petLevel.currentExp, petLevel.currentExpMultiplierPercentage, petBond.currentBondMeterPercentage);

        petAnimationManager = GetComponent<PetAnimationManager>();

        petBond.petAnimationManager = petAnimationManager;

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        LoadConfigData();
    }

    void LateUpdate()
    {
        Camera activeCamera = Camera.main;
        if (activeCamera == null)
        {
            return;
        }

        // Turn towards the camera while keeping the pet upright
        Vector3 direction = activeCamera.transform.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.000001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    void OnEnable()
    {
        // Subscribe to bond increases to update the EXP multiplier
        petBond.OnBondIncrease += petLevel.IncreaseExpMultiplier;
    }

    void OnDisable()
    {
        // Unsubscribe to bond increases to update the EXP multiplier
        petBond.OnBondIncrease -= petLevel.IncreaseExpMultiplier;
    }

    /// <summary>
    /// Loads the pet settings from GameConfig
    /// </summary>
    void LoadConfigData()
    {
        if (GameConfig.Pet == null)
        {
            return;
        }

        petLevel.LoadConfigData(GameConfig.Pet);
    }

    /// <summary>
    /// Updates the existing PetData object with the pet's current information and progression
    /// </summary>
    public void SavePetData()
    {
        petData.petName = petName;
        petData.currentLevel = petLevel.currentLevel;
        petData.currentExp = petLevel.currentExp;
        petData.currentExpMultiplierPercentage = petLevel.currentExpMultiplierPercentage;
        petData.bondMeterPercentage = petBond.currentBondMeterPercentage;
    }

    /// <summary>
    /// Loads the pet's saved information and progression from the supplied data
    /// </summary>
    /// <param name="petData"> The saved data of the pet </param>
    public void LoadPetData(PetData petData)
    {
        this.petData = petData;
        petName = petData.petName;
        petLevel.currentLevel = petData.currentLevel;
        petLevel.currentExp = petData.currentExp;
        petLevel.currentExpMultiplierPercentage = petData.currentExpMultiplierPercentage;
        if (GameConfig.Pet != null)
        {
            petLevel.LoadConfigData(GameConfig.Pet);
        }
        else
        {
            petLevel.CalculateNextLevelExp();
        }
        petBond.currentBondMeterPercentage = petData.bondMeterPercentage;
    }
}
