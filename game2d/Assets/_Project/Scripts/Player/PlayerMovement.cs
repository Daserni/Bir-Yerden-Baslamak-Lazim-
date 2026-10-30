using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator animator;

    Vector2 moveInput;
    public Vector2 LastDir { get; private set; } = Vector2.down; // Varsayılan bakış yönü aşağı

    void Reset()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();
    }

    // Player Input component'i 'Send Messages' modundayken Move action'ı için bu metodu otomatik çağırır
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        if (moveInput != Vector2.zero)
        {
            LastDir = moveInput.normalized;
        }
    }

    void FixedUpdate()
    {
        // GameManager veya diyalog girdi engelliyorsa oyuncuyu durdur
        if (GameManager.Instance != null && GameManager.Instance.InputBlocked)
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetBool("IsMoving", false);
            return;
        }

        // Unity 6 Rigidbody2D linearVelocity kullanımı
        rb.linearVelocity = moveInput * moveSpeed;

        // Animator parametreleri
        if (animator != null)
        {
            animator.SetFloat("MoveX", moveInput.x);
            animator.SetFloat("MoveY", moveInput.y);
            animator.SetBool("IsMoving", moveInput != Vector2.zero);
        }
    }
}