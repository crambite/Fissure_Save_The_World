/*
    Daven Lim
    24/11/2026
    Handles animation states of the pet
*/

using UnityEngine;

public enum PetState
{
    idle,
    rift,
    feed,
    play
}

[RequireComponent(typeof(Animator))]
public class PetAnimationManager : MonoBehaviour
{
    [SerializeField] PetState petState;

    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        StateMachine();
    }

    /// <summary>
    /// Sets the current state of the pet
    /// </summary>
    /// <param name="petState"> Enum of the states of the pet </param>
    public void SetPetState(PetState petState)
    {
        this.petState = petState;
    }

    /// <summary>
    /// Selects the behavior to run based on the pet's current state
    /// </summary>
    void StateMachine()
    {
        switch (petState)
        {
            case PetState.idle:

                animator.SetBool("Is Idle", true);
                animator.SetBool("Is Play", false);
                animator.SetBool("Is Pet", false);
                animator.SetBool("Is Rift", false);

                break;

            case PetState.rift:
                
                animator.SetBool("Is Idle", false);
                animator.SetBool("Is Play", false);
                animator.SetBool("Is Pet", false);
                animator.SetBool("Is Rift", true);

                break;

            case PetState.feed:
                
                animator.SetBool("Is Idle", false);
                animator.SetBool("Is Play", false);
                animator.SetBool("Is Pet", true);
                animator.SetBool("Is Rift", false);

                break;

            case PetState.play:
                
                animator.SetBool("Is Idle", false);
                animator.SetBool("Is Play", true);
                animator.SetBool("Is Pet", false);
                animator.SetBool("Is Rift", false);

                break;
        }
    }

    /// <summary>
    /// Returns the pet to idle if its current state is pet
    /// </summary>
    public void StopFeed()
    {
        if (petState == PetState.feed)
        {
            petState = PetState.idle;
        }
    }

    /// <summary>
    /// Returns the pet to idle if its current state is play
    /// </summary>
    public void StopPlay()
    {
        if (petState == PetState.play)
        {
            petState = PetState.idle;
        }
    }

    /// <summary>
    /// Returns the pet to idle if its current state is rift
    /// </summary>
    public void StopRift()
    {
        if (petState == PetState.rift)
        {
            petState = PetState.idle;
        }
    }
}
