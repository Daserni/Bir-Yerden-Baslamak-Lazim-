using System.Collections;
using TMPro;
using UnityEngine;

public class SceneEventManager : MonoBehaviour
{
    public static SceneEventManager Instance;

    [Header("Ending Panels (Bitiş Panelleri)")]
    [SerializeField] GameObject goodEndingPanel;
    [SerializeField] GameObject badEndingPanel;

    [Header("Panel Text Mesh Pro Referansları")]
    [SerializeField] private TMP_Text goodEndingText;
    [SerializeField] private TMP_Text badEndingText;

    [Header("Credits & Final İçerikleri")]
    [TextArea(3, 8)]
    [SerializeField] private string creditsTextContent = "KODLAMA & OYUN TASARIMI\nFatih Şahinoğlu\n\nGÖRSEL & ART\n[Arkadaşının Adı]";

    [TextArea(2, 4)]
    [SerializeField] private string thanksTextContent = "Oynadığınız için teşekkürler!\nOyun birazdan otomatik kapatılacak...";

    private int completedInteractions = 0;
    private int goodChoiceCount = 0;

    void Awake() { Instance = this; }

    public void HandleEvent(string eventKey)
    {
        switch (eventKey)
        {
            case "fountain_bad":
            case "runner_bad":
            case "park_bad":
            case "lake_bad":
            case "librarian_bad":
                RegisterInteraction(isGood: false, eventKey);
                break;

            case "fountain_good":
            case "runner_good":
            case "park_good":
            case "lake_good":
            case "librarian_good":
                RegisterInteraction(isGood: true, eventKey);
                break;

            default:
                if (eventKey.EndsWith("_good")) RegisterInteraction(isGood: true, eventKey);
                else if (eventKey.EndsWith("_bad")) RegisterInteraction(isGood: false, eventKey);
                else Debug.LogWarning($"<color=yellow>[SceneEventManager]</color> İşlenemeyen Event Key: {eventKey}");
                break;
        }
    }

    void RegisterInteraction(bool isGood, string sourceKey = "")
    {
        completedInteractions++;
        if (isGood) goodChoiceCount++;
        Debug.Log($"<color=green>[SceneEventManager]</color> Etkileşim Sayıldı! Kaynak: <b>{sourceKey}</b> | Toplam Tamamlanan: <b>{completedInteractions}/5</b> | İyi Seçim: <b>{goodChoiceCount}</b>");

        if (completedInteractions >= 5)
        {
            Debug.Log("<color=red>[SceneEventManager]</color> 5 etkileşim tamamlandı, CheckEnding() çağrılıyor!");
            CheckEnding();
        }
    }

    void CheckEnding()
    {
        var playerInput = FindFirstObjectByType<UnityEngine.InputSystem.PlayerInput>();
        if (playerInput != null) playerInput.enabled = false;

        if (goodChoiceCount >= 3)
        {
            if (goodEndingPanel != null) goodEndingPanel.SetActive(true);
            thanksTextContent = thanksTextContent + "\n(İYİ SON)";
            StartCoroutine(AutoEndingSequence(goodEndingText));
        }
        else
        {
            if (badEndingPanel != null) badEndingPanel.SetActive(true);
            thanksTextContent = thanksTextContent + "\n(KÖTÜ SON)";
            StartCoroutine(AutoEndingSequence(badEndingText));
        }
    }

    IEnumerator AutoEndingSequence(TMP_Text targetText)
    {
        if (targetText == null) yield break;

        // 1. İlk Son Yazısında 2 saniye bekle
        yield return new WaitForSeconds(2.0f);

        // 2. Jenerik / Yapımcıları göster, 3.5 saniye bekle
        targetText.text = creditsTextContent;
        yield return new WaitForSeconds(3.5f);

        // 3. Teşekkür yazısını önce ortala sonra göster
        targetText.alignment = TextAlignmentOptions.Center;
        targetText.text = thanksTextContent;

        // 4. Ekranda 5 saniye bekleyip oyundan direkt at
        yield return new WaitForSeconds(5.0f);

        Debug.Log("5 saniye doldu, Ana Menüye dönülüyor...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");

    }
}