using System;
using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using Firebase.Auth;

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance;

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
        LoadConfigData();
    }

    /// <summary>
    /// Save player's data to database
    /// </summary>
    /// <param name="playerData"> Player's save data </param>
    public void SaveToDatabase(PlayerData playerData)
    {   
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

        // Proceed only if user is already logged in
        if (user == null)
        {
            return;
        }

        // Save data to database
        string playerDataJson = JsonUtility.ToJson(playerData);

        FirebaseDatabase.DefaultInstance.RootReference.Child("users").Child(user.UserId).SetRawJsonValueAsync(playerDataJson).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError(task.Exception);
                return;
            }
            else if (task.IsCanceled)
            {
                Debug.LogError("Cancelled creating player");
                return;
            }
        });
    }

    /// <summary>
    /// Load relevant data from database
    /// </summary>
    /// <param name="playerManager"> Playermanager of player </param>
    public void LoadDataFromDatabase(PlayerManager playerManager)
    {
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

        // Proceed only if user is already logged in
        if (user == null)
        {
            return;
        }

        // Retrieve player data form database
        FirebaseDatabase.DefaultInstance.RootReference.Child("users").Child(user.UserId).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError(task.Exception);
                return;
            }
            else if (task.IsCanceled)
            {
                Debug.LogError("Cancelled retrieveing player data");
                return;
            }

            string playerDataJson = task.Result.GetRawJsonValue();

            PlayerData playerData = JsonUtility.FromJson<PlayerData>(playerDataJson);

            // Load player data 
            playerManager.LoadPlayerData(playerData);
        });
    }

    /// <summary>
    /// Loads the config data from the database
    /// </summary>
    void LoadConfigData()
    {
        FirebaseDatabase.DefaultInstance.RootReference.Child("config").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError(task.Exception);
                return;
            }
            else if (task.IsCanceled)
            {
                Debug.LogError("Cancelled retrieving game config");
                return;
            }

            DataSnapshot pet = task.Result.Child("pet");
            DataSnapshot bond = task.Result.Child("bond");
            DataSnapshot rift = task.Result.Child("rift");

            GameConfig.Pet = new PetConfig(
                Convert.ToInt32(pet.Child("baseExpRequired").Value),
                Convert.ToInt32(pet.Child("expIncreasePerLevel").Value),
                Convert.ToInt32(pet.Child("maxExpMultiplierPercentage").Value),
                Convert.ToInt32(pet.Child("maxLevel").Value));

            GameConfig.Bond = new BondConfig(
                Convert.ToInt32(bond.Child("feedBondIncrease").Value),
                Convert.ToInt32(bond.Child("foodToIncreaseBond").Value),
                Convert.ToInt32(bond.Child("playBondIncrease").Value));

            GameConfig.Rift = new RiftConfig(
                Convert.ToInt32(rift.Child("expDropped").Value),
                Convert.ToInt32(rift.Child("gengarChance").Value),
                Convert.ToInt32(rift.Child("riftCooldown").Value),
                Convert.ToInt32(rift.Child("verityChance").Value));
        });
    }
}
