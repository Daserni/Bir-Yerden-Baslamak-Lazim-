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

        // Sola / Sağa bakışa göre Sprite Aynalama (Flip X)
        FlipSprite();

        // Animator parametreleri
        if (animator != null)
        {
            // Hareket varsa hareket yönünü, duruyorsa en son bakılan yönü Animator'a yolla
            Vector2 animDir = (moveInput != Vector2.zero) ? moveInput : LastDir;

            animator.SetFloat("MoveX", animDir.x);
            animator.SetFloat("MoveY", animDir.y);
            animator.SetBool("IsMoving", moveInput != Vector2.zero);
        }
    }

    // Sola gidiliyorsa karakteri sola aynalar, sağa gidiliyorsa normale döndürür
    void FlipSprite()
    {
        if (moveInput.x < -0.01f)
        {
            // Sola giderken X ölçeğini negatif yap
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (moveInput.x > 0.01f)
        {
            // Sağa giderken X ölçeğini pozitif yap
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
}