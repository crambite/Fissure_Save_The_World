/*
    Daven Lim
    14/11/2026
    RiftManager class responsible for spawning rifts, handling rift completion, and awarding experience points to the current pet.
*/

using UnityEngine;

public class RiftManager : MonoBehaviour
{
    [SerializeField] GameObject rift;

    [SerializeField] GameObject currentPet;

    [SerializeField] int ExpDropped;

    PetManager currentPetManager;

    [SerializeField] float riftCooldown;

    float countdownTimeElapsed;

    public enum RiftOutcome
    {
        Won,
        Lost
    }

    RiftOutcome riftOutcome;

    void Start()
    {
        SpawnRift();
    }

    /// <summary>
    /// Spawns a rift once the cooldown is over and notifies the quick-time event script to start
    /// </summary>
    void SpawnRift()
    {
        // Show the rift
        rift.SetActive(true);
    }

    /// <summary>
    /// FOR TESTING ONLY, MAIN FUNCTION IS RiftCompleted
    /// </summary>
    public void TestRiftComplete()
    {
        // Hide the rift
        rift.SetActive(false);

        DispenseXP();

        Debug.Log("Rift Completed");
        Debug.Log($"Pet current Exp: {currentPetManager.petLevel.currentExp}");
        Debug.Log($"Pet current Level: {currentPetManager.petLevel.currentLevel}");

        Invoke(nameof(SpawnRift), 5);
    }

    /// <summary>
    /// Despawns the completed rift, displays the outcome, and dispenses rewards
    /// </summary>
    /// <param name="outcome"> Whether the player won or lost the quick-time event </param>
    void RiftCompleted(RiftOutcome outcome)
    {
        // Hide the rift
        rift.SetActive(false);

        DispenseXP();

        Debug.Log("Rift Completed");
    }

    /// <summary>
    /// Dispense XP to current active pet
    /// </summary>
    void DispenseXP()
    {
        currentPet.TryGetComponent<PetManager>(out currentPetManager);

        currentPetManager?.petLevel.AddExp(ExpDropped);
    }
}
