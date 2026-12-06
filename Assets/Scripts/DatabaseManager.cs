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

        FirebaseDatabase.DefaultInstance.RootReference.Child("Users").Child(user.UserId).SetRawJsonValueAsync(playerDataJson).ContinueWithOnMainThread(task =>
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

    public void LoadDataFromDatabase(PlayerManager playerManager)
    {
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

        // Proceed only if user is already logged in
        if (user == null)
        {
            return;
        }

        // Retrieve player data form database
        FirebaseDatabase.DefaultInstance.RootReference.Child("Users").Child(user.UserId).GetValueAsync().ContinueWithOnMainThread(task =>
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
}
