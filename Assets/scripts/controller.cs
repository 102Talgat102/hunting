using UnityEngine;

public class SimplePlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 2f;
    public float gravity = -9.81f;

    float yVelocity;
    float xRotation = 0f;

    CharacterController controller;
    Camera cam;
    Animator anim; // Animator

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cam = GetComponentInChildren<Camera>();
        anim = GetComponent<Animator>(); // инициализация Animator
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Мышь
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 100f * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // Движение
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        // Передаём скорость в Animator
        Vector3 horizontalMove = new Vector3(move.x, 0f, move.z);
        float currentSpeed = horizontalMove.magnitude;
        anim.SetFloat("Speed", currentSpeed);

        if (controller.isGrounded)
            yVelocity = -2f;

        yVelocity += gravity * Time.deltaTime;
        move.y = yVelocity;

        controller.Move(move * speed * Time.deltaTime);
    }
}