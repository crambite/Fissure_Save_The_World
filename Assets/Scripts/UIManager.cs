/*
    Daven Lim
    15/11/2026
    UIManager class responsible for navigating between the home, rift, and bond screens by managing their visibility.
*/

using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject HomeUI;

    [SerializeField] GameObject RiftUI;

    [SerializeField] GameObject BondUI;

    /// <summary>
    /// Navigate to rift UI
    /// </summary>
    public void GoToRift()
    {
        HomeUI.SetActive(false);
        RiftUI.SetActive(true);
        BondUI.SetActive(false);
    }

    /// <summary>
    /// Navigate to bond UI
    /// </summary>
    public void GoToBond()
    {
        HomeUI.SetActive(false);
        RiftUI.SetActive(false);
        BondUI.SetActive(true);
    }

    /// <summary>
    /// Navigate to home UI
    /// </summary>
    public void GoToHome()
    {
        HomeUI.SetActive(true);
        RiftUI.SetActive(false);
        BondUI.SetActive(false);
    }
}
