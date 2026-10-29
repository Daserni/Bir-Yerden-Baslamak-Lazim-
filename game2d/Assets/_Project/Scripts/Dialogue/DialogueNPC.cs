using UnityEngine;

public class DialogueNPC : MonoBehaviour, IInteractable
{
    public string npcId;
    public DialogueSet[] sets;   // üstten alta bakılır, en alta koşulsuz varsayılanı koy

    public void Interact()
    {
        if (DialogueManager.Instance.IsOpen) return;
        foreach (var s in sets)
            if (s.IsMet()) { DialogueManager.Instance.Play(s, npcId); return; }
    }
}