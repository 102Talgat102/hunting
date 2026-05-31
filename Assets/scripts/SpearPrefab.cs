using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class SpearProjectile : MonoBehaviour
{
    [Header("Pickup")]
    [SerializeField] private float pickupDistance = 2f;
    [SerializeField] private float autoReturnTime = 15f;

    private Rigidbody rb;
    private bool hasHit = false;
    private bool canPickUp = false;
    private float timer = 0f;

    private SpearThrowController owner;
    private Transform playerTransform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(SpearThrowController throwController)
    {
        owner = throwController;

        if (owner != null)
            playerTransform = owner.transform;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= autoReturnTime)
        {
            ReturnToPlayer();
            return;
        }

        if (!canPickUp || playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= pickupDistance && Input.GetKeyDown(KeyCode.E))
        {
            ReturnToPlayer();
        }
    }

    private void FixedUpdate()
    {
        if (hasHit) return;

        if (rb.velocity.sqrMagnitude > 0.1f)
        {
            transform.forward = rb.velocity.normalized;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        if (hasHit) return;
        hasHit = true;
        canPickUp = true;

        ContactPoint contact = collision.contacts[0];

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        transform.position = contact.point;
        transform.SetParent(collision.transform, true);
    }

    private void ReturnToPlayer()
    {
        if (owner != null)
        {
            owner.RestoreSpear();
        }

        Destroy(gameObject);
    }
}