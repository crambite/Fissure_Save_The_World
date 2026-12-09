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

    [SerializeField, Min(0f)] float petDistanceFromRift = 0.75f;

    GameObject spawnedRift;
    bool encounterActive;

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
        if (pet == null)
        {
            petManager = null;
            return;
        }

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
    public bool TryStartRift(Transform card, Transform viewer)
    {
        if (timer > 0f || encounterActive || petManager == null ||
            petManager.gameObject != InventoryManager.currentPet)
        {
            return false;
        }

        // Place the rift at the scanned card
        Vector3 position = card.position;
        Quaternion rotation = card.rotation * rift.transform.rotation;
        if (spawnedRift == null)
        {
            spawnedRift = Instantiate(rift, position, rotation, transform);
        }
        else
        {
            spawnedRift.transform.SetPositionAndRotation(position, rotation);
        }

        // Keep the pet on the camera side of the rift at the same height
        Vector3 towardsViewer = Vector3.ProjectOnPlane(viewer.position - position, Vector3.up);
        Vector3 offset = Vector3.ClampMagnitude(towardsViewer * 0.5f, petDistanceFromRift);
        if (towardsViewer.sqrMagnitude < 0.000001f)
        {
            offset = Vector3.ProjectOnPlane(viewer.up, Vector3.up).normalized * petDistanceFromRift;
        }
        petManager.transform.position = position + offset;

        encounterActive = true;
        StartRiftCooldown();
        StartQTE?.Invoke();
        return true;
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
        encounterActive = false;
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
