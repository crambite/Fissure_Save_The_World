/*
    Daven Lim
    7/12/2026
    RiftImageTracking script responsible for starting the rift when the image is detected.
*/

using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class RiftImageTracking : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager trackedImageManager;

    [SerializeField] RiftManager riftManager;

    PetPlanePlacement placement;
    bool scanUsed;

    void Awake()
    {
        placement = trackedImageManager.GetComponent<PetPlanePlacement>();
    }

    void Update()
    {
        Camera arCamera = Camera.main;
        if (arCamera == null || !trackedImageManager.isActiveAndEnabled ||
            placement.PlacedPet == null || placement.PlacedPet != InventoryManager.currentPet)
        {
            scanUsed = false;
            return;
        }

        foreach (ARTrackedImage image in trackedImageManager.trackables)
        {
            if (image.referenceImage.name != "Rift" || image.trackingState != TrackingState.Tracking ||
                !IsInView(arCamera, image.transform.position))
            {
                continue;
            }

            if (!scanUsed)
            {
                scanUsed = riftManager.TryStartRift(image.transform, arCamera.transform);
                if (scanUsed)
                {
                    // Release the floor anchor once the encounter moves the pet
                    placement.enabled = false;
                }
            }

            return;
        }

        // Allow another scan once the card leaves the camera view
        scanUsed = false;
    }

    static bool IsInView(Camera camera, Vector3 position)
    {
        Vector3 point = camera.WorldToViewportPoint(position);
        return point.z > 0f && point.x >= 0f && point.x <= 1f && point.y >= 0f && point.y <= 1f;
    }
}
