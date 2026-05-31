using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]

    [Header("Heartbeat Sound")]
    public AudioSource heartbeatSource;

    [Header("Heal Sound")]
    public AudioSource healSource;
    public AudioClip healSound;

    public int maxHealth = 100;
    public int currentHealth;

    [Header("Animation")]
    public Animator animator;
    public string hitTrigger = "Hit";
    public string dieTrigger = "Die";

    [Header("Blood Screen UI")]
    public CanvasGroup bloodCanvasGroup;

    [Range(0f, 1f)] public float alphaAt75 = 0.2f;
    [Range(0f, 1f)] public float alphaAt50 = 0.45f;
    [Range(0f, 1f)] public float alphaAt25 = 0.7f;

    [Range(0f, 1f)] public float damageFlashAlpha = 1f;
    public float bloodReturnSpeed = 3f;

    [Header("Low Health Heartbeat (<= 25%)")]
    public Image[] pulseImages;

    [Range(0.8f, 1.5f)] public float pulseScaleMin = 1f;
    [Range(0.8f, 1.5f)] public float pulseScaleMax = 1.08f;

    [Range(0f, 1f)] public float pulseAlphaMin = 0.55f;
    [Range(0f, 1f)] public float pulseAlphaMax = 1f;

    public float beat1Duration = 0.12f;
    public float beat1ReturnDuration = 0.10f;
    public float beat2Duration = 0.14f;
    public float beat2ReturnDuration = 0.12f;
    public float pauseAfterBeat = 0.45f;

    [Header("Death UI")]
    public GameObject defeatCanvas;

    [Header("Disable On Death")]
    public MonoBehaviour[] scriptsToDisable;

    [Header("Debug")]
    public bool showDebugLogs = true;

    private bool isDead;
    private float targetBloodAlpha = 0f;
    private bool lockBloodAtFull = false;

    private RectTransform[] pulseRects;
    private Vector3[] pulseOriginalScales;

    public bool IsDead => isDead;

    private void Start()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (healSource == null)
            healSource = GetComponent<AudioSource>();

        if (defeatCanvas != null)
            defeatCanvas.SetActive(false);

        CachePulseImages();
        UpdateBloodTargetAlpha(true);
        ResetPulseVisuals(targetBloodAlpha);
    }

    private void Update()
    {
        HandleBloodFade();
        HandleLowHealthHeartbeat();
        HandleHeartbeatLoop();
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (showDebugLogs)
            Debug.Log("Player HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (animator != null && !string.IsNullOrEmpty(hitTrigger))
                animator.SetTrigger(hitTrigger);

            UpdateBloodTargetAlpha(false);
        }
    }

    private void HandleHeartbeatLoop()
    {
        if (heartbeatSource == null)
            return;

        float healthPercent = (float)currentHealth / maxHealth;

        if (isDead)
        {
            if (heartbeatSource.isPlaying)
                heartbeatSource.Stop();
            return;
        }

        if (healthPercent <= 0.25f)
        {
            if (!heartbeatSource.isPlaying)
                heartbeatSource.Play();
        }
        else
        {
            if (heartbeatSource.isPlaying)
                heartbeatSource.Stop();
        }
    }

    public void Heal(int amount)
    {
        if (isDead)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (showDebugLogs)
            Debug.Log("Player healed. HP: " + currentHealth);

        if (healSource != null && healSound != null)
            healSource.PlayOneShot(healSound);

        UpdateBloodTargetAlpha(true);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentHealth = 0;

        if (showDebugLogs)
            Debug.Log("Player died");

        if (animator != null && !string.IsNullOrEmpty(dieTrigger))
            animator.SetTrigger(dieTrigger);

        if (bloodCanvasGroup != null)
        {
            bloodCanvasGroup.alpha = 1f;
            targetBloodAlpha = 1f;
            lockBloodAtFull = true;
        }

        SetPulseImagesAlpha(1f);
        SetPulseImagesScale(pulseScaleMax);

        DisablePlayerControl();

        if (defeatCanvas != null)
            defeatCanvas.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void DisablePlayerControl()
    {
        if (scriptsToDisable == null || scriptsToDisable.Length == 0)
            return;

        for (int i = 0; i < scriptsToDisable.Length; i++)
        {
            if (scriptsToDisable[i] != null)
                scriptsToDisable[i].enabled = false;
        }
    }

    private void UpdateBloodTargetAlpha(bool instant)
    {
        float healthPercent = (float)currentHealth / maxHealth;

        if (healthPercent <= 0.25f)
            targetBloodAlpha = alphaAt25;
        else if (healthPercent <= 0.5f)
            targetBloodAlpha = alphaAt50;
        else if (healthPercent <= 0.75f)
            targetBloodAlpha = alphaAt75;
        else
            targetBloodAlpha = 0f;

        if (bloodCanvasGroup != null)
        {
            if (instant)
                bloodCanvasGroup.alpha = targetBloodAlpha;
            else
                bloodCanvasGroup.alpha = damageFlashAlpha;
        }
    }

    private void HandleBloodFade()
    {
        if (bloodCanvasGroup != null && !lockBloodAtFull)
        {
            bloodCanvasGroup.alpha = Mathf.MoveTowards(
                bloodCanvasGroup.alpha,
                targetBloodAlpha,
                bloodReturnSpeed * Time.deltaTime
            );
        }
    }

    private void HandleLowHealthHeartbeat()
    {
        if (pulseImages == null || pulseImages.Length == 0)
            return;

        float healthPercent = (float)currentHealth / maxHealth;

        if (isDead)
        {
            SetPulseImagesAlpha(1f);
            SetPulseImagesScale(pulseScaleMax);
            return;
        }

        if (healthPercent > 0.25f)
        {
            ResetPulseVisuals(targetBloodAlpha);
            return;
        }

        float cycleLength =
            beat1Duration +
            beat1ReturnDuration +
            beat2Duration +
            beat2ReturnDuration +
            pauseAfterBeat;

        float timeInCycle = Time.time % cycleLength;

        float alpha;
        float scale;

        if (timeInCycle < beat1Duration)
        {
            float t = timeInCycle / beat1Duration;
            alpha = Mathf.Lerp(pulseAlphaMin, pulseAlphaMax, t);
            scale = Mathf.Lerp(pulseScaleMin, pulseScaleMax, t);
        }
        else if (timeInCycle < beat1Duration + beat1ReturnDuration)
        {
            float t = (timeInCycle - beat1Duration) / beat1ReturnDuration;
            alpha = Mathf.Lerp(pulseAlphaMax, pulseAlphaMin + 0.1f, t);
            scale = Mathf.Lerp(pulseScaleMax, pulseScaleMin, t);
        }
        else if (timeInCycle < beat1Duration + beat1ReturnDuration + beat2Duration)
        {
            float t = (timeInCycle - beat1Duration - beat1ReturnDuration) / beat2Duration;
            alpha = Mathf.Lerp(pulseAlphaMin + 0.1f, pulseAlphaMax, t);
            scale = Mathf.Lerp(pulseScaleMin, pulseScaleMax, t);
        }
        else if (timeInCycle < beat1Duration + beat1ReturnDuration + beat2Duration + beat2ReturnDuration)
        {
            float t = (timeInCycle - beat1Duration - beat1ReturnDuration - beat2Duration) / beat2ReturnDuration;
            alpha = Mathf.Lerp(pulseAlphaMax, pulseAlphaMin, t);
            scale = Mathf.Lerp(pulseScaleMax, pulseScaleMin, t);
        }
        else
        {
            alpha = pulseAlphaMin;
            scale = pulseScaleMin;
        }

        SetPulseImagesAlpha(alpha);
        SetPulseImagesScale(scale);
    }

    private void CachePulseImages()
    {
        if (pulseImages == null || pulseImages.Length == 0)
            return;

        pulseRects = new RectTransform[pulseImages.Length];
        pulseOriginalScales = new Vector3[pulseImages.Length];

        for (int i = 0; i < pulseImages.Length; i++)
        {
            if (pulseImages[i] == null)
                continue;

            pulseRects[i] = pulseImages[i].rectTransform;
            pulseOriginalScales[i] = pulseRects[i].localScale;
        }
    }

    private void ResetPulseVisuals(float alpha)
    {
        SetPulseImagesAlpha(alpha);
        SetPulseImagesScale(1f);
    }

    private void SetPulseImagesAlpha(float alpha)
    {
        if (pulseImages == null)
            return;

        for (int i = 0; i < pulseImages.Length; i++)
        {
            if (pulseImages[i] == null)
                continue;

            Color c = pulseImages[i].color;
            c.a = alpha;
            pulseImages[i].color = c;
        }
    }

    private void SetPulseImagesScale(float scaleMultiplier)
    {
        if (pulseRects == null || pulseOriginalScales == null)
            return;

        for (int i = 0; i < pulseRects.Length; i++)
        {
            if (pulseRects[i] == null)
                continue;

            pulseRects[i].localScale = pulseOriginalScales[i] * scaleMultiplier;
        }
    }
}