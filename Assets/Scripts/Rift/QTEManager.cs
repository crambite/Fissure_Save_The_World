/*
    Daven Lim
    19/11/2026
    QTEManager class responsible for responding to QTE requests and spawning buttons at random positions
*/

using UnityEngine;
using System;

public class QTEManager : MonoBehaviour
{
    /// <summary>
    /// Triggers when QTE is won or lost
    /// </summary>
    public event Action<RiftOutcome> QTEOutcome;

    [Header("SetUp")]

    [SerializeField] RiftManager riftManager;

    /// <summary>
    /// Whether the QTE was requested
    /// </summary>
    bool qteRequested;

    [SerializeField] RectTransform spawnArea;
    
    float spawnAreaHeight;

    float spawnAreaWidth;

    [SerializeField] GameObject button;

    float buttonAreaHeight;

    float buttonAreaWidth;

    [Header("Button Press Duration")]
    /// <summary>
    /// Minimum time a button can spawn with
    /// </summary>
    [SerializeField] float minButtonPressDuration;

    /// <summary>
    /// Maximum time a button can spawn with
    /// </summary>
    [SerializeField] float maxButtonPressDuration;

    [Header("Button Count")]
    /// <summary>
    /// Minimum buttons that can be spawned
    /// </summary>
    [SerializeField] int minButtons;

    /// <summary>
    /// Maximum buttons that can be spawned
    /// </summary>
    [SerializeField] int maxButtons;

    /// <summary>
    /// Max amount of buttons allowed this runtime
    /// </summary>
    int currentMaxButtons;

    int currentButtons;
    
    /// <summary>
    /// Number of buttons succesfully completed
    /// </summary>
    int buttonsCompleted;

    [Header("Button Spawn Time")]
    /// <summary>
    /// Minimum time between buttom spawns
    /// </summary>
    [SerializeField] float minButtonSpawnTime;

    /// <summary>
    /// Maximum time between button spawns
    /// </summary>
    [SerializeField] float maxButtonSpawnTime;

    float timer;

    /// <summary>
    /// Caches the spawn area and button dimensions and initializes the QTE state
    /// </summary>
    void Awake()
    {
        GetDimensions();
        ResetQTE();
    }

    /// <summary>
    /// Subscribes to RiftManager while this component is enabled
    /// </summary>
    void OnEnable()
    {
        // Subscribes to the StartQTE event to start the QTE
        riftManager.StartQTE += QTERequested;
    }

    /// <summary>
    /// Unsubscribes from RiftManager and spawned buttons when this component is disabled
    /// </summary>
    void OnDisable()
    {
        // Unsubscribes to the StartQTE event to start the QTE
        riftManager.StartQTE -= QTERequested;
        ResetQTE();
    }

    /// <summary>
    /// Updates the active QTE
    /// </summary>
    void Update()
    {
        StartQTE();
    }

    /// <summary>
    /// Resets the previous QTE and starts a new one when RiftManager requests it
    /// </summary>
    void QTERequested()
    {
        ResetQTE();
        qteRequested = true;
    }

    /// <summary>
    /// Resets QTE 
    /// </summary>
    void ResetQTE()
    {
        qteRequested = false;
        timer = UnityEngine.Random.Range(minButtonSpawnTime, maxButtonSpawnTime);
        currentMaxButtons = UnityEngine.Random.Range(minButtons, maxButtons + 1);
        currentButtons = 0;
        buttonsCompleted = 0;
    }

    /// <summary>
    /// Updates the spawn timer and spawns a button when the timer expires
    /// </summary>
    void StartQTE()
    {
        if (!qteRequested)
        {
            return;
        }

        if (currentButtons >= currentMaxButtons)
        {
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnButton();

            // Reset timer
            timer = UnityEngine.Random.Range(minButtonSpawnTime, maxButtonSpawnTime);
        }
    }

    /// <summary>
    /// Caches the dimensions of the spawn area and button prefab
    /// </summary>
    void GetDimensions()
    {
        spawnAreaHeight = spawnArea.rect.height;
        spawnAreaWidth = spawnArea.rect.width;

        RectTransform buttonRect = button.GetComponent<RectTransform>();
        buttonAreaHeight = buttonRect.rect.height;
        buttonAreaWidth = buttonRect.rect.width;
    }

    /// <summary>
    /// Spawns a QTE button within the spawn area and assigns its press time
    /// </summary>
    void SpawnButton()
    {
        GameObject spawnedButton = Instantiate(button, spawnArea);
        RectTransform spawnedButtonRect = spawnedButton.GetComponent<RectTransform>();
        spawnedButton.TryGetComponent<QTEButton>(out QTEButton qteButton);

        // Area where the button can spawn in
        float minX = -spawnAreaWidth / 2 + buttonAreaWidth / 2;
        float maxX = spawnAreaWidth / 2 - buttonAreaWidth / 2;
        float minY = -spawnAreaHeight / 2 + buttonAreaHeight / 2;
        float maxY = spawnAreaHeight / 2 - buttonAreaHeight / 2;

        spawnedButtonRect.anchoredPosition = new Vector2(UnityEngine.Random.Range(minX, maxX), UnityEngine.Random.Range(minY, maxY));
        qteButton.SetPressTime(UnityEngine.Random.Range(minButtonPressDuration, maxButtonPressDuration));

        // Subscribe to the ButtonMissed event to trigger the loss of the QTE event
        qteButton.ButtonMissed += TrackLost;

        // Subscribe to the ButtonHit event to trigger checking for whethert the QTE was won
        qteButton.ButtonPressed += TrackButtonPress;

        // Increase the current button amount
        currentButtons += 1;
    }

    /// <summary>
    /// Ends the QTE as a loss and resets it for another request
    /// </summary>
    void TrackLost()
    {
        if (!qteRequested)
        {
            return;
        }

        qteRequested = false;
        QTEOutcome?.Invoke(RiftOutcome.Lost);
        ResetQTE();
    }

    /// <summary>
    /// Tracks successful button presses and ends the QTE when the target is reached
    /// </summary>
    void TrackButtonPress()
    {
        if (!qteRequested)
        {
            return;
        }

        buttonsCompleted += 1;

        if (buttonsCompleted < currentMaxButtons)
        {
            return;
        }

        qteRequested = false;
        QTEOutcome?.Invoke(RiftOutcome.Won);
        ResetQTE();
    }
}
