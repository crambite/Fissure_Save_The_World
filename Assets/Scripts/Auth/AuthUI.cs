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

    public void Login()
    {
        authManager.Login();
    }

    public void Register()
    {
        authManager.Register();
    }

    public void ForgetPassword()
    {
        authManager.ResetPassword();
    }
}
