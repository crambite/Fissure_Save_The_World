/*
    Daven Lim
    7/12/2026
    RiftImageTracking script responsible for starting the rift when the image is detected.
*/

using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class RiftImageTracking : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager trackedImageManager;

    [SerializeField] RiftManager riftManager;

    void OnEnable()
    {
        trackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);
    }

    void OnDisable()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged);
    }

    /// <summary>
    /// Handles changes to tracked images
    /// </summary>
    void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> changes)
    {
        // Handle newly detected images
        foreach (ARTrackedImage trackedImage in changes.added)
        {
            riftManager.StartRift();
        }
    }
}
