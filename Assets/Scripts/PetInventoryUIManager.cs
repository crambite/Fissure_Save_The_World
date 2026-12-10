/*
    Daven Lim
    5/12/26
    PetInventoryUIManager handles the swapping of pets
*/

using UnityEngine;
using UnityEngine.UI;
using TMPro; // add at the top

public class PetInventoryUIManager : MonoBehaviour
{
    PlayerManager player;
    
    SceneLoader sceneLoader;

    [Header("Objects")]
    [SerializeField] private GameObject objectA;
    [SerializeField] private GameObject objectB;
    [SerializeField] private GameObject objectC;
    [SerializeField] private GameObject petInfo;
    [SerializeField] private GameObject errorPanel;

    [SerializeField] private TMP_Text petText;
    [SerializeField] private TMP_Text petName;


    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip clip;
    private GameObject[] switchButtons;

    private PetManager petManager;

    private void Awake()
    {
        switchButtons = new[] { objectA, objectB, objectC };
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindFirstObjectByType<PlayerManager>();

        sceneLoader = FindFirstObjectByType<SceneLoader>();
        Show(0);

    }

    /// <summary>
    /// Returns to home screen
    /// </summary>
    public void GoHome()
    {
        sceneLoader.StartLoadingScene(SceneList.Home);
    }

    /// <summary>
    /// Switch to kiew pet
    /// </summary>
    public void SwitchToKiew()
    {
        player.inventoryManager.SetCurrentPet("Kiew");
    }

    /// <summary>
    /// Switch to gengar pet
    /// </summary>
    public void SwitchToGengar()
    {
        player.inventoryManager.SetCurrentPet("Gengar");
    }

    /// <summary>
    /// Switch to verity pet
    /// </summary>
    public void SwitchToVerity()
    {
        player.inventoryManager.SetCurrentPet("Verity");
    }

    public void ShowA() => Show(0);
    public void ShowB() => Show(1);
    public void ShowC() => Show(2);

    /// <summary>
    /// Show the corresponding button to the inventory button the player pressed
    /// </summary>
    private void Show(int index)
    {
        for (int i = 0; i < switchButtons.Length; i++)
        {
            if (switchButtons[i] != null)
                switchButtons[i].SetActive(i == index);
        }
    }

    public void ToggleStats()
    {
        print("Toggling Stats");
        petInfo.SetActive(!petInfo.activeSelf);
        InventoryManager.currentPet.TryGetComponent<PetManager>(out PetManager petManager);

        petText.text = $"LEVEL: {petManager.petData.currentLevel}\nBOND AMOUNT: {petManager.petData.bondMeterPercentage}%\nCURRENT EXP: {petManager.petData.currentExpMultiplierPercentage}";
        petName.text = InventoryManager.currentPet.name.ToUpper().Split("(")[0];
    }
    public void ToggleErrorPanel(){
        errorPanel.SetActive(!errorPanel.activeSelf);
        if (errorPanel.activeSelf){
            audioSource.clip = clip;
            audioSource.Play();

        }
    }
}
