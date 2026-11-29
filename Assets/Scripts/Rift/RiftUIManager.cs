using UnityEngine;

public class RiftUIManager : MonoBehaviour
{
    [SerializeField] RiftManager riftManager;

    SceneLoader sceneLoader;

    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();
    }

    /// <summary>
    /// Spawns the rift ans starts the QTE
    /// </summary>
    public void SpawnRift()
    {
        riftManager.StartRift();
    }

    public void GoHome()
    {
        sceneLoader.StartLoadingScene(SceneList.Home);
    }
}
