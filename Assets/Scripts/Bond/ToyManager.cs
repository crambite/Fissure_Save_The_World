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
 
    void Awake()
    {
        Debug.Log("Started play");

        timer = 0;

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

        Destroy(gameObject);

        Debug.Log("Play session finished");
    }
    
    /// <summary>
    /// Set the required move time of the pet
    /// </summary>
    /// <param name="requiredMoveTimeSeconds"> Amount of time the toy needs to move to complete the play session </param>
    public void SetRequiredMoveTime(float requiredMoveTimeSeconds)
    {
        this.requiredMoveTimeSeconds = requiredMoveTimeSeconds;
    }
}
