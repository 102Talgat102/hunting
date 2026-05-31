using UnityEngine;
using UnityEngine.AI;

public class DeerAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform predator;

    [Header("Detection Distances")]
    public float alertDistance = 20f;
    public float fleeDistance = 12f;
    public float safeDistance = 28f;

    [Header("Flee Behaviour")]
    public float extraFleeTime = 3f;
    public float postEscapeAlertTime = 5f;

    [Header("Movement Area")]
    public float wanderRadius = 35f;
    public float shortWalkMinDistance = 6f;
    public float shortWalkMaxDistance = 12f;
    public float longWalkChance = 0.35f;

    [Header("Agent Speeds")]
    public float walkSpeed = 1.6f;
    public float runSpeed = 5.5f;

    [Header("State Durations")]
    public float minWalkTime = 4f;
    public float maxWalkTime = 8f;
    public float minIdleTime = 2f;
    public float maxIdleTime = 5f;
    public float minEatTime = 3f;
    public float maxEatTime = 6f;
    public float minLookTime = 2f;
    public float maxLookTime = 4f;

    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Dead Body")]
    public float interactDistance = 3f;
    public KeyCode collectKey = KeyCode.F;
    public float deadBodyLifetime = 90f;
    public int healAmount = 30;

    [Header("Animation Names")]
    public string idleAnim = "Idle";
    public string walkAnim = "walk";
    public string runAnim = "Run";
    public string eatAnim = "Eat";
    public string lookAnim1 = "Look Around 1";
    public string lookAnim2 = "Look Around 2";
    public string dieAnim1 = "Die 1";
    public string dieAnim2 = "Die 2";

    [Header("Debug")]
    public bool drawDebugGizmos = true;

    private Animator animator;
    private NavMeshAgent agent;
    private Vector3 homePosition;
    private float stateTimer;
    private float deadBodyTimer;
    private float fleeTimer;

    public bool IsDead { get; private set; }

    private enum DeerState
    {
        Walk,
        Idle,
        Eat,
        Alert,
        Flee,
        Dead
    }

    private DeerState currentState;

    private void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
        {
            Debug.LogError("Animator не найден на " + gameObject.name);
            enabled = false;
            return;
        }

        if (agent == null)
        {
            Debug.LogError("NavMeshAgent не найден на " + gameObject.name);
            enabled = false;
            return;
        }

        currentHealth = maxHealth;

        animator.applyRootMotion = false;
        homePosition = transform.position;

        agent.speed = walkSpeed;
        agent.stoppingDistance = 0.2f;
        agent.autoBraking = true;

        SetWalkState(true);
    }

    private void Update()
    {
        if (IsDead)
        {
            HandleDeadBodyInteraction();
            return;
        }

        Transform nearestThreat = GetNearestThreat();
        float nearestThreatDistance = GetNearestThreatDistance();

        if (nearestThreat != null && nearestThreatDistance <= fleeDistance)
        {
            if (currentState != DeerState.Flee)
                SetRunState();

            fleeTimer = extraFleeTime;
            FleeFromThreat(nearestThreat);
            return;
        }

        if (currentState == DeerState.Flee)
        {
            if (nearestThreat != null && nearestThreatDistance < safeDistance)
            {
                fleeTimer = extraFleeTime;
                FleeFromThreat(nearestThreat);
                return;
            }

            if (fleeTimer > 0f)
            {
                fleeTimer -= Time.deltaTime;
                ContinueForwardFlee();
                return;
            }

            StartPostEscapeAlert();
            return;
        }

        if (nearestThreat != null && nearestThreatDistance <= alertDistance)
        {
            if (currentState != DeerState.Alert)
                SetAlertState();

            UpdateAlert(nearestThreat);
            return;
        }

        UpdateCalmBehaviour();
    }

    private void UpdateCalmBehaviour()
    {
        switch (currentState)
        {
            case DeerState.Walk:
                stateTimer -= Time.deltaTime;

                if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.3f)
                {
                    PickRandomCalmState();
                }
                else if (stateTimer <= 0f)
                {
                    PickRandomCalmState();
                }
                break;

            case DeerState.Idle:
            case DeerState.Eat:
            case DeerState.Alert:
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0f)
                    SetWalkState(false);
                break;
        }
    }

    private void SetWalkState(bool forceLongWalk)
    {
        currentState = DeerState.Walk;

        animator.Play(walkAnim, 0, 0f);

        agent.isStopped = false;
        agent.speed = walkSpeed;

        Vector3 destination = GetRandomWalkPoint(forceLongWalk);

        if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
        else
            agent.SetDestination(transform.position);

        stateTimer = Random.Range(minWalkTime, maxWalkTime);
    }

    private Vector3 GetRandomWalkPoint(bool forceLongWalk)
    {
        bool doLongWalk = forceLongWalk || Random.value < longWalkChance;

        if (doLongWalk)
        {
            Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
            return homePosition + new Vector3(randomCircle.x, 0f, randomCircle.y);
        }

        float distance = Random.Range(shortWalkMinDistance, shortWalkMaxDistance);
        Vector2 dir2D = Random.insideUnitCircle.normalized * distance;
        return transform.position + new Vector3(dir2D.x, 0f, dir2D.y);
    }

    private void SetIdleState()
    {
        currentState = DeerState.Idle;
        animator.Play(idleAnim, 0, 0f);
        agent.isStopped = true;
        stateTimer = Random.Range(minIdleTime, maxIdleTime);
    }

    private void SetEatState()
    {
        currentState = DeerState.Eat;
        animator.Play(eatAnim, 0, 0f);
        agent.isStopped = true;
        stateTimer = Random.Range(minEatTime, maxEatTime);
    }

    private void SetAlertState()
    {
        currentState = DeerState.Alert;
        agent.isStopped = true;
        PlayRandomLookAnimation();
        stateTimer = Random.Range(minLookTime, maxLookTime);
    }

    private void StartPostEscapeAlert()
    {
        currentState = DeerState.Alert;
        agent.isStopped = true;
        PlayRandomLookAnimation();
        stateTimer = postEscapeAlertTime;
    }

    private void UpdateAlert(Transform threat)
    {
        agent.isStopped = true;

        Vector3 dir = threat.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 6f * Time.deltaTime);
        }

        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            PlayRandomLookAnimation();
            stateTimer = Random.Range(minLookTime, maxLookTime);
        }
    }

    private void SetRunState()
    {
        currentState = DeerState.Flee;
        animator.Play(runAnim, 0, 0f);
        agent.isStopped = false;
        agent.speed = runSpeed;
    }

    private void FleeFromThreat(Transform threat)
    {
        Vector3 away = transform.position - threat.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
            away = transform.forward;

        away.Normalize();

        Vector3 side = Vector3.Cross(Vector3.up, away).normalized;
        float sideOffset = Random.Range(-4f, 4f);

        Vector3 desiredPoint = transform.position + away * 16f + side * sideOffset;

        if (NavMesh.SamplePosition(desiredPoint, out NavMeshHit hit, 12f, NavMesh.AllAreas))
        {
            agent.isStopped = false;
            agent.speed = runSpeed;
            agent.SetDestination(hit.position);
        }
    }

    private void ContinueForwardFlee()
    {
        Vector3 forwardPoint = transform.position + transform.forward * 14f;

        if (NavMesh.SamplePosition(forwardPoint, out NavMeshHit hit, 12f, NavMesh.AllAreas))
        {
            agent.isStopped = false;
            agent.speed = runSpeed;
            agent.SetDestination(hit.position);
        }
    }

    private void PickRandomCalmState()
    {
        int randomState = Random.Range(0, 4);

        if (randomState == 0 || randomState == 1)
            SetWalkState(false);
        else if (randomState == 2)
            SetIdleState();
        else
            SetEatState();
    }

    private void PlayRandomLookAnimation()
    {
        if (Random.Range(0, 2) == 0)
            animator.Play(lookAnim1, 0, 0f);
        else
            animator.Play(lookAnim2, 0, 0f);
    }

    private Transform GetNearestThreat()
    {
        Transform nearest = null;
        float minDistance = float.MaxValue;

        if (player != null)
        {
            float d = Vector3.Distance(transform.position, player.position);
            if (d < minDistance)
            {
                minDistance = d;
                nearest = player;
            }
        }

        if (predator != null)
        {
            float d = Vector3.Distance(transform.position, predator.position);
            if (d < minDistance)
            {
                minDistance = d;
                nearest = predator;
            }
        }

        return nearest;
    }

    private float GetNearestThreatDistance()
    {
        Transform threat = GetNearestThreat();

        if (threat == null)
            return float.MaxValue;

        return Vector3.Distance(transform.position, threat.position);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0f)
            Die();
    }

    public void Die()
    {
        if (IsDead)
            return;

        IsDead = true;
        currentState = DeerState.Dead;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (Random.Range(0, 2) == 0)
            animator.Play(dieAnim1, 0, 0f);
        else
            animator.Play(dieAnim2, 0, 0f);

        gameObject.tag = "DeadDeer";
        deadBodyTimer = deadBodyLifetime;
    }

    private void HandleDeadBodyInteraction()
    {
        deadBodyTimer -= Time.deltaTime;

        if (deadBodyTimer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= interactDistance && Input.GetKeyDown(collectKey))
        {
            PlayerHealth playerHealth = null;

            if (player != null)
                playerHealth = player.GetComponentInChildren<PlayerHealth>(true);

            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
                Debug.Log("Хил сработал: +" + healAmount);

            }
            else
            {
                Debug.LogWarning("PlayerHealth не найден в дочерних объектах player");
            }
            UIController.Instance.AddDeerCollected();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsDead)
            return;

        if (other.CompareTag("Spear"))
            Die();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (IsDead)
            return;

        if (collision.gameObject.CompareTag("Spear"))
            Die();
    }

    public void DestroyDeadBody()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawDebugGizmos)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, alertDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, fleeDistance);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, safeDistance);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(Application.isPlaying ? homePosition : transform.position, wanderRadius);

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}