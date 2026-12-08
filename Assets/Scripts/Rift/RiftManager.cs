/*
    Daven Lim
    14/11/2026
    RiftManager class responsible for spawning rifts, handling rift completion, and awarding experience points to the current pet.
*/

using UnityEngine;
using System;
using System.Collections.Generic;

public enum RiftOutcome
{
    Won,
    Lost,
    InProgress
}

public class RiftManager : MonoBehaviour
{
    /// <summary>
    /// Triggered when the rift starts
    /// </summary>
    public event Action StartQTE;

    [SerializeField] GameObject rift;

    public int expDropped;

    public PetManager petManager {get; private set;}

    [SerializeField] float riftCooldown;

    float timer;

    [SerializeField] QTEManager qteManager;

    PlayerManager playerManager;

    public RiftOutcome riftOutcome {get; private set;}

    public List<string> rewardsGained {get; private set;} = new List<string>();

    [Header("Drop rate, chance is 1 / userInput")]
    [SerializeField] int verityChance;

    [SerializeField] int gengarChance;

    void OnEnable()
    {
        // Subscribe to the QTEOutcome event to determine the outcome of the rift
        qteManager.QTEOutcome += RiftCompleted;
    }

    void OnDisable()
    {
        // Unsubscribe to the QTEOutcome event to determine the outcome of the rift
        qteManager.QTEOutcome -= RiftCompleted;
    }

    void Awake()
    {
        riftOutcome = RiftOutcome.InProgress;
    }

    void Start()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();
        LoadConfigData();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        SwapCurrentPet(InventoryManager.currentPet);
    }

    /// <summary>
    /// Loads the rift settings from GameConfig
    /// </summary>
    void LoadConfigData()
    {
        if (GameConfig.Rift == null)
        {
            return;
        }

        expDropped = GameConfig.Rift.expDropped;
        riftCooldown = GameConfig.Rift.riftCooldown;
        verityChance = GameConfig.Rift.verityChance;
        gengarChance = GameConfig.Rift.gengarChance;
    }

    /// <summary>
    /// Swaps the pet who gains the Exp to the currently equipped one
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

        Debug.Log($"Current rift pet: {petManager.petName}");
    }

    /// <summary>
    /// Spawns a rift once the cooldown is over and notifies the quick-time event script to start
    /// </summary>
    public void StartRift()
    {
        // Ensure that cooldown is over
        if (timer > 0)
        {
            Debug.Log($"Rift cooldown is not over. Time remaining {timer} seconds");

            return;
        }

        // Start the cooldown for the rift;
        StartRiftCooldown();

        Instantiate(rift, transform.position, rift.transform.rotation);

        StartQTE?.Invoke();
    }

    /// <summary>
    /// Set the timer to the RiftCooldown
    /// </summary>
    void StartRiftCooldown()
    {
        timer = riftCooldown;
    }

    /// <summary>
    /// Despawns the completed rift, displays the outcome, and dispenses rewards
    /// </summary>
    /// <param name="outcome"> Whether the player won or lost the quick-time event </param>
    void RiftCompleted(RiftOutcome outcome)
    {
        switch (outcome)
        {
            case RiftOutcome.Won:
                Debug.Log("Rift Won");

                DispenseXP();

                DispenseRewards();

                riftOutcome = RiftOutcome.Won;

                break;

            case RiftOutcome.Lost:
                Debug.Log("Rift Lost");

                riftOutcome = RiftOutcome.Lost;

                break;
        }
    }

    /// <summary>
    /// Dispense XP to current active pet
    /// </summary>
    void DispenseXP()
    {
        petManager.petLevel.AddExp(expDropped);

        Debug.Log($"{petManager.petName} gained {expDropped} XP!");
    }

    /// <summary>
    /// Dispense rewards to the player
    /// </summary>
    void DispenseRewards()
    {
        int verityAttempt = UnityEngine.Random.Range(1, verityChance + 1);

        int gengarAttempt = UnityEngine.Random.Range(1, gengarChance + 1);

        if (verityAttempt == 1)
        {
            playerManager.AddNewPet("Verity");

            rewardsGained.Add("Verity");
        }

        if (gengarAttempt == 1)
        {
            playerManager.AddNewPet("Gengar");

            rewardsGained.Add("Gengar");
        }
    }
}
