using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI Elemanları")]
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] GameObject continuePrompt; // Sağ/Sol alttaki "E" tuşu ikonu/yazısı
    [SerializeField] Transform choiceContainer;  // Vertical Layout Group olan kapsayıcı
    [SerializeField] Button[] choiceButtons;    // Seçenek butonları
    [SerializeField] float charDelay = 0.03f;

    public bool IsOpen { get; private set; }

    DialogueSet current;
    string npcId;
    string currentVoiceSound;
    int index;
    bool typing;
    Color originalTextColor;
    Coroutine routine;

    void Awake()
    {
        Instance = this;
        if (panel != null) panel.SetActive(false);
        HideChoices();
        if (continuePrompt != null) continuePrompt.SetActive(false);
        if (bodyText != null)
        {
            originalTextColor = bodyText.color; // Mavi rengi aklında tutar
        }
    }

    // Play metodu artık optional (isteğe bağlı) ses ismi parametresi de alıyor
    public void Play(DialogueSet set, string id, string voiceSoundName = "blip")
    {
        current = set;
        npcId = id;
        currentVoiceSound = string.IsNullOrEmpty(voiceSoundName) ? "blip" : voiceSoundName;
        IsOpen = true;
        if (panel != null) panel.SetActive(true);
        Show(0);
    }

    void Show(int i)
    {
        if (i < 0 || i >= current.nodes.Length) { Close(); return; }
        index = i;
        var n = current.nodes[i];

        // Yeni metin başlarken stili sıfırla (normal metin)
        bodyText.fontStyle = FontStyles.Normal;
        bodyText.color = originalTextColor; // Veya UI fontunun varsayılan rengi

        HideChoices();
        if (continuePrompt != null) continuePrompt.SetActive(false);

        routine = StartCoroutine(Type(n));
    }

    IEnumerator Type(DialogueNode n)
    {
        typing = true;
        bodyText.text = n.text;
        bodyText.maxVisibleCharacters = 0;
        if (SoundManager.Instance != null) SoundManager.Instance.Play(currentVoiceSound, 0.1f);
        for (int i = 0; i < n.text.Length; i++)
        {
            bodyText.maxVisibleCharacters = i + 1;
            
            yield return new WaitForSecondsRealtime(charDelay);
        }

        Finish(n);
    }

    void Finish(DialogueNode n)
    {
        typing = false;
        bodyText.maxVisibleCharacters = int.MaxValue;

        // Eğer bu adımda seçenek varsa
        if (n.choices != null && n.choices.Length > 0)
        { 
            if (continuePrompt != null) continuePrompt.SetActive(false);
            ShowChoices(n.choices);
        }
        else
        {
            // Seçenek yoksa "E" tuşu ikonunu/yazısını göster
            if (continuePrompt != null) continuePrompt.SetActive(true);
        }
    }

    // PlayerInteractor (E tuşu) bunu çağırır
    public void Advance()
    {
        if (!IsOpen) return;
        var n = current.nodes[index];

        // Yazı yazılıyorsa anında tamamla
        if (typing)
        {
            StopCoroutine(routine);
            Finish(n);
            return;
        }

        // Seçenek bekleniyorsa E tuşuyla bir sonraki adıma geçme
        if (n.choices != null && n.choices.Length > 0) return;

        // Özel bir yönlendirme (nextIndex) verilmişse ona git
        if (n.nextIndex == -1)
        {
            Close(); // Diyalogu bitir
        }
        else if (n.nextIndex >= 0)
        {
            Show(n.nextIndex); // Belirtilen Node'a git
        }
        else
        {
            Show(index + 1); // Varsayılan: Bir sonraki sıradaki Node'a git
        }
    }

    void ShowChoices(Choice[] cs)
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool active = i < cs.Length;
            choiceButtons[i].gameObject.SetActive(active);

            if (!active) continue;

            var c = cs[i];
            var btnText = choiceButtons[i].GetComponentInChildren<TMP_Text>();
            if (btnText != null) btnText.text = c.text;

            choiceButtons[i].onClick.RemoveAllListeners();
            choiceButtons[i].onClick.AddListener(() => Pick(c));
        }
    }

    void Pick(Choice c)
    {
        if (!string.IsNullOrEmpty(c.setKey)) GameState.Set(c.setKey, c.setValue);
        if (c.nextIndex < 0) Close();
        Show(c.nextIndex);
    }

    void HideChoices()
    {
        foreach (var b in choiceButtons)
        {
            if (b != null) b.gameObject.SetActive(false);
        }
    }

    void Close()
    {
        IsOpen = false;
        if (panel != null) panel.SetActive(false);
        if (continuePrompt != null) continuePrompt.SetActive(false);
        GameState.Set("talked_" + npcId, 1);

        // Tetiklenen olayı bul, SceneEventManager'a yolla ve durumu sıfırla ki tekrar tetiklenmesin
        CheckAndTriggerEvent("fountain_bad");
        CheckAndTriggerEvent("fountain_good");
        CheckAndTriggerEvent("runner_bad");
        CheckAndTriggerEvent("runner_good");
        CheckAndTriggerEvent("park_bad");
        CheckAndTriggerEvent("park_good");
        CheckAndTriggerEvent("lake_bad");
        CheckAndTriggerEvent("lake_good");
        CheckAndTriggerEvent("librarian_bad");  // <-- EĞER KÜTÜPHANECİ VARSA EKLE
        CheckAndTriggerEvent("librarian_good"); // <-- EĞER KÜTÜPHANECİ VARSA EKLE
    }

    // Yardımcı metod (Kod kalabalığını ve hatayı önler)
    void CheckAndTriggerEvent(string eventKey)
    {
        if (GameState.Get(eventKey) == 1)
        {
            GameState.Set(eventKey, 0); // Durumu sıfırla
            GameState.Set(eventKey + "_done", 1); // Belirli durumun hafızada kalması için
            SceneEventManager.Instance?.HandleEvent(eventKey);
        }
    }
}