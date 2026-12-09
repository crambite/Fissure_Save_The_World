using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Places the equipped pet on the first tracked floor or table the player looks at
/// </summary>
public class PetPlanePlacement : MonoBehaviour
{
    [SerializeField] Camera arCamera;
    [SerializeField] ARPlaneManager planeManager;
    [SerializeField] ARRaycastManager raycastManager;

    [SerializeField] bool hideUntilPlaced;

    public GameObject PlacedPet { get; private set; }

    [SerializeField] ARAnchorManager anchorManager;

    ARAnchor floorAnchor;
    GameObject hiddenPet;

    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void OnEnable()
    {
        PlacedPet = null;
        HidePetWhileScanning(InventoryManager.currentPet);
    }

    void OnDisable()
    {
        if (floorAnchor != null)
        {
            Destroy(floorAnchor.gameObject);
            floorAnchor = null;
        }

        ShowHiddenPet();
    }

    void ShowHiddenPet()
    {
        if (hiddenPet != null)
        {
            hiddenPet.SetActive(true);
            hiddenPet = null;
        }
    }

    void HidePetWhileScanning(GameObject pet)
    {
        if (!hideUntilPlaced || pet == null || !pet.activeSelf)
        {
            return;
        }

        hiddenPet = pet;
        pet.SetActive(false);
    }

    void Update()
    {
        GameObject pet = InventoryManager.currentPet;

        // Follow the floor anchor as tracking improves
        if (PlacedPet != null)
        {
            if (floorAnchor != null && floorAnchor.trackingState == TrackingState.Tracking)
            {
                PlacedPet.transform.position = floorAnchor.transform.position;
            }

            return;
        }

        HidePetWhileScanning(pet);

        if (pet == null || ARSession.state != ARSessionState.SessionTracking)
        {
            return;
        }

        if (!raycastManager.Raycast(arCamera.pixelRect.center, hits, TrackableType.PlaneWithinPolygon))
        {
            return;
        }

        foreach (ARRaycastHit hit in hits)
        {
            ARPlane plane = planeManager.GetPlane(hit.trackableId);

            if (plane == null || plane.trackingState != TrackingState.Tracking ||
                plane.alignment != PlaneAlignment.HorizontalUp)
            {
                continue;
            }

            // Keep the pet at this spot when the player looks away
            floorAnchor = anchorManager.AttachAnchor(plane, hit.pose);
            if (floorAnchor == null)
            {
                continue;
            }

            pet.transform.position = floorAnchor.transform.position;
            PlacedPet = pet;
            ShowHiddenPet();
            return;
        }
    }
}
