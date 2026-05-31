using UnityEngine;

public class SpearThrowController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private SpearAimController aimController;
    [SerializeField] private SpearSwitchBySpeed speedSwitcher;

    [Header("Spears In Character")]
    [SerializeField] private GameObject spearHand;
    [SerializeField] private GameObject spearBack;
    [SerializeField] private GameObject spearAim;

    [Header("Thrown Spear")]
    [SerializeField] private GameObject spearProjectilePrefab;
    [SerializeField] private float throwForce = 22f;
    [SerializeField] private float upwardForce = 0f;
    [SerializeField] private float spawnForwardOffset = 0.3f;

    [Header("Aim")]
    [SerializeField] private float aimDistance = 100f;
    [SerializeField] private LayerMask aimMask = ~0;

    [Header("Animator Parameters")]
    [SerializeField] private string aimParameter = "IsAiming";
    [SerializeField] private string throwTrigger = "Throw";

    private bool canThrow = true;
    private bool hasSpear = true;

    public bool HasSpear => hasSpear;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (aimController == null)
            aimController = GetComponent<SpearAimController>();

        if (speedSwitcher == null)
            speedSwitcher = GetComponent<SpearSwitchBySpeed>();
    }

    private void Update()
    {
        if (animator == null || !hasSpear || !canThrow)
            return;

        bool isAiming = animator.GetBool(aimParameter);

        if (isAiming && Input.GetMouseButtonDown(0))
        {
            canThrow = false;
            animator.ResetTrigger(throwTrigger);
            animator.SetTrigger(throwTrigger);
        }
    }

    // Animation Event
    public void ThrowSpear()
    {
        if (spearProjectilePrefab == null)
        {
            Debug.LogError("Spear Projectile Prefab не назначен.");
            return;
        }

        if (throwPoint == null)
        {
            Debug.LogError("Throw Point не назначен.");
            return;
        }

        if (playerCamera == null)
        {
            Debug.LogError("Player Camera не назначена.");
            return;
        }

        Vector3 aimPoint = GetAimPoint();
        Vector3 launchDirection = (aimPoint - throwPoint.position).normalized;

        Vector3 spawnPosition = throwPoint.position + launchDirection * spawnForwardOffset;
        Quaternion spawnRotation = Quaternion.LookRotation(launchDirection);

        GameObject spear = Instantiate(spearProjectilePrefab, spawnPosition, spawnRotation);

        Rigidbody rb = spear.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("На префабе копья нет Rigidbody.");
            Destroy(spear);
            return;
        }

        SpearProjectile projectile = spear.GetComponent<SpearProjectile>();
        if (projectile != null)
        {
            projectile.Initialize(this);
        }

        hasSpear = false;

        if (aimController != null)
            aimController.DisableAiming();

        if (speedSwitcher != null)
            speedSwitcher.OnThrow();

        if (spearHand != null) spearHand.SetActive(false);
        if (spearBack != null) spearBack.SetActive(false);
        if (spearAim != null) spearAim.SetActive(false);

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 finalDirection = (launchDirection + Vector3.up * upwardForce).normalized;
        rb.AddForce(finalDirection * throwForce, ForceMode.Impulse);
    }

    private Vector3 GetAimPoint()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, aimMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        return ray.origin + ray.direction * aimDistance;
    }

    public void RestoreSpear()
    {
        hasSpear = true;
        canThrow = true;

        if (aimController != null)
            aimController.EnableAiming();

        if (speedSwitcher != null)
            speedSwitcher.OnSpearRestored();
    }
}