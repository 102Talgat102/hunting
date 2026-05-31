using UnityEngine;

public class DeathSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip fallSound;

    public float playDuration = 2f; // сколько играть

    public void PlayFallSound()
    {
        if (audioSource == null || fallSound == null)
            return;

        audioSource.clip = fallSound;
        audioSource.Play();

        Invoke(nameof(StopSound), playDuration);
    }

    private void StopSound()
    {
        if (audioSource != null)
            audioSource.Stop();
    }
}