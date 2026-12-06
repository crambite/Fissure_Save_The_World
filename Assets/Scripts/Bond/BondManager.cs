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

    public float requiredMoveTimeSeconds;

    public GameObject spawnedToy {get; private set;}

    bool toySpawned;

    [Header("Feed")]

    [SerializeField] GameObject foodItem;

    public int feedBondIncrease;

    public int foodToIncreaseBond;

    public int currentFoodAmount {get; private set;}
    
    [Tooltip("Same time as feed animation")]
    [SerializeField] float timeBetweenFeedSeconds;

    float feedTimer;

    void Awake()
    {
        // Allow player to feed instantly
        feedTimer = timeBetweenFeedSeconds;

        // Allow toy to be spawned
        toySpawned = false;
    }

    void Update()
    {
        SwapCurrentPet(InventoryManager.currentPet);

        feedTimer += Time.deltaTime;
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
    public void StartPlay()
    {
        if (petManager == null)
        {
            return;
        }

        // Ensure that the user has not spawned the toy
        if (toySpawned)
        {
            return;
        }

        // Prevent the user from spawning another toy
        toySpawned = true;

        // Spawn a new toy for the player to interact with
        spawnedToy = Instantiate(toy, transform.position, transform.rotation);
        
        ToyManager spawnedToyManager = spawnedToy.GetComponent<ToyManager>();

        spawnedToyManager.SetRequiredMoveTime(requiredMoveTimeSeconds);

        // Subscribe to the finished play event
        spawnedToyManager.FinishedPlay += EndPlay;
    }

    /// <summary>
    /// Ends the play session
    /// </summary>
    void EndPlay()
    {
        // Trigger the pet's native play function
        petManager.petBond.Play(playBondIncrease);

        Debug.Log($"Pet current bond: {petManager.petBond.currentBondMeterPercentage}");
    }

    /// <summary>
    /// Destroys the spawned toy gameObject
    /// </summary>
    public void Despawntoy()
    {
        if (spawnedToy == null)
        {
            return;
        }

        Destroy(spawnedToy);

        // Allow toy to be spawned again
        toySpawned = false;
    }

    /// <summary>
    /// Starts the feed session
    /// </summary>
    public void StartFeed()
    {
        if (petManager == null)
        {
            return;
        }

        if (feedTimer < timeBetweenFeedSeconds)
        {
            Debug.Log($"Feed cooldown not over! Wait {timeBetweenFeedSeconds - feedTimer} seconds.");

            return;
        }   

        Debug.Log("Food spawned");

        // Spawn the food item
        GameObject spawnedFoodItem = Instantiate(foodItem, transform.position, transform.rotation);

        FoodManager foodManager = spawnedFoodItem.GetComponent<FoodManager>();
        
        // Subscribe to the pet fed event
        foodManager.PetFed += EndFeed;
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

        // Trigger the pet's native feed function
        petManager.petBond.Feed(feedBondIncrease);

        // Reset the current amount of food
        currentFoodAmount = 0;

        // Reset timer
        feedTimer = 0;

        Debug.Log($"Pet current bond: {petManager.petBond.currentBondMeterPercentage}");
    }
}