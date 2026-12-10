using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Clips")]
    [SerializeField] private AudioClip eatClip;
    [SerializeField] private AudioClip playClip;
    [SerializeField] private AudioClip endPlayClip;

    private void Awake()
    {
        // Fall back to an AudioSource on this object if none was assigned
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
            audioSource.playOnAwake = false;
    }

    /// <summary>Starts the eating sound.</summary>
    public void Eat()
    {
        StartSound(eatClip);
    }

    /// <summary>Stops the eating sound.</summary>
    public void EndEat()
    {
        StopSound(eatClip);
    }

    /// <summary>Starts the playing sound.</summary>
    public void PlayWithPet()
    {
        StartSound(playClip);
    }

    /// <summary>Stops the playing sound.</summary>
    public void EndPlay()
    {
        StopSound(playClip);
        StartSound(endPlayClip);
    }

    private void StartSound(AudioClip clip)
    {
        if (audioSource == null || clip == null) return;

        audioSource.clip = clip;
        audioSource.Play();
    }

    private void StopSound(AudioClip clip)
    {
        if (audioSource == null) return;

        if (audioSource.clip == clip)
            audioSource.Stop();
    }
}
