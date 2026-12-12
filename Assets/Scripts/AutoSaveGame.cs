/*
    Daven Lim
    5/12/26
    Autosave the player's data according to how long the autosave is set as
*/

using UnityEngine;

public class AutoSaveGame : MonoBehaviour
{
    public static AutoSaveGame Instance;

    PlayerManager playerManager;

    DatabaseManager databaseManager;

    [SerializeField] float timeBetweenSavesSeconds;

    float timer = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();    

        databaseManager = DatabaseManager.Instance; 
    }

    void Update()
    {
        if (!AuthManager.UserIsLoggedIn)
        {
            timer = 0;
            return;
        }

        timer += Time.deltaTime;

        // Ensure that the time between saves has reached
        if (timer < timeBetweenSavesSeconds)
        {
            return;
        }

        SaveGame();

        // Reset timer
        timer = 0;
    }

    /// <summary>
    /// Saves the player data to the database
    /// </summary>
    void SaveGame()
    {
        playerManager.SaveCurrentPlayerData();

        databaseManager.SaveToDatabase(playerManager.playerData);

        Debug.Log("Data saved to database");
    }
}
