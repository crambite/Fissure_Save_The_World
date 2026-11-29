/*
    Daven Lim
    25/11/2026
    AuthUI class for switching between authentication panels
*/

using UnityEngine;

[RequireComponent(typeof(AuthManager))]
public class AuthUI : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] SceneLoader sceneLoader;

    [Header("Login")]
    [SerializeField] GameObject loginUi;

    [Header("Register")]
    [SerializeField] GameObject registerUi;

    AuthManager authManager;
    
    void Start()
    {
        authManager = GetComponent<AuthManager>();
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
        authManager.Login();
    }

    /// <summary>
    /// Register for an account
    /// </summary>
    public void Register()
    {
        authManager.Register();
    }

    /// <summary>
    /// Send reset password email
    /// </summary>
    public void ForgetPassword()
    {
        authManager.ResetPassword();
    }
}
