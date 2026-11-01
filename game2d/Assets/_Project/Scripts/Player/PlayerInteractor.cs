using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] float interactDistance = 1.2f;
    [SerializeField] LayerMask interactableLayer;
    [SerializeField] PlayerMovement movement;

    void Reset()
    {
        movement = GetComponent<PlayerMovement>();
        interactableLayer = LayerMask.GetMask("Interactable");
    }

    void Awake()
    {
        if (movement == null) movement = GetComponent<PlayerMovement>();
    }

    public void OnInteract(InputValue value)
    {
        if (!value.isPressed) return;

        // Diyalog açıksa yazıyı ilerlet
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen)
        {
            DialogueManager.Instance.Advance();
            return;
        }

        // Oyun duraklatılmışsa işlem yapma
        if (GameManager.Instance != null && GameManager.Instance.IsPaused) return;

        // Bakılan yönde etkileşim nesnesi ara
        Vector2 checkPos = (Vector2)transform.position + (movement.LastDir * 0.5f);
        Collider2D hit = Physics2D.OverlapCircle(checkPos, interactDistance, interactableLayer);

        if (hit != null)
        {
            if (hit.TryGetComponent<IInteractable>(out var interactable))
            {
                Debug.Log($"[Etkileşim] {hit.name} ile etkileşime geçildi.");
                interactable.Interact();
            }
            else
            {
                Debug.LogWarning($"[Etkileşim Uyarısı] {hit.name} nesnesinde IInteractable bileşeni bulunamadı.");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (movement == null) movement = GetComponent<PlayerMovement>();
        Vector2 checkPos = (Vector2)transform.position + ((movement != null ? movement.LastDir : Vector2.down) * 0.5f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkPos, interactDistance);
    }
}