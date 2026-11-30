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
    public static AuthManager Instance;

    [SerializeField] PlayerManager playerManager;

     [SerializeField] DatabaseManager databaseManager;

    /// <summary>
    /// True if the user is logged in
    /// </summary>
    public static bool UserIsLoggedIn {get; private set;}

    void OnEnable()
    {
        FirebaseAuth.DefaultInstance.StateChanged += AuthStateChangedHandler;
    }

    void OnDisable()
    {
        FirebaseAuth.DefaultInstance.StateChanged -= AuthStateChangedHandler;
    }

    void Awake()
    {
        UserIsLoggedIn = false;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void AuthStateChangedHandler(object sender, EventArgs e)
    {
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

        // Proceed only if user is already logged in
        if (user == null)
        {
            UserIsLoggedIn = false;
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
    /// <param name="registerUsername"> Input field containing the player's chosen username </param>
    /// <param name="registerEmail"> Input field containing the email address for the new account </param>
    /// <param name="registerPassword"> Input field containing the password for the new account </param>
    /// <param name="registerConfirmPassword"> Input field where the player repeats the password for confirmation </param>
    /// <param name="registerErrorText"> Text field that displays registration errors </param>
    public void Register(TMP_InputField registerUsername, TMP_InputField registerEmail, TMP_InputField registerPassword, TMP_InputField registerConfirmPassword, TMP_Text registerErrorText)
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

            playerManager.SaveCurrentPlayerData();

            databaseManager.SaveToDatabase(playerManager.playerData);

            UserIsLoggedIn = true;
        });
    }

    /// <summary>
    /// Login to an existing account
    /// </summary>
    /// <param name="loginEmail"> Input field containing the email address used to sign in </param>
    /// <param name="loginPassword"> Input field containing the password used to sign in </param>
    /// <param name="loginErrorText"> Text field that displays sign-in errors </param>
    public void Login(TMP_InputField loginEmail, TMP_InputField loginPassword, TMP_Text loginErrorText)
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
        });
    }

    /// <summary>
    /// Send reset password code to user
    /// </summary>
    /// <param name="loginEmail"> Input field containing the email address that should receive the password reset link </param>
    /// <param name="loginErrorText"> Text field that displays feedback about the password reset request </param>
    public void ResetPassword(TMP_InputField loginEmail, TMP_Text loginErrorText)
    {
        // Ensure that email has been entered
        if (string.IsNullOrWhiteSpace(loginEmail.text))
        {
            loginErrorText.text = "Enter your email";
        }

        FirebaseAuth.DefaultInstance.SendPasswordResetEmailAsync(loginEmail.text);

        loginErrorText.text = "Reset sent to your email";
    }

    /// <summary>
    /// Sign out of the current account
    /// </summary>
    public void Logout()
    {
        FirebaseAuth.DefaultInstance.SignOut();
    }
}
