/*
    Daven Lim
    6/12/2026
    FoodManager class responsible for tracking whether the food is in range of pet and triggers the PetFed event
*/

using UnityEngine;
using System;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class FoodManager : MonoBehaviour
{   
    public event Action PetFed;
    
    void OnTriggerEnter(Collider other)
    {
        // Ensure that it is a pet
        if (!other.CompareTag("Pet"))
        {
            return;
        }

        // Trigger the PetFed event when the food item enters the required distance
        PetFed?.Invoke();

        Destroy(gameObject);

        Debug.Log("Pet ate food");
    }
}