using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float kecepatan = 5f;
    public float mouseSensitivity = 2f;
    public float lookXLimit = 60f;
    public Camera playerCamera;

    private Rigidbody rb;
    private float horizontal;
    private float vertical;
    private float rotationX = 0f;

    void Start()
    {
        // import Rigidbody
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb.freezeRotation = true;
    }

    void Update()
    {
        Movement();
        CursorHandle();
    }

    void Movement()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical   = Input.GetAxis("Vertical");
    }

    void CursorHandle()
    {
        rotationX += -Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

        float rotationY = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(0, rotationY, 0);
    }

    void FixedUpdate()
    {
        Vector3 move = (transform.forward * vertical + transform.right * horizontal) * kecepatan;

        rb.linearVelocity = new Vector3(
            move.x,
            rb.linearVelocity.y,
            move.z
        );
    }
}