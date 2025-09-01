using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class PlayerMovementWASD : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody rb;
    private Animator animator;
    private Vector3 moveInput;
    private float fixedY; // Y bloqueada

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        animator.applyRootMotion = false;

        fixedY = transform.position.y; // guardamos la altura inicial
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        moveInput = new Vector3(h, 0f, v).normalized;

        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            transform.rotation = Quaternion.LookRotation(moveInput, Vector3.up);
        }
    }

    void FixedUpdate()
    {
        Vector3 newPos = transform.position + moveInput * moveSpeed * Time.fixedDeltaTime;
        newPos.y = fixedY; // bloqueamos Y
        rb.MovePosition(newPos);
    }
}
