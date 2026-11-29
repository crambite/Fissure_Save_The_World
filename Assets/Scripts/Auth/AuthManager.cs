/* 
    Daven Lim
    25/11/2026
    AuthManager class responsible for player registration and sign-in, password resets, saving and retrieving player data through Firebase Realtime Database
*/

using UnityEngine;
using Firebase.Database;
using Firebase.Auth;
using TMPro;
using Firebase.Extensions;
using Firebase;
using System;

public class AuthManager : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] PlayerManager playerManager;

    [Header("Login")]
    [SerializeField] TMP_InputField loginEmail;

    [SerializeField] TMP_InputField loginPassword;

    [SerializeField] TMP_Text loginErrorText;

    [Header("Register")]
    [SerializeField] TMP_InputField registerUsername;

    [SerializeField] TMP_InputField registerEmail;

    [SerializeField] TMP_InputField registerPassword;

    [SerializeField] TMP_InputField registerConfirmPassword;

    [SerializeField] TMP_Text registerErrorText;

    /// <summary>
    /// True if the user is logged in
    /// </summary>
    public static bool UserIsLoggedIn {get; private set;}

    void Awake()
    {
        UserIsLoggedIn = false;

        FirebaseAuth.DefaultInstance.StateChanged += AuthStateChangedHandler;
    }

    void AuthStateChangedHandler(object sender, EventArgs e)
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

            UserIsLoggedIn = true;
        });
    }

    /// <summary>
    /// Register for an account
    /// </summary>
    public void Register()
    {
        // Ensure that both entered passwords are the same
        if (registerPassword.text != registerConfirmPassword.text)
        {
            registerErrorText.text = "Passwords do not match.";

            return;
        }

        // Register player to database
        FirebaseAuth.DefaultInstance.CreateUserWithEmailAndPasswordAsync(registerEmail.text, registerPassword.text).ContinueWithOnMainThread(auth =>
        {
            if (auth.IsFaulted)
            {
                Debug.LogError(auth.Exception);
                
                FirebaseException firebaseException = auth.Exception.GetBaseException() as FirebaseException;
                
                AuthError authError = (AuthError)firebaseException.ErrorCode;

                switch (authError)
                {
                    case AuthError.EmailAlreadyInUse:
                        registerErrorText.text = "The email is already in use";
                        break;
                    case AuthError.InvalidEmail:
                        registerErrorText.text = "The email is invalid";
                        break;
                    case AuthError.WeakPassword:
                        registerErrorText.text = "Please enter a strong password with at least 6 characters";
                        break;
                    case AuthError.MissingEmail:
                        registerErrorText.text = "Please enter an email address";
                        break;
                    case AuthError.MissingPassword:
                        registerErrorText.text = "Please enter a password";
                        break;
                    default:
                        registerErrorText.text = $"{auth.Exception.Message}";
                        break;
                }

                return;
            }
            else if (auth.IsCanceled)
            {
                registerErrorText.text = "Cancelled registering account";
                return;
            }

            FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

            // Set player's username
            playerManager.SetPlayerName(registerUsername.text);

            playerManager.SavePlayerData();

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

                UserIsLoggedIn = true;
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
                Debug.LogError(auth.Exception);

                FirebaseException firebaseException = auth.Exception.GetBaseException() as FirebaseException;
                
                AuthError authError = (AuthError)firebaseException.ErrorCode;

                switch (authError)
                {
                    case AuthError.InvalidEmail:
                        loginErrorText.text = "The email is invalid";
                        break;
                    case AuthError.MissingEmail:
                        loginErrorText.text = "Please enter an email address";
                        break;
                    case AuthError.MissingPassword:
                        loginErrorText.text = "Please enter a password";
                        break;
                    default:
                        loginErrorText.text = $"{auth.Exception.Message}";
                        break;
                }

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
                playerManager.LoadPlayerData(playerData);

                UserIsLoggedIn = true;
            });
        });
    }

    /// <summary>
    /// Send reset password code to user
    /// </summary>
    public void ResetPassword()
    {
        // Ensure that email has been entered
        if (string.IsNullOrWhiteSpace(loginEmail.text))
        {
            loginErrorText.text = "Enter your email";
        }

        FirebaseAuth.DefaultInstance.SendPasswordResetEmailAsync(loginEmail.text);

        loginErrorText.text = "Reset sent to your email";
    }
}
