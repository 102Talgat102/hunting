using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class WolfAttack : MonoBehaviour
{
    [Header("Wolf References")]
    public Transform player;
    public NavMeshAgent agent;
    public Animator animator;
    public WolfAI wolfAI;
    public WolfHealth wolfHealth;
    [Header("Eat Sound")]
public AudioSource eatAudioSource;
public AudioClip eatSound;
    [Header("Attack Sound")]
public AudioSource audioSource;
public AudioClip[] attackSounds;
public float attackSoundDelay = 0.4f;

    [Header("Player (Auto Find)")]
    public PlayerHealth playerHealth;
    public PlayerDefense playerDefense;

    [Header("Attack Settings")]
    public float attackDistance = 3.5f;
    public float attackCooldown = 2.5f;
    public int attackDamage = 20;
    public float warningDuration = 1f;
    public float attackAnimationDuration = 1.2f;

    [Header("Real Hit Check")]
    public float damageHitDistance = 2.3f;
    [Range(0f, 180f)] public float damageHitAngle = 100f;

    [Header("After Player Death")]
    public float eatDistance = 1.8f;
    public string eatTrigger = "Eat";

    [Header("Attack Animation Triggers")]
    public string attackTrigger1 = "Attack";
    public string attackTrigger2 = "Attack2";

    [Header("UI Warning")]
    public GameObject warningPanel;

    [Header("Debug")]
    public bool showDebugLogs = true;

    private bool isAttacking;
    private bool isEating;
    private float nextAttackTime;

    public bool IsAttacking => isAttacking;

    // 🔥 чтобы не было конфликта UI
    private static WolfAttack currentAttacker;

    private void Start()
    {
        if (eatAudioSource == null)
    eatAudioSource = GetComponent<AudioSource>();
        if (audioSource == null)
    audioSource = GetComponent<AudioSource>();
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (wolfAI == null)
            wolfAI = GetComponent<WolfAI>();

        if (wolfHealth == null)
            wolfHealth = GetComponent<WolfHealth>();

        FindPlayerReferences();

        // 🔥 НАХОДИМ BlockPanel ДАЖЕ ЕСЛИ ОН ВЫКЛЮЧЕН
        Transform[] allObjects = Resources.FindObjectsOfTypeAll<Transform>();

        foreach (Transform t in allObjects)
        {
            if (t.name == "BlockPanel")
            {
                warningPanel = t.gameObject;
                break;
            }
        }

        if (warningPanel == null)
        {
            Debug.LogError("BlockPanel НЕ найден!");
        }
        else
        {
            warningPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (player == null || playerHealth == null || playerDefense == null)
        {
            FindPlayerReferences();
            return;
        }

        if (wolfHealth != null && wolfHealth.IsDead)
            return;

        if (playerHealth.IsDead)
        {
            HandleDeadPlayer();
            return;
        }

        if (isEating || isAttacking || Time.time < nextAttackTime)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackDistance)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private void FindPlayerReferences()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
            return;

        if (playerHealth == null)
            playerHealth = player.GetComponentInChildren<PlayerHealth>();

        if (playerDefense == null)
            playerDefense = player.GetComponentInChildren<PlayerDefense>();
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        agent.ResetPath();
        agent.isStopped = true;

        if (wolfAI != null)
            wolfAI.enabled = false;

        // поворот к игроку
        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        transform.rotation = Quaternion.LookRotation(dir);

        ShowWarning();
        playerDefense.OpenDefenseWindow();

        yield return new WaitForSeconds(warningDuration);

        HideWarning();

        if (Random.Range(0, 2) == 0)
            animator.SetTrigger(attackTrigger1);
        else
            animator.SetTrigger(attackTrigger2);

        StartCoroutine(PlayAttackSoundWithDelay());

        yield return new WaitForSeconds(attackAnimationDuration);

        agent.isStopped = false;

        if (wolfAI != null && !wolfHealth.IsDead && !playerHealth.IsDead)
            wolfAI.enabled = true;

        playerDefense.CloseDefenseWindow();

        isAttacking = false;
    }
    private IEnumerator PlayAttackSoundWithDelay()
{
    yield return new WaitForSeconds(attackSoundDelay);

    if (audioSource == null || attackSounds == null || attackSounds.Length == 0)
        yield break;

    AudioClip clip = attackSounds[Random.Range(0, attackSounds.Length)];

    if (clip != null)
        audioSource.PlayOneShot(clip);
}
    public void DealDamageToPlayer()
    {
        if (playerHealth.IsDead)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > damageHitDistance)
        {
            playerDefense.CloseDefenseWindow();
            return;
        }

        Vector3 dir = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dir);

        if (angle > damageHitAngle * 0.5f)
        {
            playerDefense.CloseDefenseWindow();
            return;
        }

        if (!playerDefense.ConsumeDefenseResult())
        {
            playerHealth.TakeDamage(attackDamage);
        }
    }

    private void HandleDeadPlayer()
    {
        if (isEating)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > eatDistance)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            agent.ResetPath();
            StartEating();
        }
    }

    private void StartEating()
{
    isEating = true;
    isAttacking = false;

    HideWarning();

    playerDefense.CloseDefenseWindow();
    animator.SetTrigger(eatTrigger);

    // 🔊 ЗВУК ЕДЫ
    if (eatAudioSource != null && eatSound != null)
    {
        eatAudioSource.clip = eatSound;
        eatAudioSource.loop = true;
        eatAudioSource.Play();
    }
}

    // 🔥 только один волк управляет UI
    private void ShowWarning()
    {
        if (currentAttacker != null && currentAttacker != this)
            return;

        currentAttacker = this;

        if (warningPanel != null)
            warningPanel.SetActive(true);
    }

    private void HideWarning()
    {
        if (currentAttacker == this)
        {
            if (warningPanel != null)
                warningPanel.SetActive(false);

            currentAttacker = null;
        }
    }
}