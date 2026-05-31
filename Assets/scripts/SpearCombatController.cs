using UnityEngine;

public class SpearCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpearThrowController throwController;
    [SerializeField] private AudioSource audioSource;

    [Header("Animator Parameters")]
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private string combatBool = "IsSpearCombat";
    [SerializeField] private string attack1Trigger = "Attack1";
    [SerializeField] private string attack2Trigger = "Attack2";
    [SerializeField] private string attack3Trigger = "Attack3";

    [Header("Attack State Names")]
    [SerializeField] private string attackState1 = "удар копьем 1";
    [SerializeField] private string attackState2 = "удар копьем 2";
    [SerializeField] private string attackState3 = "удар копьем 3";

    [Header("Attack Sounds")]
    [SerializeField] private AudioClip attackSound1;
    [SerializeField] private AudioClip attackSound2;
    [SerializeField] private AudioClip attackSound3;
    [SerializeField, Range(0f, 1f)] private float attackVolume = 1f;

    [Header("Settings")]
    [SerializeField] private float moveThreshold = 0.15f;
    [SerializeField] private float attackCooldown = 0.15f;
    [SerializeField] private float idleExitTime = 5f;

    [Header("Wolf Damage Settings")]
    [SerializeField] private int wolfDamage = 25;
    [SerializeField] private float wolfAttackRadius = 2.5f;
    [SerializeField] private float wolfAttackDistance = 2.7f;
    [SerializeField, Range(0f, 180f)] private float wolfAttackAngle = 80f;
    [SerializeField] private Transform damagePoint;
    [SerializeField] private LayerMask wolfLayer;
    [SerializeField] private bool showDamageDebug = true;

    private bool isAttacking;
    private float cooldownTimer;
    private float idleTimer;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (throwController == null)
            throwController = GetComponent<SpearThrowController>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (animator == null)
            return;

        if (throwController != null && !throwController.HasSpear)
        {
            ExitCombat();
            return;
        }

        cooldownTimer -= Time.deltaTime;

        float speed = animator.GetFloat(speedParameter);
        bool isMoving = speed > moveThreshold;

        if (isMoving)
        {
            ExitCombat();
            return;
        }

        UpdateAttackState();

        if (Input.GetMouseButtonDown(0) && !isAttacking && cooldownTimer <= 0f)
        {
            StartRandomAttack();
            idleTimer = 0f;
            return;
        }

        if (animator.GetBool(combatBool) && !isAttacking)
        {
            idleTimer += Time.deltaTime;

            if (idleTimer >= idleExitTime)
            {
                ExitCombat();
            }
        }
    }

    private void UpdateAttackState()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        bool inAttack =
            stateInfo.IsName(attackState1) ||
            stateInfo.IsName(attackState2) ||
            stateInfo.IsName(attackState3);

        if (inAttack)
        {
            isAttacking = true;
            return;
        }

        if (isAttacking && !inAttack)
        {
            isAttacking = false;
            idleTimer = 0f;
        }
    }

    private void StartRandomAttack()
    {
        if (isAttacking)
            return;

        if (throwController != null && !throwController.HasSpear)
            return;

        isAttacking = true;
        cooldownTimer = attackCooldown;

        animator.SetBool(combatBool, true);

        animator.ResetTrigger(attack1Trigger);
        animator.ResetTrigger(attack2Trigger);
        animator.ResetTrigger(attack3Trigger);

        int randomAttack = Random.Range(1, 4);

        switch (randomAttack)
        {
            case 1:
                animator.SetTrigger(attack1Trigger);
                PlayAttackSound(attackSound1);
                break;

            case 2:
                animator.SetTrigger(attack2Trigger);
                PlayAttackSound(attackSound2);
                break;

            case 3:
                animator.SetTrigger(attack3Trigger);
                PlayAttackSound(attackSound3);
                break;
        }
    }

    private void PlayAttackSound(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        if (audioSource.isPlaying)
            return;

        audioSource.PlayOneShot(clip, attackVolume);
    }

    private void ExitCombat()
    {
        animator.SetBool(combatBool, false);
        isAttacking = false;
        idleTimer = 0f;

        animator.ResetTrigger(attack1Trigger);
        animator.ResetTrigger(attack2Trigger);
        animator.ResetTrigger(attack3Trigger);
    }

    public void DealDamageToWolf()
    {
        Vector3 center = damagePoint != null ? damagePoint.position : transform.position;

        Collider[] hits = wolfLayer.value == 0
            ? Physics.OverlapSphere(center, wolfAttackRadius)
            : Physics.OverlapSphere(center, wolfAttackRadius, wolfLayer);

        WolfHealth closestWolf = null;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < hits.Length; i++)
        {
            WolfHealth wolf = hits[i].GetComponentInParent<WolfHealth>();

            if (wolf == null || wolf.IsDead)
                continue;

            Vector3 directionToWolf = (wolf.transform.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, directionToWolf);
            float distance = Vector3.Distance(transform.position, wolf.transform.position);

            if (angle <= wolfAttackAngle * 0.5f && distance <= wolfAttackDistance)
            {
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestWolf = wolf;
                }
            }
        }

        if (closestWolf != null)
        {
            closestWolf.TakeDamage(wolfDamage);

            if (showDamageDebug)
                Debug.Log("Попадание по ближайшему волку: " + closestWolf.name);
        }
        else if (showDamageDebug)
        {
            Debug.Log("Удар копьём не попал по волку");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = damagePoint != null ? damagePoint.position : transform.position;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, wolfAttackRadius);

        Vector3 forward = transform.forward * wolfAttackDistance;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, forward);
    }
}