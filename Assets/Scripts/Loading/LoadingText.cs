using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Loops a TextMeshPro text through "Loading", "Loading.", "Loading..." and back.
/// Attach to the same GameObject as a TextMeshProUGUI (or TMP_Text) component.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class LoadingText : MonoBehaviour
{
    [SerializeField] private string baseText = "Loading";
    [SerializeField] private int maxDots = 3;
    [SerializeField] private float interval = 0.4f;

    private TMP_Text label;
    private Coroutine routine;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        routine = StartCoroutine(Animate());
    }

    private void OnDisable()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }
    }

    private IEnumerator Animate()
    {
        int dots = 0;
        while (true)
        {
            label.text = baseText + new string('.', dots);
            dots = (dots + 1) % (maxDots + 1); // 0,1,2,3,0,1,...

            // Realtime so it keeps animating even if Time.timeScale is 0
            yield return new WaitForSecondsRealtime(interval);
        }
    }
}