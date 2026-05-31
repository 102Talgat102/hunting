using UnityEngine;
using Cinemachine;

public class AimCameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    [SerializeField] private Animator animator;

    [Header("Animator Parameter")]
    [SerializeField] private string aimParameter = "IsAiming";

    [Header("Normal Camera Settings")]
    [SerializeField] private Vector3 normalShoulderOffset = new Vector3(0.2f, 0.45f, 0f);
    [SerializeField] private float normalVerticalArmLength = 0.4f;
    [SerializeField] private float normalCameraDistance = 4f;
    [SerializeField] private float normalFOV = 40f;

    [Header("Aim Camera Settings")]
    [SerializeField] private Vector3 aimShoulderOffset = new Vector3(0.75f, 0.65f, 0f);
    [SerializeField] private float aimVerticalArmLength = 0.2f;
    [SerializeField] private float aimCameraDistance = 2f;
    [SerializeField] private float aimFOV = 32f;

    [Header("Settings")]
    [SerializeField] private float smoothSpeed = 8f;

    private Cinemachine3rdPersonFollow thirdPersonFollow;

    private void Awake()
    {
        if (virtualCamera == null)
            virtualCamera = GetComponent<CinemachineVirtualCamera>();

        if (animator == null)
            animator = GetComponentInParent<Animator>();

        if (virtualCamera != null)
        {
            thirdPersonFollow = virtualCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
        }

        if (thirdPersonFollow == null)
        {
            Debug.LogError("Cinemachine3rdPersonFollow не найден на камере " + gameObject.name);
        }
    }

    private void LateUpdate()
    {
        if (thirdPersonFollow == null || animator == null || virtualCamera == null) return;

        bool isAiming = animator.GetBool(aimParameter);

        Vector3 targetShoulderOffset = isAiming ? aimShoulderOffset : normalShoulderOffset;
        float targetVerticalArmLength = isAiming ? aimVerticalArmLength : normalVerticalArmLength;
        float targetCameraDistance = isAiming ? aimCameraDistance : normalCameraDistance;
        float targetFOV = isAiming ? aimFOV : normalFOV;

        thirdPersonFollow.ShoulderOffset = Vector3.Lerp(
            thirdPersonFollow.ShoulderOffset,
            targetShoulderOffset,
            Time.deltaTime * smoothSpeed
        );

        thirdPersonFollow.VerticalArmLength = Mathf.Lerp(
            thirdPersonFollow.VerticalArmLength,
            targetVerticalArmLength,
            Time.deltaTime * smoothSpeed
        );

        thirdPersonFollow.CameraDistance = Mathf.Lerp(
            thirdPersonFollow.CameraDistance,
            targetCameraDistance,
            Time.deltaTime * smoothSpeed
        );

        virtualCamera.m_Lens.FieldOfView = Mathf.Lerp(
            virtualCamera.m_Lens.FieldOfView,
            targetFOV,
            Time.deltaTime * smoothSpeed
        );
    }
}