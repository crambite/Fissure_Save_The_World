/*
    Daven Lim
    5/12/2026
    Toy script that tracks how long the toy if being played with
*/

using UnityEngine;
using System;

public class ToyManager : MonoBehaviour
{
    public event Action FinishedPlay;

    Vector3 previousPos;

    float requiredMoveTimeSeconds;

    public float timer {get; private set;}

    float cooldown;

    bool cooldownOver;
 
    void Awake()
    {
        Debug.Log("Started play");

        timer = 0;

        // Allow player to instantly play with pet
        cooldownOver = true;

        previousPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        IncreaseTimerIfMoved();
        PlayFinished();
    }

    /// <summary>
    /// Incrase the timer if the object has moved
    /// </summary>
    void IncreaseTimerIfMoved()
    {
        // Prevent player from playing during the cooldown();
        if (!cooldownOver)
        {
            Debug.Log("Cooldown not over!");

            return;
        }

        if (transform.position == previousPos)
        {
            return;
        }

        previousPos = transform.position;

        timer += Time.deltaTime;
    }

    /// <summary>
    /// Finish the playing session and trigger the FinishedPlay event
    /// </summary>
    void PlayFinished()
    {
        if (timer < requiredMoveTimeSeconds)
        {
            return;
        }

        FinishedPlay?.Invoke();

        // Reset timer
        timer = 0;

        // Start cooldown
        cooldownOver = false;

        // Reset cooldown after the cooldown is over
        Invoke(nameof(FinishCooldown), cooldown);

        Debug.Log("Play session finished");
    }
    
    /// <summary>
    /// Finishes the cooldown to allow the player to play again
    /// </summary>
    void FinishCooldown()
    {
        cooldownOver = true;
    }

    /// <summary>
    /// Set the required move time of the pet
    /// </summary>
    /// <param name="requiredMoveTimeSeconds"> Amount of time the toy needs to move to complete the play session </param>
    public void SetRequiredMoveTime(float requiredMoveTimeSeconds, float cooldown)
    {
        this.requiredMoveTimeSeconds = requiredMoveTimeSeconds;
        this.cooldown = cooldown;
    }
}
