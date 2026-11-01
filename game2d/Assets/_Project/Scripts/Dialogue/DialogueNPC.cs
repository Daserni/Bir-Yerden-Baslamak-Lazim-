using UnityEngine;

public class DialogueNPC : MonoBehaviour, IInteractable
{
    public string npcId;
    [Header("Diyalog Ses Efekti İsmi")]
    [Tooltip("SoundManager içindeki sesin tam adını yazın (Örn: diyalog-sesi-ince)")]
    public string voiceSoundName = "mid"; // Varsayılan değer

    [Header("Etkileşim Anı Animasyonu (İsteğe Bağlı)")]
    [SerializeField] private Animator npcAnimator;
    [SerializeField] private string interactTriggerName;

    public DialogueSet[] sets;   // üstten alta bakılır, en alta koşulsuz varsayılanı koy

    public void Interact()
    {
        if (DialogueManager.Instance.IsOpen) return;
        // Etkileşime geçildiği an tanımlı animasyon varsa direkt oynat
        if (npcAnimator != null && !string.IsNullOrEmpty(interactTriggerName))
        {
            npcAnimator.SetTrigger(interactTriggerName);
        }

        foreach (var s in sets)
            if (s.IsMet()) { DialogueManager.Instance.Play(s, npcId, voiceSoundName); return; }
    }
}