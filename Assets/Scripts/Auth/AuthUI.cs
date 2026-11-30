/*
    Daven Lim
    25/11/2026
    AuthUI class for switching between authentication panels
*/

using UnityEngine;
using TMPro;

public class AuthUI : MonoBehaviour
{
    SceneLoader sceneLoader;

    AuthManager authManager;

    [Header("Login")]
    [SerializeField] GameObject loginUi;

    [SerializeField] TMP_InputField loginEmail;

    [SerializeField] TMP_InputField loginPassword;

    [SerializeField] TMP_Text loginErrorText;

    [Header("Register")]
    [SerializeField] GameObject registerUi;

    [SerializeField] TMP_InputField registerUsername;

    [SerializeField] TMP_InputField registerEmail;

    [SerializeField] TMP_InputField registerPassword;

    [SerializeField] TMP_InputField registerConfirmPassword;

    [SerializeField] TMP_Text registerErrorText;
    
    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();

        authManager = FindFirstObjectByType<AuthManager>();
    }

    void Update()
    {
        ChangeSceneOnLogIn();
    }

    /// <summary>
    /// Change the user's scene to the main game on login
    /// </summary>
    void ChangeSceneOnLogIn()
    {
        if (AuthManager.UserIsLoggedIn)
        {
            sceneLoader.StartLoadingScene(SceneList.Home);
        }
    }

    /// <summary>
    /// Go to register page
    /// </summary>
    public void GoToRegister()
    {
        registerUi.SetActive(true);
        loginUi.SetActive(false);
    }

    /// <summary>
    /// Go to login page
    /// </summary>
    public void GoToLogin()
    {
        registerUi.SetActive(false);
        loginUi.SetActive(true);
    }

    /// <summary>
    /// Login to account
    /// </summary>
    public void Login()
    {
        authManager.Login(loginEmail, loginPassword, loginErrorText);
    }

    /// <summary>
    /// Register for an account
    /// </summary>
    public void Register()
    {
        authManager.Register(registerUsername, registerEmail, registerPassword, registerConfirmPassword, registerErrorText);
    }

    /// <summary>
    /// Send reset password email
    /// </summary>
    public void ForgetPassword()
    {
        authManager.ResetPassword(loginEmail, loginErrorText);
    }
}
