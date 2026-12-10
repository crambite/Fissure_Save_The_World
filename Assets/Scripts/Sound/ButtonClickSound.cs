using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a click sound whenever any Button in the scene is pressed.
/// Put this on one GameObject per scene (e.g. an empty "UIAudio" object).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;
    [SerializeField] private bool includeInactiveButtons = true;

    private AudioSource audioSource;
    private readonly HashSet<Button> registered = new HashSet<Button>();

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        RegisterAllButtons();
    }

    /// <summary>
    /// Finds every Button in the scene and hooks up the sound.
    /// Call this again if you spawn new buttons at runtime.
    /// </summary>
    public void RegisterAllButtons()
    {
        FindObjectsInactive mode = includeInactiveButtons
            ? FindObjectsInactive.Include
            : FindObjectsInactive.Exclude;

        Button[] buttons = FindObjectsByType<Button>(mode, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            Register(button);
        }
    }

    /// <summary>
    /// Hooks up a single button (use for buttons you instantiate at runtime).
    /// </summary>
    public void Register(Button button)
    {
        if (button == null || registered.Contains(button)) return;

        button.onClick.AddListener(PlayClick);
        registered.Add(button);
    }

    private void PlayClick()
    {
        if (clickSound != null)
            audioSource.PlayOneShot(clickSound, volume);
    }

    private void OnDestroy()
    {
        foreach (Button button in registered)
        {
            if (button != null)
                button.onClick.RemoveListener(PlayClick);
        }
        registered.Clear();
    }
}