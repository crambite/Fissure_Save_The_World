/*
    Daven Lim
    7/12/2026
    BondImageTracking class responsible for deciding which bond prefab is spawned and starting the activity
*/

using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class BondImageTracking : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] ARTrackedImageManager trackedImageManager;

    [SerializeField] BondManager bondManager;

    GameObject spawnedFood;

    void LateUpdate()
    {
        Camera arCamera = Camera.main;

        if (arCamera == null || !trackedImageManager.isActiveAndEnabled)
        {
            return;
        }

        foreach (ARTrackedImage image in trackedImageManager.trackables)
        {
            if (image.trackingState != TrackingState.Tracking)
            {
                continue;
            }

            // Some devices keep tracking the card after it leaves the camera view
            Vector3 point = arCamera.WorldToViewportPoint(image.transform.position);
            if (point.z <= 0f || point.x < 0f || point.x > 1f || point.y < 0f || point.y > 1f)
            {
                continue;
            }

            switch (image.referenceImage.name)
            {
                case "Feed":
                    // Refill the bone while the card is visible and feeding is ready
                    if (spawnedFood == null && bondManager.CanFeed)
                    {
                        spawnedFood = bondManager.StartFeed(image.transform);
                    }
                    break;

                case "Play":
                    if (bondManager.spawnedToy == null)
                    {
                        bondManager.StartPlay(image.transform);
                    }
                    break;
            }
        }
    }
}
