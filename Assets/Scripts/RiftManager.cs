/*
    Daven Lim
    14/11/2026
    RiftManager class responsible for spawning rifts, handling rift completion, and awarding experience points to the current pet.
*/

using UnityEngine;
using System;

public enum RiftOutcome
{
    Won,
    Lost,
}

public class RiftManager : MonoBehaviour
{
    /// <summary>
    /// Triggered when the rift starts
    /// </summary>
    public event Action StartQTE;

    [SerializeField] GameObject rift;

    [SerializeField] int expDropped;

    PetManager currentPetManager;

    [SerializeField] float riftCooldown;

    float timer;

    [SerializeField] InventoryManager inventoryManager;

    [SerializeField] QTEManager qteManager;

    RiftOutcome riftOutcome;

    void OnEnable()
    {
        // Subscribe to the SwapCurrentPet event to swap the current pet 
        inventoryManager.SwapCurrentPet += SwapCurrentPet;

        // Subscribe to the QTEOutcome event to determine the outcome of the rift
        qteManager.QTEOutcome += RiftCompleted;
    }

    void OnDisable()
    {
        // Unsubscribe to the SwapCurrentPet event to swap the current pet
        inventoryManager.SwapCurrentPet -= SwapCurrentPet;

        // Unsubscribe to the QTEOutcome event to determine the outcome of the rift
        qteManager.QTEOutcome -= RiftCompleted;
    }

    void Update()
    {
        timer -= Time.deltaTime;
    }

    /// <summary>
    /// Swaps the pet who gains the Exp to the currently equipped one
    /// </summary>
    /// <param name="pet"> Gameobject of the pet </param>
    void SwapCurrentPet(GameObject pet)
    {
        pet.TryGetComponent<PetManager>(out currentPetManager);

        Debug.Log($"Current rift pet: {currentPetManager.petName}");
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

        // Show the rift
        rift.SetActive(true);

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
        // Hide the rift
        rift.SetActive(false);

        switch (outcome)
        {
            case RiftOutcome.Won:
                Debug.Log("Rift Won");

                DispenseXP();

                break;

            case RiftOutcome.Lost:
                Debug.Log("Rift Lost");
                break;
        }
    }

    /// <summary>
    /// Dispense XP to current active pet
    /// </summary>
    void DispenseXP()
    {
        currentPetManager.petLevel.AddExp(expDropped);

        Debug.Log($"{currentPetManager.petName} gained {expDropped} XP!");
    }
}
