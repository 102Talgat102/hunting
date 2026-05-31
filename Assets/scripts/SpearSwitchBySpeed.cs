using UnityEngine;

public class SpearSwitchBySpeed : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [Header("Spears")]
    [SerializeField] private GameObject spearHand;
    [SerializeField] private GameObject spearBack;
    [SerializeField] private GameObject spearAim;

    [Header("Settings")]
    [SerializeField] private float sprintSpeed = 4.1f;

    private bool hasThrown = false;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (animator == null) return;

        if (hasThrown)
        {
            SetAllSpears(false, false, false);
            return;
        }

        float speed = animator.GetFloat("Speed");
        bool isAiming = animator.GetBool("IsAiming");

        if (isAiming)
        {
            SetAllSpears(false, false, true);
            return;
        }

        if (speed > sprintSpeed)
        {
            SetAllSpears(false, true, false);
        }
        else
        {
            SetAllSpears(true, false, false);
        }
    }

    private void SetAllSpears(bool hand, bool back, bool aim)
    {
        if (spearHand != null) spearHand.SetActive(hand);
        if (spearBack != null) spearBack.SetActive(back);
        if (spearAim != null) spearAim.SetActive(aim);
    }

    public void OnThrow()
    {
        hasThrown = true;
        SetAllSpears(false, false, false);
    }

    public void OnSpearRestored()
    {
        hasThrown = false;
    }
}