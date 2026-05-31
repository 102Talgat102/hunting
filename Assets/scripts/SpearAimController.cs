using UnityEngine;

public class SpearAimController : MonoBehaviour
{
    private Animator _animator;

    [Header("Animator Parameters")]
    [SerializeField] private string aimParameter = "IsAiming";

    [Header("Spear Rotation")]
    [SerializeField] private Transform spear;
    [SerializeField] private Vector3 normalRotation;
    [SerializeField] private Vector3 aimRotation;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("UI")]
    [SerializeField] private GameObject crosshair;

    private bool canAim = true;

    private void Awake()
    {
        _animator = GetComponent<Animator>();

        if (_animator == null)
        {
            Debug.LogError("Animator не найден на объекте " + gameObject.name);
        }

        // 🔥 при старте скрываем прицел
        if (crosshair != null)
            crosshair.SetActive(false);
    }

    private void Update()
    {
        if (_animator == null) return;

        bool isAiming = canAim && Input.GetMouseButton(1);
        _animator.SetBool(aimParameter, isAiming);

        // 🔥 включаем/выключаем прицел
        if (crosshair != null)
            crosshair.SetActive(isAiming);

        UpdateSpearRotation(isAiming);
    }

    private void UpdateSpearRotation(bool isAiming)
    {
        if (spear == null) return;

        Quaternion targetRotation = isAiming
            ? Quaternion.Euler(aimRotation)
            : Quaternion.Euler(normalRotation);

        spear.localRotation = Quaternion.Lerp(
            spear.localRotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );
    }

    public void DisableAiming()
    {
        canAim = false;

        if (_animator != null)
        {
            _animator.SetBool(aimParameter, false);
        }

        // 🔥 обязательно выключаем прицел
        if (crosshair != null)
            crosshair.SetActive(false);
    }

    public void EnableAiming()
    {
        canAim = true;

        // прицел сам включится в Update
    }
}