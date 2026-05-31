using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WolfAI : MonoBehaviour
{
    public enum WolfState
    {
        Idle,
        Wander,
        Chase
    }

    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;
    public Animator animator;
    public SimpleDayNight dayNightSystem;
    public WolfAttack wolfAttack;

    [Header("Howl Sound")]
    public AudioSource howlAudioSource;
    public AudioClip howlSound;

    [Header("Detection")]
    public float dayDetectDistance = 8f;
    public float nightDetectDistance = 18f;
    public float runDistance = 10f;
    public float stopDistance = 2f;

    [Header("Movement")]
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float wanderRadius = 12f;

    [Header("Idle Time")]
    public float minIdleTime = 2f;
    public float maxIdleTime = 5f;

    [Header("Night Howl Call")]
    public bool howlAndCallAtNight = true;
    public bool canSummon = true;
    public float howlDuration = 1.5f;
    public int calledWolvesCount = 3;

    [Header("Called Chase")]
    public float calledChaseDuration = 10f;

    [Header("Called Speed Boost")]
    public float calledSpeedMultiplier = 1.5f;

    [Header("Idle Behavior")]
    public bool allowIdleHowlAtNightOnly = true;

    [Header("Animation")]
    public string speedParam = "Speed";
    public string howlTrigger = "Howl";
    public string sitTrigger = "Sit";

    private WolfState currentState;
    private float idleTimer;
    private Vector3 startPoint;

    private bool hasSummonedThisChase;
    private bool isHowling;
    private bool playerWasDetectedLastFrame;

    private bool wasCalledByHowl;
    private float calledChaseTimer;

    private float originalWalkSpeed;
    private float originalRunSpeed;

    private void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (wolfAttack == null)
            wolfAttack = GetComponent<WolfAttack>();

        if (howlAudioSource == null)
            howlAudioSource = GetComponent<AudioSource>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogWarning("WolfAI: объект с тегом Player не найден.");

        if (dayNightSystem == null)
            dayNightSystem = FindFirstObjectByType<SimpleDayNight>();

        originalWalkSpeed = walkSpeed;
        originalRunSpeed = runSpeed;

        startPoint = transform.position;
        SetIdle();
    }

    private void Update()
    {
        if (player == null || agent == null || animator == null)
            return;

        if (wolfAttack != null && wolfAttack.IsAttacking)
        {
            animator.SetFloat(speedParam, 0f);
            return;
        }

        if (isHowling)
        {
            animator.SetFloat(speedParam, 0f);
            return;
        }

        float currentDetectDistance = GetCurrentDetectDistance();
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        bool playerDetected = distanceToPlayer <= currentDetectDistance;

        if (playerDetected && !playerWasDetectedLastFrame)
        {
            OnFirstDetectPlayer();
        }

        if (!playerDetected && playerWasDetectedLastFrame)
        {
            hasSummonedThisChase = false;
        }

        playerWasDetectedLastFrame = playerDetected;

        if (playerDetected)
        {
            wasCalledByHowl = false;
            walkSpeed = originalWalkSpeed;
            runSpeed = originalRunSpeed;
            ChasePlayer(distanceToPlayer);
            return;
        }

        if (wasCalledByHowl)
        {
            UpdateCalledChase(distanceToPlayer);
            return;
        }

        switch (currentState)
        {
            case WolfState.Idle:
                UpdateIdle();
                break;

            case WolfState.Wander:
                UpdateWander();
                break;

            case WolfState.Chase:
                SetIdle();
                break;
        }
    }

    private void OnFirstDetectPlayer()
    {
        bool isNight = dayNightSystem != null && dayNightSystem.IsNight;

        if (!isNight || !howlAndCallAtNight || hasSummonedThisChase || !canSummon)
            return;

        StartCoroutine(HowlAndCallRoutine());
    }

    private IEnumerator HowlAndCallRoutine()
    {
        hasSummonedThisChase = true;
        isHowling = true;

        if (agent.enabled)
        {
            agent.ResetPath();
            agent.isStopped = true;
        }

        animator.SetFloat(speedParam, 0f);

        Vector3 lookPos = player.position - transform.position;
        lookPos.y = 0f;
        if (lookPos != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(lookPos);

        if (!string.IsNullOrEmpty(howlTrigger))
            animator.SetTrigger(howlTrigger);

        // 🔊 ЗВУК ВОЯ
        if (howlAudioSource != null && howlSound != null)
        {
            howlAudioSource.PlayOneShot(howlSound);
        }

        yield return new WaitForSeconds(howlDuration);

        CallNearestWolves();

        if (agent.enabled)
            agent.isStopped = false;

        isHowling = false;
    }

    private void CallNearestWolves()
    {
        WolfAI[] allWolves = FindObjectsByType<WolfAI>(FindObjectsSortMode.None);

        List<WolfAI> nearbyWolves = new List<WolfAI>();

        foreach (WolfAI wolf in allWolves)
        {
            if (wolf == null)
                continue;

            if (wolf == this)
                continue;

            nearbyWolves.Add(wolf);
        }

        nearbyWolves.Sort((a, b) =>
        {
            float distA = Vector3.Distance(transform.position, a.transform.position);
            float distB = Vector3.Distance(transform.position, b.transform.position);
            return distA.CompareTo(distB);
        });

        int count = Mathf.Min(calledWolvesCount, nearbyWolves.Count);

        for (int i = 0; i < count; i++)
        {
            nearbyWolves[i].OnHearHowl(player);
        }
    }

    public void OnHearHowl(Transform targetPlayer)
    {
        if (targetPlayer == null)
            return;

        player = targetPlayer;
        wasCalledByHowl = true;
        calledChaseTimer = calledChaseDuration;
        currentState = WolfState.Chase;

        canSummon = false;
        hasSummonedThisChase = true;

        walkSpeed = originalWalkSpeed * calledSpeedMultiplier;
        runSpeed = originalRunSpeed * calledSpeedMultiplier;

        if (agent == null || !agent.enabled)
            return;

        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void UpdateCalledChase(float distanceToPlayer)
    {
        calledChaseTimer -= Time.deltaTime;

        if (calledChaseTimer <= 0f)
        {
            wasCalledByHowl = false;
            walkSpeed = originalWalkSpeed;
            runSpeed = originalRunSpeed;
            SetIdle();
            return;
        }

        ChasePlayer(distanceToPlayer);
    }

    private float GetCurrentDetectDistance()
    {
        if (dayNightSystem != null && dayNightSystem.IsNight)
            return nightDetectDistance;

        return dayDetectDistance;
    }

    private void UpdateIdle()
    {
        idleTimer -= Time.deltaTime;
        animator.SetFloat(speedParam, 0f);

        if (idleTimer <= 0f)
        {
            int randomAction = Random.Range(0, 4);
            bool isNight = dayNightSystem != null && dayNightSystem.IsNight;

            if (randomAction == 0)
            {
                if (allowIdleHowlAtNightOnly)
                {
                    if (isNight && !string.IsNullOrEmpty(howlTrigger))
                    {
                        animator.SetTrigger(howlTrigger);

                       

                        idleTimer = Random.Range(2f, 4f);
                    }
                    else
                    {
                        GoToRandomPoint();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(howlTrigger))
                        animator.SetTrigger(howlTrigger);

                    idleTimer = Random.Range(2f, 4f);
                }
            }
            else if (randomAction == 1)
            {
                if (!string.IsNullOrEmpty(sitTrigger))
                    animator.SetTrigger(sitTrigger);

                idleTimer = Random.Range(2f, 4f);
            }
            else
            {
                GoToRandomPoint();
            }
        }
    }

    private void UpdateWander()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            SetIdle();
            return;
        }

        animator.SetFloat(speedParam, 0.5f);
    }

    private void ChasePlayer(float distance)
    {
        currentState = WolfState.Chase;

        if (distance <= stopDistance)
        {
            agent.ResetPath();
            animator.SetFloat(speedParam, 0f);
            return;
        }

        agent.SetDestination(player.position);
        agent.speed = runSpeed;
        animator.SetFloat(speedParam, 1f);
    }

    private void GoToRandomPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += startPoint;
        randomDirection.y = transform.position.y;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.speed = walkSpeed;
            agent.SetDestination(hit.position);
            currentState = WolfState.Wander;
        }
        else
        {
            SetIdle();
        }
    }

    private void SetIdle()
    {
        currentState = WolfState.Idle;

        if (agent != null && agent.enabled)
        {
            agent.isStopped = false;
            agent.ResetPath();
            agent.speed = originalWalkSpeed;
        }

        walkSpeed = originalWalkSpeed;
        runSpeed = originalRunSpeed;

        animator.SetFloat(speedParam, 0f);
        idleTimer = Random.Range(minIdleTime, maxIdleTime);
    }
}