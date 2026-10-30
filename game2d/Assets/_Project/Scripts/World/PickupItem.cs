using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] string itemKey = "trash";
    [SerializeField] int amount = 1;
    [SerializeField] string soundName = "pickup";

    public void Interact()
    {
        // GameState'e eşya miktarını ekle
        GameState.Add(itemKey, amount);

        // Ses çal (SoundManager varsa)
        if (SoundManager.Instance != null && !string.IsNullOrEmpty(soundName))
        {
            SoundManager.Instance.Play(soundName, 0.1f);
        }

        // Nesneyi sahneden kaldır
        Destroy(gameObject);
    }
}