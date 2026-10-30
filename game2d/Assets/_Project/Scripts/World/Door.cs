using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] Transform targetPoint;
    [SerializeField] string requiredKey;
    [SerializeField] int minValue = 1;
    [SerializeField] string lockedSound = "locked";
    [SerializeField] string openSound = "door";

    public void Interact()
    {
        // Anahtar/şart kontrolü (Şart tanımlıysa ve karşılanmıyorsa kapı açılmaz)
        if (!string.IsNullOrEmpty(requiredKey) && !GameState.Has(requiredKey, minValue))
        {
            if (SoundManager.Instance != null && !string.IsNullOrEmpty(lockedSound))
                SoundManager.Instance.Play(lockedSound);
            return;
        }

        // Geçiş sesi
        if (SoundManager.Instance != null && !string.IsNullOrEmpty(openSound))
            SoundManager.Instance.Play(openSound);

        // Oyuncuyu hedef noktaya ışınla
        if (targetPoint != null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) player.transform.position = targetPoint.position;
        }
    }
}