/*
    Daven Lim
    15/11/2026
    BondManager class responsible for handling play and petting interactions to increase the current pet's bond.
*/

using UnityEngine;

public class BondManager : MonoBehaviour
{   
    [Header("Setup")]
    PetManager petManager;
    
    [Header("Play")]
    [SerializeField] int playBondIncrease;

    [SerializeField] GameObject toy;

    [Tooltip("Same time as play animation")]
    [SerializeField] float cooldownSeconds;

    public float requiredMoveTimeSeconds;

    public GameObject spawnedToy {get; private set;}

    [Header("Feed")]

    [SerializeField] GameObject foodItem;

    public int feedBondIncrease;

    public int foodToIncreaseBond;

    public int currentFoodAmount {get; private set;}
    
    [Tooltip("Same time as feed animation")]
    [SerializeField] float timeBetweenFeedSeconds;


    private AudioManager audioManager;

    float feedTimer;

    /// <summary>
    /// Checks if a pet is equipped and the feed cooldown is over
    /// </summary>
    public bool CanFeed => petManager != null && feedTimer >= timeBetweenFeedSeconds;

    void Awake()
    {
        // Allow player to feed instantly
        feedTimer = timeBetweenFeedSeconds;
    }

    void Start()
    {
        LoadConfigData();
        audioManager = GetComponent<AudioManager>();
    }

    void Update()
    {
        SwapCurrentPet(InventoryManager.currentPet);

        feedTimer += Time.deltaTime;
    }

    /// <summary>
    /// Loads the bond settings from GameConfig
    /// </summary>
    void LoadConfigData()
    {
        if (GameConfig.Bond == null)
        {
            return;
        }

        playBondIncrease = GameConfig.Bond.playBondIncrease;
        feedBondIncrease = GameConfig.Bond.feedBondIncrease;
        foodToIncreaseBond = GameConfig.Bond.foodToIncreaseBond;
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
    /// Spawns the item directly on the tracked image or at the bond manager for UI buttons
    /// </summary>
    /// <param name="prefab"> Item to spawn </param>
    /// <param name="trackedImage"> Image detected by the camera </param>
    GameObject SpawnItem(GameObject prefab, Transform trackedImage)
    {
        Transform spawnPoint = trackedImage != null ? trackedImage : transform;

        return Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
    }

    /// <summary>
    /// Plays with the current pet to increase its bond
    /// </summary>
    public void StartPlay(Transform trackedImage)
    {
        if (petManager == null)
        {
            return;
        }

        // Spawn a new toy for the player to interact with
        spawnedToy = SpawnItem(toy, trackedImage);
        
        ToyManager spawnedToyManager = spawnedToy.GetComponent<ToyManager>();
        audioManager.PlayWithPet();
        spawnedToyManager.SetRequiredMoveTime(requiredMoveTimeSeconds, cooldownSeconds);

        // Subscribe to the finished play event
        spawnedToyManager.FinishedPlay += EndPlay;
    }

    /// <summary>
    /// Ends the play session
    /// </summary>
    void EndPlay()
    {
        audioManager.EndPlay();
        // Trigger the pet's native play function
        petManager.petBond.Play(playBondIncrease);

        Debug.Log($"Pet current bond: {petManager.petBond.currentBondMeterPercentage}");
    }

    /// <summary>
    /// Starts the feed session
    /// </summary>
    /// <param name="trackedImage"> Image to spawn the food on when feeding through AR </param>
    /// <returns> Spawned food item or null if the pet cannot be fed </returns>
    public GameObject StartFeed(Transform trackedImage)
    {
        if (!CanFeed)
        {
            if (petManager != null)
            {
                Debug.Log($"Feed cooldown not over! Wait {timeBetweenFeedSeconds - feedTimer} seconds.");
            }

            return null;
        }

        Debug.Log("Food spawned");
        audioManager.Eat();

        // Spawn the food item
        GameObject spawnedFoodItem = SpawnItem(foodItem, trackedImage);
        feedTimer = 0f;

        FoodManager foodManager = spawnedFoodItem.GetComponent<FoodManager>();
        
        // Subscribe to the pet fed event
        foodManager.PetFed += EndFeed;

        return spawnedFoodItem;
    }

    /// <summary>
    /// Ends the feed session
    /// </summary>
    void EndFeed()
    {
        // Incerase the current amount of food
        currentFoodAmount += 1;

        if (currentFoodAmount < foodToIncreaseBond)
        {   
            // Reset timer
            feedTimer = 0;

            return;
        }
        audioManager.EndEat();
        // Trigger the pet's native feed function and give it bond xp
        petManager.petBond.Feed(feedBondIncrease);

        // Reset the current amount of food
        currentFoodAmount = 0;

        // Reset timer
        feedTimer = 0;

        Debug.Log($"Pet current bond: {petManager.petBond.currentBondMeterPercentage}");
    }
}
