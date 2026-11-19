/*
    Daven Lim
    19/11/2026
    QTEButton class responsible for tracking a QTE button's press time and destroying it when pressed or when its time expires
*/

using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(Button))]
public class QTEButton : MonoBehaviour
{
    public event Action ButtonMissed;

    public event Action ButtonPressed;

    /// <summary>
    /// Time allowed for the player to press this button, in seconds
    /// </summary>
    float pressTime;

    /// <summary>
    /// Whether the player has pressed this button
    /// </summary>
    bool wasPressed;

    Button button;

    float timer;

    void Awake()
    {
        // Gets the Button component and subscribes to its click event
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonPressed);
    }

    void OnDestroy()
    {
        // Removes the click event listener when this button is destroyed
        button.onClick.RemoveListener(OnButtonPressed);
    }

    /// <summary>
    /// Counts down the remaining press time and destroys the button when it is pressed or the timer expires
    /// </summary>
    void Update()
    {
        if (wasPressed)
        {
            Destroy(gameObject);

            ButtonPressed?.Invoke();

            return;
        }

        timer -= Time.deltaTime;

        // Lose
        if (timer <= 0f)
        {
            Destroy(gameObject);

            ButtonMissed?.Invoke();
        }
    }

    /// <summary>
    /// Sets the time allowed to press the QTE button and starts its timer
    /// </summary>
    /// <param name="time"> The time allowed to press the button </param>
    public void SetPressTime(float time)
    {
        pressTime = time;
        timer = pressTime;
        wasPressed = false;
    }

    /// <summary>
    /// Marks the QTE button as pressed
    /// </summary>
    void OnButtonPressed()
    {
        wasPressed = true;
    }
}