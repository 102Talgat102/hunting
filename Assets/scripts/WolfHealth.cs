using UnityEngine;
using UnityEngine.AI;

public class WolfHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Tooltip("Сколько урона получает волк за один удар")]
    public int damagePerHit = 25;

    [Header("Death Settings")]
    [Tooltip("Через сколько секунд исчезает после смерти")]
    public float destroyAfterDeath = 10f;

    [Tooltip("Оставить тело или сразу исчезать")]
    public bool destroyOnDeath = true;

    [Header("Animation Settings")]
    public string aliveBool = "Alive";
    public string damageTrigger = "Damage";
    public string dieTrigger = "Die";

    [Header("Death Sound")]
    public AudioSource audioSource;
    public AudioClip deathSound;

    [Header("Debug")]
    public bool showDebugLogs = true;

    [Header("References (Auto)")]
    public Animator animator;
    public NavMeshAgent agent;
    public Collider wolfCollider;
    public WolfAI wolfAI;
    public WolfAttack wolfAttack;

    private bool isDead = false;
    public bool IsDead => isDead;

    private void Start()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (wolfCollider == null)
            wolfCollider = GetComponent<Collider>();

        if (wolfAI == null)
            wolfAI = GetComponent<WolfAI>();

        if (wolfAttack == null)
            wolfAttack = GetComponent<WolfAttack>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (animator != null && !string.IsNullOrEmpty(aliveBool))
            animator.SetBool(aliveBool, true);
    }

    private void Update()
    {
        if (!isDead && currentHealth <= 0)
        {
            Die();
            return;
        }

        // ТЕСТ: нажми K, чтобы ударить волка
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(damagePerHit);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || currentHealth <= 0)
            return;

        currentHealth -= damage;

        if (showDebugLogs)
            Debug.Log($"Wolf HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (animator != null && !string.IsNullOrEmpty(damageTrigger))
                animator.SetTrigger(damageTrigger);
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentHealth = 0;

        if (showDebugLogs)
            Debug.Log("Wolf died");

        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (wolfAI != null)
            wolfAI.enabled = false;

        if (wolfAttack != null)
            wolfAttack.enabled = false;

        if (wolfCollider != null)
            wolfCollider.enabled = false;

        if (animator != null)
        {
            if (!string.IsNullOrEmpty(aliveBool))
                animator.SetBool(aliveBool, false);

            if (!string.IsNullOrEmpty(dieTrigger))
                animator.SetTrigger(dieTrigger);
        }

        if (destroyOnDeath)
            UIController.Instance.AddWolfKilled();
            Destroy(gameObject, destroyAfterDeath);
    }
}