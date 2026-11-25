using UnityEngine;
using Firebase.Database;
using Firebase.Auth;
using TMPro;
using Firebase.Extensions;

public class FirebaseAuthManager : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] PlayerManager playerManager;

    [Header("Login")]
    [SerializeField] GameObject login;

    [SerializeField] TMP_InputField loginEmail;

    [SerializeField] TMP_InputField loginPassword;

    [SerializeField] TMP_Text loginErrorText;

    [Header("Register")]
    [SerializeField] GameObject register;

    [SerializeField] TMP_InputField registerUsername;

    [SerializeField] TMP_InputField registerEmail;

    [SerializeField] TMP_InputField registerPassword;

    [SerializeField] TMP_InputField registerConfirmPassword;

    [SerializeField] TMP_Text registerErrorText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Register for an account
    /// </summary>
    public void Register()
    {
        // Register player to database
        FirebaseAuth.DefaultInstance.CreateUserWithEmailAndPasswordAsync(registerEmail.text, registerPassword.text).ContinueWithOnMainThread(auth =>
        {
            if (auth.IsFaulted)
            {
                registerErrorText.text = $"{auth.Exception}";
                return;
            }
            else if (auth.IsCanceled)
            {
                registerErrorText.text = "Cancelled registering account";
                return;
            }

            FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

            Debug.Log($"Logged in User's ID is {FirebaseAuth.DefaultInstance.CurrentUser.UserId}");

            // Set player's username
            playerManager.SetPlayerName(registerUsername.text);

            playerManager.SaveData();

            // Save newly created player data to data base
            string playerDataJson = JsonUtility.ToJson(playerManager.playerData);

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
                Debug.Log("Created new player");
            });
        });
    }

    /// <summary>
    /// Login to an existing account
    /// </summary>
    public void Login()
    {
        FirebaseAuth.DefaultInstance.SignInWithEmailAndPasswordAsync(loginEmail.text, loginPassword.text).ContinueWithOnMainThread(auth => 
        {  
            if (auth.IsFaulted)
            {
                loginErrorText.text = $"{auth.Exception}";
                return;
            }
            else if (auth.IsCanceled)
            {
                loginErrorText.text = "Cancelled loging in";
                return;
            }

            FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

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
                playerManager.LoadData(playerData);
            });
        });
    }
    
    /// <summary>
    /// Go to register page
    /// </summary>
    public void GoToRegister()
    {
        register.SetActive(true);
        login.SetActive(false);
    }

    /// <summary>
    /// Go to login page
    /// </summary>
    public void GoToLogin()
    {
        register.SetActive(false);
        login.SetActive(true);
    }
}
