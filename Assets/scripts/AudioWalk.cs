using UnityEngine;

public class SimpleFootsteps : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Loop Clips")]
    public AudioClip walkClip;
    public AudioClip runClip;

    [Header("Volume")]
    public float walkVolume = 1f;
    public float runVolume = 1.2f;

    [Header("Start Offset (секунды)")]
    public float startOffset = 0.2f;

    [Header("Ground Check")]
    public bool isGrounded = true;

    private bool wasRunning;

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        bool isMoving = Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f;
        bool isRunning = isMoving && Input.GetKey(KeyCode.LeftShift);

        if (isGrounded && isMoving)
        {
            if (isRunning)
            {
                if (!audioSource.isPlaying || audioSource.clip != runClip)
                {
                    StartLoop(runClip, runVolume, 1.05f);
                }
            }
            else
            {
                if (!audioSource.isPlaying || audioSource.clip != walkClip)
                {
                    StartLoop(walkClip, walkVolume, 1f);
                }
            }
        }
        else
        {
            StopLoop();
        }

        wasRunning = isRunning;
    }

    void StartLoop(AudioClip clip, float volume, float pitch)
    {
        if (clip == null) return;

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.loop = true;

        // 👉 старт не с начала
        audioSource.time = startOffset;

        audioSource.Play();
    }

    void StopLoop()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
            audioSource.clip = null;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}