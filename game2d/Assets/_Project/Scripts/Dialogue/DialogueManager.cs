using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text nameText, bodyText;
    [SerializeField] Image portraitImage;
    [SerializeField] Button[] choiceButtons;   // 3-4 tane, çocuklarında TMP_Text
    [SerializeField] float charDelay = 0.03f;

    public bool IsOpen { get; private set; }

    DialogueSet current; string npcId; int index; bool typing; Coroutine routine;

    void Awake() { Instance = this; panel.SetActive(false); HideChoices(); }

    public void Play(DialogueSet set, string id)
    {
        current = set; npcId = id; IsOpen = true;
        panel.SetActive(true);
        Show(0);
    }

    void Show(int i)
    {
        if (i < 0 || i >= current.nodes.Length) { Close(); return; }
        index = i;
        var n = current.nodes[i];
        nameText.text = n.speaker;
        portraitImage.sprite = n.portrait;
        portraitImage.enabled = n.portrait != null;
        HideChoices();
        routine = StartCoroutine(Type(n));
    }

    IEnumerator Type(DialogueNode n)
    {
        typing = true;
        bodyText.text = n.text;
        bodyText.maxVisibleCharacters = 0;
        for (int i = 0; i < n.text.Length; i++)
        {
            bodyText.maxVisibleCharacters = i + 1;
            if (i % 2 == 0 && !char.IsWhiteSpace(n.text[i])) SoundManager.Instance.Play("blip", 0.1f);
            yield return new WaitForSecondsRealtime(charDelay);
        }
        Finish(n);
    }

    void Finish(DialogueNode n)
    {
        typing = false;
        bodyText.maxVisibleCharacters = int.MaxValue;
        if (n.choices != null && n.choices.Length > 0) ShowChoices(n.choices);
    }

    // Interact tuşuna basılınca PlayerInteractor bunu çağırır
    public void Advance()
    {
        if (!IsOpen) return;
        var n = current.nodes[index];
        if (typing) { StopCoroutine(routine); Finish(n); return; }
        if (n.choices != null && n.choices.Length > 0) return; // seçim bekleniyor
        Show(index + 1);
    }

    void ShowChoices(Choice[] cs)
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool active = i < cs.Length;
            choiceButtons[i].gameObject.SetActive(active);
            if (!active) continue;
            var c = cs[i];
            choiceButtons[i].GetComponentInChildren<TMP_Text>().text = c.text;
            choiceButtons[i].onClick.RemoveAllListeners();
            choiceButtons[i].onClick.AddListener(() => Pick(c));
        }
    }

    void Pick(Choice c)
    {
        if (!string.IsNullOrEmpty(c.setKey)) GameState.Set(c.setKey, c.setValue);
        Show(c.nextIndex);
    }

    void HideChoices() { foreach (var b in choiceButtons) b.gameObject.SetActive(false); }

    void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        GameState.Set("talked_" + npcId, 1);   // "tekrar konuşma" setleri bunu koşul yapar
    }
}