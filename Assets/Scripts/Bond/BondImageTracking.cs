/*
    Daven Lim
    7/12/2026
    BondImageTracking class responsible for deciding which bond prefab is spawned and starting the activity
*/

using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class BondImageTracking : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] ARTrackedImageManager trackedImageManager;

    [SerializeField] BondManager bondManager;

    ARTrackedImage feedImage;
    GameObject spawnedFood;
    Coroutine foodRespawn;

    void OnEnable()
    {
        trackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);

        // Check if the feed image was already detected before this script was enabled
        foreach (ARTrackedImage image in trackedImageManager.trackables)
        {
            if (image.referenceImage.name == "Feed")
            {
                TrackFeedImage(image);
                break;
            }
        }
    }

    void OnDisable()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged);

        if (foodRespawn != null)
        {
            StopCoroutine(foodRespawn);
            foodRespawn = null;
        }
    }

    /// <summary>
    /// Handles changes to tracked images
    /// </summary>
    void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> changes)
    {
        // Clear the feed image reference when the image is removed
        foreach (var removed in changes.removed)
        {
            if (feedImage != null && removed.Key == feedImage.trackableId)
            {
                feedImage = null;
            }
        }

        // Handle newly detected images
        foreach (ARTrackedImage trackedImage in changes.added)
        {
            SpawnItem(trackedImage);
        }

        // Update item visibility based on tracking
        foreach (ARTrackedImage trackedImage in changes.updated)
        {
            UpdateItemVisibility(trackedImage);
        }
    }

    /// <summary>
    /// Spawns the corresponding item based on the detected image
    /// </summary>
    /// <param name="trackedImage"> Image detected by the camera </param>
    void SpawnItem(ARTrackedImage trackedImage)
    {
        switch (trackedImage.referenceImage.name)
        {
            case "Feed":
                TrackFeedImage(trackedImage);
                break;

            case "Play":
                bondManager.StartPlay(trackedImage.transform);
                break;
        }
    }

    /// <summary>
    /// Keeps track of the feed image and starts the food respawn coroutine
    /// </summary>
    /// <param name="image"> Feed image detected by the camera </param>
    void TrackFeedImage(ARTrackedImage image)
    {
        // Remove the food from the previous feed image
        if (feedImage != image && spawnedFood != null)
        {
            Destroy(spawnedFood);
            spawnedFood = null;
        }

        feedImage = image;

        // Ensure that only one food respawn coroutine is running
        if (foodRespawn == null)
        {
            foodRespawn = StartCoroutine(RespawnFood());
        }
    }

    /// <summary>
    /// Respawns food on the tracked image once the feed cooldown is over
    /// </summary>
    IEnumerator RespawnFood()
    {
        // Wait until the previous food is gone, the pet can feed and the image is tracked again
        var readyToSpawn = new WaitUntil(() => feedImage == null ||
            (spawnedFood == null && bondManager.CanFeed &&
             feedImage.trackingState == TrackingState.Tracking));

        while (true)
        {
            yield return readyToSpawn;

            // Stop respawning food if the feed image was removed
            if (feedImage == null)
            {
                foodRespawn = null;
                yield break;
            }

            spawnedFood = bondManager.StartFeed(feedImage.transform);
        }
    }

    /// <summary>
    /// Updates item visibility based on the image tracking state
    /// </summary>
    /// <param name="trackedImage"> Image currently being tracked </param>
    void UpdateItemVisibility(ARTrackedImage trackedImage)
    {
        bool isTracking = trackedImage.trackingState == TrackingState.Tracking;

        foreach (Transform child in trackedImage.transform)
        {
            child.gameObject.SetActive(isTracking);
        }
    }
}